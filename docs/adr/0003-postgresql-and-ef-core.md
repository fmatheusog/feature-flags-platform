# 0003: PostgreSQL with EF Core

**Status:** Accepted

## Context

Most of the work is editing entities: flags, segments, keys and members. The isolation and history rules need SQL: policies, grants and composite keys.

## Decision

- PostgreSQL 18, with the image pinned by digest.
- EF Core 11 with the Npgsql provider. Rules and segment definitions are `jsonb`.
- EF Core migrations, with explicit SQL for policies and grants, applied by a migration bundle run as `flags_owner` before the new version starts. The application connects as `flags_app`.
- Migrations only go forward and stay compatible with the previous version ([ADR 0012](0012-blue-green.md)).

## Alternatives

- **Dapper and SQL files:** the choice in a ledger, where the SQL is the rule. Here it would be many lines of hand-written updates. [EF migration bundles](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying) keep the separate deploy identity.
- **Migrations at application start:** simpler, but gives the running application rights to change the schema.
- **PostgreSQL 19:** released in November 2026. Nothing in it is needed, and 18 has more fix releases.
- **A document database or Redis:** another system to run; the snapshot cache fits in the process.

## Consequences

- Generated SQL has to be read in review, above all in migrations.
