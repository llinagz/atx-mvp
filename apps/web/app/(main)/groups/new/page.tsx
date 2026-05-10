import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { TextArea, TextField } from "@/components/ui/TextField";
import { Camera, Globe2, Rocket } from "lucide-react";

export default function NewGroupPage() {
  return (
    <div className="stack">
      <AppHeader backHref="/groups" />
      <section className="stack-tight">
        <h1 className="screen-title">Forja tu Comunidad</h1>
        <p className="body-copy">Define el pulso de tu proximo grupo de exploracion urbana o aventura al aire libre.</p>
      </section>
      <form className="form-card stack">
        <button className="surface-card stack-tight" style={{ padding: 24, border: 0, color: "var(--on-surface)" }} type="button">
          <Camera color="var(--primary)" />
          <strong>Subir foto de portada</strong>
          <span className="body-copy">JPG o PNG panoramico</span>
        </button>
        <TextField label="Nombre del grupo" placeholder="Cumbres & Cafe" />
        <TextArea label="Descripcion motivadora" placeholder="Que hace unica a esta crew?" />
        <div className="stats-grid">
          <span className="badge badge-secondary">
            <Globe2 size={14} /> Publico
          </span>
          <span className="badge badge-primary">Aventura</span>
        </div>
        <ButtonLink href="/groups">
          <Rocket size={18} /> Crear grupo
        </ButtonLink>
      </form>
    </div>
  );
}
