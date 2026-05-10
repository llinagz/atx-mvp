import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { TextArea, TextField } from "@/components/ui/TextField";
import { Camera, Save, Star } from "lucide-react";

export default function NewEventPage() {
  return (
    <div className="stack">
      <AppHeader backHref="/events" />
      <section className="stack-tight">
        <span className="eyebrow">Administracion</span>
        <h1 className="screen-title">Crear nuevo evento</h1>
        <p className="body-copy">Define la proxima experiencia. Los puntos se sumaran tras validar el check-in.</p>
      </section>
      <form className="form-card stack">
        <button className="surface-card stack-tight" style={{ padding: 24, border: 0, color: "var(--on-surface)" }} type="button">
          <Camera color="var(--primary)" />
          <strong>Subir imagen de portada</strong>
          <span className="body-copy">Recomendado 16:9</span>
        </button>
        <TextField label="Nombre del evento" placeholder="Underground Pulse" />
        <TextArea label="Descripcion detallada" placeholder="Que experiencia deben vivir?" />
        <TextField label="Recompensa de evento" type="number" defaultValue={8} />
        <div className="surface-card stack-tight" style={{ padding: 16 }}>
          <span className="badge badge-primary">
            <Star size={14} /> XP visual-only
          </span>
          <p className="body-copy">Prioridad, visibilidad y QR se mantienen como lenguaje visual, no como reglas MVP.</p>
        </div>
        <ButtonLink href="/events">
          <Save size={18} /> Guardar evento
        </ButtonLink>
      </form>
    </div>
  );
}
