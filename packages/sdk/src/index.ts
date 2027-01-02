// Public entry of the SDK, the library that client applications use to read flags. The
// server and browser clients arrive with their own features (docs/architecture.md).

/**
 * The snapshot format this SDK understands. A snapshot with another number is rejected
 * instead of being half understood (ADR 0007).
 */
export const SNAPSHOT_SCHEMA = 1
