# ATX Mobile Preview Deployment

read_when: You deploy or diagnose Vercel, Render, CORS, OAuth callbacks, or mobile preview.

Objetivo: probar el MVP desde movil con previews web por PR usando Supabase Postgres como persistencia compartida.

read_when: You need the shared mobile preview flow. For fake users with isolated data, read `docs/isolated-staging.md` instead.

## Topologia recomendada

- Frontend `apps/web` desplegado en Vercel.
- Backend `apps/api` desplegado en Render.
- Todas las previews web apuntan a una API staging compartida.

Este documento describe un staging compartido. No lo uses para usuarios falsos si quieres aislamiento completo de produccion; para eso usa `docs/isolated-staging.md`.

## Vercel

Configura un proyecto nuevo con estos valores:

- Repository: `llinagz/atx-mvp`
- Root Directory: `apps/web`
- Framework: `Next.js`
- Install Command: default
- Build Command: default

Variables de entorno minimas:

- `NEXT_PUBLIC_API_BASE_URL=https://atx-mvp.onrender.com/api`
- `NEXT_PUBLIC_SUPABASE_URL`
- `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY`
- `NEXT_PUBLIC_APP_URL=https://<branch-or-pr>.vercel.app`

Variable legacy compatible:

- `NEXT_PUBLIC_SUPABASE_ANON_KEY`

Resultado esperado:

- Cada PR genera una preview `https://<branch-or-pr>.vercel.app`
- La preview consume la API staging publica

## Render

Crear un Web Service con:

- Source repository: `llinagz/atx-mvp`
- Branch: `main` para staging compartida
- Runtime: `Docker`
- Dockerfile path: `apps/api/src/ATX.Api/Dockerfile`
- Alternative: usar el `render.yaml` de la raiz como Blueprint
- Health check path: `/`
- Plan:
  - `Starter` recomendado para una URL de pruebas mas estable
  - `Free` valido si priorizas coste cero y aceptas cold starts

Variables de entorno minimas:

- `ASPNETCORE_ENVIRONMENT=Production`
- `SUPABASE_URL=https://<project-ref>.supabase.co`
- `SUPABASE_DB_CONNECTION_STRING=<cadena Postgres privada de Supabase>`
- La configuracion versionada ya permite previews `https://*.vercel.app`

Variables de entorno recomendadas:

- `CORS_ALLOWED_ORIGINS=https://<tu-web-estable>.vercel.app`
- `CORS_ALLOW_VERCEL_PREVIEWS=true` si se quiere forzar desde Render

Notas:

- El backend no arranca sin `SUPABASE_DB_CONNECTION_STRING`, `DATABASE_URL` o `ConnectionStrings:AtxPostgres`.
- El backend no valida llamadas de negocio sin un JWT de Supabase en `Authorization: Bearer <token>`.
- Si se usa un dominio custom o una URL estable de Vercel, añadirla a `CORS_ALLOWED_ORIGINS`.
- `CORS_ALLOW_VERCEL_PREVIEWS=true` abre acceso a previews `https://*.vercel.app` cuando se gestiona por variable de entorno.

## Flujo diario

1. Crear rama de funcionalidad.
2. Implementar y pushear.
3. Abrir PR a `main`.
4. Vercel genera preview web.
5. Revisar la URL en escritorio y movil.
6. Merge a `main` cuando la preview este bien.

## Verificacion

- La preview redirige a `/login` si no hay sesion.
- Para cuentas manuales de staging creadas en Supabase Auth, sigue
  [staging-test-users.md](staging-test-users.md). Deben estar confirmadas antes
  del login.
- Tras iniciar sesion con Supabase, la preview carga `/home`, `/groups`, `/checkins` y `/profile`.
- La web puede leer y escribir contra la API staging.
- Las llamadas a la API incluyen `Authorization` y no dependen de `X-User-Id`.
- No hay errores CORS.
- No hay referencias a `127.0.0.1` en la preview remota.
- En Supabase Auth > Redirect URLs existen:
  - `http://127.0.0.1:3000/auth/callback`
  - `http://localhost:3000/auth/callback`
  - `https://*.vercel.app/auth/callback`
