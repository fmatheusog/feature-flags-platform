# 0007: Versioned snapshots, refreshed by polling

**Status:** Accepted

## Context

A flag must be turned off in seconds, and many instances may ask for the same data.

## Decision

- Each environment has a version, raised in the transaction of every change to its flags or segments.
- The SDK asks every 10 seconds, with jitter, sending the last `ETag`. Nothing new is a 304 with no body.
- The API keeps each serialized snapshot in memory, keyed by version, and reads the current version from the database on each request. Two processes during a deploy need no invalidation, and a revoked key stops at the next request.

## Alternatives

- **Server-sent events:** changes in under a second, with long connections to drain in a deploy, reconnection logic, and polling still needed as a fallback. It can be added later without changing the snapshot.
- **WebSockets:** two-way traffic that nothing needs.
- **`LISTEN/NOTIFY` to invalidate the cache:** saves one indexed read per request, and a lost notification leaves stale flags.

## Consequences

- A change takes up to the interval to arrive.
- Each request costs a small database read. It is measured in the load run.
