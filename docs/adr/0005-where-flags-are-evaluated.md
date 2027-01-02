# 0005: Local evaluation on servers, remote evaluation for browsers

**Status:** Accepted

## Context

A check must not add latency or fail when the platform is down. But a snapshot has every rule and user key of the targeting, and anything sent to a browser is public.

## Decision

Two kinds of key, one SDK package:

| | Server key (secret) | Browser key (public) |
|---|---|---|
| Downloads | The snapshot | Results for one context, of browser-visible flags |
| Evaluates | In the application, in TypeScript | In the platform, in C# |
| During an outage | Any context keeps working | A context seen before keeps its last results; a new one gets the defaults |

The server path is built first.

## Alternatives

- **Only remote evaluation:** one evaluator and no rules outside, but a network call on the path and no answer for new users during an outage.
- **Only local evaluation, also in browsers:** simplest and most resilient, but publishes the targeting lists.
- **Hashed user keys in browser snapshots:** hides little, since common identifiers can be guessed.

## Consequences

- Two evaluators to keep equal.
- Browsers have weaker resilience than servers, and the documentation says so.
