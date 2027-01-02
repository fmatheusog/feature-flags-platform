# 0008: The SDK never fails the application

**Status:** Accepted

## Context

This is the main promise of the platform.

## Decision

- Checks are synchronous, read memory and never throw. Each call gives a default.
- Values come from: last snapshot, persisted snapshot, bootstrap snapshot, default.
- Requests time out after 3 seconds. Failures back off from the interval up to 60 seconds, with jitter; success returns to normal. 401 retries every 5 minutes.
- A response is validated before it replaces anything. Invalid data is reported and ignored.
- The snapshot is persisted through a small store interface: a file written atomically in Node, `localStorage` in browsers.
- Values do not expire. `status()` and an error callback tell the application how old they are.

## Alternatives

- **Expire values after a time:** avoids very old flags, but turns a long outage into a sudden change of behavior.
- **Clear on 401:** makes revocation stronger, but a mistake with a key would turn features off everywhere.
- **A relay service near the application:** resilient for many instances, and one more thing to run.

## Consequences

- A kill switch cannot reach an application during an outage. The documentation states it.
- A revoked key stops updates but does not erase what was already downloaded.
- The persisted file contains targeting data and needs the protection of the server.
