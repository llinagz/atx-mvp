# ATX MVP Project Context

read_when: You need product scope, durable architectural decisions, routes, or domain rules.

## Product

ATX is a gamified social network for real-world experiences. Private friend
groups create events, submit photo check-ins, validate other members, and
compete through group points and rankings.

The MVP focuses on:

- Private groups with creator, administrator, and member roles.
- Any group member can create an event; the event creator or a group administrator can later manage or delete it.
- Photo check-ins validated by group creators or administrators.
- Points and ranking within each group.

Public social discovery, streaks, badges, QR flows, and other visual concepts
are outside the current backend contract unless implemented explicitly.

## System Boundaries

- `apps/web`: mobile-first Next.js PWA.
- `apps/api`: ASP.NET Core API using pragmatic Clean Architecture.
- `supabase`: Supabase Auth and PostgreSQL migrations.

The browser uses Supabase directly only for authentication. It sends the access
token to the API, and the API owns authorization and all business-data access.
The API requires PostgreSQL and Supabase JWT configuration and fails closed when
they are absent.

## Durable Decisions

- Event date ranges are continuous and inclusive.
- Check-in windows use `Europe/Madrid`.
- Only ongoing events accept check-ins.
- A check-in is approved with one positive vote from a group creator or
  administrator; unresolved check-ins expire after 24 hours.
- Group invitations are single-use, expire after seven days, store only a
  SHA-256 token hash, and are consumed transactionally.
- Business tables are not a browser-facing Supabase Data API. The private
  `atx_backend` database role is narrowly granted and the application performs
  authorization.
- Visual media currently uses transitional data URLs in some flows; production
  storage work should use private object storage with bounded uploads.

## Main Routes

Web: `/login`, `/register`, `/home`, `/groups`, `/groups/new`,
`/groups/[groupId]`, `/groups/[groupId]/settings`, `/join/[token]`,
`/checkins`, `/checkins/[eventId]`, `/events`, `/events/new`,
`/events/[eventId]/edit`, and `/profile`.

API:

- Profile: `GET /api/me`, `POST /api/me/profile`.
- Groups: list, create, read, update, delete, membership roles, leave, and
  invitations under `/api/groups` and `/api/invites`.
- Events: list/create by group and update/delete by event.
- Check-ins: availability, creation, feed, validation, withdrawal, deletion,
  and expiration.

## Local Commands

From the repository root:

```powershell
dotnet build ATX.slnx
dotnet run --project apps/api/tests/ATX.Tests/ATX.Tests.csproj
dotnet run --project apps/api/src/ATX.Api/ATX.Api.csproj
```

From `apps/web`:

```powershell
npm.cmd run dev
npm.cmd run test
npm.cmd run lint
npm.cmd run build
```

Default local URLs are `http://localhost:5160` for the API and
`http://127.0.0.1:3000` for the web.
