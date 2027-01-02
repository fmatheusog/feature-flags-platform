# 0004: Tenant isolation with row-level security

**Status:** Accepted

## Context

A forgotten filter in one query must not show or change another organization's flags.

## Decision

- Shared tables with `organization_id`, and composite foreign keys that include it. Foreign key checks ignore row-level security, so the keys have to carry the tenant.
- Row-level security on every tenant table, with policies that compare with the setting `app.organization_id`. Without the setting, no row is visible.
- Each request opens one transaction and sets it with `set_config(..., true)`, which ends with the transaction, so a pooled connection carries nothing over.
- `flags_app` is not the owner of the tables and has no `BYPASSRLS`.
- Two lookups happen before the organization is known: the SDK key and the member at entry. Each is a `SECURITY DEFINER` function that returns only what is needed (environment, organization and kind for a key; name, role and organization for a member).
- Tests run plain SQL with `flags_app` and try to cross.

## Alternatives

- **EF Core global query filters:** easy and visible in C#, but `IgnoreQueryFilters`, raw SQL or a new query path skips them. Keeping both would mean two places to explain.
- **A schema or database per organization:** strongest separation, with migrations per tenant for no need here.

## Consequences

- Policies are less visible than C#; the architecture and tests point to them.
- Every request uses a transaction, including reads.
