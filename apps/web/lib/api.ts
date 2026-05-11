const apiBaseUrl = process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://127.0.0.1:5160/api";
const demoUserId = process.env.NEXT_PUBLIC_ATX_DEMO_USER_ID ?? "11111111-1111-1111-1111-111111111111";

export type MemberRole = "Creator" | "Administrator" | "Member";
export type CheckInStatus = "Pending" | "Approved" | "Rejected" | "Expired";

export type ProfileDto = {
  id: string;
  username: string;
  fullName: string | null;
  avatarUrl: string | null;
  city: string | null;
  totalPoints: number;
};

export type GroupDto = {
  id: string;
  name: string;
  description: string | null;
  imageUrl: string | null;
  creatorId: string;
  role: MemberRole;
  totalPoints: number;
  memberCount: number;
  activeEventCount: number;
  createdAt: string;
};

export type GroupMemberDto = {
  userId: string;
  username: string;
  avatarUrl: string | null;
  role: MemberRole;
  totalPoints: number;
};

export type EventDto = {
  id: string;
  groupId: string;
  groupName: string;
  name: string;
  description: string | null;
  imageUrl: string | null;
  pointsReward: number;
  isActive: boolean;
  createdAt: string;
};

export type GroupDetailDto = {
  group: GroupDto;
  members: GroupMemberDto[];
  activeEvents: EventDto[];
};

export type GroupInviteDto = {
  id: string;
  groupId: string;
  code: string;
  joinUrl: string;
  createdAt: string;
  expiresAt: string | null;
};

export type CheckInDto = {
  id: string;
  userId: string;
  username: string;
  eventId: string;
  eventName: string;
  groupId: string;
  groupName: string;
  imageUrl: string;
  status: CheckInStatus;
  createdAt: string;
  positiveVotes: number;
  negativeVotes: number;
};

export type AvailableCheckInEventDto = {
  eventId: string;
  groupId: string;
  groupName: string;
  eventName: string;
  description: string | null;
  imageUrl: string | null;
  pointsReward: number;
};

type JsonBody = Record<string, unknown>;

export async function atxApi<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${apiBaseUrl}${path}`, {
    cache: "no-store",
    ...init,
    headers: {
      "Content-Type": "application/json",
      "X-User-Id": demoUserId,
      ...(init?.headers ?? {})
    }
  });

  if (!response.ok) {
    let detail = "";
    try {
      const body = (await response.json()) as { message?: string; code?: string };
      detail = body.message ?? body.code ?? "";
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

export function createInvite(groupId: string) {
  return atxApi<GroupInviteDto>(`/groups/${groupId}/invites`, { method: "POST" });
}

export function joinInvite(code: string) {
  return atxApi<GroupDto>(`/invites/${code}/join`, { method: "POST" });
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

export function getFeedCheckIns() {
  return atxApi<CheckInDto[]>("/feed/checkins");
}

export function castValidation(checkInId: string, isPositive: boolean) {
  return atxApi<CheckInDto>(`/checkins/${checkInId}/validations`, jsonInit("POST", { isPositive }));
}

export function roleLabel(role: MemberRole) {
  if (role === "Creator") {
    return "Creador";
  }

  if (role === "Administrator") {
    return "Administrador";
  }

  return "Miembro";
}

export function isAdminRole(role: MemberRole) {
  return role === "Creator" || role === "Administrator";
}

const dateFormatter = new Intl.DateTimeFormat("es-ES", {
  day: "2-digit",
  month: "short",
  timeZone: "UTC"
});

const dateTimeFormatter = new Intl.DateTimeFormat("es-ES", {
  day: "2-digit",
  month: "short",
  hour: "2-digit",
  minute: "2-digit",
  timeZone: "UTC"
});

export function formatShortDate(value: string | null | undefined) {
  if (!value) {
    return null;
  }

  return dateFormatter.format(new Date(value));
}

export function formatShortDateTime(value: string) {
  return dateTimeFormatter.format(new Date(value));
}

export function fallbackImage(seed: string) {
  return `https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=1200&q=80&seed=${encodeURIComponent(seed)}`;
}
