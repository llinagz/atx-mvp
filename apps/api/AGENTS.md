# API Guide

Applies to `apps/api`.

- Preserve layer direction: Domain has pure rules; Application owns contracts;
  Services owns use cases; Infrastructure implements ports; Api stays thin.
- Controllers delegate to services. Do not place authorization or business
  invariants only in controllers.
- Use parameterized Npgsql commands and cancellation tokens.
- Authorization must bind the authenticated `sub` to the target group, member,
  event, check-in, or invite before a protected read or mutation.
- Multi-row and read-modify-write invariants require one database transaction,
  appropriate row locking or compare-and-set, and checked affected-row counts.
- Keep the production fail-closed behavior when database/Auth configuration is
  absent. `X-User-Id` remains development-only behind its explicit flag.
- Add regression coverage to the console test runner when practical; run
  `dotnet build ATX.slnx` and the `ATX.Tests` project from the repo root.
