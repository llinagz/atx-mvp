# Staging Test Users

read_when: Necesitas crear usuarios manuales de prueba en Supabase staging para login por email/password.

Fecha de referencia: 24/05/2026

## Objetivo

Usar cuentas limpias creadas manualmente en Supabase Auth para probar staging con correos y contrasenas controlados, sin depender de las cuentas demo sembradas en `supabase/seed.sql`.

## Importante

- Las cuentas seed como `marcos.demo@atx.local` o `marta.demo@atx.local` existen como dataset de prueba, pero el repo no versiona una contrasena util para ellas.
- Un usuario nuevo creado en Supabase Auth puede iniciar sesion en staging y obtener perfil base automatico al usar la app.
- Ese usuario no heredara grupos, puntos ni actividad demo ya sembrados para `marcos/adrian/marta/carlos`, porque esas relaciones cuelgan de UUIDs concretos, no del email.

## Procedimiento recomendado

1. Abrir el proyecto Supabase de staging.
2. Ir a `Authentication` -> `Users`.
3. Crear un usuario nuevo con el email y la contrasena ficticios que quieras usar.
4. Confirmar el email del usuario antes de probar login:
   - Si el panel ofrece marcar confirmacion al crear el usuario, usarlo.
   - Si no, confirmar el usuario desde el flujo que ofrezca Supabase en ese proyecto.
5. Entrar en la web de staging por `/login` con ese email y esa contrasena.

Patron sugerido para cuentas de prueba:

- `nombre+staging@example.com`
- `qa+atx-staging@example.com`

## Resultado esperado

- El login por email/password funciona sin OAuth.
- La sesion entra en la app con normalidad.
- La API puede crear el perfil base del usuario si no existe todavia.
- La cuenta entra limpia: sin membresias seed, sin ranking heredado y sin actividad demo previa.

## Validacion

Comprobar al menos esto despues del alta manual:

- El usuario aparece como confirmado en Supabase Auth.
- El login en staging no devuelve errores de credenciales o confirmacion.
- La navegacion autenticada llega a `/home`.
- El perfil existe aunque la cuenta sea nueva.
- No aparecen grupos ni puntos demo salvo que se hayan asignado manualmente.

## Si mas adelante quieres cuentas con datos demo

Ese es otro flujo distinto. Harian falta cambios manuales en datos para enlazar el usuario Auth con perfiles o membresias concretas del dataset seed, o sembrar un nuevo dataset para ese usuario.
