# Exception catalogue

> **Why this matters.** The honest comparison at the heart of this project lives
> in the exceptions, not the happy path. Anything can process a clean invoice;
> the difference between a clerk, a robot and an integration layer shows up when
> the input is ambiguous or the environment misbehaves. This catalogue fixes the
> full set of deviations **in Act 1** so Acts 2 and 3 face identical inputs and
> the only variable is the approach.
>
> Every data exception is exercised by a specific sample invoice (see the
> [manifest](../../tools/invoice-generator/invoices.json) and
> [03 — Decision tables](03-decision-tables.md)). Every system exception is
> produced on demand by a deliberate legacy behaviour of VeteranERP or
> LedgerMaster 98 (built in Act 1, weeks 3–5).

## How to read this

Each entry lists the **trigger**, how it is **detected**, and the expected
handling in each act:

- **AS-IS** — what the human clerk does today.
- **Act 2 (robot)** — what a properly built UiPath REFramework robot does. RPA
  distinguishes **business exceptions** (the data is the problem — park it, move
  on) from **application exceptions** (the environment is the problem — retry,
  then escalate). Each entry says which it is.
- **Act 3 (integration)** — what the API-first + AI layer does, always with the
  rule "low confidence → human, never silent guessing."

---

## A. Data / content exceptions (input-driven)

These are properties of the invoice. They are the same bytes for all three acts.

### EXC-01 — Unknown item (not in the master at all)
- **Trigger:** an invoice line whose goods do not correspond to any item in
  VeteranERP's master. Sample: **INV-2026-0014**, line 2 — *"Wartel M20 messing
  vernikkeld"* (cable gland), vendor code `EM-CG20`, which maps to nothing.
- **Detection:** lookup by code fails *and* no description match is credible.
- **AS-IS:** clerk parks the line, queries the requester or procurement; the rest
  of the invoice can still be processed. The line is **not** entered as an order.
- **Act 2 (robot):** **business exception.** The queue item (or the offending
  line) is marked failed with reason `UNKNOWN_ITEM` and lands in the exception
  queue; the robot continues with the next item. No retry — retrying cannot help.
- **Act 3 (integration):** the matcher returns no candidate above threshold →
  the line is routed to the human exception view with the extracted text and a
  "create item / reject" action. Deterministic: an unknown item is never
  invented.
- **Routing:** DT3 catch-all → `EXCEPTION` (see 03).

### EXC-02 — Vendor item code not in the mapping table (description-only line)
- **Trigger:** the vendor's printed code is not in `vendor_item_codes`, so the
  line can only be resolved from its description. This is the deliberate gap in
  the seed data. Samples: **INV-2026-0012** (`DC-TR10` → threaded rod
  `ITM-10005`), **INV-2026-0013** (`WB-DMS200`, German *"Drehmomentschlüssel"* →
  torque wrench `ITM-40003`), and **INV-2026-0015** lines 15–16.
- **Detection:** exact code lookup misses; a description is present.
- **AS-IS:** clerk reads the description — sometimes across languages — and uses
  judgement to pick the internal item. Slow but usually correct.
- **Act 2 (robot):** VeteranERP search is **exact match only**, so the robot has
  no path to resolve these. Best case it is engineered to treat them as a
  **business exception** (`NO_CODE_MATCH`) and queue them — i.e. the robot
  *cannot* do the clerk's judgement work. This is the limitation Act 3 removes.
- **Act 3 (integration):** the **fuzzy matcher** (embeddings/LLM) proposes the
  internal item with a **confidence score**. Above threshold → auto-resolved and
  logged with the score; below → human confirms once, and the confirmed pairing
  is written back to the mapping table so it is exact next time (the table
  *learns*). This is the project's hero capability.
- **Routing once matched:** normal DT1–DT3 (all sample cases here resolve to
  `AUTO_APPROVE`).

### EXC-03 — Unreadable / scanned line (no text layer)
- **Trigger:** the invoice is a scan (rasterised, skewed, noisy) with no
  reliable text layer. Samples: **INV-2026-0010**, **INV-2026-0011** (`render:
  scanned`).
- **Detection:** no/low-quality embedded text; OCR/vision confidence varies by
  line.
