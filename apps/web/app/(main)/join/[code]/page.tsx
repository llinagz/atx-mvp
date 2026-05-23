import { AppHeader } from "@/components/layout/AppHeader";
import { Button } from "@/components/ui/Button";
import { joinInviteAction } from "@/lib/actions";
import { Users } from "lucide-react";

export default async function JoinPage({ params }: { params: Promise<{ code: string }> }) {
  const { code } = await params;
  const acceptAction = joinInviteAction.bind(null, code);

  return (
    <div className="stack">
      <AppHeader backHref="/groups" />
      <section className="surface-panel stack" style={{ padding: 22, textAlign: "center" }}>
        <span className="badge badge-primary" style={{ marginInline: "auto" }}>
          Invitacion ATX
        </span>
        <h1 className="screen-title">Unete al grupo</h1>
        <p className="body-copy">Codigo {code}. En cuanto aceptes, entraras en el grupo y podras empezar a compartir experiencias con tu gente.</p>
        <form action={acceptAction}>
          <Button style={{ width: "100%" }}>
            <Users size={18} /> Aceptar invitacion
          </Button>
        </form>
      </section>
    </div>
  );
}
