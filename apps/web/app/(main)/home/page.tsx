import { AppHeader } from "@/components/layout/AppHeader";
import { ButtonLink } from "@/components/ui/Button";
import { FeedClient } from "@/components/feed/FeedClient";
import { feedCheckIns } from "@/features/shared/mock-data";
import { Plus } from "lucide-react";

export default function HomePage() {
  return (
    <div className="stack">
      <AppHeader />
      <section className="stack-tight">
        <h1 className="screen-title">
          Lo que vivas,
          <br />
          <span style={{ color: "var(--primary)" }}>cuenta.</span>
        </h1>
        <p className="body-copy">Feed de actividad para validar experiencias reales de tus crews.</p>
      </section>
      <FeedClient initialItems={feedCheckIns} />
      <ButtonLink href="/checkins" className="fab" aria-label="Nuevo check-in">
        <Plus />
      </ButtonLink>
    </div>
  );
}
