import { fallbackImage, formatShortDate, type EventDto } from "@/lib/api";
import { Calendar, Camera, Circle } from "lucide-react";
import Link from "next/link";

export function EventCard({ event, href }: { event: EventDto; href?: string }) {
  const createdAt = formatShortDate(event.createdAt);

  return (
    <Link href={href ?? `/checkins/${event.id}`} className="surface-panel stack" style={{ padding: 14 }}>
      <div className="media-card">
        <img src={event.imageUrl ?? fallbackImage(event.id)} alt={event.name} />
        <div className="media-content stack-tight">
          <span className="badge badge-secondary">{event.groupName}</span>
          <h2 className="section-title">{event.name}</h2>
          <p className="body-copy">{event.description ?? "Experiencia activa de la crew."}</p>
        </div>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        {createdAt ? (
          <span className="badge">
            <Calendar size={14} /> {createdAt}
          </span>
        ) : (
          <span aria-hidden="true" />
        )}
        <span className="badge badge-primary">+{event.pointsReward}</span>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge">
          <Circle size={14} /> {event.isActive ? "Activo" : "Pausado"}
        </span>
        <span className="badge badge-secondary">
          <Camera size={14} /> Check-In
        </span>
      </div>
    </Link>
  );
}
