# Backend Architecture

ATX sigue una Clean Architecture pragmatica:

- Domain no depende de nada y contiene reglas como resolucion de check-ins.
- Application define contratos, DTOs y puertos.
- Services implementa casos de uso orientados al producto.
- Infrastructure adapta almacenamiento, reloj y contexto de usuario.
- Api expone controllers finos y transforma errores de dominio en HTTP.

La demo local usa repositorios en memoria para ser ejecutable sin credenciales. La migracion Supabase deja listo el modelo persistente para conectar una implementacion Npgsql cuando esten fijadas las variables de entorno del proyecto real.
