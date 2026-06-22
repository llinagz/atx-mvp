"use client";

import { fallbackImage, roleLabel, type GroupDto } from "@/lib/api-shared";
import { ArrowRight, Crown, Users } from "lucide-react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { type MouseEvent, useState, useTransition } from "react";
import { Spinner } from "../ui/Spinner";

export function CrewCardContent({ crew, loading = false }: { crew: GroupDto; loading?: boolean }) {
  const label = roleLabel(crew.role);

  return (
    <>
      <div className="media-card" style={{ minHeight: 176 }}>
        <img src={crew.imageUrl ?? fallbackImage(crew.id)} alt={crew.name} />
        <div className="media-content stack-tight">
          <span className={`badge ${crew.role === "Creator" ? "badge-primary" : "badge-secondary"}`}>
            {crew.role === "Creator" ? <Crown size={14} /> : <Users size={14} />} {label}
          </span>
          <h2 className="section-title">{crew.name}</h2>
          <p className="body-copy">
            {crew.memberCount} miembros - {crew.activeEventCount} eventos activos
          </p>
        </div>
      </div>
      <div className="between crew-card-affordance-row" style={{ paddingInline: 4 }}>
        <span className="badge badge-primary">+{crew.totalPoints.toLocaleString("es-ES")} PTS</span>
        {loading ? (
          <span className="crew-card-affordance" aria-hidden="true">
            <Spinner size="sm" label="Entrando en el grupo..." />
          </span>
        ) : (
          <span className="crew-card-affordance" aria-hidden="true">
            <ArrowRight color="var(--primary)" />
          </span>
        )}
      </div>
    </>
  );
}

export function CrewCard({ crew }: { crew: GroupDto }) {
  const href = `/groups/${crew.id}`;
  const router = useRouter();
  const [hasRequestedNavigation, setHasRequestedNavigation] = useState(false);
  const [isPending, startTransition] = useTransition();
  const loading = hasRequestedNavigation || isPending;

  function handleClick(event: MouseEvent<HTMLAnchorElement>) {
    if (
      loading ||
      event.defaultPrevented ||
      event.button !== 0 ||
      event.metaKey ||
      event.ctrlKey ||
      event.shiftKey ||
      event.altKey
    ) {
      if (loading) {
        event.preventDefault();
      }

      return;
    }

    event.preventDefault();
    setHasRequestedNavigation(true);
    startTransition(() => {
      router.push(href);
    });
  }

  return (
    <Link
      href={href}
      className="surface-panel stack crew-card-link"
      style={{ padding: 14 }}
      aria-busy={loading}
      onClick={handleClick}
    >
      <CrewCardContent crew={crew} loading={loading} />
      {loading ? <span className="sr-only">Entrando en el grupo...</span> : null}
    </Link>
  );
}
