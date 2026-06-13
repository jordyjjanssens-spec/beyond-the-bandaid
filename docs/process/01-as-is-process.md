# AS-IS process: vendor invoice → purchase order

> **Scope.** This document describes the *current, manual* process exactly as a
> clerk performs it today against the two legacy systems — **VeteranERP** (item
> master) and **LedgerMaster 98** (accounting). It is the baseline that Act 2
> automates with a robot and Act 3 replaces with an integration layer. The same
> process, the same seed data and the same sample invoices are used in all three
> acts so the comparison is apples to apples.
>
> Companion documents: [02 — BPMN](02-bpmn.drawio) · [03 — Decision tables](03-decision-tables.md) · [04 — Exception catalogue](04-exception-catalogue.md).

## 1. Purpose and trigger

A supplier sends a **vendor invoice** (PDF) to a shared accounts-payable mailbox.
The clerk's job is to turn each invoice into a **purchase order** in the
accounting system, with every line correctly identified, costed, taxed, and —
where the rules demand it — approved by a manager. The process ends when the
order carries a confirmation number from LedgerMaster 98, or when a line lands
in the exception queue for manual follow-up.

The trigger is the arrival of an invoice in the mailbox. There is no upstream
purchase-order matching in this demo (no three-way match): the invoice *is* the
work item. This is deliberate — it keeps the scope to a single, self-contained
process while still exercising lookup, rule-based enrichment, approval routing
and data entry, which together cover the vast majority of real RPA invoice work.

## 2. Systems and data

| System | Role | Notable AS-IS pain |
|---|---|---|
| **Shared mailbox** | Inbound channel for invoice PDFs | No structure; PDFs are digital *or* scanned, single- or multi-page |
| **VeteranERP** | Item master — the system of record for items, contract prices, vendor item-code mappings, cost centres, tax codes and the decision tables | Exact-match search only, full postbacks, paginated results, two-tab item detail, session timeout, auto-generated control IDs |
| **LedgerMaster 98** | Accounting — where the purchase order is created | Frameset layout, multi-step wizard that loses state on back-navigation, one postback per order line, confirmation number only on a final printable page |

Both systems are seeded from a single shared data set (see
[`seed/Bandaid.Data/Seeding/SeedData.cs`](../../seed/Bandaid.Data/Seeding/SeedData.cs)),
so the master data is identical across acts. The data set contains five
vendors (Belgium, Netherlands, Germany), twenty-three items across five
categories (FAST, ELEC, SAFE, TOOL, OFFC), the vendor item-code mapping table
(**deliberately incomplete**), four cost centres, three tax codes, and the three
decision tables as rows.

A property worth stating up front, because the whole project turns on it: the
**vendor item-code mapping table is intentionally full of gaps.** Three items
(threaded rod `ITM-10005`, contactor `ITM-20004`, torque wrench `ITM-40003`)
have *no* vendor mapping at all, and most items are mapped for only one or two
of the five vendors. In the AS-IS world a human bridges those gaps by reading
the line description and using judgement. That human judgement is exactly what
the Act 2 robot cannot reproduce and what the Act 3 fuzzy matcher is built to
restore.

## 3. Actors

| Actor | AS-IS responsibility | Across the acts |
|---|---|---|
| **Vendor** | Sends the invoice | Unchanged in all acts — the input is fixed |
| **Clerk** | Reads the invoice, looks up each line in VeteranERP, applies the decision tables, routes for approval, enters the order in LedgerMaster 98 | Replaced by the robot in Act 2, by the integration layer in Act 3 |
| **Team manager** | Approves lines above the auto-approve threshold but within their limit | Stays human in every act; only the *approval experience* improves |
| **Senior manager** | Approves high-value lines and large price deviations | Stays human in every act |

The managers never go away. A recurring point of the project is that good
automation does not remove the human from genuinely human decisions — it removes
the human from the *clerical* work and makes the remaining human decisions
faster and better-evidenced.

## 4. The process, step by step

### Step 1 — Receive and open the invoice
The clerk opens the next invoice PDF from the mailbox. Invoices vary: some are
clean digital PDFs, some are scanned (rasterised, slightly skewed, noisy), some
run to multiple pages with fifteen or more lines. The clerk reads the **header**
(vendor, invoice number, invoice date, currency, totals) and the **lines** (the
vendor's own item code where present, a free-text description, quantity, and
unit price).

### Step 2 — Identify the vendor
The clerk matches the invoice's sender to a vendor record in VeteranERP. The
vendor record carries the **country**, which drives the tax decision (DT2), and
the payment terms. All five demo vendors exist in the master, so vendor
identification itself does not fail in this process — but note that the vendor's
country (BE / NL / DE) is what later determines domestic VAT versus an
intra-community acquisition with reverse charge.

### Step 3 — Look up each line in VeteranERP
For every invoice line the clerk must find the **internal item number**. Two
paths exist, and the clerk falls back from the first to the second:

