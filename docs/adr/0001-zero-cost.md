# 0001: Zero cost: local system, static demo and a playbook tested in CI

**Status:** Accepted

## Context

This is a personal project with no budget. It has to show how the platform is built, installed and deployed, and a visitor should understand it without installing anything.

## Decision

- No service that can charge: no card and no free trial.
- The whole system starts with one Docker Compose command at `http://localhost:4331`, and every published port is `43xx` on `127.0.0.1`.
- The public demo is a static site on GitHub Pages ([ADR 0011](0011-demo.md)).
- Ansible prepares a Debian server with one playbook (install) and releases a version with another (deploy). A repeated install changes nothing; a deploy always switches colors ([ADR 0012](0012-blue-green.md)).
- Images reach the server with `docker save` and `docker load`, so no registry is needed.
- CI tests the playbooks against a privileged Debian container that runs its own Docker daemon: install, install again with no change, deploy, rollback. It runs only on a GitHub runner, never on a developer machine, and never mounts the Docker socket of the host.
- Local passwords and SDK keys are public defaults in `compose.yaml`. Outside the local system they are required variables, and the playbooks refuse the defaults. No secret in the repository or in CI.
- The playbooks keep the proxy on `127.0.0.1`, because the console has no password. Reaching a deployed console takes an SSH tunnel.

## Alternatives

- **A rented server:** a live demo, with a monthly cost and a console open to strangers.
- **Free hosting plans:** terms change, services sleep and free databases expire. A flag platform that sleeps would contradict its purpose.

## Consequences

- The playbook test does not prove DNS, TLS or real hardware.
- A privileged container is acceptable on a runner that is thrown away, and nowhere else.
- Without a public server, the outage behavior is proven by tests and shown in the demo by a switch.
