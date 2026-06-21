import { FeedClient } from "@/components/feed/FeedClient";
import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { getFeedCheckIns, getMe, getMyGroups } from "@/lib/api";
import { Plus, PlusCircle, Users } from "lucide-react";
import Image from "next/image";

export const dynamic = "force-dynamic";
export const revalidate = 0;

export default async function HomePage() {
  try {
    const [feedCheckIns, groups, me] = await Promise.all([getFeedCheckIns(), getMyGroups(), getMe()]);
    const hasGroups = groups.length > 0;

    return (
      <div className="stack">
        <AppHeader />
        <section className="stack-tight">
          <h1 className="screen-title">
            Lo que vivas,
            <br />
            <span style={{ color: "var(--primary)" }}>cuenta.</span>
          </h1>
          <p className="body-copy">Feed de actividad para validar experiencias reales de tus grupos.</p>
        </section>
        {hasGroups ? <FeedClient initialItems={feedCheckIns} currentUserId={me.id} /> : <HomeOnboardingEmptyState />}
        {hasGroups ? (
          <ButtonLink href="/checkins" className="fab" aria-label="Nuevo check-in">
            <Plus />
          </ButtonLink>
        ) : null}
      </div>
    );
  } catch (error) {
    if (!isHomeDataError(error)) {
      throw error;
    }

    console.error("[home] Failed to load home data", error);

    return (
      <div className="stack">
        <AppHeader />
        <section className="surface-panel stack">
          <h1 className="section-title">No pudimos cargar tu Home</h1>
          <p className="body-copy">
            La sesion esta bien, pero la API no respondio a tiempo o devolvio un error al cargar tu actividad.
          </p>
          <div className="cluster">
            <ButtonLink href="/home">Reintentar</ButtonLink>
            <ButtonLink href="/login" variant="secondary">
              Volver a iniciar sesion
            </ButtonLink>
          </div>
        </section>
      </div>
    );
  }
}

function isHomeDataError(error: unknown) {
  return error instanceof Error && (error.message.startsWith("ATX API error") || error.message.includes("fetch failed"));
}

function HomeOnboardingEmptyState() {
  return (
    <section className="surface-panel home-onboarding stack">
      <div className="home-onboarding-media">
        <Image
          src="/onboarding/create-group.png"
          alt="Amigos preparando un grupo privado de aventuras en ATX"
          width={1024}
          height={1536}
          priority
          sizes="(min-width: 480px) 444px, calc(100vw - 72px)"
        />
      </div>
      <div className="stack-tight">
        <span className="badge badge-secondary">
          <Users size={14} /> Empieza en grupo
        </span>
        <h2 className="section-title">Crea tu primer grupo y enciende el juego</h2>
        <p className="body-copy">
          Invita a tus amigos, proponed planes reales y convertid cada check-in en puntos, ranking y recuerdos compartidos.
        </p>
      </div>
      <ButtonLink href="/groups/new">
        <PlusCircle size={18} /> Crear mi primer grupo
      </ButtonLink>
    </section>
  );
}
