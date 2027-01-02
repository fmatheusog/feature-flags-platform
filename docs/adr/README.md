# Architecture decision records

Each record explains one decision: the context, the choice, the alternatives and what the choice costs.

Once merged into `main`, an accepted record is not rewritten; a new record replaces it.

| Number | Decision | Status |
|---|---|---|
| [0001](0001-zero-cost.md) | Zero cost: local system, static demo and a playbook tested in CI | Accepted |
| [0002](0002-dotnet-modular-monolith.md) | .NET 11 and a small modular monolith | Accepted |
| [0003](0003-postgresql-and-ef-core.md) | PostgreSQL with EF Core | Accepted |
| [0004](0004-tenant-isolation.md) | Tenant isolation with row-level security | Accepted |
| [0005](0005-where-flags-are-evaluated.md) | Local evaluation on servers, remote evaluation for browsers | Accepted |
| [0006](0006-deterministic-bucketing.md) | Deterministic bucketing with MurmurHash3 | Accepted |
| [0007](0007-snapshot-polling.md) | Versioned snapshots, refreshed by polling | Accepted |
| [0008](0008-sdk-resilience.md) | The SDK never fails the application | Accepted |
| [0009](0009-roles-and-session.md) | Three roles, real permissions and simulated login | Accepted |
| [0010](0010-revisions-and-history.md) | Optimistic concurrency and an append-only history | Accepted |
| [0011](0011-demo.md) | The demo runs the real SDK over exported data | Accepted |
| [0012](0012-blue-green.md) | Blue-green deployment behind nginx | Accepted |
| [0013](0013-service-level-objectives.md) | Service levels measured from the access log | Accepted |
