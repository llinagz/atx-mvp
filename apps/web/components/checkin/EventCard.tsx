import {
  eventCloseLabel,
  eventStatusLabel,
  fallbackImage,
  formatEventDateRange,
  type EventDto
} from "@/lib/api";
import { Calendar, Camera, Circle } from "lucide-react";
import Link from "next/link";

export function EventCard({ event, href }: { event: EventDto; href?: string }) {
  return (
    <Link href={href ?? `/checkins/${event.id}`} className="surface-panel stack" style={{ padding: 14 }}>
      <div className="media-card event-card-media">
        <img src={event.imageUrl ?? fallbackImage(event.id)} alt={event.name} />
        <div className="media-content stack-tight">
          <span className="badge badge-secondary">{event.groupName}</span>
          <h2 className="section-title">{event.name}</h2>
          <p className="body-copy event-card-description">{event.description ?? "Experiencia activa del grupo."}</p>
        </div>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge">
          <Calendar size={14} /> {formatEventDateRange(event.startDate, event.endDate)}
        </span>
        <span className="badge badge-primary">+{event.pointsReward}</span>
      </div>
      <p className="body-copy" style={{ paddingInline: 4 }}>{eventCloseLabel(event)}</p>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge">
          <Circle size={14} /> {eventStatusLabel(event.status)}
        </span>
        <span className="badge badge-secondary">
          <Camera size={14} /> Check-In
        </span>
      </div>
    </Link>
  );
}
