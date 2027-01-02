# 0009: Three roles, real permissions and simulated login

**Status:** Accepted

## Context

Permissions are part of the scope. Passwords are not, and would be a barrier for visitors.

## Decision

- The entry page lists fictional members of two organizations. The choice creates a cookie session (`HttpOnly`, `SameSite=Strict`, own name); writes require a known `Origin`.
- Roles per organization: **viewer** reads; **editor** changes flags and segments of environments that are not protected; **admin** also changes protected ones, keys and roles.
- Creating and archiving a flag is an editor action: a new flag is off everywhere. Archiving a flag that is on in a protected environment requires admin.
- `browser_visible` changes what production exposes, so only an admin sets it.
- The server decides; the console only hides what it would refuse.

## Alternatives

- **Roles per project or per environment with custom permissions:** what larger products do, with many more screens and cases.
- **ASP.NET Core Identity or Keycloak:** real login code that has nothing to do with the challenges.

## Consequences

- Anyone can be anyone, acceptable only with fictional data and closed ports.
- A real login replaces the session endpoint; permissions and their tests stay.
