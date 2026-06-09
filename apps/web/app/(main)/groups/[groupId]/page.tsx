import { EventCard } from "@/components/checkin/EventCard";
import { RankingList } from "@/components/crew/RankingList";
import { AppHeader } from "@/components/layout/AppHeader";
import { Button, ButtonLink } from "@/components/ui/Button";
import { createInviteAction } from "@/lib/actions";
import { fallbackImage, getGroup } from "@/lib/api";
import { Edit, Send, Users } from "lucide-react";

export default async function GroupDetailPage({ params }: { params: Promise<{ groupId: string }> }) {
  const { groupId } = await params;
  const detail = await getGroup(groupId);
  const crew = detail.group;
  const inviteAction = createInviteAction.bind(null, crew.id);
  const canManage = crew.role === "Creator" || crew.role === "Administrator";

  return (
    <div className="stack">
      <AppHeader backHref="/groups" settingsHref={canManage || crew.role === "Member" ? `/groups/${crew.id}/settings` : undefined} />
      <section className="media-card" style={{ minHeight: 260 }}>
        <img src={crew.imageUrl ?? fallbackImage(crew.id)} alt={crew.name} />
        <div className="media-content stack-tight">
          <span className="badge badge-primary">Nivel Elite</span>
          <h1 className="screen-title">{crew.name}</h1>
          <p className="body-copy">{crew.description ?? "Grupo privado ATX."}</p>
        </div>
      </section>
      <div className="stats-grid">
        {canManage ? (
          <form action={inviteAction}>
            <Button variant="secondary" style={{ width: "100%" }}>
              <Send size={18} /> Invitar amigos
            </Button>
          </form>
        ) : (
          <div className="surface-card" style={{ minHeight: 52 }} />
        )}
        <ButtonLink href={`/groups/${crew.id}/settings`} variant="ghost">
          <Edit size={18} /> {canManage ? "Modificar" : "Mi membresia"}
        </ButtonLink>
      </div>
      <RankingList members={detail.members} />
      <section className="stack">
        <div className="between">
          <h2 className="section-title">Eventos activos</h2>
          <span className="badge badge-secondary">{detail.activeEvents.length} en vivo</span>
        </div>
        {detail.activeEvents.map((event) => (
          <EventCard event={event} key={event.id} />
        ))}
      </section>
      <section className="surface-panel stack" style={{ padding: 18 }}>
        <div className="between">
          <h2 className="section-title">Miembros del grupo</h2>
          <span className="badge">
            <Users size={14} /> {crew.memberCount}
          </span>
        </div>
        <p className="body-copy">El ranking se actualiza cuando un check-in queda aprobado por validacion social.</p>
      </section>
    </div>
  );
}
