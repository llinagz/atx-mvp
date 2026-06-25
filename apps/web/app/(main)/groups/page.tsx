import { CrewCard } from "@/components/crew/CrewCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { getMyGroups } from "@/lib/api";
import { PlusCircle, Sparkles } from "lucide-react";

export default async function GroupsPage() {
  const crews = await getMyGroups();

  return (
    <div className="stack">
      <AppHeader />
      <section className="stack-tight">
        <h1 className="screen-title">Explora tus grupos</h1>
        <p className="body-copy">Conecta con la ciudad y la naturaleza desde tus grupos privados.</p>
      </section>

      <section className="surface-panel stack" style={{ padding: 18 }}>
        <span className="badge badge-primary">
          <Sparkles size={14} /> ¿Tienes una nueva idea?
        </span>
        <h2 className="section-title">Lidera tu propia comunidad</h2>
        <p className="body-copy">Organiza rutas urbanas, escapadas a la montana o noches memorables.</p>
        <ButtonLink href="/groups/new">
          <PlusCircle size={18} /> Crear nuevo grupo
        </ButtonLink>
      </section>

      <div className="stack">
        {crews.map((crew) => (
          <CrewCard crew={crew} key={crew.id} />
        ))}
      </div>
    </div>
  );
}
