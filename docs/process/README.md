# Process documentation (Act 1)

The functional baseline for the whole project: the business process the robot
(Act 2) and the integration layer (Act 3) each reproduce, plus the rules and the
sample inputs they all share.

| Doc | Contents |
|---|---|
| [01 — AS-IS process](01-as-is-process.md) | Narrative of the current manual process: trigger, systems, actors, step-by-step flow, worked example, volume characteristics |
| [02 — BPMN](02-bpmn.svg) ([editable source](02-bpmn.drawio)) | Swimlane diagram of the AS-IS flow across Clerk / VeteranERP / Manager / LedgerMaster 98 |
| [03 — Decision tables](03-decision-tables.md) | DT1 (cost centre), DT2 (tax code), DT3 (approval routing) as data, with evaluation semantics and open refinements |
| [04 — Exception catalogue](04-exception-catalogue.md) | Every data and system exception, its handling in each act, and the sample invoice that exercises it |

![AS-IS process BPMN](02-bpmn.svg)

The decision-table rows live as CSV in [`decision-tables/`](decision-tables/) and
as `SeedData.DecisionTableRows` in the .NET data project. The sample invoices and
their expected routing live in
[`tools/invoice-generator/invoices.json`](../../tools/invoice-generator/invoices.json);
[`validate.py`](../../tools/invoice-generator/validate.py) checks that the two
never drift apart.
