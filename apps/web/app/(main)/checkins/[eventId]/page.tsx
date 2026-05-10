import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { findEvent } from "@/features/shared/mock-data";
import { Camera, RefreshCw, Send } from "lucide-react";

export default async function CheckInCapturePage({ params }: { params: Promise<{ eventId: string }> }) {
  const { eventId } = await params;
  const event = findEvent(eventId);

  return (
    <div className="stack">
      <div className="photo-stage">
        <img src={event.imageUrl} alt={event.name} />
        <div className="photo-overlay">
          <AppHeader backHref="/checkins" />
        </div>
        <div className="photo-actions stack">
          <section className="surface-panel stack-tight" style={{ padding: 18 }}>
            <span className="eyebrow">Evento actual</span>
            <h1 className="section-title">{event.name}</h1>
            <p className="body-copy">{event.location}</p>
            <div className="between">
              <span className="badge badge-secondary">{event.when}</span>
              <span className="badge badge-primary">+{event.points} PTS</span>
            </div>
          </section>
          <div className="stats-grid">
            <button className="btn btn-secondary" type="button">
              <RefreshCw size={18} /> Rehacer
            </button>
            <ButtonLink href="/home">
              <Send size={18} /> Publicar
            </ButtonLink>
          </div>
          <button className="btn btn-ghost" type="button">
            <Camera size={18} /> Abrir camara o galeria
          </button>
        </div>
      </div>
    </div>
  );
}