- **AS-IS:** clerk simply reads the paper/scan. No issue for a human.
- **Act 2 (robot):** PDF data-extraction over a pure image fails or needs an OCR
  engine bolted on; quality is unreliable. Depending on the Act 2 extraction
  decision (open decision #3), low-confidence lines become a **business
  exception** for manual keying. Demonstrates that "the robot read the invoice"
  quietly depends on the invoice being digital.
- **Act 3 (integration):** vision/LLM extraction into a **strict JSON schema**;
  schema validation rejects malformed output; per-field confidence below
  threshold → human queue. Same guardrail as every other LLM output.

### EXC-04 — Price deviation beyond tolerance (controlled, not an error)
- **Trigger:** invoiced unit price deviates > 2 % from the item's contract price.
  Samples: **INV-2026-0008** (€0.21 vs €0.18, +16.7 %), **INV-2026-0009**
  (€13.20 vs €12.50, +5.6 %).
- **Detection:** compare invoiced price to `contract_price`.
- **AS-IS / Act 2 / Act 3:** this is a **routing** outcome, not a failure — it
  suppresses auto-approval and sends the line to a manager (currently
  team manager; see the open refinement in 03). Listed here so it is not
  mistaken for an exception: the line is fully processable, just not silently.

---

## B. System / application exceptions (environment-driven)

These are produced by the legacy apps' deliberate behaviours, mostly biting in
Act 2. They are why a robot that works on Monday breaks on Tuesday.

### EXC-05 — Session timeout (VeteranERP)
- **Trigger:** inactivity past the session limit; a modal "session expired" page
  appears mid-task. Most likely on long invoices (**INV-2026-0015**, 16 lines).
- **AS-IS:** clerk logs back in and resumes, mildly annoyed.
- **Act 2 (robot):** **application exception.** The robot must detect the modal,
  re-authenticate, and resume the current queue item idempotently (retry policy
  in REFramework). Handled well, it is invisible; handled badly, it double-posts
  or stalls.
- **Act 3 (integration):** not applicable — there is no UI session; the adapter
  talks to the database/API.

### EXC-06 — Auto-generated control IDs reshuffle on a "version bump" (VeteranERP)
- **Trigger:** a build flag regenerates element IDs (`ctl00_Main_Grid_ctl03_…`
  style), simulating a vendor release. This is the **centrepiece of the Act 2
  failure demo.**
- **AS-IS:** invisible to a human — the page looks the same.
- **Act 2 (robot):** selectors break; the robot dies, often mid-queue. This is
  not a handleable exception so much as the structural fragility of UI
  automation. Act 2's post documents diagnosis time, fix cost, and the
  N robots × M apps × release-cadence multiplier.
- **Act 3 (integration):** **immune** — nothing depends on the rendered DOM.
  Flipping the same flag changes nothing. This is Act 3's mirror-image
  resilience demo.

### EXC-07 — Nightly batch window banner blocks the UI (VeteranERP)
- **Trigger:** a cron-style toggle shows a "nightly batch in progress" banner
  that disables interaction.
- **AS-IS:** clerk waits or comes back later.
- **Act 2 (robot):** **application exception** — detect the banner, back off and
  retry later (scheduling/retry concern for unattended runs at 3 a.m.).
- **Act 3 (integration):** not applicable at the UI level; the adapter's
  availability is its own concern, handled by ordinary service health checks.

### EXC-08 — Order-entry wizard loses state on back-navigation (LedgerMaster 98)
- **Trigger:** navigating back in the multi-step order wizard discards entered
  lines; each line is its own postback.
- **AS-IS:** clerk learns never to press Back; re-keys if it happens.
- **Act 2 (robot):** **application exception** risk — the robot must drive the
  wizard strictly forward and verify each line was accepted before continuing.
- **Act 3 (integration):** not applicable — posting is a single idempotent
  transaction through the adapter (see EXC-09).

### EXC-09 — Duplicate posting on retry (idempotency)
- **Trigger:** any retry after a partial success (timeout mid-entry, re-run of a
  queue item) risks creating the order twice.
- **AS-IS:** clerk notices the confirmation number was already issued and stops.
- **Act 2 (robot):** must scrape and record the LedgerMaster **confirmation
  number** and guard against re-entry; getting this wrong produces duplicate
  purchase orders.
- **Act 3 (integration):** **idempotent posting** by construction — a natural
  key (invoice id + line) makes re-posting a no-op. Called out as a senior
  design property, not an afterthought.

---

## Coverage summary

| Code | Exception | Exercised by | Primary act affected |
|---|---|---|---|
| EXC-01 | Unknown item | INV-2026-0014 (L2) | all (exception queue) |
| EXC-02 | Unmapped code / description-only | INV-2026-0012, -0013, -0015 (L15–16) | Act 2 fails; Act 3 hero |
| EXC-03 | Scanned / unreadable | INV-2026-0010, -0011 | Act 2 weak; Act 3 vision |
| EXC-04 | Price deviation (routing) | INV-2026-0008, -0009 | all (manager approval) |
| EXC-05 | Session timeout | INV-2026-0015 (volume) | Act 2 |
| EXC-06 | Control-ID reshuffle | VeteranERP version-bump flag | Act 2 (breaks) vs Act 3 (immune) |
| EXC-07 | Batch-window banner | VeteranERP toggle | Act 2 |
| EXC-08 | Wizard state loss | LedgerMaster wizard | Act 2 |
| EXC-09 | Duplicate posting | any retry path | Act 2 risk; Act 3 idempotent |

The data exceptions (EXC-01–04) are guaranteed present in the committed sample
set and checked by [`validate.py`](../../tools/invoice-generator/validate.py).
The system exceptions (EXC-05–09) are switched on by app behaviours implemented
in Act 1, weeks 3–5, and become the script for the Act 2 failure demo and the
Act 3 resilience demo.
