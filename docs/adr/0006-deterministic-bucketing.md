# 0006: Deterministic bucketing with MurmurHash3

**Status:** Accepted

## Context

The same user must get the same answer in C# and TypeScript, after restarts and deploys, and raising a percentage must only add users. A check in the SDK is synchronous.

## Decision

- `bucket = murmur3_32(UTF-8 "<flag key>:<salt>:<user key>", seed 0) mod 10000`; included when `bucket < rollout`.
- MurmurHash3 x86 32-bit written in each language, checked against published vectors.
- The salt is random, created with the flag and the same in all environments, so two flags do not choose the same first 10% of users.
- `conformance/*.json` holds snapshots, contexts and expected results. xUnit and Vitest both run all of them. A behavior change starts in that file.
- Text handling is where parity is most likely to break, so it has its own rules:
  - C# compares with `StringComparison.Ordinal`, because `StartsWith(string)` uses the current culture by default. [CA1310](https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1310) is off by default and is set to error.
  - TypeScript reads flags, segments and attributes with `Map` or `Object.hasOwn`, so a name such as `constructor` cannot reach the object prototype.
  - The TypeScript hash multiplies with `Math.imul` and ends with `>>> 0`, to stay in unsigned 32 bits.
  - Flag keys use a restricted set of characters, without `:`, so the input cannot be ambiguous. User keys and attributes are free text and are not Unicode normalized.

## Alternatives

- **SHA-256:** built into .NET, but in browsers only through the asynchronous Web Crypto, which would make every check asynchronous.
- **A hash package on each side:** less code, two dependencies in an SDK that otherwise has none, and still needs the shared cases.
- **Storing each user's assignment:** consistent by definition, but needs the platform at check time and grows with users.
- **`String.GetHashCode`:** randomized per process in .NET.

## Consequences

- Changing the hash, the input or the salt reshuffles users, so they are part of the snapshot contract.
- The modulo bias over 32 bits is negligible at this precision. The hash is not cryptographic and does not need to be.
