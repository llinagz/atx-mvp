-- Replace reusable invite codes with hashed, single-use invitation tokens.
alter table public.group_invites
  add column if not exists token_hash text,
  add column if not exists consumed_at timestamptz,
  add column if not exists consumed_by uuid references public.profiles(id) on delete set null;

-- Existing short codes cannot be recovered as secure tokens, so invalidate them.
do $$
begin
  if exists (
    select 1
    from information_schema.columns
    where table_schema = 'public'
      and table_name = 'group_invites'
      and column_name = 'code'
  ) then
    execute $migration$
      update public.group_invites
      set is_revoked = true,
          token_hash = encode(sha256(code::bytea), 'hex')
      where token_hash is null
    $migration$;
  end if;
end
$$;

alter table public.group_invites
  alter column token_hash set not null;

create unique index if not exists idx_group_invites_token_hash
  on public.group_invites(token_hash);

drop index if exists public.idx_group_invites_code;

alter table public.group_invites
  drop column if exists code;
