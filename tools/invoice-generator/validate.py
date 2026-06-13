#!/usr/bin/env python3
"""Validate the sample-invoice manifest against the decision tables.

This is the guard that keeps the sample set honest: it loads the decision
tables DT1-DT3 from docs/process/decision-tables/*.csv, recomputes the correct
cost centre, tax code and approval route for every invoice line straight from
those rules, and asserts the result equals the expected value recorded in
invoices.json. If the manifest ever drifts from the rules (or the rules change
without the manifest), this fails — so it doubles as a CI check.

No third-party dependencies: standard library only.

Exit code 0 = everything consistent; 1 = at least one mismatch.
"""
from __future__ import annotations

import csv
import json
import sys
from collections import Counter
from pathlib import Path
from typing import Optional

HERE = Path(__file__).resolve().parent
REPO = HERE.parent.parent
DT_DIR = REPO / "docs" / "process" / "decision-tables"
MANIFEST = HERE / "invoices.json"

# Expected shape of the set, straight from the project plan (§2 sample set).
EXPECTED_CASE_COUNTS = {
    "happy_path": 5,
    "over_threshold_team": 1,
    "over_threshold_senior": 1,
    "price_deviation": 2,
    "scanned": 2,
    "description_only": 2,
    "unknown_item": 1,
    "multi_page": 1,
}


def _num(value: str) -> Optional[float]:
    value = (value or "").strip()
    return float(value) if value else None


def load_dt1():
    rows = []
    with open(DT_DIR / "dt1-cost-center.csv", newline="", encoding="utf-8") as fh:
        for r in csv.DictReader(fh):
            rows.append((int(r["row_order"]), r["item_category"], r["ordering_department"], r["cost_center"]))
    return sorted(rows)


def load_dt2():
    rows = []
    with open(DT_DIR / "dt2-tax-code.csv", newline="", encoding="utf-8") as fh:
        for r in csv.DictReader(fh):
            rows.append((int(r["row_order"]), r["item_category"], r["vendor_country"], r["tax_code"]))
    return sorted(rows)


def load_dt3():
    rows = []
    with open(DT_DIR / "dt3-approval-routing.csv", newline="", encoding="utf-8") as fh:
        for r in csv.DictReader(fh):
            rows.append((
                int(r["row_order"]),
                _num(r["min_line_value"]),
                _num(r["max_line_value"]),
                _num(r["max_price_deviation_pct"]),
                r["route"],
            ))
    return sorted(rows)


def eval_dt1(dt1, category, department) -> Optional[str]:
    for _, key_cat, key_dept, out in dt1:
        if (key_cat in ("*", category)) and (key_dept in ("*", department)):
            return out
    return None


def eval_dt2(dt2, category, country) -> Optional[str]:
    for _, key_cat, key_country, out in dt2:
        if (key_cat in ("*", category)) and (key_country in ("*", country)):
            return out
    return None


def eval_dt3(dt3, line_value, deviation_pct) -> str:
    for _, min_v, max_v, max_dev, route in dt3:
        if min_v is not None and line_value < min_v:
            continue
        if max_v is not None and line_value > max_v:
            continue
        if max_dev is not None and deviation_pct > max_dev:
            continue
        return route
    return "EXCEPTION"


def main() -> int:
    dt1, dt2, dt3 = load_dt1(), load_dt2(), load_dt3()
    manifest = json.loads(MANIFEST.read_text(encoding="utf-8"))
    vendors = manifest["vendors"]
    invoices = manifest["invoices"]

    errors: list[str] = []
    line_count = 0
    case_counts: Counter[str] = Counter()

    for inv in invoices:
        case_counts[inv["case"]] += 1
        vendor = vendors[inv["vendor_code"]]
        country = vendor["country"]
        header_dept = inv["ordering_department"]

        for i, line in enumerate(inv["lines"], start=1):
            line_count += 1
            tag = f"{inv['id']} line {i} ({line.get('vendor_item_code')})"
            dept = line.get("ordering_department", header_dept)

            # Unknown item: lookup fails before enrichment -> exception.
            if line["internal_item_number"] is None:
                got_route = "EXCEPTION"
                got_cc = None
                got_tax = None
                if line.get("exception_type") != "unknown_item":
                    errors.append(f"{tag}: unknown item should have exception_type 'unknown_item'")
            else:
                line_value = round(line["qty"] * line["unit_price"], 2)
                contract = line["contract_price"]
                deviation = abs(line["unit_price"] - contract) / contract * 100 if contract else 0.0
                got_cc = eval_dt1(dt1, line["category"], dept)
                got_tax = eval_dt2(dt2, line["category"], country)
                got_route = eval_dt3(dt3, line_value, deviation)

            # Compare recomputed values against the manifest's expected values.
            for label, got, exp in (
                ("cost_center", got_cc, line["expected_cost_center"]),
                ("tax_code", got_tax, line["expected_tax_code"]),
                ("route", got_route, line["expected_route"]),
            ):
                if got != exp:
                    errors.append(f"{tag}: {label} expected {exp!r} but rules give {got!r}")

    # Structural checks on the set as a whole.
    if len(invoices) != 15:
        errors.append(f"expected 15 invoices, found {len(invoices)}")
    for case, want in EXPECTED_CASE_COUNTS.items():
        if case_counts.get(case, 0) != want:
            errors.append(f"case '{case}': expected {want}, found {case_counts.get(case, 0)}")

    print(f"Invoices: {len(invoices)}   Lines: {line_count}")
    print("Case coverage: " + ", ".join(f"{c}={case_counts.get(c, 0)}" for c in EXPECTED_CASE_COUNTS))

    if errors:
        print(f"\nFAIL — {len(errors)} problem(s):")
        for e in errors:
            print(f"  - {e}")
        return 1
    print("\nOK — every line routes through DT1-DT3 exactly as the manifest expects.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
