alter table public.events
  add column if not exists start_date date,
  add column if not exists end_date date,
  add column if not exists check_in_close_day_offset smallint,
  add column if not exists check_in_close_time time;

update public.events
set start_date = coalesce(start_date, (now() at time zone 'Europe/Madrid')::date),
    end_date = coalesce(end_date, (now() at time zone 'Europe/Madrid')::date),
    check_in_close_day_offset = coalesce(check_in_close_day_offset, 0),
    check_in_close_time = coalesce(check_in_close_time, time '23:59:59');

alter table public.events
  alter column start_date set not null,
  alter column end_date set not null,
  alter column check_in_close_day_offset set not null,
  alter column check_in_close_time set not null,
  alter column start_date set default ((now() at time zone 'Europe/Madrid')::date),
  alter column end_date set default ((now() at time zone 'Europe/Madrid')::date),
  alter column check_in_close_day_offset set default 0,
  alter column check_in_close_time set default time '23:59:59';

alter table public.events
  drop constraint if exists events_date_range_valid,
  drop constraint if exists events_close_day_offset_valid;

alter table public.events
  add constraint events_date_range_valid check (end_date >= start_date),
  add constraint events_close_day_offset_valid check (check_in_close_day_offset in (0, 1));

drop index if exists public.idx_events_group_active;
create index if not exists idx_events_group_dates
  on public.events(group_id, start_date, end_date);
