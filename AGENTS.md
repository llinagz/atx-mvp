# ATX Repository Guide

This file contains repository-specific guidance. Personal workflow rules belong
in the global Codex instructions and are not repeated here.

## Start Here

- Read `README.md`, then `docs/README.md`.
- Open only the documents whose `read_when` applies to the task.
- Keep changes inside the owning application or layer; avoid unrelated cleanup.
- Never commit credentials, Supabase connection strings, OAuth secrets, tokens,
  generated build output, or private security artifacts.

## Repository Map

- `apps/web`: Next.js App Router PWA. Local rules: `apps/web/AGENTS.md`.
- `apps/api`: ASP.NET Core API with pragmatic Clean Architecture. Local rules:
  `apps/api/AGENTS.md`.
- `supabase`: schema, migrations, seed data, and database bootstrap. Local rules:
  `supabase/AGENTS.md`.
- `docs`: durable product, architecture, operations, and audit summaries.

## Architecture

- The browser uses Supabase directly for Auth only.
- Business data crosses the authenticated .NET API; do not add browser-side
  queries to ATX business tables.
- Dependency direction is `Domain <- Application <- Services`, with
  `Infrastructure` implementing ports and `Api` composing the runtime.
- Put business invariants in domain/services and enforce integrity-critical
  invariants again in PostgreSQL when concurrency can bypass application checks.
- Prefer small, testable changes that preserve existing contracts.

## Verification

From the repository root:

```powershell
dotnet build ATX.slnx
dotnet run --project apps/api/tests/ATX.Tests/ATX.Tests.csproj
```

From `apps/web`:

```powershell
npm.cmd run test
npm.cmd run lint
npm.cmd run build
```

Run dependency audits when dependencies or lockfiles change. The web smoke test
requires its external runtime configuration. Before handoff, report every check
run and any check that could not run.

## Security Review

- Treat authentication, authorization, tenant boundaries, redirects, uploads,
  SQL migrations, and CI secrets as security-sensitive.
- Add a regression test for a fixed vulnerability when the harness supports it.
- Keep detailed security evidence outside Git; commit only sanitized summaries.
- Review migration grants and RLS together. RLS alone does not remove Data API
  privileges.
