import { EventCard } from "@/components/checkin/EventCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { RankingList } from "@/components/crew/RankingList";
import { ButtonLink } from "@/components/ui/Button";
import { events, findCrew } from "@/features/shared/mock-data";
import { Edit, Send, Users } from "lucide-react";

export default async function GroupDetailPage({ params }: { params: Promise<{ groupId: string }> }) {
  const { groupId } = await params;
  const crew = findCrew(groupId);
  const crewEvents = events.filter((event) => event.crewId === crew.id);

  return (
    <div className="stack">
      <AppHeader backHref="/groups" settingsHref={`/groups/${crew.id}/settings`} />
      <section className="media-card" style={{ minHeight: 260 }}>
        <img src={crew.imageUrl} alt={crew.name} />
        <div className="media-content stack-tight">
          <span className="badge badge-primary">Nivel Elite</span>
          <h1 className="screen-title">{crew.name}</h1>
          <p className="body-copy">{crew.description}</p>
        </div>
      </section>
      <div className="stats-grid">
        <ButtonLink href="/groups" variant="secondary">
          <Send size={18} /> Invitar amigos
        </ButtonLink>
        <ButtonLink href={`/groups/${crew.id}/settings`} variant="ghost">
          <Edit size={18} /> Modificar
        </ButtonLink>
      </div>
      <RankingList />
      <section className="stack">
        <div className="between">
          <h2 className="section-title">Eventos activos</h2>
          <span className="badge badge-secondary">{crewEvents.length} en vivo</span>
        </div>
        {crewEvents.map((event) => (
          <EventCard event={event} key={event.id} />
        ))}
      </section>
      <section className="surface-panel stack" style={{ padding: 18 }}>
        <div className="between">
          <h2 className="section-title">Miembros del Crew</h2>
          <span className="badge">
            <Users size={14} /> {crew.members}
          </span>
        </div>
        <p className="body-copy">Los administradores podran ajustar puntos desde la API y la pantalla de configuracion.</p>
      </section>
    </div>
  );
}