1. **By vendor item code.** If the vendor printed a code the clerk recognises,
   they search VeteranERP for it via the vendor item-code mapping. Search is
   **exact match only** and results are **paginated ten per page** — every
   search is a full postback, and the item detail is split across a *General*
   tab and a *Financial* tab, so retrieving the GL account and contract price
   takes extra navigation.
2. **By description, using judgement.** When the vendor's code is not in the
   mapping table (the deliberate gaps), the clerk reads the description —
   sometimes in another language, e.g. a German supplier writing
   *"Drehmomentschlüssel 1/2 Zoll 40–200 Nm"* for a torque wrench — and decides
   which internal item it corresponds to. If they are confident, they proceed;
   if not, the line becomes an exception.

From the matched item the clerk records: internal item number, **category**, **GL
account**, and **current contract price**.

### Step 4 — Enrich each line with the decision tables
With category, department, vendor country, line value and contract price in
hand, the clerk applies the three decision tables (full logic in
[03 — Decision tables](03-decision-tables.md)):

- **DT1 — Cost centre** from (item category, ordering department).
- **DT2 — Tax code** from (item category, vendor country).
- **DT3 — Approval route** from (line value, price deviation from contract).

The **ordering department** (Production `PROD` or Maintenance `MAINT`) is not on
the invoice — it comes from the requisition / who asked for the goods — so the
clerk supplies it as a processing input. In this demo it is recorded per invoice
in the [invoice manifest](../../tools/invoice-generator/invoices.json).

### Step 5 — Route for approval where required
DT3 decides the route per line:

- **Auto-approve** — small value *and* price within tolerance: no human needed.
- **Team manager** — mid value, or a small line whose price deviates from
  contract beyond tolerance.
- **Senior manager** — high value.
- **Exception** — line cannot be processed (unknown item, unreadable line).

Lines needing approval wait for a manager. In the AS-IS world this is an email
with the line details; the manager replies "approved" or "rejected", and the
clerk resumes. This handoff is where invoices sit idle for days.

### Step 6 — Enter the order in LedgerMaster 98
Approved and auto-approved lines are keyed into LedgerMaster 98 as a purchase
order. The order-entry wizard is multi-step and **loses its state if the clerk
navigates back**; each line is added through its **own postback**; and the
**confirmation number** appears only on a final printable page, which the clerk
must read and record against the invoice. Lines that went to the exception queue
are *not* entered — they are parked for manual resolution.

### Step 7 — Archive and report
The clerk files the processed invoice, notes the LedgerMaster confirmation
number, and the exception queue retains anything unresolved. In a real shop this
closes the loop with a daily reconciliation; in the demo it is the natural end
of the work item.

## 5. Worked example

Invoice **INV-2026-0006** from *ElektroGroothandel Maes NV* (Belgium), ordering
department **Production**:

| Line | Vendor code | Item | Qty | Unit price | Line value | Category | Lookup |
|---|---|---|---:|---:|---:|---|---|
| 1 | `EM-FD22` | Frequency drive 2.2 kW (`ITM-20005`) | 3 | €412.00 | €1,236.00 | ELEC | exact, by code |

Enrichment: DT1 (ELEC, PROD) → cost centre **CC-100 Production**; DT2
(\*, BE) → tax code **V21** (domestic VAT 21 %); DT3 (line value €1,236, price at
contract) → **TEAM_MANAGER** (above the €500 auto-approve threshold, at or below
€5,000). The clerk emails the team manager, waits for approval, then enters one
order line in LedgerMaster 98 and records the confirmation number. One line —
multiple postbacks, one human handoff, two tabs of navigation, and a printable
page to scrape.

## 6. Volume and timing characteristics

These shape how painful Act 2 will be and how much Act 3 saves:

- **Per-line postbacks.** Every search and every order line is a server round
  trip. A sixteen-line invoice (see `INV-2026-0015`) is sixteen "Add line"
  postbacks plus the lookups.
- **Pagination.** Exact-match search returning paginated results means the
  robot, like the clerk, must handle "next page" navigation.
- **Session timeout.** VeteranERP logs the session out after inactivity and
  shows a modal "session expired" page; long invoices risk timing out mid-work.
- **Approval latency.** The manager handoff is asynchronous and unbounded — the
  dominant source of end-to-end delay, and untouched by Act 2 (the robot still
  emails and waits).

## 7. What "done" looks like for this document

The AS-IS process is fully specified when a reader can, with only this document,
the decision tables and the sample invoices, **execute the whole process by hand
end to end** against the two apps once they exist (Act 1, weeks 3–5). The BPMN in
[02](02-bpmn.drawio) renders the same flow as a swimlane diagram; the decision
logic is in [03](03-decision-tables.md); every way the process can deviate is
catalogued in [04](04-exception-catalogue.md).
