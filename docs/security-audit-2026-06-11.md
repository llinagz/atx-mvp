# Security Audit Summary - 2026-06-11

read_when: You change authentication, authorization, redirects, uploads, check-ins, database migrations, deployment, or CI.

## Scope

Repository-wide review of 144 versioned source and configuration files across
the Next.js web app, ASP.NET Core API, Supabase SQL, scripts, deployment, and CI.
The review combined threat modeling, full-file discovery, candidate validation,
attack-path calibration, and dependency checks.

Detailed evidence, database observations, and validation artifacts are stored
outside Git. This document intentionally excludes secrets and reproduction
payloads.

## Remediated

### High: business tables reachable through Supabase Data API

The schema created tables in `public` without versioned RLS/grant hardening.
Existing Supabase projects can grant table access to `anon` and `authenticated`,
allowing browser clients to bypass API business authorization when permissive
policies exist.

Migration `20260611103000_lock_down_business_data_api.sql` enables RLS, revokes
all business-table privileges from browser roles, removes legacy policies, and
hardens default privileges. The private backend role remains the sole
business-data client.

### Medium: post-authentication redirect canonicalization

The return-path validator rejected absolute and protocol-relative URLs but did
not reject backslash separators. It now rejects backslashes and has regression
coverage.

## Validated Backlog

These items survived as medium-severity security findings or lower-priority
integrity hardening:

- Check-ins can be submitted repeatedly for the same user and event.
- Concurrent validation resolution can award points more than once.
- Image uploads are buffered and persisted as data URLs with weak content
  validation, creating storage and response amplification.

Address concurrency and uniqueness with database transactions, row locks or
compare-and-set updates, affected-row checks, and constraints. Move image flows
to bounded private object storage.

Global expiry, creator-transfer concurrency, and unbounded profile fields were
recorded as lower-impact hardening items rather than reportable vulnerabilities.

## Deferred Deployment Checks

Host-derived OAuth callback origins and explicit cookie `Secure` behavior depend
on trusted proxy and production HTTPS configuration. Keep `NEXT_PUBLIC_APP_URL`
environment-specific, restrict callback URLs in Supabase, and verify HTTPS/HSTS
at deployment boundaries.

## Suppressed Candidate

A live `group_members` update policy looked cross-group at first inspection, but
its obsolete role literal cannot satisfy the table's allowed role constraint.
It was ineffective rather than privilege-escalating. The policy is removed by
the Data API lockdown migration to eliminate ambiguity and future drift.
