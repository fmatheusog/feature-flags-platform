# 0013: Service levels measured from the access log

**Status:** Accepted

## Context

Service level objectives are in the scope. There are no real users, so there is no month of traffic to report.

## Decision

| Indicator | Objective |
|---|---|
| SDK requests that do not answer 5xx | 99.9% |
| Snapshot latency, 95th percentile | under 50 ms |
| Browser evaluation latency, 95th percentile | under 100 ms |
| Change visible in a connected SDK | under 15 s |

A script sends load to the Compose system, with a snapshot close to the 1 MB limit and including a deploy, and computes the first three from the nginx access log; a test measures the fourth. The report names the machine and the commit. The objectives would apply to a 30-day window in a real installation, and the document does not claim that they were met over one.

## Alternatives

- **Prometheus and Grafana:** the usual tools, two more containers and dashboards that nobody watches.
- **Objectives written but not measured:** costs nothing and shows nothing.

## Consequences

- No alerts and no history of error budget.
- Numbers from a laptop or a CI runner describe that machine only.
