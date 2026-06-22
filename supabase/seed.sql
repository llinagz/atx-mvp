-- Demo data for local/staging ATX environments.
-- Do not use @atx.local accounts as real users.

insert into auth.users (instance_id, id, aud, role, email, encrypted_password, email_confirmed_at, raw_app_meta_data, raw_user_meta_data, is_super_admin, created_at, updated_at)
values
  ('00000000-0000-0000-0000-000000000000', '11111111-1111-1111-1111-111111111111', 'authenticated', 'authenticated', 'marcos.demo@atx.local', null, now(), '{"provider":"email","providers":["email"]}'::jsonb, '{"name":"Marcos Almeria"}'::jsonb, false, now(), now()),
  ('00000000-0000-0000-0000-000000000000', '22222222-2222-2222-2222-222222222222', 'authenticated', 'authenticated', 'adrian.demo@atx.local', null, now(), '{"provider":"email","providers":["email"]}'::jsonb, '{"name":"Adrian G."}'::jsonb, false, now(), now()),
  ('00000000-0000-0000-0000-000000000000', '33333333-3333-3333-3333-333333333333', 'authenticated', 'authenticated', 'marta.demo@atx.local', null, now(), '{"provider":"email","providers":["email"]}'::jsonb, '{"name":"Marta R."}'::jsonb, false, now(), now()),
  ('00000000-0000-0000-0000-000000000000', '44444444-4444-4444-4444-444444444444', 'authenticated', 'authenticated', 'carlos.demo@atx.local', null, now(), '{"provider":"email","providers":["email"]}'::jsonb, '{"name":"Carlos P."}'::jsonb, false, now(), now())
on conflict (id) do update set email = excluded.email, updated_at = now();

insert into public.profiles (id, username, full_name, avatar_url, city, updated_at)
values
  ('11111111-1111-1111-1111-111111111111', 'marcos_atx', 'Marcos Almeria', null, 'Madrid, ES', now()),
  ('22222222-2222-2222-2222-222222222222', 'adrian_g', 'Adrian G.', null, 'Madrid, ES', now()),
  ('33333333-3333-3333-3333-333333333333', 'marta_r', 'Marta R.', null, 'Vigo, ES', now()),
  ('44444444-4444-4444-4444-444444444444', 'carlos_p', 'Carlos P.', null, 'A Coruna, ES', now())
on conflict (id) do update set username = excluded.username, full_name = excluded.full_name, avatar_url = excluded.avatar_url, city = excluded.city, updated_at = now();

insert into public.groups (id, name, description, image_url, creator_id, created_at)
values
  ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'Night Owls Madrid', 'Exploradores de la noche urbana, eventos exclusivos y musica electronica.', 'https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=1200&q=80', '11111111-1111-1111-1111-111111111111', now() - interval '45 days'),
  ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'Senderistas', 'Rutas, pueblos y naturaleza viva para sumar puntos fuera de casa.', 'https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?auto=format&fit=crop&w=1200&q=80', '11111111-1111-1111-1111-111111111111', now() - interval '30 days'),
  ('cccccccc-cccc-cccc-cccc-cccccccccccc', 'Urban Explorers ATX', 'Parkour, fotografia nocturna y azoteas con pulso de ciudad.', 'https://images.unsplash.com/photo-1494526585095-c41746248156?auto=format&fit=crop&w=1200&q=80', '22222222-2222-2222-2222-222222222222', now() - interval '20 days')
on conflict (id) do update set name = excluded.name, description = excluded.description, image_url = excluded.image_url, creator_id = excluded.creator_id;

insert into public.group_members (group_id, user_id, role, total_points, joined_at)
values
  ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '11111111-1111-1111-1111-111111111111', 'Creator', 4200, now() - interval '45 days'),
  ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '22222222-2222-2222-2222-222222222222', 'Member', 1200, now() - interval '44 days'),
  ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '33333333-3333-3333-3333-333333333333', 'Member', 980, now() - interval '40 days'),
  ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '11111111-1111-1111-1111-111111111111', 'Creator', 8250, now() - interval '30 days'),
  ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '44444444-4444-4444-4444-444444444444', 'Member', 610, now() - interval '29 days'),
  ('cccccccc-cccc-cccc-cccc-cccccccccccc', '11111111-1111-1111-1111-111111111111', 'Member', 420, now() - interval '18 days'),
  ('cccccccc-cccc-cccc-cccc-cccccccccccc', '22222222-2222-2222-2222-222222222222', 'Creator', 1400, now() - interval '20 days'),
  ('cccccccc-cccc-cccc-cccc-cccccccccccc', '33333333-3333-3333-3333-333333333333', 'Member', 850, now() - interval '15 days')
