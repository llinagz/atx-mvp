import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { BadgeCheck, Flame, Group, Mountain } from "lucide-react";

export default function OnboardingPage() {
  return (
    <div className="stack">
      <AppHeader />
      <section className="surface-panel stack" style={{ padding: 22, minHeight: "58dvh", justifyContent: "center", textAlign: "center" }}>
        <span className="badge badge-primary" style={{ marginInline: "auto" }}>
          Live Adventure
        </span>
        <h1 className="hero-title">Aun no tienes ningun grupo!</h1>
        <p className="body-copy">Crea tu primer grupo para empezar a sumar puntos y vivir experiencias increibles.</p>
        <ButtonLink href="/groups/new">
          <Group size={18} /> Crear mi primer grupo
        </ButtonLink>
        <ButtonLink href="/groups" variant="secondary">
          Explorar grupos publicos
        </ButtonLink>
      </section>
      <div className="stats-grid">
        <div className="stat-card">
          <Flame color="var(--primary)" />
          <strong>Racha diaria</strong>
        </div>
        <div className="stat-card">
          <BadgeCheck color="var(--secondary)" />
          <strong>Insignias</strong>
        </div>
        <div className="stat-card">
          <Mountain color="var(--tertiary)" />
          <strong>Misiones</strong>
        </div>
        <div className="stat-card">
          <Group color="var(--primary)" />
          <strong>Grupos</strong>
        </div>
      </div>
    </div>
  );
}
