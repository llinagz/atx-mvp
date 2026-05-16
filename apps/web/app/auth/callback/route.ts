import { getRequestOrigin, sanitizeNextPath } from "@/lib/auth-redirect";
import { resolveOAuthCallbackResult } from "@/lib/oauth-callback";
import { createClient } from "@/lib/supabase/server";
import { NextResponse, type NextRequest } from "next/server";

export async function GET(request: NextRequest) {
  const requestUrl = new URL(request.url);
  const code = requestUrl.searchParams.get("code");
  const next = sanitizeNextPath(requestUrl.searchParams.get("next"));
  const supabase = await createClient();
  const origin = getRequestOrigin(request);

  let exchangeError = false;
  let caughtError: unknown;

  if (code && supabase) {
    const { error } = await supabase.auth.exchangeCodeForSession(code);
    exchangeError = Boolean(error);
    caughtError = error;
  }

  const result = resolveOAuthCallbackResult({
    code,
    next,
    hasSupabaseClient: Boolean(supabase),
    exchangeError
  });

  if (result.logExchangeError) {
    console.error("[auth/callback] Error exchanging OAuth code", caughtError);
  }

  return NextResponse.redirect(new URL(result.redirectPath, origin));
}
