import { CrewCard } from "@/components/crew/CrewCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { getCreatedGroups } from "@/lib/api";
import { PlusCircle, TrendingUp } from "lucide-react";

export default async function EventsPage() {
  const createdCrews = await getCreatedGroups();

  return (
    <div className="stack">
      <AppHeader />
      <section className="stack-tight">
        <h1 className="screen-title">Tus comunidades</h1>
        <p className="body-copy">Gestiona eventos y grupos que has creado en la ciudad.</p>
      </section>
      <div className="stack">
        {createdCrews.map((crew) => (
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
        <p className="body-copy">Cada evento que publiques quedara listo para mover a tu grupo y abrir nuevos check-ins.</p>
      </section>
    </div>
  );
}
