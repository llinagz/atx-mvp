import { AppHeader } from "@/components/layout/AppHeader";
import { Button } from "@/components/ui/Button";
import { TextField } from "@/components/ui/TextField";
import { createCheckInAction } from "@/lib/actions";
import { fallbackImage, getEvent } from "@/lib/api";
import { Camera, RefreshCw, Send } from "lucide-react";

export default async function CheckInCapturePage({ params }: { params: Promise<{ eventId: string }> }) {
  const { eventId } = await params;
  const event = await getEvent(eventId);
  const publishAction = createCheckInAction.bind(null, event.id);
  const previewImage = event.imageUrl ?? fallbackImage(event.id);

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
          <TextField label="URL de foto" name="imageUrl" defaultValue={previewImage} required />
          <div className="stats-grid">
            <button className="btn btn-secondary" type="reset">
              <RefreshCw size={18} /> Rehacer
            </button>
            <Button>
              <Send size={18} /> Publicar
            </Button>
          </div>
          <button className="btn btn-ghost" type="button" disabled>
            <Camera size={18} /> Camara en rama Storage
          </button>
        </form>
      </div>
    </div>
  );
}
