# Backend Architecture

ATX sigue una Clean Architecture pragmatica:

- Domain no depende de nada y contiene reglas como resolucion de check-ins.
- Application define contratos, DTOs y puertos.
- Services implementa casos de uso orientados al producto.
- Infrastructure adapta almacenamiento, reloj y contexto de usuario.
- Api expone controllers finos y transforma errores de dominio en HTTP.

La demo local usa repositorios en memoria cuando no hay credenciales configuradas. Al definir `SUPABASE_DB_CONNECTION_STRING`, `DATABASE_URL` o `ConnectionStrings:AtxPostgres`, Infrastructure registra repositorios Npgsql contra Supabase Postgres para `profiles`, `groups`, `group_members`, `group_invites`, `events`, `check_ins` y `validations`.

read_when: Cambia persistencia, despliegue backend, variables de entorno o integracion Supabase.
