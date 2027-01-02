# Milestones and issues

Each issue is one pull request, or a few small ones, in this order. Every issue also requires tests for its behavior, green CI and updated documents. An issue with a new screen also applies the [visual direction](design.md), passes axe in both themes and is checked at 360, 768 and 1440 px.

## M1. Foundation

| # | Issue | Acceptance criteria |
|---|---|---|
| 1 | .NET solution and CI | Three projects and two test projects build with warnings as errors; CI runs build, format, tests, package audit and a secret scan of the history; actions pinned by commit |
| 2 | Database, API container and Compose | `docker compose up db --wait` on 127.0.0.1:4332; `flags_owner` and `flags_app` created; `flags_app` cannot create tables; API Dockerfile and Compose service with `/health/live`; `docker compose up --build --wait` serves it on 127.0.0.1:4331 |
| 3 | TypeScript workspace | `packages/sdk` and `web` with strict TypeScript, lint, tests and build in `pnpm check` and CI; lock file and audit |

## M2. First switch, end to end

| # | Issue | Acceptance criteria |
|---|---|---|
| 4 | Core schema with isolation | Organizations, members, projects, environments, flags, configurations, SDK keys (with name and prefix) and change records, with composite keys and row-level security; migrations applied by a Compose step, and `docker compose up --wait` succeeds when that step exits; `/health/ready`; tests with `flags_app`, also on a reused connection, show no rows without the setting, refuse cross-organization insert and update, and cannot update change records |
| 5 | Seed | Two fictional organizations, members of each role, projects with three environments and flags at 100% without rules; running twice adds nothing; local server and browser keys come from variables with public local defaults and are stored hashed |
| 6 | Server keys and snapshot | Hardened lookup function for keys; `GET /sdk/v1/snapshot` returns schema 1 of the architecture, without archived flags, with an `ETag` from the content, 304 on a weak match, 401 for unknown or revoked; one cached snapshot per environment, read in one `REPEATABLE READ` transaction; two organizations at the same version get their own flags; structured logs without keys |
| 7 | Server SDK, first version | `isEnabled` is synchronous and returns the default before readiness; on and off only; polls and applies changes; `close()`; replaceable `fetch`; `examples/server-app` shows a flag changing after a database update that raises the version |
| 8 | Session and roles | Member list and simulated login through hardened lookup functions; cookie with the member id only, role read on each request, `Origin` check; Data Protection keys in a volume with a fixed application name; a session survives a restart of the container; tests for each role |
| 9 | Switch API | Projects and flags with their configurations and revision; `PUT` switches a flag on or off with `If-Match` (412 with current state and author, 428); admin and comment required for a protected environment; version raised first and change record written in the same transaction |
| 10 | First page with a switch | Entry page and one page of flags of the development environment with an On/Off switch, with tokens and fonts, served by the API image; a browser test clicks the switch and sees the answer of `examples/server-app` change |

## M3. Rules and consistent rollout

| # | Issue | Acceptance criteria |
|---|---|---|
| 11 | Conformance cases | JSON format documented; cases for off, rule order, every operator including negative ones with several values, a rule without conditions, segments, unknown segment, missing and non-text attribute, missing and empty user key, `key` as attribute, names such as `constructor`, 0% and 100%, non-ASCII keys; published MurmurHash3 vectors |
| 12 | C# evaluator | Passes all cases; ordinal comparisons enforced by analyzer; no package references |
| 13 | TypeScript evaluator | Passes the same files; no runtime dependencies; the server client evaluates with it and gives reason and bucket |
| 14 | Distribution and monotonicity | 25% of 100,000 fixed keys within 24.5% to 25.5%; users included at 10% are included at 20%, in both languages |
| 15 | Segments and seeded rules | Table of key lists with isolation tests; included in the snapshot; the seed gains segments, rules, partial rollouts and browser-visible flags, evaluated by the sample application |

## M4. Resilient SDK and playground

