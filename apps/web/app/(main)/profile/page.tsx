import { CrewCard } from "@/components/crew/CrewCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { crews, me } from "@/features/shared/mock-data";
import { Bolt, Medal, Star } from "lucide-react";

export default function ProfilePage() {
  const totalPoints = crews.reduce((sum, crew) => sum + crew.points, 0);

  return (
    <div className="stack">
      <AppHeader />
      <section className="surface-panel stack" style={{ padding: 20, textAlign: "center", alignItems: "center" }}>
        <img
          src={me.avatarUrl}
          alt={me.name}
          style={{ width: 104, height: 104, borderRadius: 32, objectFit: "cover", boxShadow: "var(--shadow-soft)" }}
        />
        <span className="badge badge-primary">Nivel 24</span>
        <div>
          <h1 className="section-title">{me.name}</h1>
          <p className="body-copy">@{me.username} · {me.city}</p>
        </div>
        <div className="stats-grid" style={{ width: "100%" }}>
          <div className="stat-card">
            <Bolt color="var(--primary)" />
            <span className="stat-value">{totalPoints.toLocaleString("es-ES")}</span>
            <span className="body-copy">Puntos totales</span>
          </div>
          <div className="stat-card">
            <Star color="var(--secondary)" />
            <span className="stat-value">12 d</span>
            <span className="body-copy">Racha actual</span>
          </div>
        </div>
      </section>
      <section className="stack">
        <div className="between">
          <h2 className="section-title">Mis grupos</h2>
          <span className="badge">Ver todos</span>
        </div>
        {crews.slice(0, 2).map((crew) => (
          <CrewCard crew={crew} key={crew.id} />
        ))}
      </section>
      <section className="surface-panel stack-tight" style={{ padding: 18 }}>
        <span className="badge badge-primary">
          <Medal size={14} /> Desbloqueo de hoy
        </span>
        <h2 className="section-title">Explorador de la Sierra</h2>
        <p className="body-copy">Has completado 3 rutas en 7 dias. Visual-only para el MVP.</p>
      </section>
    </div>
  );
}
