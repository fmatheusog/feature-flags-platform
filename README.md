# Feature Flags Platform

**English** | [Português](README.pt-BR.md)

A multi-tenant feature flag platform, focused on SaaS architecture, low latency and continuous delivery.

> **Status:** foundation in progress. `docker compose up --build --wait` starts PostgreSQL and an API that only answers http://localhost:4331/health/live, with no feature yet; this README describes the intended design.

## Problem

Teams want to release features gradually and turn them off in seconds, without a new deployment. The applications that depend on the platform must also keep working when the platform itself is down.

## Engineering challenges

- **Resilience:** client applications keep the last known flags if the platform is unavailable
- **Latency:** checking a flag must not slow down the application that uses it
- **Consistent rollout:** the same user always gets the same result in a percentage rollout
- **Isolation:** no tenant can read or affect another tenant's flags

## Planned scope

- **Front end:** console for flags and segments, with role-based permissions and the change history of each flag
- **Back end:** multi-tenancy, gradual rollout rules, cached evaluation API, client SDK
- **Infrastructure:** infrastructure as code, CI/CD with blue-green deployment and rollback, service level objectives

**Out of scope:** billing and experiment analysis (A/B test statistics).

## Stack

| Area | Choice |
|---|---|
| Front end | React, TypeScript |
| Back end | C#, .NET |
| Client SDK | TypeScript |
| Database | PostgreSQL |
| Infrastructure | Docker Compose, Ansible tested in CI, static demo on GitHub Pages |

## Roadmap

- [x] Requirements, architecture and first decision records
- [ ] Foundation
- [ ] First switch end to end: API, SDK and one page
- [ ] Rules, segments and consistent rollout
- [ ] SDK resilience and a public playground
- [ ] Management console, permissions and change history
- [ ] Browser applications
- [ ] Blue-green deployment and rollback
- [ ] Service level objectives and first release

## Documentation

- [Requirements](docs/requirements.md)
- [Architecture](docs/architecture.md)
- [Decision records](docs/adr/README.md)
- [Visual direction](docs/design.md)
- [Milestones and issues](docs/roadmap-issues.md)
