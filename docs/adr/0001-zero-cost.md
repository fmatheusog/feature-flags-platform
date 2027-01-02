# 0001: Zero cost: local system, static demo and a playbook tested in CI

**Status:** Accepted

## Context

This is a personal project with no budget. It has to show how the platform is built, installed and deployed, and a visitor should understand it without installing anything.

## Decision

- No service that can charge: no card and no free trial.
- The whole system starts with one Docker Compose command at `http://localhost:4331`, and every published port is `43xx` on `127.0.0.1`.
- The public demo is a static site on GitHub Pages ([ADR 0011](0011-demo.md)).
- Ansible installs and deploys on a Debian server. CI runs it against a container: first run healthy, second run changes nothing, then a deploy and a rollback.
- Local passwords are public defaults in `compose.yaml`. Outside the local system they are required variables, and the playbook refuses a default. No secret in the repository or in CI.

## Alternatives

- **A rented server:** a live demo, with a monthly cost and a console open to strangers.
- **Free hosting plans:** terms change, services sleep and free databases expire. A flag platform that sleeps would contradict its purpose.

## Consequences

- The playbook test does not prove DNS, TLS or real hardware.
- Without a public server, the outage behavior is proven by tests and shown in the demo by a switch.
