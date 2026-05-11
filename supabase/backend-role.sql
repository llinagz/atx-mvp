-- Backend database role bootstrap.
-- Replace the placeholder before running. Never commit a real password.

do $$
begin
  if not exists (select 1 from pg_roles where rolname = 'atx_backend') then
    create role atx_backend login password '<REPLACE_WITH_STRONG_PASSWORD>' nosuperuser nocreatedb nocreaterole noinherit;
  else
    alter role atx_backend with login password '<REPLACE_WITH_STRONG_PASSWORD>' nosuperuser nocreatedb nocreaterole noinherit;
  end if;
end $$;

grant usage on schema public to atx_backend;
grant select, insert, update, delete on
  public.profiles,
  public.groups,
  public.group_members,
  public.group_invites,
  public.events,
  public.check_ins,
  public.validations
to atx_backend;

-- The backend is a trusted server and performs authorization in application code.
-- Keep this role scoped to ATX tables only; do not grant schema ownership.
alter role atx_backend bypassrls;
