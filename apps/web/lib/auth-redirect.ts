import type { NextRequest } from "next/server";

const defaultAppUrl = "http://127.0.0.1:3000";

function sanitizeOrigin(value: string | null | undefined) {
  if (!value) {
    return null;
  }

  try {
    const url = new URL(value);
    return `${url.protocol}//${url.host}`;
  } catch {
    return null;
  }
}

function fallbackAppUrl() {
  return sanitizeOrigin(process.env.NEXT_PUBLIC_APP_URL) ?? defaultAppUrl;
}

export function resolveAppOriginFromHeaders(headers: Headers) {
  const directOrigin = sanitizeOrigin(headers.get("origin"));
  if (directOrigin) {
    return directOrigin;
  }

  const forwardedProto = headers.get("x-forwarded-proto");
  const forwardedHost = headers.get("x-forwarded-host");
  if (forwardedProto && forwardedHost) {
    return sanitizeOrigin(`${forwardedProto}://${forwardedHost}`) ?? fallbackAppUrl();
  }

  const host = headers.get("host");
  if (host) {
    return sanitizeOrigin(`https://${host}`) ?? fallbackAppUrl();
  }

  return fallbackAppUrl();
}

export function getOAuthRedirectTo(headers: Headers, nextPath = "/home") {
  const origin = resolveAppOriginFromHeaders(headers);
  const next = sanitizeNextPath(nextPath);
  return `${origin}/auth/callback?next=${encodeURIComponent(next)}`;
}

export function sanitizeNextPath(value: string | null | undefined) {
  if (!value || !value.startsWith("/")) {
    return "/home";
  }

  if (value.startsWith("//") || value.includes("\\")) {
    return "/home";
  }

  return value;
}

export function getRequestOrigin(request: NextRequest) {
  return sanitizeOrigin(request.nextUrl.origin) ?? fallbackAppUrl();
}
