# Supabase Guide

Applies to `supabase`.

- Add forward-only timestamped migrations; do not rewrite applied migrations.
- The web uses Supabase Auth only. `anon` and `authenticated` must not receive
  privileges on ATX business tables.
- Enable RLS on every exposed `public` table and review grants separately.
- The private `atx_backend` role is the only business-data client. Keep it
  non-owner, narrowly granted, and `BYPASSRLS`; never expose its credentials.
- Prefer constraints, unique indexes, foreign keys, and transactions for
  integrity rules that must survive concurrent requests.
- Migrations must be idempotent where practical and safe for existing data.
- Never put real passwords, project identifiers, tokens, or connection strings
  in migrations, seeds, examples, or logs.
