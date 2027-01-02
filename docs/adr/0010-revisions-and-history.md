# 0010: Optimistic concurrency and an append-only history

**Status:** Accepted

## Context

Two people may edit one flag, and after an incident the team needs to know what changed.

## Decision

- Flags, configurations and segments have a revision, returned in the body. A write builds `If-Match` from it; a stale one gets 412 and the console shows the current state. The value does not travel in an `ETag` header, which a proxy that compresses may weaken, and list responses carry many revisions anyway.
- Each change inserts a record with actor, project, environment when there is one, comment and the state before and after, in the same transaction. `flags_app` can insert and read records, not change them. Key hashes are never recorded.
- The API requires a comment for changes to a protected environment, and for archiving, unarchiving and browser visibility.
- The history is shown on the page of each flag. Records of segments and keys are available through the API.

## Alternatives

- **Last write wins:** silently loses a change to a production flag.
- **Triggers that write the history:** catch any writer, but do not know the comment and hide behavior from the C# code.
- **Event sourcing:** history and state from one source, and much more to build and explain.

## Consequences

- A change made directly in the database leaves no record.
- Restoring an old version is a manual edit in the first version.
