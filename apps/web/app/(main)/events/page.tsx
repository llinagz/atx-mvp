import { CrewCard } from "@/components/crew/CrewCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { getMyGroups } from "@/lib/api";
import { PlusCircle, TrendingUp } from "lucide-react";

export default async function EventsPage() {
  const groups = await getMyGroups();

  return (
    <div className="stack">
      <AppHeader />
      <section className="stack-tight">
        <h1 className="screen-title">Tus grupos</h1>
        <p className="body-copy">Crea planes y sigue la actividad de los grupos donde participas.</p>
      </section>
      <div className="stack">
        {groups.map((crew) => (
          <CrewCard crew={crew} key={crew.id} />
        ))}
      </div>
      <ButtonLink href="/events/new">
        <PlusCircle size={18} /> Crear nuevo evento
      </ButtonLink>
      <section className="surface-panel stack-tight" style={{ padding: 18 }}>
        <span className="badge badge-primary">
          <TrendingUp size={14} /> Gestion real
        </span>
        <p className="body-copy">Cada evento que publiques quedara activo al instante para que tu grupo pueda empezar con los check-ins.</p>
      </section>
    </div>
  );
}
