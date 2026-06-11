-- Business data is served by the ATX API, not directly by Supabase Data API.
-- Keep Supabase Auth available to the web while denying anon/authenticated
-- access to application tables.

alter table public.profiles enable row level security;
alter table public.groups enable row level security;
alter table public.group_members enable row level security;
alter table public.group_invites enable row level security;
alter table public.events enable row level security;
alter table public.check_ins enable row level security;
alter table public.validations enable row level security;

revoke all privileges on table
  public.profiles,
  public.groups,
  public.group_members,
  public.group_invites,
  public.events,
  public.check_ins,
  public.validations
from anon, authenticated;

revoke execute on function public.prevent_self_validation() from public, anon, authenticated;

-- Remove legacy browser-facing policies. The private atx_backend role bypasses
-- RLS and remains limited by the explicit grants in supabase/backend-role.sql.
drop policy if exists "Usuarios solo pueden crear sus propios check-ins" on public.check_ins;
drop policy if exists "Solo administradores pueden modificar puntos" on public.group_members;
drop policy if exists "Usuarios pueden ver miembros de sus grupos" on public.group_members;

alter default privileges for role postgres in schema public
  revoke all privileges on tables from anon, authenticated;

alter default privileges for role postgres in schema public
  revoke execute on functions from public, anon, authenticated;
