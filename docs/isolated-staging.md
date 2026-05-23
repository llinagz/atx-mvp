# ATX isolated staging

read_when: You need a safe fake-user environment that stays separate from production.

## Purpose

Use this setup when you want to test ATX with fake users without touching production data, production Auth, or production deploys.

The old remote branch `origin/sandbox/fake-testing` was created on 2026-05-16 and only added `docs/Manual_ATX_Instrucciones.docx`. It is behind `main`, so the clean path is to keep it as history and use a new branch created from `main`:

```powershell
git switch sandbox/fake-testing-clean
```

This branch should stay aligned with `main` and contain only staging/test-environment documentation or changes that are safe to keep away from production.

## Topology

- Web: Vercel project or Vercel preview dedicated to fake testing.
- API: separate Render Web Service, not the production API service.
- Supabase: separate Supabase project for fake testing, with its own Auth and Postgres.
- Data: `supabase/seed.sql` is the source for fake users and demo groups/events/check-ins.

Do not point fake-testing web or API deployments at production Supabase.

## Environment variables

### Web

Set these in the fake-testing Vercel environment:

```env
NEXT_PUBLIC_API_BASE_URL=https://<fake-testing-api>.onrender.com/api
NEXT_PUBLIC_SUPABASE_URL=https://<fake-testing-project-ref>.supabase.co
NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY=<fake-testing-publishable-key>
NEXT_PUBLIC_APP_URL=https://<fake-testing-web>.vercel.app
```

`NEXT_PUBLIC_SUPABASE_ANON_KEY` can still be used as a legacy fallback, but prefer the publishable key.

### API

Set these in the fake-testing Render service:

```env
ASPNETCORE_ENVIRONMENT=Production
SUPABASE_URL=https://<fake-testing-project-ref>.supabase.co
SUPABASE_DB_CONNECTION_STRING=<fake-testing-postgres-connection-string>
CORS_ALLOWED_ORIGINS=https://<fake-testing-web>.vercel.app
CORS_ALLOW_VERCEL_PREVIEWS=true
```

Keep `ATX_ALLOW_DEMO_USER_HEADER` unset in remote fake-testing. It is only for local `Development`.

## Supabase fake-testing setup

1. Create a separate Supabase project for fake testing.
2. Apply `supabase/migrations/20260510190000_atx_mvp_schema.sql`.
3. Apply `supabase/seed.sql` only to the fake-testing database.
4. Configure Supabase Auth providers for this project, including Google if the test needs OAuth.
5. In Supabase Auth URL Configuration, add the fake-testing web callback:

```text
https://<fake-testing-web>.vercel.app/auth/callback
https://*.vercel.app/auth/callback
http://127.0.0.1:3000/auth/callback
http://localhost:3000/auth/callback
```

The seed creates fake accounts under `@atx.local`. Treat those users as test-only data and never migrate them to production.

## Deployment flow

1. Keep `sandbox/fake-testing-clean` updated:

```powershell
git fetch origin
git switch sandbox/fake-testing-clean
git merge origin/main
```

2. Push the branch when local validation is green:

```powershell
git push -u origin sandbox/fake-testing-clean
```

3. In Render, create a separate Web Service for fake testing:

- Source repository: `llinagz/atx-mvp`
- Branch: `sandbox/fake-testing-clean`
- Runtime: `Docker`
- Dockerfile path: `apps/api/src/ATX.Api/Dockerfile`
- Docker context: `.`
- Health check path: `/`
- Environment variables: use the API block above.

4. In Vercel, create a separate fake-testing project or configure a preview for this branch:

- Repository: `llinagz/atx-mvp`
- Root Directory: `apps/web`
- Build Command: `npm run build`
- Environment variables: use the web block above.

## Validation checklist

Run these before considering the branch ready:

```powershell
git log --oneline main..sandbox/fake-testing-clean
dotnet build ATX.slnx
dotnet run --project apps/api/tests/ATX.Tests/ATX.Tests.csproj
```

```powershell
cd apps/web
npm.cmd run build
npm.cmd run test:auth
npm.cmd run smoke
```

For remote fake-testing, also verify:

- Login works with the fake-testing Supabase project.
- `/home`, `/groups`, `/checkins`, `/events`, and `/profile` load.
- API calls include `Authorization: Bearer <token>`.
- Browser console has no CORS errors.
- Remote pages do not call `127.0.0.1` or production API/Supabase URLs.

