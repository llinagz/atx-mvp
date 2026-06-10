import test from "node:test";
import assert from "node:assert/strict";
import {
  adminManagementDescription,
  buildMembershipSettingsViewModel,
  creatorLeaveDescription,
  memberLeaveDescription,
  membershipRoleLabel
} from "../lib/group-membership.ts";
import type { GroupMemberDto } from "../lib/api-shared.ts";

const creatorId = "00000000-0000-0000-0000-000000000001";
const adminId = "00000000-0000-0000-0000-000000000002";
const memberId = "00000000-0000-0000-0000-000000000003";

const members: GroupMemberDto[] = [
  { userId: creatorId, username: "marcos", avatarUrl: null, role: "Creator", totalPoints: 1200 },
  { userId: adminId, username: "marta", avatarUrl: null, role: "Administrator", totalPoints: 950 },
  { userId: memberId, username: "adrian", avatarUrl: null, role: "Member", totalPoints: 880 }
];

test("creator view model exposes admin management outside the leave flow", () => {
  const viewModel = buildMembershipSettingsViewModel("Creator", members, creatorId);

  assert.equal(viewModel.isCreator, true);
  assert.equal(viewModel.canManagePoints, true);
  assert.deepEqual(
    viewModel.admins.map((member) => member.userId),
    [adminId]
  );
  assert.deepEqual(
    viewModel.manageableMembers.map((member) => member.userId),
    [adminId, memberId]
  );
});

test("member view model hides role management controls", () => {
  const viewModel = buildMembershipSettingsViewModel("Member", members, creatorId);

  assert.equal(viewModel.isCreator, false);
  assert.equal(viewModel.canManagePoints, false);
  assert.deepEqual(
    viewModel.manageableMembers.map((member) => member.userId),
    [adminId, memberId]
  );
});

test("role labels stay explicit for creator, admins and members", () => {
  assert.equal(membershipRoleLabel("Creator", creatorId, creatorId), "Creador");
  assert.equal(membershipRoleLabel("Administrator", adminId, creatorId), "Administrador");
  assert.equal(membershipRoleLabel("Member", memberId, creatorId), "Miembro");
});

test("copy explains admin responsibilities and creator leave requirement", () => {
  assert.match(adminManagementDescription, /delegar invitaciones, eventos y ajustes diarios/i);
  assert.match(creatorLeaveDescription, /transfiere la propiedad a un administrador/i);
  assert.match(memberLeaveDescription, /Dejaras de ver ranking, eventos y check-ins/i);
});
