# 0004: Tenant isolation with row-level security

**Status:** Accepted

## Context

A forgotten filter in one query must not show or change another organization's flags.

## Decision

- Shared tables with `organization_id`, and composite foreign keys that include it. Foreign key checks ignore row-level security, so the keys have to carry the tenant.
- Row-level security on every tenant table. Policies compare with `NULLIF(current_setting('app.organization_id', true), '')::uuid`: on a connection that was already used, the setting can come back as an empty string, which must show no rows and not raise a cast error.
- Each request opens one transaction explicitly and calls `set_config(..., true)` before any other statement. The setting ends with the transaction, so a pooled connection carries nothing over.
- Results are materialized inside the transaction, and it is committed before the response is written.
- EF Core automatic retries stay off. A retrying execution strategy rejects transactions opened by the code unless the whole unit runs inside it.
- `flags_app` is not the owner of the tables and has no `BYPASSRLS`.
- Three lookups happen before the organization is known: the SDK key, the member of a session and the list of members on the entry page. Each is a `SECURITY DEFINER` function that returns only what is needed (environment, organization and kind for a key; name, role and organization for members). Each has a fixed `search_path`, and `EXECUTE` is revoked from `PUBLIC` and granted only to `flags_app`.
- Caches in the process are outside row-level security, so they are keyed by environment, never by a value that two organizations can share.
- Tests run plain SQL with `flags_app`, also on a reused connection, and try to cross.

## Alternatives

- **EF Core global query filters:** easy and visible in C#, but `IgnoreQueryFilters`, raw SQL or a new query path skips them. Keeping both would mean two places to explain.
- **A schema or database per organization:** strongest separation, with migrations per tenant for no need here.

## Consequences

- Policies are less visible than C#; the architecture and tests point to them.
- Every request uses a transaction, including reads.
