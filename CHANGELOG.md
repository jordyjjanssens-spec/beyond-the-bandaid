# Changelog

All notable changes to this project are documented here.
Format based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

### Added — Act 1, Week 1
- Repository skeleton: solution, docker-compose with two placeholder .NET 8 apps, CI workflow.
- EF Core data model (shared entities, one DbContext per legacy app) and idempotent seeder.
- Seeder idempotency tests.
- ADR-001 (web pastiche over desktop apps), ADR-002 (SQLite, one database per app).
