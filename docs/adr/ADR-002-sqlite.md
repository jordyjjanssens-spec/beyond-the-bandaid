# ADR-002: SQLite, one database file per legacy app

Date / Status: 2026-06-12 / Accepted

## Context

Both mock legacy apps need persistent storage, seedable from one shared seed
set so Acts 1-3 face identical data. The whole demo must run via
`docker compose up` with zero external dependencies and no credentials.

## Options considered

1. **SQL Server in a container** — closest to a real .NET legacy stack, but a
   ~1.5 GB image, slow startup, license terms to mind, and overkill for demo data.
2. **PostgreSQL in a container** — lighter, but an anachronism in the
   WebForms-era fiction and still an extra moving part.
3. **SQLite** — zero infrastructure, file-per-database, fully supported by
   EF Core, instant startup.

## Decision

SQLite, with **one database file per app** (`veteran-erp.db`,
`ledgermaster98.db`). The two systems deliberately do *not* share a database —
each keeps its own copy of the vendor master. That mirrors real legacy
landscapes and preserves the thesis: the integration problem exists precisely
because systems hold their own data behind their own UIs.

A single shared EF Core model (`seed/Bandaid.Data`) with one `DbContext` per
app, plus an idempotent seeder (`seed/Bandaid.Seeder`), keeps the seed set
single-sourced.

## Consequences (incl. what would change this decision)

- No DB container, no credentials, trivially portable; databases can be reset
  by deleting files.
- Act 3's LegacyAdapter will read/write these files directly — an ADR there
  must state what the adapter *pretends* to be (negotiated DB access vs file
  interface) so the demo stays honest.
- Concurrency is limited (SQLite writer lock) — irrelevant at demo scale;
  would revisit if the hosted demo saw real concurrent load.
