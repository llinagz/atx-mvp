"use client";

import { createClient } from "@/lib/supabase/client";
import type { CheckInDto } from "./api-shared";

const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://127.0.0.1:5160/api";
const demoUserId = process.env.NEXT_PUBLIC_ATX_DEMO_USER_ID;

type JsonBody = Record<string, unknown>;

async function atxApiClient<T>(path: string, init?: RequestInit): Promise<T> {
  const supabase = createClient();
  const { data } = supabase ? await supabase.auth.getSession() : { data: { session: null } };
  const accessToken = data.session?.access_token ?? null;
  const authHeaders: Record<string, string> = accessToken ? { Authorization: `Bearer ${accessToken}` } : {};
  const demoHeaders: Record<string, string> = !accessToken && process.env.NODE_ENV === "development" && demoUserId
    ? { "X-User-Id": demoUserId }
    : {};

  const response = await fetch(`${apiBaseUrl}${path}`, {
    cache: "no-store",
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...authHeaders,
      ...demoHeaders,
      ...(init?.headers ?? {})
    }
  });

  if (!response.ok) {
    let detail = "";
    try {
      const body = (await response.json()) as { detail?: string; message?: string; code?: string; title?: string };
      detail = body.detail ?? body.message ?? body.code ?? body.title ?? "";
    } catch {
      detail = await response.text();
    }

    throw new Error(`ATX API error ${response.status}${detail ? `: ${detail}` : ""}`);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

function jsonInit(method: string, body: JsonBody): RequestInit {
  return {
    method,
    body: JSON.stringify(body)
  };
}

export function castValidation(checkInId: string, isPositive: boolean) {
  return atxApiClient<CheckInDto>(`/checkins/${checkInId}/validations`, jsonInit("POST", { isPositive }));
}

export function withdrawValidation(checkInId: string) {
  return atxApiClient<CheckInDto>(`/checkins/${checkInId}/validations/me`, { method: "DELETE" });
}
