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
  joinUrl: string;
  createdAt: string;
  expiresAt: string;
};

export type GroupInvitePreviewDto = {
  groupId: string;
  groupName: string;
  groupImageUrl: string | null;
  invitedBy: string;
  expiresAt: string;
  status: "Active" | "Expired" | "Consumed" | "Revoked";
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
  currentUserVote: boolean | null;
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
