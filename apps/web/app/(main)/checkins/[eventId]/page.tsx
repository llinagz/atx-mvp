import { AppHeader } from "@/components/layout/AppHeader";
import { Button } from "@/components/ui/Button";
import { PhotoField } from "@/components/ui/PhotoField";
import { createCheckInAction } from "@/lib/actions";
import { fallbackImage, getEvent, getGroup, isAdminRole } from "@/lib/api";
import { Pencil, RefreshCw, Send } from "lucide-react";
import Link from "next/link";

export default async function CheckInCapturePage({ params }: { params: Promise<{ eventId: string }> }) {
  const { eventId } = await params;
  const event = await getEvent(eventId);
  const group = await getGroup(event.groupId);
  const publishAction = createCheckInAction.bind(null, event.id);
  const previewImage = event.imageUrl ?? fallbackImage(event.id);
  const canEditEvent = isAdminRole(group.group.role);

  return (
    <div className="stack">
      <div className="photo-stage">
        <img src={previewImage} alt={event.name} />
        <div className="photo-overlay">
          <AppHeader backHref="/checkins" />
        </div>
        <form action={publishAction} className="photo-actions stack">
          <section className="surface-panel stack-tight" style={{ padding: 18 }}>
            <span className="eyebrow">Evento actual</span>
            <h1 className="section-title">{event.name}</h1>
            <p className="body-copy">{event.groupName}</p>
            <div className="between">
              <span className="badge badge-secondary">{event.isActive ? "Activo" : "Pausado"}</span>
              <span className="badge badge-primary">+{event.pointsReward} PTS</span>
            </div>
          </section>
          <PhotoField label="Tu foto del check-in" name="imageFile" required hint="Selecciona una imagen desde tu galeria para validar tu asistencia." />
          <div className="stats-grid">
            <button className="btn btn-secondary" type="reset">
              <RefreshCw size={18} /> Rehacer
            </button>
            <Button>
              <Send size={18} /> Publicar
            </Button>
          </div>
          {canEditEvent ? (
            <Link className="btn btn-secondary" href={`/events/${event.id}/edit`}>
              <Pencil size={18} /> Editar evento
            </Link>
          ) : null}
        </form>
      </div>
    </div>
  );
}
