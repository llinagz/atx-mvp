import { EventCard } from "@/components/checkin/EventCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { events } from "@/features/shared/mock-data";
import { Info, QrCode } from "lucide-react";

export default function CheckInsPage() {
  return (
    <div className="stack">
      <AppHeader />
      <section className="stack-tight">
        <h1 className="screen-title">
          Escanea tu
          <br />
          <span style={{ color: "var(--secondary)" }}>Presencia</span>
        </h1>
        <p className="body-copy">Confirma tu asistencia a eventos activos de tus crews.</p>
      </section>
      <section className="surface-panel stack" style={{ padding: 18 }}>
        <span className="badge badge-secondary">
          <Info size={14} /> Regla MVP
        </span>
        <p className="body-copy">Los check-ins necesitan al menos 2 votos de miembros de la crew. En grupos pequenos hacen falta 3 miembros para resolver.</p>
      </section>
      {events.map((event) => (
        <EventCard event={event} key={event.id} />
      ))}
      <div className="surface-card stack-tight" style={{ padding: 18 }}>
        <span className="badge badge-primary">
          <QrCode size={14} /> QR visual-only
        </span>
        <p className="body-copy">El prototipo conserva el lenguaje de escaneo, pero el MVP real usara foto + validacion social.</p>
      </div>
    </div>
  );
}
