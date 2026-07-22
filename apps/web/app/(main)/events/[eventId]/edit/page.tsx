import { AppHeader } from "@/components/layout/AppHeader";
import { EventScheduleFields } from "@/components/events/EventScheduleFields";
import { Button } from "@/components/ui/Button";
import { PhotoField } from "@/components/ui/PhotoField";
import { TextArea, TextField } from "@/components/ui/TextField";
import { deleteEventAction, updateEventAction } from "@/lib/actions";
import { canManageEvent, fallbackImage, getEvent, getGroup, getMe } from "@/lib/api";
import { Camera, CheckCircle, Star, Trash2 } from "lucide-react";
import { redirect } from "next/navigation";

export default async function EditEventPage({ params }: { params: Promise<{ eventId: string }> }) {
  const { eventId } = await params;
  const event = await getEvent(eventId);
  const [group, me] = await Promise.all([getGroup(event.groupId), getMe()]);
  const saveAction = updateEventAction.bind(null, event.id);
  const removeAction = deleteEventAction.bind(null, event.id, event.groupId);
  const canManageCurrentEvent = canManageEvent(group.group.role, me.id, event);

  if (!canManageCurrentEvent) {
    redirect(`/groups/${event.groupId}`);
  }

  return (
    <div className="stack">
      <AppHeader backHref={`/groups/${event.groupId}/settings`} />
      <section className="stack-tight">
        <span className="eyebrow">Gestion de eventos</span>
        <h1 className="screen-title">Modificar evento</h1>
      </section>
      <form action={saveAction} className="form-card stack">
        <div className="media-card" style={{ minHeight: 210 }}>
          <img src={event.imageUrl ?? fallbackImage(event.id)} alt={event.name} />
          <div className="media-content">
            <span className="badge badge-primary">
              <Camera size={14} /> Portada actual
            </span>
          </div>
        </div>
        <input name="currentImageUrl" type="hidden" value={event.imageUrl ?? ""} />
        <PhotoField bucket="event-images" label="Imagen de portada" name="imageFile" hint="Si no eliges una imagen nueva, se conservara la portada actual." />
        <TextField label="Titulo del evento" name="name" defaultValue={event.name} required />
        <TextArea label="Descripcion" name="description" defaultValue={event.description ?? ""} />
        <TextField label="Puntos de recompensa" name="pointsReward" type="number" defaultValue={event.pointsReward} min={1} required />
        <EventScheduleFields
          closeDayOffset={event.checkInCloseDayOffset}
          closeTime={event.checkInCloseTime}
          endDate={event.endDate}
          startDate={event.startDate}
        />
        <label className="cluster surface-card" style={{ padding: 14, cursor: "pointer" }}>
          <input type="checkbox" name="isActive" defaultChecked={event.isActive} />
          <span>Evento activo</span>
        </label>
        <section className="surface-card stack-tight" style={{ padding: 16 }}>
          <span className="badge badge-primary">
            <Star size={14} /> Vista previa
          </span>
          <h2 className="section-title">{event.name}</h2>
          <p className="body-copy">+{event.pointsReward} PTS - {event.groupName}</p>
        </section>
        <Button>
          <CheckCircle size={18} /> Actualizar evento
        </Button>
      </form>
      {canManageCurrentEvent ? (
        <form action={removeAction}>
          <Button variant="secondary" style={{ width: "100%", color: "var(--danger)" }}>
            <Trash2 size={18} /> Eliminar evento
          </Button>
        </form>
      ) : null}
    </div>
  );
}
