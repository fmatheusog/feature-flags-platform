# 0008: The SDK never fails the application

**Status:** Accepted

## Context

This is the main promise of the platform.

## Decision

- Checks are synchronous, read memory and never throw. Each call gives a default.
- Values come from: last snapshot, persisted snapshot, default.
- Requests time out after 3 seconds. Failures back off from the interval up to 60 seconds, with jitter; success returns to normal. 401 retries every 5 minutes.
- A response is validated before it replaces anything. Invalid data is reported and ignored.
- The snapshot is persisted through a small store interface: a file written atomically in Node, `localStorage` in browsers. Replacing an open file can fail on Windows; the store reports it and keeps the previous file.
- What is stored carries a SHA-256 fingerprint of the URL and the key, never the key. A different fingerprint means the file belongs to another environment or platform, and it is ignored.
- `close()` stops the timers and requests of a client.
- Values do not expire. `status()` and an error callback tell the application how old they are.

## Alternatives

- **A bootstrap snapshot shipped with the application:** covers a first start during an outage, with a second copy of the flags that gets old. The default of each call covers it.
- **Expire values after a time:** avoids very old flags, but turns a long outage into a sudden change of behavior.
- **Clear on 401:** makes revocation stronger, but a mistake with a key would turn features off everywhere.
- **A relay service near the application:** resilient for many instances, and one more thing to run.

## Consequences

- A kill switch cannot reach an application during an outage. The documentation states it.
- After an outage, the backoff can delay a change by up to 60 seconds. The 15 seconds of Q6 are for a connected SDK.
- Changing the key of an application discards its persisted snapshot, so it should be done while the platform is up.
- A revoked key stops updates but does not erase what was already downloaded.
- The persisted file contains targeting data and needs the protection of the server.
