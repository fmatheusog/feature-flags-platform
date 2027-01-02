# Architecture

This document describes the intended design of the first version. The reasons behind each choice are in the [decision records](adr/README.md).

## Overview

The local system is one .NET process, one PostgreSQL database and a reverse proxy. The public demo is only static files.

```mermaid
flowchart LR
    subgraph platform [Platform]
        P[Proxy] --> API[API and console files]
        API --> DB[(PostgreSQL)]
    end
    M[Member] --> P
    subgraph apps [Client applications]
        S[Server app with SDK] -->|snapshot, every 10 s| P
        B[Browser app with SDK] -->|evaluate one context| P
        S --- F[(Snapshot file)]
        B --- L[(localStorage)]
    end
```

The platform is never in the path of a flag check. The SDK answers from memory; the network only refreshes that memory.

## Repository layout

| Path | Responsibility |
|---|---|
| `src/Evaluation` | Snapshot model, rules and bucketing. No dependencies, no I/O |
| `src/Data` | EF Core context, migrations, tenant scope and change records |
| `src/Api` | Session, permissions, console API, SDK endpoints, files of the page |
| `tests/Unit` | Evaluation and shared conformance cases |
| `tests/Integration` | Isolation, permissions and API with a real PostgreSQL |
| `packages/sdk` | TypeScript SDK: evaluator, server client, browser client |
| `web` | React console, used by the local system and the demo |
| `conformance` | Evaluation cases shared by C# and TypeScript |
| `infra` | Proxy configuration, Ansible playbook, deploy and rollback scripts, load script |
| `db` | Script that creates the database roles |

Project references are the boundary: `Evaluation` references nothing, `Data` references `Evaluation`, `Api` references both.

## Data model

```mermaid
erDiagram
    ORGANIZATIONS ||--o{ MEMBERS : has
    ORGANIZATIONS ||--o{ PROJECTS : has
    PROJECTS ||--|{ ENVIRONMENTS : has
    PROJECTS ||--o{ FLAGS : has
    FLAGS ||--|{ FLAG_CONFIGS : "one per environment"
    ENVIRONMENTS ||--o{ FLAG_CONFIGS : has
    ENVIRONMENTS ||--o{ SEGMENTS : has
    ENVIRONMENTS ||--o{ SDK_KEYS : has
    ORGANIZATIONS ||--o{ CHANGES : records

    ENVIRONMENTS {
        uuid id PK
        text name
        bool protected
        bigint version "raised by every change that affects the snapshot"
    }
    FLAGS {
        uuid id PK
        text key "unique in the project"
        text salt "set once, used for bucketing"
        bool browser_visible
        bool archived
    }
    FLAG_CONFIGS {
        uuid flag_id PK
        uuid environment_id PK
        bool enabled
        jsonb rules
        int rollout "0 to 10000"
        int revision "optimistic concurrency"
    }
    SEGMENTS {
        uuid id PK
        text key
        jsonb definition
        int revision
    }
    SDK_KEYS {
        uuid id PK
        text kind "server or browser"
        bytea hash "SHA-256, the key is never stored"
        timestamptz revoked_at
    }
    CHANGES {
        bigint id PK
        uuid actor_id
        text target
        text action
        text comment
        jsonb before
        jsonb after
        timestamptz created_at
    }
```

Every table of a tenant carries `organization_id`, and foreign keys include it, so a row cannot point into another organization ([ADR 0004](adr/0004-tenant-isolation.md)). Rules are JSON because they are always read and written as a whole.

## Evaluation

```
flag off                          -> false
first rule whose conditions match -> bucket < rule rollout
no rule matched                   -> bucket < flag rollout

bucket = murmur3_32( UTF-8 of "<flag key>:<salt>:<user key>", seed 0 ) mod 10000
```

The rollout is in hundredths of a percent ([ADR 0006](adr/0006-deterministic-bucketing.md)). For the flag `new-checkout` with salt `7f3a9c21`, `user-1` is in bucket 3972: excluded at 25%, included at 50% and above, everywhere.

Each result has a reason: `off`, `rule` with its position, `fallthrough`, `no_key`, `not_found` or `error`.

## Snapshot

```json
{
  "schema": 1,
  "version": 42,
  "flags": {
    "new-checkout": {
      "enabled": true,
      "salt": "7f3a9c21",
      "rules": [{ "conditions": [{ "op": "inSegment", "values": ["testers"] }], "rollout": 10000 }],
      "rollout": 2500
    }
  },
  "segments": {
    "testers": { "included": ["user-2"], "excluded": [], "conditions": [] }
  }
}
```

Operators: `in`, `notIn`, `contains`, `startsWith`, `endsWith`, `inSegment`, `notInSegment`. A negative operator on a missing attribute does not match either. A reader rejects a `schema` it does not know, so a new operator raises the number.

## API

