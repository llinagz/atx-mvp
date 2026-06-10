import type { GroupMemberDto, MemberRole } from "./api-shared";

export type MembershipSettingsViewModel = {
  admins: GroupMemberDto[];
  manageableMembers: GroupMemberDto[];
  isCreator: boolean;
  canManagePoints: boolean;
};

export const adminManagementDescription =
  "Designa administradores para delegar invitaciones, eventos y ajustes diarios del grupo sin perder la propiedad.";

export const creatorLeaveDescription =
  "Antes de salir, transfiere la propiedad a un administrador. Despues dejaras de ver ranking, eventos y check-ins del grupo.";

export const memberLeaveDescription =
  "Dejaras de ver ranking, eventos y check-ins de este grupo.";

export function membershipRoleLabel(role: MemberRole, userId: string, creatorId: string) {
  if (userId === creatorId) {
    return "Creador";
  }

  if (role === "Administrator") {
    return "Administrador";
  }

  return "Miembro";
}

export function buildMembershipSettingsViewModel(
  currentRole: MemberRole,
  members: GroupMemberDto[],
  creatorId: string
): MembershipSettingsViewModel {
  return {
    admins: members.filter((member) => member.role === "Administrator"),
    manageableMembers: members.filter((member) => member.userId !== creatorId),
    isCreator: currentRole === "Creator",
    canManagePoints: currentRole === "Creator" || currentRole === "Administrator"
  };
}
