import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { TextArea, TextField } from "@/components/ui/TextField";
import { findEvent } from "@/features/shared/mock-data";
import { Camera, CheckCircle, Star } from "lucide-react";

export default async function EditEventPage({ params }: { params: Promise<{ eventId: string }> }) {
  const { eventId } = await params;
  const event = findEvent(eventId);

  return (
    <div className="stack">
      <AppHeader backHref={`/groups/${event.crewId}/settings`} />
      <section className="stack-tight">
        <span className="eyebrow">Gestion de eventos</span>
        <h1 className="screen-title">Modificar evento</h1>
      </section>
      <form className="form-card stack">
        <div className="media-card" style={{ minHeight: 210 }}>
          <img src={event.imageUrl} alt={event.name} />
          <div className="media-content">
            <span className="badge badge-primary">
              <Camera size={14} /> Cambiar portada
            </span>
          </div>
        </div>
        <TextField label="Titulo del evento" defaultValue={event.name} />
        <TextArea label="Descripcion" defaultValue={event.description} />
        <TextField label="Puntos de recompensa" type="number" defaultValue={event.points} />
        <section className="surface-card stack-tight" style={{ padding: 16 }}>
          <span className="badge badge-primary">
            <Star size={14} /> Vista previa en feed
          </span>
          <h2 className="section-title">{event.name}</h2>
          <p className="body-copy">{event.points * 100} PTS · {event.when}</p>
        </section>
        <ButtonLink href={`/groups/${event.crewId}/settings`}>
          <CheckCircle size={18} /> Actualizar evento
        </ButtonLink>
      </form>
    </div>
  );
}
