-- ATX MVP schema for Supabase Postgres.
-- The backend owns business writes; Supabase Auth owns auth.users.

create extension if not exists "uuid-ossp";

create table if not exists public.profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  username text not null unique,
  full_name text,
  avatar_url text,
  city text,
  updated_at timestamptz not null default now()
);

create table if not exists public.groups (
  id uuid primary key default uuid_generate_v4(),
  name text not null,
  description text,
  image_url text,
  creator_id uuid not null references public.profiles(id) on delete restrict,
  created_at timestamptz not null default now()
);

create table if not exists public.group_members (
  group_id uuid not null references public.groups(id) on delete cascade,
  user_id uuid not null references public.profiles(id) on delete cascade,
  role text not null check (role in ('Creator', 'Administrator', 'Member')),
  total_points integer not null default 0 check (total_points >= 0),
  joined_at timestamptz not null default now(),
  primary key (group_id, user_id)
);

create table if not exists public.group_invites (
  id uuid primary key default uuid_generate_v4(),
  group_id uuid not null references public.groups(id) on delete cascade,
  token_hash text not null unique,
  created_by uuid not null references public.profiles(id) on delete restrict,
  created_at timestamptz not null default now(),
  expires_at timestamptz,
  is_revoked boolean not null default false,
  consumed_at timestamptz,
  consumed_by uuid references public.profiles(id) on delete set null
);

create table if not exists public.events (
  id uuid primary key default uuid_generate_v4(),
  group_id uuid not null references public.groups(id) on delete cascade,
  name text not null,
  description text,
  image_url text,
  points_reward integer not null check (points_reward > 0),
  is_active boolean not null default true,
  start_date date not null default ((now() at time zone 'Europe/Madrid')::date),
  end_date date not null default ((now() at time zone 'Europe/Madrid')::date),
  check_in_close_day_offset smallint not null default 0,
  check_in_close_time time not null default time '23:59:59',
  constraint events_close_day_offset_valid check (check_in_close_day_offset in (0, 1)),
  constraint events_date_range_valid check (end_date >= start_date),
  created_at timestamptz not null default now()
);

create table if not exists public.check_ins (
  id uuid primary key default uuid_generate_v4(),
  user_id uuid not null references public.profiles(id) on delete cascade,
  event_id uuid not null references public.events(id) on delete cascade,
  group_id uuid not null references public.groups(id) on delete cascade,
  image_url text not null,
  status text not null default 'Pending' check (status in ('Pending', 'Approved', 'Rejected', 'Expired')),
  created_at timestamptz not null default now(),
  resolved_at timestamptz,
  points_awarded boolean not null default false
);

create table if not exists public.validations (
  id uuid primary key default uuid_generate_v4(),
  check_in_id uuid not null references public.check_ins(id) on delete cascade,
  validator_id uuid not null references public.profiles(id) on delete cascade,
  is_positive boolean not null,
  created_at timestamptz not null default now(),
  unique (check_in_id, validator_id)
);

create index if not exists idx_group_members_user on public.group_members(user_id);
create index if not exists idx_group_members_ranking on public.group_members(group_id, total_points desc);
create index if not exists idx_events_group_dates on public.events(group_id, start_date, end_date);
create index if not exists idx_check_ins_group_status on public.check_ins(group_id, status, created_at desc);
create index if not exists idx_check_ins_event on public.check_ins(event_id);
create index if not exists idx_validations_check_in on public.validations(check_in_id);
create index if not exists idx_group_invites_token_hash on public.group_invites(token_hash);

create or replace function public.prevent_self_validation()
returns trigger
language plpgsql
as $$
begin
  if exists (
    select 1
    from public.check_ins ci
    where ci.id = new.check_in_id
      and ci.user_id = new.validator_id
  ) then
    raise exception 'Users cannot validate their own check-ins';
  end if;

  return new;
end;
$$;

drop trigger if exists trg_prevent_self_validation on public.validations;
create trigger trg_prevent_self_validation
before insert on public.validations
for each row execute function public.prevent_self_validation();

insert into storage.buckets (id, name, public)
values
  ('avatars', 'avatars', false),
  ('crew-images', 'crew-images', false),
  ('event-images', 'event-images', false),
  ('check-in-images', 'check-in-images', false)
on conflict (id) do update set public = excluded.public;
