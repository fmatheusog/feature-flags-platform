# Milestones and issues

Each issue is one pull request, or a few small ones, in this order. Every issue also requires tests for its behavior, green CI and updated documents.

## M1. Foundation

| # | Issue | Acceptance criteria |
|---|---|---|
| 1 | .NET solution and CI | Three projects and two test projects build with warnings as errors; CI runs build, format, tests, package audit and a secret scan of the history; actions pinned by commit |
| 2 | Database, roles and Compose | `docker compose up db --wait` on 127.0.0.1:4332; `flags_owner` and `flags_app` created; `flags_app` cannot create tables |
| 3 | TypeScript workspace | `packages/sdk` and `web` with strict TypeScript, lint, tests and build in `pnpm check` and CI; lock file and audit |

## M2. First flag end to end

| # | Issue | Acceptance criteria |
|---|---|---|
| 4 | Core schema with isolation | Organizations, projects, environments, flags and configurations with composite keys and row-level security; tests with `flags_app` show no rows without the setting and refuse cross-organization insert and update |
| 5 | Seed | Two fictional organizations, members of each role, projects with three environments and sample flags; running twice adds nothing; local server and browser keys come from variables with public local defaults and are stored hashed |
| 6 | Server keys and on/off snapshot | Hashed key found through the lookup function; `GET /sdk/v1/snapshot` returns the schema of the architecture with `ETag`, 304 on match, 401 for unknown or revoked; structured logs without keys; `/health/live` and `/health/ready` |
| 7 | Server SDK, first version | `isEnabled` is synchronous and returns the default before readiness; polls and applies changes; a script shows a flag changing after a database update that raises the version |

## M3. Rules and consistent rollout

| # | Issue | Acceptance criteria |
|---|---|---|
| 8 | Conformance cases | JSON format documented; cases for off, rule order, every operator, segments, missing key and attribute, 0% and 100%, non-ASCII keys; published MurmurHash3 vectors |
| 9 | C# evaluator | Passes all cases; no package references |
| 10 | TypeScript evaluator | Passes the same files; no runtime dependencies |
| 11 | Distribution and monotonicity | 25% of 100,000 fixed keys within 24.5% to 25.5%; users included at 10% are included at 20%, in both languages |
| 12 | Segments | Table, isolation tests, included in the snapshot and evaluated by a seeded rule |

## M4. Resilient SDK

| # | Issue | Acceptance criteria |
|---|---|---|
| 13 | Timeouts, backoff and validation | Fake server tests: hang, refused, 500, 429, 401, broken and unknown-schema bodies; checks keep the previous values; retry times verified with a fake clock |
| 14 | Persisted and bootstrap snapshots | Order of sources as documented; atomic file write; unreadable or unwritable file is reported, not thrown; `status()` and error callback |
| 15 | Outage test with the real system | CI stops the API container: values unchanged, application restart keeps them from the file, reconnection delivers a change made afterwards |

## M5. Console

| # | Issue | Acceptance criteria |
|---|---|---|
| 16 | Session and permissions | Simulated login, cookie and `Origin` check; tests for each role on a protected and an unprotected environment |
| 17 | Flag write API with history | Create, configure, archive; revision with `If-Match` (412, 428); version raised and change record written in one transaction; app role cannot update records |
| 18 | Console shell | Tokens, fonts, theme switch, entry page, project and environment selectors and band; axe clean in both themes |
| 19 | Flags list and on/off | Loading, empty and error states; production confirmation with comment; roles reflected |
| 20 | Rules and rollout editor | Keyboard usable; field errors from the API; 412 keeps the draft; rollout strip |
| 21 | Segments screen | API and screen to create, edit and delete; deleting a used segment is refused with the flags listed |
| 22 | Explain a context | Results and reasons match the conformance behavior; strip marks the user's bucket |
| 23 | History screen | Per project and per flag, with before and after, cursor pagination |
| 24 | Keys and members | Key shown once, revoke, roles; admin only; the last admin cannot be demoted |

## M6. Browser applications

| # | Issue | Acceptance criteria |
|---|---|---|
| 25 | Browser evaluation endpoint | Browser key only; only visible flags; no rules in the response; CORS without credentials; request size limit; rate limit per key on both SDK endpoints |
| 26 | Browser SDK client | `identify`, synchronous checks, results cached per context; outage tests for a known and a new context |

## M7. Public demo

| # | Issue | Acceptance criteria |
|---|---|---|
| 27 | Export command and read-only console | Data from a real run; CI compares a new export; permanent notice with date and commit |
| 28 | Playground | Real SDK, 100 fictional users, toggle and percentage, cut off, restart, reconnect; announced to screen readers; 360, 768 and 1440 px checked |
| 29 | Publish on GitHub Pages | Workflow deploys from `main`; browser tests pass against the published site |

## M8. Deployment and release

| # | Issue | Acceptance criteria |
|---|---|---|
| 30 | Production images and Compose | Non-root, read-only containers; one command starts everything on 127.0.0.1:4331 from a clean clone |
| 31 | Blue-green deploy and rollback | Script deploys and rolls back; test under load sees zero failed SDK requests and rollback under 60 s; a broken image never receives traffic |
| 32 | Ansible playbook | CI: install, second run with no change, deploy, rollback; default passwords refused |
| 33 | Load run and service levels | Report of the four indicators and check latency, with machine and commit; missed objectives are reported, not hidden |
| 34 | Security and accessibility review | Findings fixed or recorded; manual keyboard, screen reader and zoom pass |
| 35 | READMEs and v1.0.0 | Both languages with real captures, decisions, limits and how to run; release published |
