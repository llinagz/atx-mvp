import { EventCard } from "@/components/checkin/EventCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { Button } from "@/components/ui/Button";
import { PhotoField } from "@/components/ui/PhotoField";
import { TextArea, TextField } from "@/components/ui/TextField";
import { deleteGroupAction, updateGroupAction } from "@/lib/actions";
import { canManageEvent, getGroup, getMe } from "@/lib/api";
import { Camera, Plus, Trash2 } from "lucide-react";
import Link from "next/link";
import { MembershipSettings } from "./MembershipSettings";

export default async function GroupSettingsPage({ params }: { params: Promise<{ groupId: string }> }) {
  const { groupId } = await params;
  const [detail, me] = await Promise.all([getGroup(groupId), getMe()]);
  const crew = detail.group;
  const saveAction = updateGroupAction.bind(null, crew.id);
  const removeAction = deleteGroupAction.bind(null, crew.id);
  const canManage = crew.role === "Creator" || crew.role === "Administrator";
  const canDelete = crew.role === "Creator";

  return (
    <div className="stack">
      <AppHeader backHref={`/groups/${crew.id}`} />
      <section className="stack-tight">
        <h1 className="screen-title">Configurar grupo</h1>
        <p className="body-copy">
          {canManage
            ? "Gestiona identidad, portada, miembros, administradores y eventos asociados."
            : "Revisa tu membresia y decide si quieres seguir formando parte del grupo."}
        </p>
      </section>
      {canManage ? (
        <>
          <form action={saveAction} className="form-card stack">
            <div className="surface-card stack-tight" style={{ padding: 22, color: "var(--on-surface)" }}>
              <Camera color="var(--primary)" />
              <strong>Cambiar portada</strong>
              <p className="body-copy">Elige una nueva fotografia desde tu dispositivo.</p>
            </div>
            <input name="currentImageUrl" type="hidden" value={crew.imageUrl ?? ""} />
            <PhotoField bucket="crew-images" label="Foto de portada" name="imageFile" hint="Si no eliges una foto nueva, se conservara la portada actual." />
            <TextField label="Nombre del grupo" name="name" defaultValue={crew.name} required />
            <TextArea label="Descripcion" name="description" defaultValue={crew.description ?? ""} />
            <div className="stats-grid">
              <div className="stat-card">
                <span className="stat-value">{crew.memberCount}</span>
                <span className="body-copy">Miembros</span>
              </div>
              <div className="stat-card">
                <span className="stat-value">{crew.activeEventCount}</span>
                <span className="body-copy">Eventos</span>
              </div>
            </div>
            <Button>Guardar cambios</Button>
          </form>
        </>
      ) : null}
      <section className="stack">
        <div className="between">
          <h2 className="section-title">Eventos del grupo</h2>
          <Link className="btn btn-ghost" href={`/events/new?groupId=${crew.id}`}>
            <Plus size={16} /> Crear
          </Link>
        </div>
        {detail.events.map((event) => (
          <EventCard
            event={event}
            href={canManageEvent(crew.role, me.id, event) ? `/events/${event.id}/edit` : undefined}
            key={event.id}
          />
        ))}
      </section>
      <MembershipSettings creatorId={crew.creatorId} currentRole={crew.role} groupId={crew.id} members={detail.members} />
      {canDelete ? (
        <form action={removeAction}>
          <button className="btn btn-secondary" style={{ color: "var(--danger)", width: "100%" }} type="submit">
            <Trash2 size={18} /> Eliminar grupo permanente
          </button>
        </form>
      ) : null}
    </div>
  );
}
