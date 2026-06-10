# Backend Architecture

ATX sigue una Clean Architecture pragmatica:

- Domain no depende de nada y contiene reglas como resolucion de check-ins.
- Application define contratos, DTOs y puertos.
- Services implementa casos de uso orientados al producto.
- Infrastructure adapta almacenamiento, reloj y contexto de usuario.
- Api expone controllers finos y transforma errores de dominio en HTTP.

La API requiere Supabase Postgres para arrancar. Al definir `SUPABASE_DB_CONNECTION_STRING`, `DATABASE_URL` o `ConnectionStrings:AtxPostgres`, Infrastructure acepta formato URL `postgresql://...` o formato Npgsql `Host=...;Port=...`, y registra repositorios Npgsql contra Supabase Postgres para `profiles`, `groups`, `group_members`, `group_invites`, `events`, `check_ins` y `validations`. Si falta la cadena de conexion, el arranque falla con un error de configuracion para evitar pruebas accidentales contra datos en memoria.

La API tambien requiere Supabase Auth. `ATX.Api` valida JWT Bearer emitidos por Supabase con issuer `{SUPABASE_URL}/auth/v1`, audience `authenticated` por defecto y claves publicas JWKS desde `{SUPABASE_URL}/auth/v1/.well-known/jwks.json`. `ATX.Infrastructure` expone el usuario autenticado mediante `ICurrentUserContext`, leyendo `sub` como UUID y `email` desde claims. El header demo `X-User-Id` solo se acepta en `Development` cuando `ATX_ALLOW_DEMO_USER_HEADER=true`; en produccion no autentica.

Las invitaciones de grupo usan tokens aleatorios de 32 bytes codificados para URL. Solo se persiste SHA-256, junto con caducidad, revocacion y consumo. La vista previa se sirve mediante un servicio publico que no resuelve `ICurrentUserContext`; la aceptacion requiere JWT y bloquea la fila `group_invites` con `FOR UPDATE` para crear perfil, membresia y consumo dentro de una misma transaccion.

read_when: Cambia persistencia, despliegue backend, variables de entorno o integracion Supabase.
