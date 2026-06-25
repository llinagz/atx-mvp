import { CrewCard } from "@/components/crew/CrewCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { fallbackImage, getMe, getMyGroups } from "@/lib/api";
import { Bolt, Medal, Star } from "lucide-react";
import { ProfileForm } from "./ProfileForm";

export default async function ProfilePage() {
  const [me, crews] = await Promise.all([getMe(), getMyGroups()]);

  return (
    <div className="stack">
      <AppHeader />
      <section className="surface-panel stack" style={{ padding: 20, textAlign: "center", alignItems: "center" }}>
        <img
          src={me.avatarUrl ?? fallbackImage(me.id)}
          alt={me.fullName ?? me.username}
          style={{ width: 104, height: 104, borderRadius: 32, objectFit: "cover", boxShadow: "var(--shadow-soft)" }}
        />
        <span className="badge badge-primary">Supabase Auth</span>
        <div>
          <h1 className="section-title">{me.fullName ?? me.username}</h1>
          <p className="body-copy">@{me.username} - {me.city ?? "Sin ciudad"}</p>
        </div>
        <div className="stats-grid" style={{ width: "100%" }}>
          <div className="stat-card">
            <Bolt color="var(--primary)" />
            <span className="stat-value">{me.totalPoints.toLocaleString("es-ES")}</span>
            <span className="body-copy">Puntos totales</span>
          </div>
          <div className="stat-card">
            <Star color="var(--secondary)" />
            <span className="stat-value">{crews.length}</span>
            <span className="body-copy">Grupos activos</span>
          </div>
        </div>
      </section>
      <section className="stack">
        <div className="between">
          <h2 className="section-title">Editar perfil</h2>
          <span className="badge badge-secondary">Visible en grupos y ranking</span>
        </div>
        <ProfileForm me={me} />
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
          <Medal size={14} /> Deja tu huella en ATX
        </span>
        <h2 className="section-title">¡Sal a explorar!</h2>
        <p className="body-copy">Cada experiencia suma presencia en tu perfil y refuerza como te reconoce tu grupo.</p>
      </section>
    </div>
  );
}
