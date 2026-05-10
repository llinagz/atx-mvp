import { CrewCard } from "@/components/crew/CrewCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { crews } from "@/features/shared/mock-data";
import { PlusCircle, TrendingUp } from "lucide-react";

export default function EventsPage() {
  const createdCrews = crews.filter((crew) => crew.role === "Creador" || crew.role === "Administrador");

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
          <TrendingUp size={14} /> Tu impacto digital
        </span>
        <p className="body-copy">Tus grupos han movilizado a mas de 2.400 personas este mes.</p>
      </section>
    </div>
  );
}
