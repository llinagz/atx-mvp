import { EventCard } from "@/components/checkin/EventCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { getAvailableCheckIns, type EventDto } from "@/lib/api";
import { Info, QrCode } from "lucide-react";

export default async function CheckInsPage() {
  const available = await getAvailableCheckIns();
  const events: EventDto[] = available.map((event) => ({
    id: event.eventId,
    groupId: event.groupId,
    groupName: event.groupName,
    name: event.eventName,
    description: event.description,
    imageUrl: event.imageUrl,
    pointsReward: event.pointsReward,
    isActive: true,
    createdAt: new Date().toISOString()
  }));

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
        <p className="body-copy">El prototipo conserva el lenguaje de escaneo, pero el MVP real usa foto + validacion social.</p>
      </div>
    </div>
  );
}
