# 0010: Optimistic concurrency and an append-only history

**Status:** Accepted

## Context

Two people may edit one flag, and after an incident the team needs to know what changed.

## Decision

- Configurations and segments have a revision, returned as `ETag`. A write needs `If-Match`; a stale one gets 412 and the console shows the current state.
- Each change inserts a record with actor, comment and the state before and after, in the same transaction. `flags_app` can insert and read records, not change them.
- A comment is required for protected environments.

## Alternatives

- **Last write wins:** silently loses a change to a production flag.
- **Triggers that write the history:** catch any writer, but do not know the comment and hide behavior from the C# code.
- **Event sourcing:** history and state from one source, and much more to build and explain.

## Consequences

- A change made directly in the database leaves no record.
- Restoring an old version is a manual edit in the first version.
