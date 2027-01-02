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
| During an outage | Any context keeps working | The last context keeps its last results; a new one gets the defaults |

The server path is built first.

The browser client:

- asks every 10 seconds, with jitter, only while the tab is visible, and again as soon as it becomes visible;
- drops the results of the previous context as soon as `identify` receives another one, so one user never sees the values of another;
- ignores a late response for a previous context;
- keeps in `localStorage` only the results of the latest context;
- stops with `close()`, like the server client.

The endpoint returns values only, without reasons or rule positions.

## Alternatives

- **Only remote evaluation:** one evaluator and no rules outside, but a network call on the path and no answer for new users during an outage.
- **Only local evaluation, also in browsers:** simplest and most resilient, but publishes the targeting lists.
- **Hashed user keys in browser snapshots:** hides little, since common identifiers can be guessed.
- **Cache the results of several contexts:** covers switching users during an outage, and needs eviction rules for a rare case.

## Consequences

- Two evaluators to keep equal.
- Browsers have weaker resilience than servers, and the documentation says so.
- The browser key is public, so anyone can ask for the values of any user key or attributes. Browser-visible flags must not protect anything secret.
