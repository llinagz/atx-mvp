"use client";

import { TextField } from "@/components/ui/TextField";
import { FormMessage } from "@/components/ui/FormMessage";
import { Button } from "@/components/ui/Button";
import { initialActionState } from "@/lib/action-state";
import { leaveGroupAction, updateGroupMemberPointsAction, updateGroupMemberRoleAction } from "@/lib/actions";
import { roleLabel, type GroupMemberDto, type MemberRole } from "@/lib/api-shared";
import { Shield, Trophy, UserMinus, Users } from "lucide-react";
import { useRouter } from "next/navigation";
import { useActionState, useEffect } from "react";

type MembershipSettingsProps = {
  groupId: string;
  creatorId: string;
  currentRole: MemberRole;
  members: GroupMemberDto[];
};

function RoleForm({
  groupId,
  member,
  creatorId
}: {
  groupId: string;
  member: GroupMemberDto;
  creatorId: string;
}) {
  const router = useRouter();
  const [state, formAction, pending] = useActionState(
    updateGroupMemberRoleAction.bind(null, groupId, member.userId),
    initialActionState
  );
  const nextRole = member.role === "Administrator" ? "Member" : "Administrator";
  const label = member.role === "Administrator" ? "Quitar admin" : "Hacer admin";

  useEffect(() => {
    if (state.status !== "success") {
      return;
    }

    const refreshHandle = window.setTimeout(() => {
      router.refresh();
    }, 400);

    return () => window.clearTimeout(refreshHandle);
  }, [router, state.status]);

  return (
    <form action={formAction} className="surface-card stack-tight ghost-border" style={{ padding: 16 }}>
      <input name="role" type="hidden" value={nextRole} />
      <div className="between" style={{ alignItems: "start" }}>
        <div className="stack-tight" style={{ gap: 6 }}>
          <strong>{member.username}</strong>
          <p className="body-copy">{member.userId === creatorId ? "Creador" : roleLabel(member.role)}</p>
        </div>
        <span className="badge">{member.totalPoints.toLocaleString("es-ES")} pts</span>
      </div>
      <FormMessage
        message={state.message}
        tone={state.status === "success" ? "success" : state.status === "error" ? "error" : "info"}
      />
      <Button disabled={pending} type="submit" variant={member.role === "Administrator" ? "secondary" : "ghost"}>
        <Shield size={16} /> {pending ? "Guardando..." : label}
      </Button>
    </form>
  );
}

function PointsForm({
  groupId,
  member,
  creatorId
}: {
  groupId: string;
  member: GroupMemberDto;
  creatorId: string;
}) {
  const router = useRouter();
  const [state, formAction, pending] = useActionState(
    updateGroupMemberPointsAction.bind(null, groupId, member.userId),
    initialActionState
  );

  useEffect(() => {
    if (state.status !== "success") {
      return;
    }

    const refreshHandle = window.setTimeout(() => {
      router.refresh();
    }, 400);

    return () => window.clearTimeout(refreshHandle);
  }, [router, state.status]);

  return (
    <form action={formAction} className="surface-card stack-tight ghost-border" style={{ padding: 16 }}>
      <input name="currentTotalPoints" type="hidden" value={member.totalPoints} />
      <div className="between" style={{ alignItems: "start" }}>
        <div className="stack-tight" style={{ gap: 6 }}>
          <strong>{member.username}</strong>
          <p className="body-copy">{member.userId === creatorId ? "Creador" : roleLabel(member.role)}</p>
        </div>
        <span className="badge">{member.totalPoints.toLocaleString("es-ES")} pts</span>
      </div>
      <TextField
        defaultValue={member.totalPoints}
        inputMode="numeric"
        label="Total definitivo"
        min={0}
        name="totalPoints"
        required
        step={1}
        type="number"
      />
      <p className="body-copy">Usa esta correccion solo para resolver injusticias, incidencias o errores puntuales del juego.</p>
      <FormMessage
        message={state.message}
        tone={state.status === "success" ? "success" : state.status === "error" ? "error" : "info"}
      />
      <Button disabled={pending} type="submit" variant="ghost">
        <Trophy size={16} /> {pending ? "Guardando..." : "Guardar puntos"}
      </Button>
    </form>
  );
}

export function MembershipSettings({ groupId, creatorId, currentRole, members }: MembershipSettingsProps) {
  const [leaveState, leaveAction, leavePending] = useActionState(
    leaveGroupAction.bind(null, groupId),
    initialActionState
  );
  const admins = members.filter((member) => member.role === "Administrator");
  const manageableMembers = members.filter((member) => member.userId !== creatorId);
  const isCreator = currentRole === "Creator";
  const canManagePoints = currentRole === "Creator" || currentRole === "Administrator";

  return (
    <>
      {canManagePoints ? (
        <section className="stack">
          <div className="between">
            <h2 className="section-title">Corregir puntos</h2>
            <span className="badge badge-secondary">
              <Trophy size={14} /> {members.length}
            </span>
          </div>
          <p className="body-copy">Fija manualmente el total de cualquier miembro cuando necesites corregir una injusticia o una equivocacion.</p>
          {members.map((member) => (
            <PointsForm creatorId={creatorId} groupId={groupId} key={`points-${member.userId}`} member={member} />
          ))}
        </section>
      ) : null}

      {isCreator ? (
        <section className="stack">
          <div className="between">
            <h2 className="section-title">Administradores</h2>
            <span className="badge badge-secondary">
              <Users size={14} /> {admins.length}
            </span>
          </div>
          <p className="body-copy">Promociona miembros para que puedan recibir la propiedad del grupo cuando quieras salir.</p>
          {manageableMembers.map((member) => (
            <RoleForm creatorId={creatorId} groupId={groupId} key={member.userId} member={member} />
          ))}
        </section>
      ) : null}

      <section className="form-card stack">
        <div className="stack-tight">
          <h2 className="section-title" style={{ color: "var(--danger)" }}>Salir del grupo</h2>
          <p className="body-copy">
            {isCreator
              ? "Antes de salir, transfiere la propiedad a un administrador. Despues dejaras de ver ranking, eventos y check-ins del grupo."
              : "Dejaras de ver ranking, eventos y check-ins de este grupo."}
          </p>
        </div>
        <form action={leaveAction} className="stack-tight">
          {isCreator ? (
            <div className="field">
              <label htmlFor="transferCreatorToUserId">Nuevo creador</label>
              <select className="input" defaultValue="" id="transferCreatorToUserId" name="transferCreatorToUserId" required>
                <option value="" disabled>Selecciona un administrador</option>
                {admins.map((member) => (
                  <option key={member.userId} value={member.userId}>
                    {member.username}
                  </option>
                ))}
              </select>
            </div>
          ) : null}
          <FormMessage
            message={leaveState.message}
            tone={leaveState.status === "error" ? "error" : leaveState.status === "success" ? "success" : "info"}
          />
          <Button disabled={leavePending} type="submit" variant="secondary" style={{ color: "var(--danger)" }}>
            <UserMinus size={18} /> {leavePending ? "Saliendo..." : "Salir del grupo"}
          </Button>
        </form>
      </section>
    </>
  );
}
