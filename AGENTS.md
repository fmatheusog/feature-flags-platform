# Working in this repository

Instructions for coding agents, and a quick guide for people.

## Commands

Requires the .NET 11 SDK, Node 26, pnpm 12 and Docker. The `dotnet` and `docker compose` commands work; the `pnpm` ones are planned, and the change that creates each command confirms or corrects its line. The integration tests need the database running.

| Command | What it does |
|---|---|
| `docker compose up --build --wait` | Start the whole system at http://localhost:4331 |
| `docker compose up db --wait` | Start only PostgreSQL, on port 4332 |
| `dotnet build` | Build; warnings are errors |
| `dotnet format --verify-no-changes` | Check the format |
| `dotnet test --project tests/Unit` | Project boundaries; later rules and conformance cases |
| `dotnet test --project tests/Integration` | The API in memory and the database roles; later isolation |
| `pnpm install --frozen-lockfile` | Install the SDK and web dependencies |
| `pnpm check` | Format, lint, types, tests and build of SDK and web |
| `pnpm dev` | Console on port 4330, expecting the API on port 4333 |

## Read first

- [Requirements](docs/requirements.md)
- [Architecture](docs/architecture.md)
- [Decision records](docs/adr/README.md)
- [Visual direction](docs/design.md)

## Rules that must not be broken

1. **A flag check never does I/O, never throws and always has a default.**
2. **Evaluation behavior changes in `conformance/` first**, and in both evaluators in the same pull request. This applies once both exist (after issue 13 of the [roadmap](docs/roadmap-issues.md)).
3. **Hash, bucket input and salts do not change.** It would move users in every client.
4. **Every tenant table has row-level security** and composite foreign keys. Test with `flags_app`, never a superuser.
5. **Browser keys receive results only**, of browser-visible flags.
6. **SDK keys are stored as hashes** and never logged.
7. **Migrations stay compatible with the previous version.**
8. **No service that can charge.** Only fictional data. No secrets in the repository.
9. Published ports are `43xx`, bound to `127.0.0.1`.
10. **The playbook test runs only on a GitHub runner.** It needs a privileged container.

## Boundaries

- `src/Evaluation` has no package references and does no I/O.
- `packages/sdk` has no runtime dependencies and imports nothing from `web`.
- `web` talks to the API through types generated from OpenAPI.

## How to work

- One focused change per pull request, linked to an issue.
- A change that contradicts a decision record needs a new record first.
- Do not lower a threshold, skip a test or edit an expected result to make a check pass. Report the failure.
- A new dependency states in the pull request why the code cannot reasonably be written here.
- When a requirement is unclear, choose the simplest option that fits the documents and record it in an ADR.

## Writing

- Code, commits and documents are in English.
- `README.md` and `README.pt-BR.md` are updated together.
- Commits follow Conventional Commits.
- Every relevant file, function and component has a comment that says what it does and why it exists.
