insert into storage.buckets (id, name, public, file_size_limit, allowed_mime_types)
values
  ('avatars', 'avatars', false, 5242880, array['image/jpeg', 'image/png', 'image/webp']),
  ('crew-images', 'crew-images', false, 5242880, array['image/jpeg', 'image/png', 'image/webp']),
  ('event-images', 'event-images', false, 5242880, array['image/jpeg', 'image/png', 'image/webp']),
  ('check-in-images', 'check-in-images', false, 5242880, array['image/jpeg', 'image/png', 'image/webp'])
on conflict (id) do update
set public = excluded.public,
    file_size_limit = excluded.file_size_limit,
    allowed_mime_types = excluded.allowed_mime_types;

drop policy if exists "atx media owner insert" on storage.objects;
drop policy if exists "atx media owner select" on storage.objects;
drop policy if exists "atx media owner update" on storage.objects;
drop policy if exists "atx media owner delete" on storage.objects;

create policy "atx media owner insert" on storage.objects for insert to authenticated
with check (bucket_id in ('avatars', 'crew-images', 'event-images', 'check-in-images') and (storage.foldername(name))[1] = (select auth.jwt() ->> 'sub'));
create policy "atx media owner select" on storage.objects for select to authenticated
using (bucket_id in ('avatars', 'crew-images', 'event-images', 'check-in-images') and (storage.foldername(name))[1] = (select auth.jwt() ->> 'sub'));
create policy "atx media owner update" on storage.objects for update to authenticated
using (bucket_id in ('avatars', 'crew-images', 'event-images', 'check-in-images') and (storage.foldername(name))[1] = (select auth.jwt() ->> 'sub'))
with check (bucket_id in ('avatars', 'crew-images', 'event-images', 'check-in-images') and (storage.foldername(name))[1] = (select auth.jwt() ->> 'sub'));
create policy "atx media owner delete" on storage.objects for delete to authenticated
using (bucket_id in ('avatars', 'crew-images', 'event-images', 'check-in-images') and (storage.foldername(name))[1] = (select auth.jwt() ->> 'sub'));
