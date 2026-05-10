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
        <h1 className="screen-title">Unete a la crew</h1>
        <p className="body-copy">Codigo {code}. Al aceptar, la API local unira tu usuario demo si aun no pertenece a la crew.</p>
        <form action={acceptAction}>
          <Button style={{ width: "100%" }}>
            <Users size={18} /> Aceptar invitacion
          </Button>
        </form>
      </section>
    </div>
  );
}
