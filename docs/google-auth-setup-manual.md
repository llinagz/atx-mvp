# Manual Google Auth (ATX MVP)

Fecha de referencia: 17/05/2026

Este manual deja documentado como configurar y verificar el login con Google en este repo (`atx-mvp`) usando Supabase Auth + Next.js.

## 1. Variables de entorno necesarias

### Web (`apps/web/.env.local`)

```env
NEXT_PUBLIC_API_BASE_URL=http://127.0.0.1:5160/api
NEXT_PUBLIC_SUPABASE_URL=https://<project-ref>.supabase.co
NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY=<sb_publishable_key>
NEXT_PUBLIC_APP_URL=http://127.0.0.1:3000
```

Notas:
- Si no tienes publishable key, puedes usar `NEXT_PUBLIC_SUPABASE_ANON_KEY` (legacy).
- Si faltan `NEXT_PUBLIC_SUPABASE_URL` o key publica, la app redirige a `/login` con mensaje de configuracion.

### API (entorno local o hosting)

```env
SUPABASE_URL=https://<project-ref>.supabase.co
SUPABASE_DB_CONNECTION_STRING=<postgres_connection_string>
```

`SUPABASE_URL` se usa para validar JWT de Supabase en backend.

## 2. Activar Google en Supabase

En Supabase Dashboard:
1. `Authentication` -> `Providers` -> `Google`.
2. Activar `Enable sign in with Google`.
3. Rellenar `Client ID` y `Client Secret` (se obtienen de Google Cloud Console).
4. Guardar.

Si no esta activado, aparece este error al iniciar OAuth:

```json
{"code":400,"error_code":"validation_failed","msg":"Unsupported provider: provider is not enabled"}
```

## 3. Crear credenciales OAuth en Google Cloud

1. Abrir [Google Cloud Console](https://console.cloud.google.com/).
2. Seleccionar/crear proyecto.
3. Ir a `APIs y servicios` -> `Pantalla de consentimiento OAuth`.
4. Configurar app (tipo `External`) y anadir tu correo en `Test users` si esta en testing.
5. Ir a `APIs y servicios` -> `Credenciales`.
6. `+ Crear credenciales` -> `ID de cliente de OAuth`.
7. Tipo: `Web application`.
8. En `Authorized redirect URIs`, anadir exactamente:
   - `https://<project-ref>.supabase.co/auth/v1/callback`
9. Guardar y copiar:
   - `Client ID`
   - `Client secret`
10. Pegar esos valores en Supabase (paso 2).

## 4. Redirect URLs en Supabase (clave para local + preview)

En `Authentication` -> `URL Configuration`:

- `Site URL`: dominio principal del entorno (por ejemplo prod estable).
- `Redirect URLs`: incluir como minimo:
  - `http://127.0.0.1:3000/auth/callback`
  - `http://localhost:3000/auth/callback`
  - `https://*.vercel.app/auth/callback`

## 5. Arranque local recomendado

### API

```powershell
dotnet run --project apps/api/src/ATX.Api/ATX.Api.csproj
```

### Web

```powershell
cd apps/web
npm.cmd run dev
```

La web debe indicar `Environments: .env.local` en el arranque de Next.js.

## 6. Verificacion funcional

1. Abrir `http://127.0.0.1:3000/login`.
2. Clicar `Entrar con Google` (ya no requiere completar email/password gracias a `formNoValidate`).
3. Completar login Google.
4. Verificar redireccion final a `/home`.
5. Verificar navegacion a `/groups`, `/checkins`, `/profile`.

Checks automaticos utiles:

```powershell
cd apps/web
npm.cmd run test:auth
npm.cmd run lint
npm.cmd run smoke
```

## 7. Errores comunes y solucion

### A) `Configura NEXT_PUBLIC_SUPABASE_URL y la publishable key de Supabase`
- Causa: faltan variables publicas en `apps/web/.env.local` o no se reinicio `next dev`.
- Solucion: crear/completar `.env.local` y reiniciar web.

### B) `Unsupported provider: provider is not enabled`
- Causa: proveedor Google desactivado en Supabase.
- Solucion: activar Google provider y cargar Client ID/Secret.

### C) `127.0.0.1 refused to connect`
- Causa: web no levantada en puerto 3000.
- Solucion: `npm.cmd run dev` en `apps/web`.

## 8. Cambios implementados en esta rama

Rama: `codex/google-auth-robust`

- Flujo OAuth endurecido (origin/forwarded headers/fallback).
- Callback con manejo explicito de errores y sanitizacion de `next`.
- Tests de regresion OAuth callback.
- Botones Google en login/register con `formNoValidate`.
- Documentacion actualizada en `README.md` y `docs/mobile-preview-deployment.md`.
