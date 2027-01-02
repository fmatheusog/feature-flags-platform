# 0012: Blue-green deployment behind nginx

**Status:** Accepted

## Context

The scope includes deployment without interruption and rollback, on one server with Docker Compose.

## Decision

- Compose has nginx, PostgreSQL and two application services, `blue` and `green`; one is active.
- A deploy runs the migration bundle, starts the idle color with the new image, waits for `/health/ready`, runs a smoke request, points nginx to it and reloads. The old one keeps running until the next deploy.
- Rollback points back and reloads. It does not undo migrations.
- Migrations are expand then contract: a column or table is removed only one release after the code stops using it.
- The same script is used by Ansible and by the CI test, which sends SDK requests during the switch and counts failures.

## Alternatives

- **Recreating one container:** simple, with a gap on every deploy.
- **Kubernetes or Swarm:** rolling updates built in, and far more than one server needs.
- **Traefik:** discovers containers by itself, and needs the Docker socket. **Caddy:** also good; nginx is more widely known.

## Consequences

- Twice the application memory on the server.
- The proxy and the database are still single points of failure; the SDK is what covers them for clients.
- Schema changes take two releases.
