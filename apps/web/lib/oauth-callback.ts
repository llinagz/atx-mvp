import { sanitizeNextPath } from "./auth-redirect";

const missingConfigMessage = "Configura NEXT_PUBLIC_SUPABASE_URL y la publishable key de Supabase.";
const missingCodeMessage = "No se recibio el codigo de autenticacion.";
const exchangeFailureMessage = "No se pudo completar el login con Google.";

export type OAuthCallbackInput = {
  code: string | null;
  next: string | null;
  hasSupabaseClient: boolean;
  exchangeError: boolean;
};

export type OAuthCallbackResult = {
  redirectPath: string;
  logExchangeError: boolean;
};

function loginRedirect(message: string): OAuthCallbackResult {
  return {
    redirectPath: `/login?message=${encodeURIComponent(message)}`,
    logExchangeError: false
  };
}

export function resolveOAuthCallbackResult(input: OAuthCallbackInput): OAuthCallbackResult {
  if (!input.hasSupabaseClient) {
    return loginRedirect(missingConfigMessage);
  }

  if (!input.code) {
    return loginRedirect(missingCodeMessage);
  }

  if (input.exchangeError) {
    return {
      redirectPath: `/login?message=${encodeURIComponent(exchangeFailureMessage)}`,
      logExchangeError: true
    };
  }

  return {
    redirectPath: sanitizeNextPath(input.next),
    logExchangeError: false
  };
}
