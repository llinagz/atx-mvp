import { AppHeader } from "@/components/layout/AppHeader";
import { Button } from "@/components/ui/Button";
import { PhotoField } from "@/components/ui/PhotoField";
import { TextArea, TextField } from "@/components/ui/TextField";
import { createGroupAction } from "@/lib/actions";
import { Camera, Globe2, Rocket } from "lucide-react";

export default function NewGroupPage() {
  return (
    <div className="stack">
      <AppHeader backHref="/groups" />
      <section className="stack-tight">
        <h1 className="screen-title">Forja tu Comunidad</h1>
        <p className="body-copy">Define el pulso de tu proximo grupo de exploracion urbana o aventura al aire libre.</p>
      </section>
      <form action={createGroupAction} className="form-card stack">
        <div className="surface-card stack-tight" style={{ padding: 24, color: "var(--on-surface)" }}>
          <Camera color="var(--primary)" />
          <strong>Foto de portada</strong>
          <span className="body-copy">Elige una fotografia desde tu dispositivo.</span>
        </div>
        <PhotoField label="Foto de portada" name="imageFile" hint="Formatos de imagen habituales, como JPG, PNG o WebP." />
        <TextField label="Nombre del grupo" name="name" placeholder="Cumbres & Cafe" required />
        <TextArea label="Descripcion motivadora" name="description" placeholder="Que hace unico a este grupo?" />
        <div className="stats-grid">
          <span className="badge badge-secondary">
            <Globe2 size={14} /> Circulo privado
          </span>
          <span className="badge badge-primary">Aventura</span>
        </div>
        <Button>
          <Rocket size={18} /> Crear grupo
        </Button>
      </form>
    </div>
  );
}
