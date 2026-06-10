import { AutoJoinInvite } from "@/components/crew/AutoJoinInvite";
import { ButtonLink } from "@/components/ui/Button";
import { fallbackImage, getInvitePreview } from "@/lib/api";
import { getVerifiedClaims } from "@/lib/supabase/server";
import { CalendarClock, ShieldCheck, Users } from "lucide-react";
import type { Metadata } from "next";

export const metadata: Metadata = {
  referrer: "no-referrer",
  robots: {
    index: false,
    follow: false
  }
};

const statusCopy = {
  Expired: "Esta invitacion ha caducado. Pide a un administrador que genere una nueva.",
  Consumed: "Esta invitacion ya se ha utilizado.",
  Revoked: "Esta invitacion ya no esta activa."
} as const;

export default async function JoinPage({ params }: { params: Promise<{ token: string }> }) {
  const { token } = await params;
  let preview;

  try {
    preview = await getInvitePreview(token);
  } catch {
    return (
      <main className="auth-shell">
        <section className="surface-panel stack" style={{ padding: 24, textAlign: "center" }}>
          <h1 className="screen-title">Invitacion no encontrada</h1>
          <p className="body-copy">El enlace no es valido o ya no existe.</p>
          <ButtonLink href="/login">Ir a ATX</ButtonLink>
        </section>
      </main>
    );
  }

  const claims = await getVerifiedClaims();
  const next = `/join/${encodeURIComponent(token)}`;
  const active = preview.status === "Active";

  return (
    <main className="auth-shell">
      <section className="surface-panel stack invite-landing">
        <img className="invite-group-image" src={preview.groupImageUrl ?? fallbackImage(preview.groupId)} alt={preview.groupName} />
        <span className="badge badge-primary" style={{ width: "fit-content" }}>Invitacion ATX</span>
        <div className="stack-tight">
          <h1 className="screen-title">Unete a {preview.groupName}</h1>
          <p className="body-copy">{preview.invitedBy} te ha invitado a formar parte de este grupo privado.</p>
        </div>
        <div className="stack-tight">
          <p className="cluster body-copy"><Users size={18} /> Entraras como miembro del grupo.</p>
          <p className="cluster body-copy"><CalendarClock size={18} /> El enlace es valido hasta {new Date(preview.expiresAt).toLocaleDateString("es-ES")}.</p>
          <p className="cluster body-copy"><ShieldCheck size={18} /> Solo puede utilizarse una vez.</p>
        </div>

        {!active ? (
          <p className="auth-message">{statusCopy[preview.status as keyof typeof statusCopy]}</p>
        ) : claims ? (
          <AutoJoinInvite token={token} />
        ) : (
          <div className="stack-tight">
            <ButtonLink href={`/register?next=${encodeURIComponent(next)}`}>Crear cuenta y unirme</ButtonLink>
            <ButtonLink href={`/login?next=${encodeURIComponent(next)}`} variant="secondary">Ya tengo cuenta</ButtonLink>
          </div>
        )}
      </section>
    </main>
  );
}
