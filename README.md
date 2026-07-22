# ATX MVP

Monorepo para una demo local de ATX: PWA mobile-first con Next.js, API ASP.NET Core en Clean Architecture y migracion inicial para Supabase.

Los eventos pueden durar un solo dia o un intervalo continuo. Cualquier miembro de un grupo puede crear su propio evento, que nace activo al instante; despues, ese creador o cualquier administrador del grupo pueden editarlo o eliminarlo. Cada evento define si los check-ins cierran al terminar el ultimo dia o con hasta tres dias de margen a una hora concreta. Las ventanas se calculan con la zona horaria `Europe/Madrid` y la API rechaza cualquier check-in fuera de plazo.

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

La API requiere Supabase Postgres y Supabase Auth para arrancar. Configura `SUPABASE_DB_CONNECTION_STRING`, `DATABASE_URL` o `ConnectionStrings:AtxPostgres` para persistencia, y `SUPABASE_URL` para validar JWT de Supabase. Las llamadas de negocio deben enviar `Authorization: Bearer <access_token>`.

Variables utiles:

- `NEXT_PUBLIC_API_BASE_URL`: base URL publica de la API para el frontend.
- `NEXT_PUBLIC_SUPABASE_URL`: URL publica del proyecto Supabase para Auth.
- `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY`: publishable key publica de Supabase para el frontend.
- `NEXT_PUBLIC_SUPABASE_ANON_KEY`: alternativa legacy compatible si aun no usas publishable keys.
- `NEXT_PUBLIC_APP_URL`: URL publica base de la web para callbacks OAuth cuando `origin` no llegue en cabeceras (ejemplo preview Vercel).
- `SUPABASE_DB_CONNECTION_STRING`: connection string Postgres privada y obligatoria del backend para Supabase.
- `SUPABASE_URL`: URL del proyecto Supabase usada por la API para validar JWT.
- `SUPABASE_SERVICE_ROLE_KEY`: clave privada de servidor usada solo por la API para firmar y eliminar imágenes de Storage; nunca usar un prefijo `NEXT_PUBLIC_`.
- `SUPABASE_JWT_AUDIENCE`: audience esperado del JWT; por defecto `authenticated`.
- `ATX_ALLOW_DEMO_USER_HEADER=true`: fallback local para aceptar `X-User-Id` solo en `Development`.
- `DATABASE_URL`: alternativa compatible con hosts como Render.
- `CORS_ALLOWED_ORIGINS`: lista separada por comas con orígenes exactos permitidos por la API.
- `CORS_ALLOW_VERCEL_PREVIEWS=true`: permite orígenes `https://*.vercel.app` para previews web.

Ejemplo local:

```powershell
$env:NEXT_PUBLIC_API_BASE_URL="http://127.0.0.1:5160/api"
$env:NEXT_PUBLIC_SUPABASE_URL="https://<project-ref>.supabase.co"
$env:NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY="sb_publishable_..."
$env:NEXT_PUBLIC_APP_URL="http://127.0.0.1:3000"
```

## Preview remoto para movil

Recomendacion actual:

- `apps/web` en Vercel.
- `apps/api` en Render como unica API staging compartida.

Si quieres probar con usuarios falsos en un entorno separado de produccion, usa la guia de staging aislado en `docs/isolated-staging.md`. Ese flujo usa una rama limpia desde `main`, un servicio Render separado y un proyecto Supabase propio para fake testing.

### Frontend en Vercel

1. Importa el repo en Vercel.
2. Configura `apps/web` como `Root Directory`.
3. Usa `npm install` como `Install Command` y `npm run build` como `Build Command`.
4. Anade `NEXT_PUBLIC_API_BASE_URL=https://atx-mvp.onrender.com/api` en Production y Preview.
5. Anade `NEXT_PUBLIC_SUPABASE_URL` y `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` para login, registro y sesiones.
6. Manten previews automaticas por PR activadas.

### API en Render

La API incluye un `Dockerfile` en `apps/api/src/ATX.Api/Dockerfile`.
Tambien hay un `render.yaml` en la raiz para dejar el servicio documentado como Blueprint.
Para el entorno aislado de usuarios falsos, usa `render.fake-testing.yaml` como referencia y apunta Render a la rama `sandbox/fake-testing-clean`.

Configuracion sugerida del servicio:

- Runtime: `Docker`
- Dockerfile path: `apps/api/src/ATX.Api/Dockerfile`
- Health check path: `/`
- Plan:
  - `Starter` si quieres evitar cold starts en la API staging
  - `Free` si solo quieres probar sin coste y aceptas arranques mas lentos
- Environment:
  - `ASPNETCORE_ENVIRONMENT=Production`
  - `SUPABASE_URL=https://<project-ref>.supabase.co`
  - `CORS_ALLOW_VERCEL_PREVIEWS=true` si quieres sobrescribir el valor versionado
  - `CORS_ALLOWED_ORIGINS=https://<tu-web-estable>.vercel.app` cuando exista un dominio fijo adicional

