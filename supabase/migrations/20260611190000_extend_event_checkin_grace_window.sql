alter table public.events
  drop constraint if exists events_close_day_offset_valid;

alter table public.events
  add constraint events_close_day_offset_valid check (check_in_close_day_offset between 0 and 3);
