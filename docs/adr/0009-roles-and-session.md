# 0009: Three roles, real permissions and simulated login

**Status:** Accepted

## Context

Permissions are part of the scope. Passwords are not, and would be a barrier for visitors.

## Decision

- The entry page lists fictional members of two organizations. The choice creates a cookie session (`HttpOnly`, `SameSite=Strict`, own name); writes require a known `Origin`.
- The cookie holds only the member id. Organization and role are read on every request, so a changed role takes effect at once.
- The keys that encrypt the cookie (ASP.NET Core Data Protection) are kept in a volume, with a fixed application name, so that sessions survive restarts and are shared by both colors of a deploy.
- Roles per organization: **viewer** reads; **editor** changes flags and segments of environments that are not protected; **admin** also changes protected ones and keys. Roles come from the seed.
- Creating a flag and editing its description are editor actions. A new flag is off everywhere, which changes the answer in production too: from the default of the application to `false`.
- Archiving and unarchiving are admin actions. An archived flag returns the application's default, which can turn a feature on in production, and unarchiving brings back an old configuration.
- `browser_visible` changes what production exposes, so only an admin sets it.
- The server decides; the console only hides what it would refuse.

## Alternatives

- **Roles per project or per environment with custom permissions:** what larger products do, with many more screens and cases.
- **ASP.NET Core Identity or Keycloak:** real login code that has nothing to do with the challenges.
- **A screen to change roles:** seeded roles already prove the permissions, and it would add the rule about the last admin.
- **The role inside the cookie:** one query less, and a demoted member keeps the old role until the cookie ends.

## Consequences

- Anyone can be anyone, acceptable only with fictional data and closed ports.
- A real login replaces the session endpoint; permissions and their tests stay.
- The key volume holds secrets that are not encrypted at rest; it has the protection of the server.
