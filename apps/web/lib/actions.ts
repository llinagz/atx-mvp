"use server";

import {
  createCheckIn,
  createEvent,
  createGroup,
  createInvite,
  deleteCheckIn,
  deleteGroup,
  deleteEvent,
  leaveGroup,
  joinInvite,
  updateGroupMemberPoints,
  updateGroupMemberRole,
  updateEvent,
  updateGroup,
  upsertProfile
} from "@/lib/api";
import { imageUrlFromFormData } from "@/lib/form-images";
import { normalizeTotalPointsInput } from "@/lib/member-points";
import { revalidatePath } from "next/cache";
import { headers } from "next/headers";
import { redirect } from "next/navigation";
import { resolveAppOriginFromHeaders } from "./auth-redirect";
import type { ActionState } from "./action-state";

function text(formData: FormData, key: string) {
  const value = formData.get(key);
  return typeof value === "string" ? value.trim() : "";
}

function optionalText(formData: FormData, key: string) {
  const value = text(formData, key);
  return value.length > 0 ? value : null;
}

function positiveInt(formData: FormData, key: string, fallback: number) {
  const parsed = Number.parseInt(text(formData, key), 10);
  return Number.isFinite(parsed) && parsed > 0 ? parsed : fallback;
}

function boundedInt(formData: FormData, key: string, fallback: number, min: number, max: number) {
  const parsed = Number.parseInt(text(formData, key), 10);
  return Number.isFinite(parsed) && parsed >= min && parsed <= max ? parsed : fallback;
}

function eventSchedule(formData: FormData) {
  const startDate = text(formData, "startDate");
  const endDate = text(formData, "durationType") === "range" ? text(formData, "endDate") : startDate;
  const closeDayOffset = boundedInt(formData, "checkInCloseDayOffset", 0, 0, 3);

  return {
    startDate,
    endDate,
    checkInCloseDayOffset: closeDayOffset,
    checkInCloseTime: closeDayOffset > 0 ? `${text(formData, "checkInCloseTime") || "06:00"}:00` : "23:59:59"
  };
}

function messageFromError(error: unknown) {
  if (error instanceof Error) {
    if (error.message.includes(":")) {
      const [, detail] = error.message.split(/:\s+/, 2);
      return detail || error.message;
    }

    return error.message;
  }

  return "No se pudo completar la accion.";
}

export async function createGroupAction(formData: FormData) {
  const group = await createGroup({
    name: text(formData, "name"),
    description: optionalText(formData, "description"),
    imageUrl: await imageUrlFromFormData(formData, "imageFile")
  });

  revalidatePath("/groups");
  redirect(`/groups/${group.id}`);
}

export async function updateGroupAction(groupId: string, formData: FormData) {
  await updateGroup(groupId, {
    name: text(formData, "name"),
    description: optionalText(formData, "description"),
    imageUrl: await imageUrlFromFormData(formData, "imageFile", "currentImageUrl")
  });

  revalidatePath("/groups");
  revalidatePath(`/groups/${groupId}`);
  redirect(`/groups/${groupId}`);
}

export type InviteActionState = {
  status: "idle" | "success" | "error";
  message?: string;
  joinUrl?: string;
};

export async function createInviteAction(
  groupId: string,
  previousState: InviteActionState
): Promise<InviteActionState> {
  void previousState;
  try {
    const invite = await createInvite(groupId);
    const requestHeaders = await headers();
    const origin = resolveAppOriginFromHeaders(requestHeaders);

    return {
      status: "success",
      joinUrl: new URL(invite.joinUrl, origin).toString()
    };
  } catch (error) {
    return {
      status: "error",
      message: messageFromError(error)
    };
  }
}

export async function deleteGroupAction(groupId: string) {
  await deleteGroup(groupId);

  revalidatePath("/groups");
  revalidatePath("/events");
  revalidatePath("/home");
  revalidatePath("/checkins");
  redirect("/home");
}

export type JoinInviteState = {
  status: "idle" | "success" | "error";
  message?: string;
  groupId?: string;
};

export async function joinInviteAction(token: string, previousState: JoinInviteState): Promise<JoinInviteState> {
  void previousState;
  try {
    const group = await joinInvite(token);

    return {
      status: "success",
      groupId: group.id
    };
  } catch (error) {
    return {
      status: "error",
      message: messageFromError(error)
    };
  }
}