on conflict (group_id, user_id) do update set role = excluded.role, total_points = excluded.total_points, joined_at = excluded.joined_at;

insert into public.events (
  id, group_id, created_by, name, description, image_url, points_reward, is_active,
  start_date, end_date, check_in_close_day_offset, check_in_close_time, created_at
)
values
  (
    'dddddddd-dddd-dddd-dddd-dddddddddddd',
    'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
    '11111111-1111-1111-1111-111111111111',
    'Salir por Vigo de noche',
    'Noche de musica y locales por el centro.',
    'https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?auto=format&fit=crop&w=1200&q=80',
    8,
    true,
    (now() at time zone 'Europe/Madrid')::date,
    (now() at time zone 'Europe/Madrid')::date,
    1,
    time '06:00',
    now() - interval '5 days'
  ),
  (
    'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee',
    'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb',
    '11111111-1111-1111-1111-111111111111',
    'Ribeira Sacra: Ruta Sil',
    'Miradores, senderismo y vistas panoramicas.',
    'https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1200&q=80',
    12,
    true,
    (now() at time zone 'Europe/Madrid')::date,
    (now() at time zone 'Europe/Madrid')::date,
    0,
    time '23:59:59',
    now() - interval '3 days'
  ),
  (
    'ffffffff-ffff-ffff-ffff-ffffffffffff',
    'cccccccc-cccc-cccc-cccc-cccccccccccc',
    '22222222-2222-2222-2222-222222222222',
    'Festival de Ortigueira',
    'Musica, costa y energia durante varios dias.',
    'https://images.unsplash.com/photo-1519501025264-65ba15a82390?auto=format&fit=crop&w=1200&q=80',
    10,
    true,
    (now() at time zone 'Europe/Madrid')::date,
    ((now() at time zone 'Europe/Madrid')::date + 2),
    0,
    time '23:59:59',
    now() - interval '2 days'
  )
on conflict (id) do update set
  group_id = excluded.group_id,
  created_by = excluded.created_by,
  name = excluded.name,
  description = excluded.description,
  image_url = excluded.image_url,
  points_reward = excluded.points_reward,
  is_active = excluded.is_active,
  start_date = excluded.start_date,
  end_date = excluded.end_date,
  check_in_close_day_offset = excluded.check_in_close_day_offset,
  check_in_close_time = excluded.check_in_close_time;

insert into public.check_ins (id, user_id, event_id, group_id, image_url, status, created_at, resolved_at, points_awarded)
values
  ('12121212-1212-1212-1212-121212121212', '22222222-2222-2222-2222-222222222222', 'dddddddd-dddd-dddd-dddd-dddddddddddd', 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', 'https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1000&q=80', 'Pending', now() - interval '1 hour', null, false),
  ('34343434-3434-3434-3434-343434343434', '33333333-3333-3333-3333-333333333333', 'ffffffff-ffff-ffff-ffff-ffffffffffff', 'cccccccc-cccc-cccc-cccc-cccccccccccc', 'https://images.unsplash.com/photo-1480714378408-67cf0d13bc1f?auto=format&fit=crop&w=1000&q=80', 'Pending', now() - interval '3 hours', null, false),
  ('56565656-5656-5656-5656-565656565656', '44444444-4444-4444-4444-444444444444', 'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', 'https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1000&q=80', 'Approved', now() - interval '8 hours', now() - interval '6 hours', true)
on conflict (id) do update set user_id = excluded.user_id, event_id = excluded.event_id, group_id = excluded.group_id, image_url = excluded.image_url, status = excluded.status, created_at = excluded.created_at, resolved_at = excluded.resolved_at, points_awarded = excluded.points_awarded;
