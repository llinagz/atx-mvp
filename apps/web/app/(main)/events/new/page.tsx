import { AppHeader } from "@/components/layout/AppHeader";
import { EventScheduleFields } from "@/components/events/EventScheduleFields";
import { Button } from "@/components/ui/Button";
import { PhotoField } from "@/components/ui/PhotoField";
import { TextArea, TextField } from "@/components/ui/TextField";
import { createEventAction } from "@/lib/actions";
import { getMyGroups } from "@/lib/api";
import { Camera, Save, Star } from "lucide-react";

export default async function NewEventPage({ searchParams }: { searchParams: Promise<{ groupId?: string }> }) {
  const [{ groupId }, groups] = await Promise.all([searchParams, getMyGroups()]);
  const selectedGroupId = groupId ?? groups[0]?.id ?? "";

  return (
    <div className="stack">
      <AppHeader backHref="/events" />
      <section className="stack-tight">
        <span className="eyebrow">Tu grupo</span>
        <h1 className="screen-title">Crear nuevo evento</h1>
        <p className="body-copy">Lanza tu plan para cualquier grupo donde seas miembro. El evento quedara activo al publicarlo.</p>
      </section>
      {groups.length > 0 ? (
        <form action={createEventAction} className="form-card stack">
          <div className="surface-card stack-tight" style={{ padding: 24, color: "var(--on-surface)" }}>
            <Camera color="var(--primary)" />
            <strong>Imagen de portada</strong>
            <span className="body-copy">Elige una fotografia desde tu dispositivo.</span>
          </div>
          <div className="field">
            <label htmlFor="groupId">Grupo</label>
            <select className="input" id="groupId" name="groupId" defaultValue={selectedGroupId} required>
              {groups.map((group) => (
                <option key={group.id} value={group.id}>
                  {group.name}
                </option>
              ))}
            </select>
          </div>
          <PhotoField bucket="event-images" label="Imagen de portada" name="imageFile" hint="Formatos de imagen habituales, como JPG, PNG o WebP." />
          <TextField label="Nombre del evento" name="name" placeholder="Underground Pulse" required />
          <TextArea label="Descripcion detallada" name="description" placeholder="Que experiencia deben vivir?" />
          <TextField label="Recompensa de evento" name="pointsReward" type="number" defaultValue={8} min={1} required />
          <EventScheduleFields />
          <div className="surface-card stack-tight" style={{ padding: 16 }}>
            <span className="badge badge-primary">
              <Star size={14} /> Convocatoria cuidada
            </span>
            <p className="body-copy">Define bien la energia del plan: una portada potente, una descripcion clara y una recompensa que invite a sumarse.</p>
          </div>
          <Button>
            <Save size={18} /> Guardar evento
          </Button>
        </form>
      ) : (
        <section className="surface-panel stack-tight" style={{ padding: 18 }}>
          <h2 className="section-title">Primero unete a un grupo</h2>
          <p className="body-copy">Necesitas pertenecer a un grupo para publicar un evento y empezar a mover check-ins.</p>
        </section>
      )}
    </div>
  );
}
