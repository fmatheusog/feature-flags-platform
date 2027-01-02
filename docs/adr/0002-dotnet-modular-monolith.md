# 0002: .NET 11 and a small modular monolith

**Status:** Accepted

## Context

.NET 10 (LTS) and .NET 11 (STS) both end support on November 14, 2028 ([support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)).

## Decision

- .NET 11 and C# 15, with Minimal APIs and no mediator.
- Three projects: `Evaluation` (pure rules, no dependencies), `Data` and `Api`.
- xUnit v3. Integration tests use the PostgreSQL of Docker Compose.
- Central package versions, lock files, warnings as errors.

## Alternatives

- **.NET 10:** one year more mature; the same end of support, so no gain here.
- **A separate evaluation service:** could scale apart from the console, but there is one small database and servers do not even call the platform to evaluate ([ADR 0005](0005-where-flags-are-evaluated.md)).
- **Domain, Application and Infrastructure layers:** mostly interfaces with one implementation at this size.
- **Node.js:** one language with the SDK, but C# is the back end of this project and of the author's profession.

## Consequences

- The evaluation rules exist twice, in C# and TypeScript ([ADR 0006](0006-deterministic-bucketing.md)).
- The project must move to another version before November 2028.
