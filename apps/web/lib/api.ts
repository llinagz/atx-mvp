import "server-only";
import { getAccessToken } from "@/lib/supabase/server";
import type {
  AvailableCheckInEventDto,
  CheckInDto,
  EventDto,
  GroupDetailDto,
  GroupDto,
  GroupInviteDto,
  GroupInvitePreviewDto,
  GroupMemberDto,
  ProfileDto
} from "./api-shared";

export * from "./api-shared";

const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://127.0.0.1:5160/api";
const demoUserId = process.env.NEXT_PUBLIC_ATX_DEMO_USER_ID;

type JsonBody = Record<string, unknown>;

export async function atxApi<T>(path: string, init?: RequestInit): Promise<T> {
  const accessToken = await getAccessToken();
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
    const contentType = response.headers.get("content-type") ?? "";
    let detail = "";
    if (contentType.includes("application/json")) {
      try {
        const body = (await response.json()) as { detail?: string; message?: string; code?: string; title?: string };
        detail = body.detail ?? body.message ?? body.code ?? body.title ?? "";
      } catch {
        detail = "";
      }
    } else {
      try {
        detail = await response.text();
      } catch {
        detail = "";
      }
    }

    throw new Error(`ATX API error ${response.status}${detail ? `: ${detail}` : ""}`);
  }

  if (response.status === 204 || response.status === 205) {
    return undefined as T;
  }

  const contentLength = response.headers.get("content-length");
  if (contentLength === "0") {
    return undefined as T;
  }

  const contentType = response.headers.get("content-type") ?? "";
  if (!contentType.includes("application/json")) {
    const text = await response.text();
    if (!text.trim()) {
      return undefined as T;
    }
  }

  return hydrateMediaUrls(await response.json() as T);
}

async function hydrateMediaUrls<T>(value: T): Promise<T> {
  const cache = new Map<string, string>();
  async function visit(current: unknown): Promise<unknown> {
    if (Array.isArray(current)) return Promise.all(current.map(visit));
    if (!current || typeof current !== "object") return current;
    const record = current as Record<string, unknown>;
    await Promise.all(Object.entries(record).map(async ([key, child]) => {
      if ((key === "avatarUrl" || key === "imageUrl" || key === "groupImageUrl") && typeof child === "string" && child.startsWith("storage://")) {
        let signedUrl = cache.get(child);
        if (!signedUrl) {
          signedUrl = await signMedia(child);
          cache.set(child, signedUrl);
        }
        record[key] = signedUrl;
        return;
      }
      record[key] = await visit(child);
    }));
    return record;
  }
  return await visit(value) as T;
}

async function signMedia(reference: string) {
  const accessToken = await getAccessToken();
  const response = await fetch(`${apiBaseUrl}/media/sign`, {
    method: "POST",
    cache: "no-store",
    headers: { "Content-Type": "application/json", ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}) },
    body: JSON.stringify({ reference })
  });
  if (!response.ok) throw new Error("No se pudo cargar la imagen privada.");
  return (await response.json() as { signedUrl: string }).signedUrl;
}

function jsonInit(method: string, body: JsonBody): RequestInit {
  return {
    method,
    body: JSON.stringify(body)
  };
}

export function getMe() {
  return atxApi<ProfileDto>("/me");
}

export function upsertProfile(body: JsonBody) {
  return atxApi<ProfileDto>("/me/profile", jsonInit("POST", body));
}

export function getMyGroups() {
  return atxApi<GroupDto[]>("/groups");
}

export function getCreatedGroups() {
  return atxApi<GroupDto[]>("/groups/created");
}

export function getGroup(groupId: string) {
  return atxApi<GroupDetailDto>(`/groups/${groupId}`);
}

export function createGroup(body: JsonBody) {
  return atxApi<GroupDto>("/groups", jsonInit("POST", body));
}

export function updateGroup(groupId: string, body: JsonBody) {
  return atxApi<GroupDto>(`/groups/${groupId}`, jsonInit("PATCH", body));
}

export function updateGroupMemberPoints(groupId: string, userId: string, body: JsonBody) {
  return atxApi<GroupMemberDto>(`/groups/${groupId}/members/${userId}/points`, jsonInit("PATCH", body));
}

export function updateGroupMemberRole(groupId: string, userId: string, body: JsonBody) {
  return atxApi<GroupMemberDto>(`/groups/${groupId}/members/${userId}/role`, jsonInit("PATCH", body));
}

export function deleteGroup(groupId: string) {
  return atxApi<void>(`/groups/${groupId}`, { method: "DELETE" });
}

export function leaveGroup(groupId: string, body: JsonBody) {
  return atxApi<void>(`/groups/${groupId}/leave`, jsonInit("POST", body));
}

export function createInvite(groupId: string) {
  return atxApi<GroupInviteDto>(`/groups/${groupId}/invites`, { method: "POST" });
}

export function getInvitePreview(token: string) {
  return atxApi<GroupInvitePreviewDto>(`/invites/${encodeURIComponent(token)}`);
}

export function joinInvite(token: string) {
  return atxApi<GroupDto>(`/invites/${encodeURIComponent(token)}/join`, { method: "POST" });
}

export function getGroupEvents(groupId: string) {
  return atxApi<EventDto[]>(`/groups/${groupId}/events`);
}

export function getEvent(eventId: string) {
  return atxApi<EventDto>(`/events/${eventId}`);
}

export function createEvent(groupId: string, body: JsonBody) {
  return atxApi<EventDto>(`/groups/${groupId}/events`, jsonInit("POST", body));
}

export function updateEvent(eventId: string, body: JsonBody) {
  return atxApi<EventDto>(`/events/${eventId}`, jsonInit("PATCH", body));
}

export function deleteEvent(eventId: string) {
  return atxApi<void>(`/events/${eventId}`, { method: "DELETE" });
}

export function getAvailableCheckIns() {
  return atxApi<AvailableCheckInEventDto[]>("/checkins/available");
}

export function createCheckIn(eventId: string, body: JsonBody) {
  return atxApi<CheckInDto>(`/events/${eventId}/checkins`, jsonInit("POST", body));
}

export function deleteCheckIn(checkInId: string) {
  return atxApi<void>(`/checkins/${checkInId}`, { method: "DELETE" });
}

export function getFeedCheckIns() {
  return atxApi<CheckInDto[]>("/feed/checkins");
}

export function castValidation(checkInId: string, isPositive: boolean) {
  return atxApi<CheckInDto>(`/checkins/${checkInId}/validations`, jsonInit("POST", { isPositive }));
}

export function withdrawValidation(checkInId: string) {
  return atxApi<CheckInDto>(`/checkins/${checkInId}/validations/me`, { method: "DELETE" });
}
