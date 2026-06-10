# ATX MVP Project Context

## Que es ATX

ATX es una red social gamificada de experiencias reales. El producto convierte planes fuera de casa en un juego privado entre grupos de amigos que crean eventos, hacen check-ins con foto, validan experiencias de otros miembros y compiten por puntos y ranking.

El MVP no busca ser una red social publica generalista. El foco es demostrar el core:

- Grupos privados.
- Creadores que pueden designar administradores dentro de cada grupo.
- Eventos creados por administradores.
- Check-ins con fotografia.
- Validacion social por miembros del grupo.
- Puntos y ranking por grupo.

## Estado actual del repo

El repo contiene una demo local completa con:

- `apps/web`: PWA mobile-first con Next.js, React, TypeScript y Tailwind.
- `apps/api`: backend ASP.NET Core con Clean Architecture.
- `supabase/migrations`: migracion SQL inicial para Supabase.
- `docs`: contexto tecnico y decisiones de arquitectura.

La app web usa Supabase Auth para sesiones reales y conserva algunos datos visuales/mock donde el MVP aun no tiene backend. La API requiere Supabase Postgres para arrancar; el modelo y los puertos estan conectados a repositorios Npgsql cuando recibe la cadena de conexion.

## Decisiones tomadas

- Frontend: Next.js App Router, React, TypeScript, Tailwind y PWA online-first.
- Estetica: sistema visual "Kinetic Horizon" inspirado en Google Stitch, con dark mode tonal, Solar Orange, Cyber Blue, Golden Hour, bottom nav fija y lenguaje de producto "Grupos".
- Backend: ASP.NET Core con Controllers clasicos y Clean Architecture pragmatica:
  - `ATX.Domain`: entidades, enums, errores y reglas puras.
  - `ATX.Application`: DTOs, requests, puertos y contratos.
  - `ATX.Services`: casos de uso y reglas de negocio.
  - `ATX.Infrastructure`: persistencia Postgres, clock y current user context.
  - `ATX.Api`: controllers, CORS, middleware y composition root.
- Auth: Supabase Auth para email/password y Google. Next.js guarda la sesion con `@supabase/ssr`, envia el `access_token` a la API y la API .NET valida JWT contra JWKS de Supabase.
- Persistencia: Supabase Postgres via Npgsql. El backend requiere `SUPABASE_DB_CONNECTION_STRING`, `DATABASE_URL` o `ConnectionStrings:AtxPostgres`; sin esa configuracion falla al arrancar.
- Validacion de check-ins: cualquier miembro del grupo excepto el autor puede votar.
- Fechas de eventos: cada evento ocupa un dia o un intervalo continuo e inclusivo de fechas.
- Ventana de check-in: abre a las 00:00 del primer dia y cierra al terminar el ultimo dia o a una hora configurada de la manana siguiente, siempre en `Europe/Madrid`.
- Estados de eventos: `Upcoming`, `Ongoing`, `Finished` y `Paused`; solo `Ongoing` admite check-ins.
- Resolucion de check-ins: se aprueba con minimo 2 votos positivos; si no alcanza apoyo suficiente, permanece pendiente hasta expirar a las 24h.
- Grupos pequenos: se mantiene minimo de 2 votos, por lo que hacen falta al menos 3 miembros para resolver check-ins.
- Invitaciones: creador y administradores generan enlaces individuales de un solo uso, con 7 dias de validez. El token se almacena hasheado y la aceptacion crea perfil, membresia y consumo de forma atomica.
- Extras visuales de Stitch como QR, rachas, badges, visibilidad publica o prioridad de evento son visual-only en MVP.

## Rutas principales

Frontend:

- `/login`
- `/register`
- `/home`
- `/onboarding`
- `/groups`
- `/groups/new`
- `/groups/[groupId]`
- `/groups/[groupId]/settings`
- `/join/[token]` (publica; continua por login, registro o Google OAuth)
- `/checkins`
- `/checkins/[eventId]`
- `/events`
- `/events/new`
- `/events/[eventId]/edit`
- `/profile`
  - ahora permite editar `username`, `city` y foto de perfil

API:

- `GET /api/me`
- `POST /api/me/profile`
- `GET /api/groups`
- `GET /api/groups/created`
- `POST /api/groups`
- `GET /api/groups/{groupId}`
- `PATCH /api/groups/{groupId}`
- `POST /api/groups/{groupId}/invites`
- `GET /api/invites/{token}` (publico)
- `PATCH /api/groups/{groupId}/members/{userId}/role`
- `POST /api/groups/{groupId}/leave`
- `POST /api/invites/{token}/join`
- `GET /api/groups/{groupId}/events`
- `POST /api/groups/{groupId}/events`
- `PATCH /api/events/{eventId}`
- `DELETE /api/events/{eventId}`
- `GET /api/checkins/available`
- `POST /api/events/{eventId}/checkins`
- `GET /api/feed/checkins`
- `POST /api/checkins/{checkInId}/validations`
- `DELETE /api/checkins/{checkInId}/validations/me`
- `DELETE /api/checkins/{checkInId}`
- `POST /api/checkins/expire`

## Comandos utiles

Desde la raiz:

```powershell
dotnet build ATX.slnx
dotnet run --project apps/api/tests/ATX.Tests/ATX.Tests.csproj
dotnet run --project apps/api/src/ATX.Api/ATX.Api.csproj
```

Desde `apps/web`:

```powershell
npm.cmd install
npm.cmd run build
npm.cmd run smoke
npm.cmd run dev
```

URLs locales habituales:

- API: `http://localhost:5160`
- Web dev: `http://127.0.0.1:3000`

Durante la implementacion inicial tambien se uso `http://127.0.0.1:3020/home` para una revision visual con el navegador integrado.

## Verificacion ya realizada

- `dotnet build ATX.slnx`: correcto.
- `dotnet run --project apps/api/tests/ATX.Tests/ATX.Tests.csproj`: correcto.
- `npm.cmd install`: correcto.
- `npm.cmd run build`: correcto.
- `npm.cmd run smoke`: correcto.
- Revision en navegador integrado de `/home`, `/groups`, `/checkins`, `/events`, `/profile`: sin errores de consola.

Nota: `npm install` reporto 2 vulnerabilidades moderadas. No se ejecuto `npm audit fix --force` porque puede introducir cambios rompientes.

## Proximos pasos recomendados

1. Completar integracion Supabase operativa:
   - Configurar `SUPABASE_DB_CONNECTION_STRING` en local/Render.
   - Configurar `SUPABASE_URL` en la API.
   - Configurar `NEXT_PUBLIC_SUPABASE_URL` y `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` en la web.
   - Crear o revisar buckets Storage.

2. Conectar el resto del frontend a API:
   - Reemplazar datos mock restantes por queries reales.

3. Completar flujos interactivos:
   - Crear grupo real.
   - Completar la subida de imagen de eventos a Storage; la creacion, edicion y ventanas de fechas ya usan la API real.
   - Subir imagen de check-in a Storage.
   - Votar check-ins desde feed.
   - Refrescar ranking tras aprobacion.

4. Endurecer calidad:
   - Migrar test runner console a xUnit si se desea.
   - Anadir E2E Playwright.
   - Revisar auditoria npm.
   - Preparar despliegue beta.

## Prompt para continuar en otro chat

Usa este texto al abrir otro chat:

```text
Estoy continuando el proyecto ATX MVP. Lee README.md, docs/PROJECT_CONTEXT.md, docs/backend-architecture.md y la estructura del repo antes de proponer cambios. Quiero seguir desde el estado actual.
```
