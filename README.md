# ATX MVP

Monorepo para una demo local de ATX: PWA mobile-first con Next.js, API ASP.NET Core en Clean Architecture y migracion inicial para Supabase.

## Estructura

- `apps/web`: PWA Next.js con pantallas basadas en Google Stitch.
- `apps/api/src/ATX.Domain`: entidades, enums y reglas puras.
- `apps/api/src/ATX.Application`: DTOs, requests, puertos y contratos.
- `apps/api/src/ATX.Services`: casos de uso y reglas de negocio.
- `apps/api/src/ATX.Infrastructure`: repositorios demo, clock y contexto de usuario.
- `apps/api/src/ATX.Api`: controllers, CORS y manejo de errores.
- `supabase/migrations`: schema SQL del MVP.

## Desarrollo local

```powershell
dotnet run --project apps/api/src/ATX.Api/ATX.Api.csproj
```

```powershell
cd apps/web
npm.cmd install
npm.cmd run dev
```

URLs por defecto:

- API: `http://localhost:5160`
- Web: `http://127.0.0.1:3000`

La API usa datos seed en memoria para que la demo arranque sin credenciales. Para cambiar de usuario demo en llamadas API, envia `X-User-Id` con uno de los ids definidos en `ATX.Infrastructure/DemoIds.cs`.

## Supabase

Aplica la migracion de `supabase/migrations/20260510190000_atx_mvp_schema.sql` sobre tu proyecto Supabase. El frontend usa Supabase directamente solo para Auth; los datos de negocio se sirven desde la API.
