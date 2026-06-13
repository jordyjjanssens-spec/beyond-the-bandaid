# Beyond the Bandaid

[![CI](https://github.com/jordyjjanssens-spec/beyond-the-bandaid/actions/workflows/ci.yml/badge.svg)](https://github.com/jordyjjanssens-spec/beyond-the-bandaid/actions/workflows/ci.yml)

> **RPA is usually a bandaid.** Robots imitate humans at a UI because legacy systems offer no other door in. This project builds the same business process three times — manually on two convincingly painful mock legacy apps, then with a properly engineered UiPath robot, then with an API-first integration layer where AI agents handle the fuzzy parts and deterministic rules handle the rest — and compares them honestly.

## The three acts

| Act | What | Status |
|---|---|---|
| **1 — The problem** | Two mock legacy apps (**VeteranERP**, **LedgerMaster 98**), seed data, sample invoices, process docs | 🚧 in progress |
| **2 — The bandaid** | A well-built UiPath REFramework robot… that still breaks when the UI changes | ⏳ planned |
| **3 — The cure** | Integration layer: LLM extraction & fuzzy matching with confidence scores, deterministic rules engine, approval UI, ops dashboard | ⏳ planned |

The business process: vendor invoice (PDF) → item lookup → rule-based enrichment → optional approval → purchase order entry. A canonical RPA case, chosen deliberately.

## Process, rules & sample data (Act 1)

The functional baseline that all three acts share is documented in
[`docs/process/`](docs/process/):

- [AS-IS process](docs/process/01-as-is-process.md) and its [BPMN](docs/process/02-bpmn.svg)
- [Decision tables DT1–DT3](docs/process/03-decision-tables.md) (rules as data)
- [Exception catalogue](docs/process/04-exception-catalogue.md)

The 15 sample invoices live in
[`tools/invoice-generator/samples/`](tools/invoice-generator/samples/) — clean,
over-threshold, price-deviation, scanned, description-only (fuzzy-match),
unknown-item and multi-page cases, all generated from a single
[manifest](tools/invoice-generator/invoices.json).
[`validate.py`](tools/invoice-generator/validate.py) recomputes every line's
routing from the decision tables and asserts it matches the manifest, so the
sample set can never silently drift from the rules (it runs in CI).

## Quickstart

```bash
docker compose up --build
```

- VeteranERP (item master): http://localhost:8081
- LedgerMaster 98 (accounting): http://localhost:8082

Both apps are currently Week-1 placeholders; the legacy pastiche lands in Act 1, weeks 3–5.

### Seed the databases

```bash
dotnet run --project seed/Bandaid.Seeder
```

Creates `data/veteran-erp.db` and `data/ledgermaster98.db` (SQLite) and fills them w