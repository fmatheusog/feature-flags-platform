# 0007: Versioned snapshots, refreshed by polling

**Status:** Accepted

## Context

A flag must be turned off in seconds, and many instances may ask for the same data.

## Decision

- Each environment has a version, raised in the transaction of every change to its flags or segments. Creating, archiving and browser visibility belong to the whole flag, so they raise all three environments of the project, in a fixed order to avoid deadlocks.
- The SDK asks every 10 seconds, with jitter, sending the last `ETag`. Nothing new is a 304 with no body. Browsers ask only while visible ([ADR 0005](0005-where-flags-are-evaluated.md)).
- The `ETag` is a SHA-256 of the serialized snapshot, which includes the environment id and the version. `If-None-Match` is compared weakly, because a proxy that compresses the response weakens the tag.
- The API keeps in memory the latest serialized snapshot of each environment, keyed by environment, and reads the current version from the database on each request. Version and content are read in one `REPEATABLE READ` transaction. Two processes during a deploy need no invalidation, and a revoked key stops at the next request.
- `/sdk/v1` is frozen at schema 1. An SDK rejects a schema it does not know and keeps its old values, so a new operator requires `/sdk/v2`.

## Alternatives

- **The version as `ETag`:** cheaper to compute, but two environments at the same version, a reseeded database or a changed serialization would answer 304 to a client that holds other flags.
- **Server-sent events:** changes in under a second, with long connections to drain in a deploy, reconnection logic, and polling still needed as a fallback. It can be added later without changing the snapshot.
- **WebSockets:** two-way traffic that nothing needs.
- **`LISTEN/NOTIFY` to invalidate the cache:** saves one indexed read per request, and a lost notification leaves stale flags.

## Consequences

- A change takes up to the interval to arrive.
- Each request costs a small database read. It is measured in the load run.
