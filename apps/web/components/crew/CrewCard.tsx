import type { Crew } from "@/features/shared/mock-data";
import { ArrowRight, Crown, Users } from "lucide-react";
import Link from "next/link";

export function CrewCard({ crew }: { crew: Crew }) {
  return (
    <Link href={`/groups/${crew.id}`} className="surface-panel stack" style={{ padding: 14 }}>
      <div className="media-card" style={{ minHeight: 176 }}>
        <img src={crew.imageUrl} alt={crew.name} />
        <div className="media-content stack-tight">
          <span className={`badge ${crew.role === "Creador" ? "badge-primary" : "badge-secondary"}`}>
            {crew.role === "Creador" ? <Crown size={14} /> : <Users size={14} />} {crew.role}
          </span>
          <h2 className="section-title">{crew.name}</h2>
          <p className="body-copy">
            {crew.members} miembros · {crew.activeEvents} eventos activos
          </p>
        </div>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge badge-primary">+{crew.points.toLocaleString("es-ES")} PTS</span>
        <ArrowRight color="var(--primary)" />
      </div>
    </Link>
  );
}
