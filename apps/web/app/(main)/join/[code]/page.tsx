import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { Users } from "lucide-react";

export default async function JoinPage({ params }: { params: Promise<{ code: string }> }) {
  const { code } = await params;

  return (
    <div className="stack">
      <AppHeader backHref="/groups" />
      <section className="surface-panel stack" style={{ padding: 22, textAlign: "center" }}>
        <span className="badge badge-primary" style={{ marginInline: "auto" }}>
          Invitacion ATX
        </span>
        <h1 className="screen-title">Unete a la crew</h1>
        <p className="body-copy">Codigo {code}. En la API real este flujo llama a POST /api/invites/{code}/join.</p>
        <ButtonLink href="/groups">
          <Users size={18} /> Aceptar invitacion
        </ButtonLink>
      </section>
    </div>
  );
}
