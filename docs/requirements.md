# Requirements

## Context

Feature Flags Platform lets a team release a feature to a part of its users and turn it off in seconds, without a new deployment. An application asks the platform through a TypeScript SDK, and keeps working when the platform does not.

All organizations, users and flags are fictional.

It runs in two ways:

| | Local system | Public demo |
|---|---|---|
| How to open it | One Docker Compose command | A link to GitHub Pages |
| What the visitor does | Manages flags and connects an application | Explores the console and plays with the real SDK in the browser |
| Data | PostgreSQL | Exported from a real run, with a permanent notice |

## Users

| User | Needs |
|---|---|
| **Application developer** | Check a flag in one line, never slower and never broken because of the platform |
| **Editor** | Change flags in development and staging, and see who is affected |
| **Admin** | Change production, manage keys and roles, and know who changed what |
| **Viewer** | See the state of the flags without being able to change them |
| **Demo visitor** | Understand the project in a few minutes, without installing anything |

## Words

| Word | Meaning |
|---|---|
| **Organization** | The tenant. Nothing crosses from one to another |
| **Project** | A set of flags of one application |
| **Environment** | `development`, `staging` or `production`. Production is protected |
| **Flag** | A named on/off decision. The key is the same in every environment; the configuration is per environment |
| **Rule** | Conditions and a percentage. The first rule that matches decides |
| **Segment** | A named group of users, per environment |
| **Context** | Who is asking: a `key` that identifies the user, and optional text attributes |
| **Snapshot** | Everything needed to evaluate the flags of one environment, with a version |

## Main flows

1. **Release gradually.** Turn a flag on for 10% of the users, raise it to 50% and then 100%. Whoever already had the feature keeps it.
2. **Turn off.** Switch a flag off. Connected applications stop showing the feature in seconds.
3. **Target.** Give a feature to a segment first, such as the internal testers.
4. **Survive an outage.** The platform stops. Applications keep the last known flags, including after their own restart, and catch up when it returns.
5. **Investigate.** Open the history of a flag and see who changed what, when and why.

## First version

### Functional requirements

| ID | Requirement |
|---|---|
| F1 | The visitor enters as one of the fictional members, without a password |
| F2 | A member sees only the projects of their organization |
| F3 | An editor creates, edits and archives flags |
| F4 | A flag is switched on or off per environment |
| F5 | A flag has ordered rules with conditions and a percentage, and a percentage for everyone else |
| F6 | An editor manages segments with included and excluded keys and conditions |
| F7 | Only an admin changes a protected environment, and the console asks for a comment |
| F8 | An admin creates and revokes SDK keys. A key is shown once |
| F9 | An admin changes the role of a member |
| F10 | Every change is recorded with the author, the time, the comment and the state before and after |
| F11 | An application evaluates flags with the SDK, on a server (local evaluation) or in a browser (remote evaluation) |
| F12 | The console explains what a given context receives, and why |

### Rules of evaluation

- A flag is boolean. A flag that is off is `false` for everyone.
- Conditions of a rule must all match. A condition matches if any of its values matches. Text is compared exactly, with case.
- The first rule whose conditions match decides with its percentage. The following rules are not tried.
- In a segment, an excluded key is never in it, an included key always is, and otherwise all the conditions must match. A segment with no conditions holds only the included keys. Segments do not contain segments.
- A percentage goes from 0 to 100 with two decimal places.
- The same flag and the same user key give the same result, in every application, language and restart. Raising a percentage never removes anyone.
- Without a user key, only 0% and 100% can be decided; any other percentage is `false`.
- An unknown or archived flag returns the default given by the application.

### Quality requirements

The numbers are targets. They will be measured in real runs, and revised if the measurement shows that they were wrong.

| ID | Area | Target |
|---|---|---|
| Q1 | Outage | With the platform stopped, slow, returning errors or invalid data, every check returns the last known value and none throws |
| Q2 | Restart during an outage | A restarted application with a persisted snapshot evaluates as before |
| Q3 | Check latency | Under 1 ms at the 99th percentile for a local check with 200 flags; no network call |
| Q4 | Consistency | The C# and TypeScript evaluators give the same result for every shared test case |
| Q5 | Distribution | At 25%, between 24.5% and 25.5% of 100,000 fixed user keys are included |
| Q6 | Propagation | A change reaches a connected SDK in up to 15 seconds |
| Q7 | Isolation | With the real database role, no query reads or changes another organization's rows, even without a `WHERE` |
| Q8 | Deployment | No failed SDK request while a new version replaces the old one; rollback in under 60 seconds |
| Q9 | Service levels | The objectives of [ADR 0013](adr/0013-service-level-objectives.md), measured in a load run |
| Q10 | Accessibility | WCAG 2.2 level AA, with automated checks and a manual review of keyboard use, screen reader announcements and 200% zoom |
| Q11 | Cost | No service that can charge for usage |

### Situations the first version must handle

| Situation | Expected behavior |
|---|---|
| Platform down when the application starts, no persisted snapshot | Bootstrap snapshot if given, otherwise the default of each check |
| Platform answers late or never | The request times out; checks are never delayed |
| Damaged or unknown snapshot format | Rejected; the previous one stays |
| Key revoked | The SDK keeps the last values, reports the error and retries slowly |
| Two people edit the same flag | The second save is refused and shows what changed |
| Segment used by a rule is deleted | Refused, with the list of flags that use it |
| Server clock of one application is wrong | No effect: nothing in evaluation uses time |

## Limits

200 flags and 100 segments per environment, 20 rules per flag, 10 conditions per rule, 1,000 keys per segment list, attributes of up to 256 characters.

## Out of scope

- Billing, experiment analysis and A/B statistics
- Flags with text, number or JSON values, and variants
- Numeric, date and version comparisons
- Registration, passwords and creation of organizations or projects (they come from the seed)
- Scheduled changes, approvals by a second person and webhooks
- Publishing the SDK to a package registry, and SDKs in other languages
- Streaming of changes ([ADR 0007](adr/0007-snapshot-polling.md)) and more than one server

## Risks

| Risk | Response |
|---|---|
| The two evaluators drift apart | One file of cases run by both test suites; a change of behavior starts there |
| A resilience test passes because the platform was never really down | The system test stops the real container and checks that requests fail |
| A browser key exposes targeting rules | Browser keys receive only results, and only of flags marked for browsers |
| The visitor takes the demo for a live system | Permanent notice that says what is real and what is not |
| Scope grows | Anything outside the first version becomes an issue, not a change to the current milestone |
