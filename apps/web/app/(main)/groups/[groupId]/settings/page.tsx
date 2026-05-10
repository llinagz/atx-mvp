import { EventCard } from "@/components/checkin/EventCard";
import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { TextArea, TextField } from "@/components/ui/TextField";
import { events, findCrew } from "@/features/shared/mock-data";
import { Camera, Plus, Trash2 } from "lucide-react";

export default async function GroupSettingsPage({ params }: { params: Promise<{ groupId: string }> }) {
  const { groupId } = await params;
  const crew = findCrew(groupId);
  const crewEvents = events.filter((event) => event.crewId === crew.id);

  return (
    <div className="stack">
      <AppHeader backHref={`/groups/${crew.id}`} />
      <section className="stack-tight">
        <h1 className="screen-title">Configurar Crew</h1>
        <p className="body-copy">Gestiona identidad, portada y eventos asociados.</p>
      </section>
      <form className="form-card stack">
        <button className="surface-card stack-tight" style={{ padding: 22, border: 0, color: "var(--on-surface)" }} type="button">
          <Camera color="var(--primary)" />
          <strong>Cambiar portada</strong>
        </button>
        <TextField label="Nombre del grupo" defaultValue={crew.name} />
        <TextArea label="Descripcion" defaultValue={crew.description} />
        <div className="stats-grid">
          <div className="stat-card">
            <span className="stat-value">{crew.members}</span>
            <span className="body-copy">Miembros</span>
          </div>
          <div className="stat-card">
            <span className="stat-value">{crew.activeEvents}</span>
            <span className="body-copy">Eventos</span>
          </div>
        </div>
        <ButtonLink href={`/groups/${crew.id}`}>Guardar cambios</ButtonLink>
      </form>
      <section className="stack">
        <div className="between">
          <h2 className="section-title">Eventos gestionados</h2>
          <ButtonLink href="/events/new" variant="ghost">
            <Plus size={16} /> Crear
          </ButtonLink>
        </div>
        {crewEvents.map((event) => (
          <EventCard event={event} href={`/events/${event.id}/edit`} key={event.id} />
        ))}
      </section>
      <button className="btn btn-secondary" style={{ color: "var(--danger)" }} type="button">
        <Trash2 size={18} /> Eliminar grupo permanente
      </button>
    </div>
  );
}
