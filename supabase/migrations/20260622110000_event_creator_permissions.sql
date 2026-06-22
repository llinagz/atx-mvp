alter table public.events
  add column if not exists created_by uuid references public.profiles(id) on delete restrict;

update public.events as events
set created_by = groups.creator_id
from public.groups as groups
where events.group_id = groups.id
  and events.created_by is null;

alter table public.events
  alter column created_by set not null;
