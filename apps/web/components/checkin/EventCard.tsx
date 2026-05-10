import type { EventItem } from "@/features/shared/mock-data";
import { Camera, MapPin, Users } from "lucide-react";
import Link from "next/link";

export function EventCard({ event, href }: { event: EventItem; href?: string }) {
  return (
    <Link href={href ?? `/checkins/${event.id}`} className="surface-panel stack" style={{ padding: 14 }}>
      <div className="media-card">
        <img src={event.imageUrl} alt={event.name} />
        <div className="media-content stack-tight">
          <span className="badge badge-secondary">{event.crewName}</span>
          <h2 className="section-title">{event.name}</h2>
          <p className="body-copy">{event.description}</p>
        </div>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge">
          <MapPin size={14} /> {event.location}
        </span>
        <span className="badge badge-primary">+{event.points}</span>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge">
          <Users size={14} /> {event.participants} participantes
        </span>
        <span className="badge badge-secondary">
          <Camera size={14} /> Check-In
        </span>
      </div>
    </Link>
  );
}