La configuracion versionada de la API permite localhost y previews `https://*.vercel.app`. Cuando exista un dominio estable adicional, anadelo tambien a `CORS_ALLOWED_ORIGINS`.

## Supabase

Aplica las migraciones de `supabase/migrations` en orden sobre tu proyecto Supabase. La migracion `20260610141727_secure_single_use_group_invites.sql` invalida los codigos antiguos y activa invitaciones individuales de un solo uso. La migracion `20260610233000_event_date_windows.sql` incorpora fechas y cierre configurable a los eventos existentes. La migracion `20260611103000_lock_down_business_data_api.sql` retira el acceso de `anon` y `authenticated` a las tablas de negocio. El frontend usa Supabase directamente solo para Auth; los datos de negocio se sirven desde la API.

La web autentica con Supabase Auth mediante email/password y Google. Next.js guarda la sesion en cookies con `@supabase/ssr`; al llamar a la API, `apps/web/lib/api.ts` adjunta el `access_token` como `Authorization: Bearer <token>`. La API valida issuer, audience, expiracion y firma contra el JWKS publico de Supabase en `/auth/v1/.well-known/jwks.json`.

Checklist OAuth Google (local + preview):

1. En Supabase Auth > URL Configuration:
   - `Site URL`: usa el dominio principal del entorno activo (por ejemplo, el dominio estable de Vercel en prod).
2. En Supabase Auth > Redirect URLs, incluye:
   - `http://127.0.0.1:3000/auth/callback`
   - `http://localhost:3000/auth/callback`
   - `https://*.vercel.app/auth/callback`
3. En la web, configura `NEXT_PUBLIC_APP_URL` por entorno:
   - Local: `http://127.0.0.1:3000`
   - Preview: `https://<preview>.vercel.app`

Sin estas URLs, Google puede autenticar correctamente pero devolver al usuario a `/login` al fallar el intercambio del codigo OAuth.

## Invitaciones a grupos

Creadores y administradores pueden generar desde el detalle del grupo un enlace privado para una persona. El enlace:

- usa un token aleatorio de 32 bytes y la base de datos conserva solo su hash SHA-256;
- caduca a los 7 dias y se consume en la primera aceptacion;
- puede compartirse mediante el selector nativo del dispositivo, WhatsApp, correo o portapapeles;
- conserva `/join/{token}` durante login, registro, confirmacion de email y Google OAuth;
- crea el perfil base y la membresia `Member` en una unica transaccion.

La landing `GET /join/{token}` es publica. En produccion debe servirse por HTTPS para que el selector nativo y el portapapeles funcionen en navegadores compatibles. No se necesita proveedor de email ni WhatsApp Business.

Para entornos de desarrollo/staging, `supabase/seed.sql` crea usuarios y datos demo. `supabase/backend-role.sql` documenta el rol privado recomendado para la API: un login `atx_backend` con permisos limitados a tablas ATX. Sustituye el placeholder de password antes de ejecutarlo y no lo commits.

Para probar staging con cuentas limpias creadas a mano en Supabase Auth, sigue [docs/staging-test-users.md](docs/staging-test-users.md). Esas cuentas pueden iniciar sesion por email/password, pero no heredan grupos ni ranking del dataset demo sembrado en `supabase/seed.sql`.

Para conectar la API a Supabase, configura en el entorno del backend una cadena Postgres privada. La API no arranca sin una de estas variables: `SUPABASE_DB_CONNECTION_STRING`, `DATABASE_URL` o `ConnectionStrings:AtxPostgres`. Puedes usar formato URL `postgresql://...` o formato Npgsql `Host=...;Port=...`.

```powershell
$env:SUPABASE_DB_CONNECTION_STRING="Host=...;Port=5432;Database=postgres;Username=postgres.<project-ref>;Password=...;SSL Mode=Require;Trust Server Certificate=true"
dotnet run --project apps/api/src/ATX.Api/ATX.Api.csproj
```

En Supabase, usa la cadena de `Connect` del dashboard. Para un backend persistente en Render o un contenedor de larga vida, la documentacion actual de Supabase recomienda direct connection si el entorno soporta IPv6, o Supavisor session pooler si necesitas IPv4. Transaction pooler es para entornos serverless y no soporta prepared statements.

`NEXT_PUBLIC_SUPABASE_URL`, `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY` y `NEXT_PUBLIC_SUPABASE_ANON_KEY` son variables publicas del frontend para Auth. No sustituyen a `SUPABASE_DB_CONNECTION_STRING` ni dan persistencia de negocio a la API. No expongas `service_role` ni secretos privados en variables `NEXT_PUBLIC_*`.