| Method and path | Who | Purpose |
|---|---|---|
| `GET /sdk/v1/snapshot` | Server key | Snapshot of the environment of the key. `ETag` is the version; `If-None-Match` gives 304 |
| `POST /sdk/v1/evaluate` | Browser key | Results of the browser-visible flags for one context |
| `GET`, `POST`, `DELETE /api/v1/session` | Anyone, member | Simulated login ([ADR 0009](adr/0009-roles-and-session.md)) |
| `GET /api/v1/projects` | Member | Projects and environments |
| `GET`, `POST /api/v1/projects/{p}/flags`, `PATCH /api/v1/projects/{p}/flags/{flag}` | Viewer reads, editor writes | Flags and archiving |
| `PUT /api/v1/environments/{e}/flags/{flag}` | Editor, admin if protected | Configuration, with `If-Match` |
| `GET`, `POST`, `PUT`, `DELETE /api/v1/environments/{e}/segments` | Same | Segments |
| `POST /api/v1/environments/{e}/explain` | Member | Result and reason of every flag for a context |
| `GET`, `POST`, `DELETE /api/v1/environments/{e}/keys` | Admin | SDK keys |
| `GET`, `PUT /api/v1/members` | Admin | Roles |
| `GET /api/v1/projects/{p}/changes` | Member | History, newest first, with a cursor |
| `GET /health/live`, `/health/ready` | Anyone | Process; database and schema |

Errors use problem details (RFC 9457) with a stable `code`. Another organization's object answers 404. A stale `If-Match` answers 412 and a missing one 428. The OpenAPI document of the build generates the TypeScript types of the console.

## SDK

```ts
const flags = createServerClient({ url, key, store: fileStore('.flags.json') });
await flags.ready({ timeoutMs: 2000 }); // optional; never rejects
flags.isEnabled('new-checkout', { key: user.id }, false); // synchronous
```

| Source of a value, in order | When |
|---|---|
| Last snapshot received | Normal operation and outages |
| Persisted snapshot | Restart during an outage |
| Bootstrap snapshot given by the application | First run during an outage |
| Default of the call | Nothing else, or unknown flag |

The browser client has the same methods for one context, set by `identify`. It caches results, not rules. Details in [ADR 0005](adr/0005-where-flags-are-evaluated.md) and [ADR 0008](adr/0008-sdk-resilience.md). The SDK has no runtime dependencies.

## Path of a change

One database transaction: check the role, compare the revision, save, raise the environment version and add the change record. Either all of it exists or none. The next poll of each SDK sees the new version. The API keeps the serialized snapshot of each environment in memory and rebuilds it only when the stored version differs, so there is nothing to invalidate.

## Trust boundaries

| Threat | Control |
|---|---|
| A member reads or changes another organization | Row-level security with the organization of the session; composite foreign keys |
| A stolen database dump gives SDK keys | Only hashes are stored; keys have 256 random bits |
| A browser key, which is public, reveals rules or internal flags | It gets only results, of flags marked visible |
| A server key leaks | Revocable; the console says it must stay on a server |
| A viewer or editor changes production | Checked on the server, by role and environment |
| Another site uses the session cookie | `SameSite=Strict`, checked `Origin` and `Host` |
| SDK endpoints are flooded | Rate limit per key, request size limit; the SDK backs off on 429 |
| History is rewritten | The application role can only insert and read changes |
| Secrets or vulnerable packages | Secret scan of the whole history, audits, lock files, actions pinned by commit |

Not covered: the owner and superuser of the database. Entering without a password is a simulation, so the system listens only on `127.0.0.1`.

## When something fails

| Failure | Behavior |
|---|---|
| API or network down | SDKs use what they have and retry with growing intervals and jitter |
| Database down | 503 and not ready; SDKs behave as above |
| Snapshot invalid | The SDK keeps the previous one and reports the error |
| Persisted snapshot unreadable or not writable | Reported; checks continue from memory |
| New version unhealthy during deploy | Traffic never moves to it |
| New version fails after the switch | Rollback points the proxy to the previous color |

## Observability

Structured logs with request id, actor or key id, and outcome; never keys or context attributes. The proxy writes one access log line per request with status and duration, from which the service levels are computed. The SDK exposes `status()`: source of the current values, version and time of the last successful refresh, and last error.

## Testing strategy

| Level | What it proves |
|---|---|
| Conformance | C# and TypeScript agree on every case in `conformance/` |
| Unit | Rules, distribution, monotonic rollout, SDK fallbacks with a fake server and clock |
| Database | With the application role, plain SQL cannot cross organizations |
| API | Roles, revisions, snapshot and change records |
| Web | Components; main flows and accessibility in a real browser |
| System | Outage with the real containers, deploy and rollback under load, playbook twice |

The two heart tests:

- **Outage.** An application with the SDK runs against the Compose system. The test stops the API, changes nothing in the application and checks every flag; restarts the application process and checks again from the file; starts the API, changes a flag and waits for it to arrive. A server that accepts and never answers, returns 500 or returns broken JSON is tested with a fake.
- **Consistency.** Both evaluators run the shared cases, including non-ASCII keys. Fixed keys prove the distribution of Q5, and that the set included at 10% is contained in the set at 20%.
