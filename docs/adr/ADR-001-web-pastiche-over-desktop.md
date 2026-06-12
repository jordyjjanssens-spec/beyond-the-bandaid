# ADR-001: Mock legacy apps are web apps styled as legacy, not real desktop apps

Date / Status: 2026-06-12 / Accepted

## Context

The project needs two convincingly painful legacy systems for the robot (Act 2)
to scrape and the integration layer (Act 3) to replace. Real RPA targets are
often Windows desktop apps (WinForms, Java Swing, Citrix-published). The mock
apps must be runnable by any reviewer via `docker compose up`, with no Windows
requirement, no vendor software and no licenses — and buildable within a
few-hours-per-week time budget.

## Options considered

1. **Real desktop apps** (WinForms/WPF) — most authentic UI-automation pain,
   but Windows-only, hard to host as a clickable demo, heavy to build, and
   excludes Mac/Linux reviewers.
2. **Web apps styled as legacy** (WebForms-era pastiche) — portable
   (docker + hosted demo), still authentically painful for a robot: full
   postbacks, auto-generated control IDs, framesets, session timeouts,
   state-losing wizards.
3. **Off-the-shelf demo systems** (e.g. sample ERPs) — fastest, but no control
   over the deliberate pain points (ID reshuffling on a "version bump" is the
   centerpiece of the Act 2 failure demo).

## Decision

Option 2: web apps styled as legacy (VeteranERP, LedgerMaster 98). All
write-ups must note explicitly that the argument applies *a fortiori* to
desktop and Citrix systems, where selectors are even more brittle and
integration options even fewer.

## Consequences (incl. what would change this decision)

- Anyone can run the full demo with `docker compose up`; a hosted demo is feasible.
- Act 2 uses UiPath's browser automation rather than desktop automation —
  acceptable, since the failure modes demonstrated (selector brittleness on a
  release) are identical in kind.
- Would change if the showpiece's audience demanded a literal desktop-RPA
  reproduction; the pastiche behaviors are documented so they could be ported
  to a WinForms shell later.
