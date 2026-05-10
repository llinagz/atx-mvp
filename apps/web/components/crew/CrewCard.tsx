import { fallbackImage, roleLabel, type GroupDto } from "@/lib/api";
import { ArrowRight, Crown, Users } from "lucide-react";
import Link from "next/link";

export function CrewCard({ crew }: { crew: GroupDto }) {
  const label = roleLabel(crew.role);

  return (
    <Link href={`/groups/${crew.id}`} className="surface-panel stack" style={{ padding: 14 }}>
      <div className="media-card" style={{ minHeight: 176 }}>
        <img src={crew.imageUrl ?? fallbackImage(crew.id)} alt={crew.name} />
        <div className="media-content stack-tight">
          <span className={`badge ${crew.role === "Creator" ? "badge-primary" : "badge-secondary"}`}>
            {crew.role === "Creator" ? <Crown size={14} /> : <Users size={14} />} {label}
          </span>
          <h2 className="section-title">{crew.name}</h2>
          <p className="body-copy">
            {crew.memberCount} miembros - {crew.activeEventCount} eventos activos
          </p>
        </div>
      </div>
      <div className="between" style={{ paddingInline: 4 }}>
        <span className="badge badge-primary">+{crew.totalPoints.toLocaleString("es-ES")} PTS</span>
        <ArrowRight color="var(--primary)" />
      </div>
    </Link>
  );
}