| # | Issue | Acceptance criteria |
|---|---|---|
| 16 | Timeouts, backoff and validation | Fake server tests: hang, refused, 500, 429, 401, broken and unknown-schema bodies; checks keep the previous values; retry times verified with a fake clock |
| 17 | Persisted snapshot | File store for Node and `localStorage` store; atomic file write; fingerprint of URL and key, with a test of a key change at equal versions; unreadable or unwritable file (also an open file on Windows) is reported, not thrown; `status()` and error callback |
| 18 | Outage test with the real system | CI stops the API container: values unchanged, application restart keeps them from the file, reconnection delivers a change made afterwards |
| 19 | Playground | Command exports the production snapshot from the seeded real API, and CI compares a new export; real SDK, 100 fictional users, toggle and percentage, rollout strip, status line, cut off, restart, reconnect; permanent notice with date and commit; announced to screen readers |
| 20 | Publish on GitHub Pages | Workflow deploys from `main`; browser tests pass against the published site |

## M5. Console

| # | Issue | Acceptance criteria |
|---|---|---|
| 21 | Flag write API | Create, edit description, archive, unarchive, browser visibility; rules and rollout in `PUT`; admin and comment where F3 and F7 require them; whole-flag changes raise every environment in a fixed order; all limits, including 1 MB of snapshot, refused with field errors; change record for each write |
| 22 | Console shell | Theme switch, project and environment selectors, environment band, navigation and roles reflected |
| 23 | Flags list | Loading, empty and error states; create and archive; production confirmation with comment |
| 24 | Rules and rollout editor | Keyboard usable; field errors from the API; 412 keeps the draft; rollout strip |
| 25 | Segments | API and screen to create, edit and delete; deleting a used segment is refused with the flags listed, also when a rule starts to use it at the same time; change record for each write |
| 26 | Explain a context | Results and reasons match the conformance behavior; strip marks the user's bucket |
| 27 | Flag history | Endpoint with cursor pagination; history with before and after on the page of the flag |
| 28 | SDK keys | API and screen; key shown once; name and prefix in the list; revoke; admin only; change record without the hash |
| 29 | Read-only demo console | Export gains flags, segments and history from a scripted series of changes; CI compares a new export; published with the playground |

## M6. Browser applications

| # | Issue | Acceptance criteria |
|---|---|---|
| 30 | Browser evaluation endpoint | Browser key only; only visible flags; values without rules or reasons; CORS without credentials; request size limit; rate limits per key for servers, per IP with a ceiling per key for browsers, and per IP for failed lookups |
| 31 | Browser SDK client | `identify`, synchronous checks, results of the latest context cached; polls only while visible; late responses ignored; no results of a previous user after `identify`; `close()`; outage tests for the last and a new context |

## M7. Deployment

| # | Issue | Acceptance criteria |
|---|---|---|
| 32 | Production images and Compose | Non-root, read-only containers, with the key volume writable; one command starts everything on 127.0.0.1:4331 from a clean clone |
| 33 | Blue-green deploy and rollback | nginx with a mounted configuration directory, only the active color and `nginx -t` before reload; forwarded address trusted only from it; access log; script deploys and rolls back; test under load with keep-alive sees zero failed requests, resets included, and rollback under 60 s; a console session survives both; a broken image never receives traffic |
| 34 | Ansible playbooks | Install and deploy playbooks; images moved with `docker save` and `load`; state file never overwritten; default passwords and SDK keys refused; proxy on 127.0.0.1; CI, in a privileged Debian container with its own Docker daemon: install, second install with no change, deploy, rollback |

## M8. Service levels and release

| # | Issue | Acceptance criteria |
|---|---|---|
| 35 | Load run and service levels | Report of the four indicators and check latency, with a snapshot near the limit, machine and commit; missed objectives are reported, not hidden |
| 36 | Security and accessibility review | Findings fixed or recorded; manual keyboard, screen reader and zoom pass |
| 37 | READMEs and v1.0.0 | Both languages with real captures, decisions, limits and how to run; release published |
