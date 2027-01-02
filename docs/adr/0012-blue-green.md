# 0012: Blue-green deployment behind nginx

**Status:** Accepted

## Context

The scope includes deployment without interruption and rollback, on one server with Docker Compose.

## Decision

- Compose has nginx, PostgreSQL and two application services, `blue` and `green`; one is active.
- A deploy runs the migration bundle, starts the idle color with the new image, waits for `/health/ready`, runs a smoke request, points nginx to it and reloads. The old one keeps running until the next deploy.
- Rollback points back and reloads. It does not undo migrations.
- How nginx switches:
  - its configuration directory is mounted, not a single file, because a replaced file may not be seen inside the container;
  - the configuration names only the active color, because nginx fails to load a host name that it cannot resolve;
  - `nginx -t` runs before every reload.
- The active color is kept in a state file. The install step creates it and never overwrites it, nor the proxy target, so installing again cannot undo a deploy.
- Both colors share the volume of Data Protection keys and the application name, so console sessions survive a switch and a rollback ([ADR 0009](0009-roles-and-session.md)).
- The old version must work with the new database and data, until the next deploy:
  - migrations are expand then contract: a column or table is removed only one release after the code stops using it;
  - a new column is nullable or has a default, so the old version can still insert;
  - readiness accepts a schema newer than the one the version knows;
  - a new value stored in `rules`, such as an operator, can be written only by the release after the one that learned to read it.
- The same script is used by the deploy playbook and by the CI test. The test sends SDK requests with kept-alive connections during the switch and the rollback; a connection reset counts as a failed request. It also checks that a console session survives both.

## Alternatives

- **Recreating one container:** simple, with a gap on every deploy.
- **Kubernetes or Swarm:** rolling updates built in, and far more than one server needs.
- **Traefik:** discovers containers by itself, and needs the Docker socket. **Caddy:** also good; nginx is more widely known.

## Consequences

- Twice the application memory on the server.
- The proxy and the database are still single points of failure; the SDK is what covers them for clients.
- Schema changes take two releases.
