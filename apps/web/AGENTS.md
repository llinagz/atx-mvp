# Web Guide

Applies to `apps/web`.

- Next.js App Router, React, strict TypeScript, Tailwind, and `@supabase/ssr`.
- Server actions and route handlers own privileged or session-aware work.
- Supabase is used from the web for Auth only. Send its access token to the ATX
  API through the existing API client for business data.
- Keep redirects same-origin. Reuse `sanitizeNextPath` and the configured app
  origin helpers; never trust raw host, forwarded-host, or return-path input.
- Validate upload type and size before buffering. Do not persist new base64 data
  URLs for production media flows; use private object storage.
- Preserve mobile-first layouts, accessible controls, loading/error states, and
  existing Spanish product language.
- Add focused tests under `tests`; run `npm.cmd run test`, `npm.cmd run lint`,
  and `npm.cmd run build`.
