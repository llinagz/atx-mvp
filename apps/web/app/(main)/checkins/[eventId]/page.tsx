import { AppHeader } from "@/components/layout/AppHeader";
import { Button } from "@/components/ui/Button";
import { PhotoField } from "@/components/ui/PhotoField";
import { createCheckInAction } from "@/lib/actions";
import {
  canManageEvent,
  eventCloseLabel,
  eventStatusLabel,
  fallbackImage,
  formatEventDateRange,
  getEvent,
  getGroup,
  getMe
} from "@/lib/api";
import { Calendar, Info, Pencil, RefreshCw, Send } from "lucide-react";
import Link from "next/link";

export default async function CheckInCapturePage({ params }: { params: Promise<{ eventId: string }> }) {
  const { eventId } = await params;
  const event = await getEvent(eventId);
  const [group, me] = await Promise.all([getGroup(event.groupId), getMe()]);
  const publishAction = createCheckInAction.bind(null, event.id);
  const previewImage = event.imageUrl ?? fallbackImage(event.id);
  const canEditEvent = canManageEvent(group.group.role, me.id, event);
  const canCheckIn = event.status === "Ongoing";

  return (
    <div className="stack">
      <div className="photo-stage">
        <img src={previewImage} alt={event.name} />
        <div className="photo-overlay">
          <AppHeader backHref={`/groups/${event.groupId}`} />
        </div>
      </div>
      <form action={publishAction} className="stack checkin-form">
        <section className="surface-panel stack-tight checkin-summary" style={{ padding: 18 }}>
          <span className="eyebrow">Evento actual</span>
          <h1 className="section-title">{event.name}</h1>
          <p className="body-copy">{event.groupName}</p>
          {event.description ? <p className="body-copy event-detail-description">{event.description}</p> : null}
          <p className="body-copy">
            <Calendar size={15} style={{ display: "inline", marginRight: 6 }} />
            {formatEventDateRange(event.startDate, event.endDate)}
          </p>
          <p className="body-copy">{eventCloseLabel(event)}</p>
          <div className="between">
            <span className="badge badge-secondary">{eventStatusLabel(event.status)}</span>
            <span className="badge badge-primary">+{event.pointsReward} PTS</span>
          </div>
        </section>
        {canCheckIn ? (
          <>
            <PhotoField bucket="check-in-images" label="Tu foto del check-in" name="imageFile" required hint="Selecciona una imagen desde tu galeria para validar tu asistencia." />
            <div className="stats-grid">
              <button className="btn btn-secondary" type="reset">
                <RefreshCw size={18} /> Rehacer
              </button>
              <Button>
                <Send size={18} /> Publicar
              </Button>
            </div>
          </>
        ) : (
          <section className="surface-panel stack-tight" style={{ padding: 18 }}>
            <span className="badge badge-secondary">
              <Info size={14} /> Check-in no disponible
            </span>
            <p className="body-copy">
              {event.status === "Upcoming"
                ? `Los check-ins se abriran el ${formatEventDateRange(event.startDate, event.startDate)}.`
                : event.status === "Paused"
                  ? "La persona creadora del evento o un administrador lo han pausado."
                  : "La ventana para hacer check-in ya ha finalizado."}
            </p>
          </section>
        )}
        {canEditEvent ? (
          <Link className="btn btn-secondary" href={`/events/${event.id}/edit`}>
            <Pencil size={18} /> Editar evento
          </Link>
        ) : null}
      </form>
    </div>
  );
}
