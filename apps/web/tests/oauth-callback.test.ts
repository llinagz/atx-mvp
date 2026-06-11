import test from "node:test";
import assert from "node:assert/strict";
import { sanitizeNextPath } from "../lib/auth-redirect.ts";
import { resolveOAuthCallbackResult } from "../lib/oauth-callback.ts";

test("redirects to /home when code exchange succeeds", () => {
  const result = resolveOAuthCallbackResult({
    code: "oauth-code",
    next: "/home",
    hasSupabaseClient: true,
    exchangeError: false
  });

  assert.equal(result.redirectPath, "/home");
  assert.equal(result.logExchangeError, false);
});

test("redirects to /login with message when code exchange fails", () => {
  const result = resolveOAuthCallbackResult({
    code: "oauth-code",
    next: "/home",
    hasSupabaseClient: true,
    exchangeError: true
  });

  assert.match(result.redirectPath, /^\/login\?message=/);
  assert.equal(result.logExchangeError, true);
});

test("falls back to /home when next is invalid", () => {
  const result = resolveOAuthCallbackResult({
    code: "oauth-code",
    next: "https://evil.example",
    hasSupabaseClient: true,
    exchangeError: false
  });

  assert.equal(result.redirectPath, "/home");
});

test("preserves a group invitation after OAuth", () => {
  const result = resolveOAuthCallbackResult({
    code: "oauth-code",
    next: "/join/secure_token",
    hasSupabaseClient: true,
    exchangeError: false
  });

  assert.equal(result.redirectPath, "/join/secure_token");
});

test("rejects backslashes in post-authentication return paths", () => {
  assert.equal(sanitizeNextPath("/\\external.example"), "/home");
  assert.equal(sanitizeNextPath("/groups/valid"), "/groups/valid");
});