export async function createEventAction(formData: FormData) {
  const groupId = text(formData, "groupId");
  const schedule = eventSchedule(formData);
  const event = await createEvent(groupId, {
    name: text(formData, "name"),
    description: optionalText(formData, "description"),
    imageUrl: await imageUrlFromFormData(formData, "imageFile"),
    pointsReward: positiveInt(formData, "pointsReward", 8),
    ...schedule
  });

  revalidatePath("/events");
  revalidatePath(`/groups/${event.groupId}`);
  redirect(`/groups/${event.groupId}/settings`);
}

export async function updateEventAction(eventId: string, formData: FormData) {
  const schedule = eventSchedule(formData);
  const event = await updateEvent(eventId, {
    name: text(formData, "name"),
    description: optionalText(formData, "description"),
    imageUrl: await imageUrlFromFormData(formData, "imageFile", "currentImageUrl"),
    pointsReward: positiveInt(formData, "pointsReward", 8),
    isActive: formData.get("isActive") === "on",
    ...schedule
  });

  revalidatePath("/events");
  revalidatePath(`/groups/${event.groupId}`);
  redirect(`/groups/${event.groupId}/settings`);
}

export async function deleteEventAction(eventId: string, groupId: string) {
  await deleteEvent(eventId);

  revalidatePath("/events");
  revalidatePath(`/groups/${groupId}`);
  redirect(`/groups/${groupId}/settings`);
}

export async function createCheckInAction(eventId: string, formData: FormData) {
  await createCheckIn(eventId, {
    imageUrl: await imageUrlFromFormData(formData, "imageFile")
  });

  revalidatePath("/home");
  revalidatePath("/checkins");
  redirect("/home");
}

export async function deleteCheckInAction(checkInId: string) {
  await deleteCheckIn(checkInId);

  revalidatePath("/home");
  revalidatePath("/checkins");
}

export async function updateProfileAction(_: ActionState, formData: FormData): Promise<ActionState> {
  try {
    await upsertProfile({
      username: text(formData, "username"),
      city: optionalText(formData, "city"),
      fullName: optionalText(formData, "fullName"),
      avatarUrl: await imageUrlFromFormData(formData, "imageFile", "currentAvatarUrl")
    });

    revalidatePath("/profile");
    revalidatePath("/home");
    revalidatePath("/groups");
    revalidatePath("/events");
    revalidatePath("/checkins");

    return {
      status: "success",
      message: "Perfil actualizado."
    };
  } catch (error) {
    return {
      status: "error",
      message: messageFromError(error)
    };
  }
}

export async function updateGroupMemberRoleAction(groupId: string, userId: string, _: ActionState, formData: FormData): Promise<ActionState> {
  try {
    await updateGroupMemberRole(groupId, userId, {
      role: text(formData, "role")
    });

    revalidatePath("/groups");
    revalidatePath(`/groups/${groupId}`);
    revalidatePath(`/groups/${groupId}/settings`);

    return {
      status: "success",
      message: "Rol actualizado."
    };
  } catch (error) {
    return {
      status: "error",
      message: messageFromError(error)
    };
  }
}

export async function updateGroupMemberPointsAction(groupId: string, userId: string, _: ActionState, formData: FormData): Promise<ActionState> {
  try {
    await updateGroupMemberPoints(groupId, userId, {
      totalPoints: normalizeTotalPointsInput(text(formData, "totalPoints"), Number.parseInt(text(formData, "currentTotalPoints"), 10))
    });

    revalidatePath("/groups");
    revalidatePath(`/groups/${groupId}`);
    revalidatePath(`/groups/${groupId}/settings`);

    return {
      status: "success",
      message: "Puntos corregidos."
    };
  } catch (error) {
    return {
      status: "error",
      message: messageFromError(error)
    };
  }
}

export async function leaveGroupAction(groupId: string, _: ActionState, formData: FormData): Promise<ActionState> {
  try {
    await leaveGroup(groupId, {
      transferCreatorToUserId: optionalText(formData, "transferCreatorToUserId")
    });

    revalidatePath("/groups");
    revalidatePath("/events");
    revalidatePath("/home");
    revalidatePath("/checkins");
    revalidatePath(`/groups/${groupId}`);
  } catch (error) {
    return {
      status: "error",
      message: messageFromError(error)
    };
  }

  redirect("/groups");
}
