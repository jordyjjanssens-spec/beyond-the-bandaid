# Decision tables (DT1–DT3)

> **Rules are data, not code.** The three decision tables below are stored as
> rows, not branches. In the .NET apps they live in
> [`SeedData.DecisionTableRows`](../../seed/Bandaid.Data/Seeding/SeedData.cs)
> (entity [`DecisionTableRow`](../../seed/Bandaid.Data/Entities/DecisionTableRow.cs));
> the same rows are mirrored here as CSV under
> [`decision-tables/`](decision-tables/) so the documentation, the sample-invoice
> validator, and later the Act 3 rules engine all read one shape. Keeping the
> logic as data is a deliberate talking point: in Act 3 a deterministic,
> versioned, auditable rules engine handles exactly this, and an LLM handles
> nothing here.

## Evaluation model

All three tables share one evaluation model:

- Rows are evaluated in ascending `row_order`; **first match wins**.
- `*` is a **wildcard** that matches any value for that column.
- DT1 and DT2 match on discrete keys; DT3 matches on numeric ranges.
- Each table ends with a **catch-all** so evaluation always produces an output —
  there is no silent "no rule matched". For DT1/DT2 an unmatched lookup is
  itself an exception (see [04 — Exception catalogue](04-exception-catalogue.md));
  for DT3 the catch-all is an explicit `EXCEPTION` route.

The wildcard ordering matters: specific rows must precede wildcard rows. In DT1,
`TOOL/MAINT` and `TOOL/PROD` are listed explicitly; in DT2 every row is already
wildcarded on category, so country alone decides.

## DT1 — Cost centre

**Input:** (item category, ordering department). **Output:** cost centre code.
Source: [`decision-tables/dt1-cost-center.csv`](decision-tables/dt1-cost-center.csv).

| # | Item category | Ordering dept | → Cost centre |
|---|---|---|---|
| 1 | FAST | PROD | CC-100 Production |
| 2 | FAST | MAINT | CC-200 Maintenance |
| 3 | ELEC | PROD | CC-100 Production |
| 4 | ELEC | MAINT | CC-200 Maintenance |
| 5 | SAFE | * | CC-300 Facilities |
| 6 | TOOL | MAINT | CC-200 Maintenance |
| 7 | TOOL | PROD | CC-100 Production |
| 8 | OFFC | * | CC-400 Office & Administration |

Reading it: production and maintenance consumables (fasteners, electrical,
tools) follow the department that ordered them; safety/PPE is always charged to
Facilities and office supplies always to Office & Administration, regardless of
who ordered. The **ordering department** is a processing input supplied per
invoice (it is not printed on the invoice) — see the
[invoice manifest](../../tools/invoice-generator/invoices.json).

## DT2 — Tax code

**Input:** (item category, vendor country). **Output:** tax code.
Source: [`decision-tables/dt2-tax-code.csv`](decision-tables/dt2-tax-code.csv).

| # | Item category | Vendor country | → Tax code |
|---|---|---|---|
| 1 | * | BE | V21 — domestic VAT 21 % |
| 2 | * | NL | ICV — intra-community acquisition, 0 % + reverse charge |
| 3 | * | DE | ICV — intra-community acquisition, 0 % + reverse charge |

A Belgian vendor bills domestic VAT; a Dutch or German vendor is an
intra-community acquisition where the buyer self-accounts the VAT (reverse
charge) and the invoice carries 0 %. Category does not currently affect the tax
code — every row is wildcarded on category — but the input is kept in the table
shape so a reduced-rate carve-out can be added later without changing the engine
(see *Refinement note 2*).

## DT3 — Approval routing

**Input:** line value (quantity × unit price) and price deviation (invoiced unit
price vs. the item's contract price, as a percentage). **Output:** approval
route. Source: [`decision-tables/dt3-approval-routing.csv`](decision-tables/dt3-approval-routing.csv).

| # | Min line value | Max line value | Max price deviation | → Route |
|---|---|---|---|---|
| 1 | — | €500 | ≤ 2 % | **AUTO_APPROVE** |
| 2 | — | €5,000 | — | **TEAM_MANAGER** |
| 3 | €5,000 | — | — | **SENIOR_MANAGER** |
| 4 | — | — | — | **EXCEPTION** (catch-all) |

How a line flows through it, first match wins:

- **Row 1** matches only when the line is *both* small (≤ €500) *and* priced
  within ±2 % of contract → no human needed.
- A small line whose price deviates **more** than 2 % fails row 1 and falls to
  **row 2** → team-manager approval. (This is the price-deviation branch the
  sample set exercises; see *Refinement note 1* on whether large deviations
  should escalate further.)
- **Row 2** catches anything up to €5,000 → team manager.
- **Row 3** catches anything above €5,000 → senior manager. At exactly €5,000,
  row 2 matches first (boundary is inclusive on the team-manager side).
- **Row 4** is reached only when line value cannot be computed — an unknown item
  or an unreadable line — and routes to the exception queue.

Worked routing examples (all verified by the validator,
[`tools/invoice-generator/validate.py`](../../tools/invoice-generator/validate.py)):

| Line value | Price deviation | Matches | Route |
|---:|---:|---|---|
| €90 | 0 % | row 1 | AUTO_APPROVE |
| €210 | +16.7 % | row 2 (row 1 fails on deviation) | TEAM_MANAGER |
| €1,236 | 0 % | row 2 | TEAM_MANAGER |
| €6,380 | 0 % | row 3 | SENIOR_MANAGER |
| n/a (unknown item) | n/a | row 4 | EXCEPTION |

## Refinement notes (open — confirm before locking)

These two points are flagged rather than silently decided, per the project's
"ask, don't assume" rule. They do not block Act 1; they should be resolved
before the Act 2 robot encodes the routing.

1. **Large price deviations currently do not escalate to a senior manager.** The
   original functional sketch in the project plan read *"price deviation > 2 % →
   senior manager"*, but the seeded DT3 only uses deviation as a gate on row 1
   (auto-approve). As it stands, a €300 line priced 30 % over contract goes to a
   **team manager**, not a senior manager. That may be the right call (low
   absolute value), or DT3 may want an explicit early row such as
   *"deviation > 10 % → SENIOR_MANAGER regardless of value"*. **Decision needed.**

2. **Tax code `V06` (reduced 6 % VAT) is in the master but unreachable by DT2.**
   The tax-code master seeds `V06`, yet no DT2 row produces it (every Belgian
   line gets `V21`). Either drop `V06` from the master for now, or add a
   category-specific reduced-rate row to DT2 (the category column already exists
   for this purpose). **Decision needed.**

## Keeping data and docs in sync

The CSVs here mirror `SeedData.DecisionTableRows`. Until the seeder is refactored
to read these CSVs directly (a candidate Act 1 refinement — it would make the
CSV the single source of truth and remove the duplication), treat **`SeedData.cs`
as authoritative** and update both together. The validator cross-checks the
sample invoices against the CSVs on every run, which will surface drift quickly.
