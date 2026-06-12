# Beyond the Bandaid

[![CI](https://github.com/jordyjanssens/beyond-the-bandaid/actions/workflows/ci.yml/badge.svg)](https://github.com/jordyjanssens/beyond-the-bandaid/actions/workflows/ci.yml)

> **RPA is usually a bandaid.** Robots imitate humans at a UI because legacy systems offer no other door in. This project builds the same business process three times — manually on two convincingly painful mock legacy apps, then with a properly engineered UiPath robot, then with an API-first integration layer where AI agents handle the fuzzy parts and deterministic rules handle the rest — and compares them honestly.

## The three acts

| Act | What | Status |
|---|---|---|
| **1 — The problem** | Two mock legacy apps (**VeteranERP**, **LedgerMaster 98**), seed data, sample invoices, process docs | 🚧 in progress |
| **2 — The bandaid** | A well-built UiPath REFramework robot… that still breaks when the UI changes | ⏳ planned |
| **3 — The cure** | Integration layer: LLM extraction & fuzzy matching with confidence scores, deterministic rules engine, approval UI, ops dashboard | ⏳ planned |

The business process: vendor invoice (PDF) → item lookup → rule-based enrichment → optional approval → purchase order entry. A canonical RPA case, chosen deliberately.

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

Creates `data/veteran-erp.db` and `data/ledgermaster98.db` (SQLite) and fills them with the shared seed set. The script is idempotent — run it as often as you like.

## Repository layout

```
apps/            VeteranERP & LedgerMaster 98 (deliberately legacy-styled web apps)
seed/            Shared EF Core data model + idempotent seeder
docs/adr/        Architecture decision records
docs/process/    AS-IS process, BPMN, decision tables (Act 1)
tools/           Invoice PDF generator (Act 1)
automation/      UiPath project (Act 2)
integration/     API layer + AI agent services (Act 3)
```

## Why this exists

The mock legacy apps are fictional pastiches "inspired by WebForms-era intranet systems" — no real vendor is being criticized. The argument applies *a fortiori* to desktop and Citrix-published systems; see [ADR-001](docs/adr/ADR-001-web-pastiche-over-desktop.md).

Blog posts (one per act) will be linked here as they publish.

## License

MIT — see [LICENSE](LICENSE).
