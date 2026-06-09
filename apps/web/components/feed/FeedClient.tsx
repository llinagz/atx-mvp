"use client";

import { Button } from "@/components/ui/Button";
import { deleteCheckInAction } from "@/lib/actions";
import { castValidation } from "@/lib/api-client";
import { fallbackImage, formatShortDateTime, type CheckInDto } from "@/lib/api-shared";
import { Check, ThumbsDown, Trash2 } from "lucide-react";
import { useRouter } from "next/navigation";
import { useState, useTransition } from "react";

export function FeedClient({ initialItems, currentUserId }: { initialItems: CheckInDto[]; currentUserId: string }) {
  const [items, setItems] = useState(initialItems);
  const [resolved, setResolved] = useState<Record<string, string>>({});
  const [pendingId, setPendingId] = useState<string | null>(null);
  const [isDeleting, startDeleteTransition] = useTransition();
  const router = useRouter();

  async function vote(id: string, isPositive: boolean) {
    setPendingId(id);
    setResolved((current) => ({ ...current, [id]: "" }));

    try {
      const updated = await castValidation(id, isPositive);
      setItems((current) => current.map((item) => (item.id === id ? updated : item)));
      setResolved((current) => ({ ...current, [id]: isPositive ? "Voto validado" : "Voto rechazado" }));
    } catch (error) {
      setResolved((current) => ({
        ...current,
        [id]: error instanceof Error ? error.message : "No se pudo registrar el voto"
      }));
    } finally {
      setPendingId(null);
    }
  }

  function removeOwnPendingCheckIn(id: string) {
    if (!window.confirm("¿Quieres eliminar este check-in pendiente? Esta accion no se puede deshacer.")) {
      return;
    }

    setPendingId(id);
    setResolved((current) => ({ ...current, [id]: "" }));

    startDeleteTransition(async () => {
      try {
        await deleteCheckInAction(id);
        setItems((current) => current.filter((item) => item.id !== id));
        router.refresh();
      } catch (error) {
        setResolved((current) => ({
          ...current,
          [id]: error instanceof Error ? error.message : "No se pudo eliminar el check-in"
        }));
      } finally {
        setPendingId(null);
      }
    });
  }

  return (
    <div className="stack">
      {items.length === 0 ? (
        <section className="surface-panel stack-tight" style={{ padding: 18 }}>
          <h2 className="section-title">Nada pendiente por validar</h2>
          <p className="body-copy">Cuando otros miembros publiquen check-ins, apareceran aqui.</p>
        </section>
      ) : null}
      {items.map((item) => (
        <article className="surface-panel stack" style={{ padding: 14 }} key={item.id}>
          <div className="between" style={{ paddingInline: 4 }}>
            <div>
              <span className="eyebrow">{item.groupName}</span>
              <h2 className="section-title">{item.username}</h2>
              <p className="body-copy">
                {item.eventName} -{" "}
                {formatShortDateTime(item.createdAt)}
              </p>
            </div>
            <span className="badge badge-primary">+{item.positiveVotes}</span>
          </div>
          <div className="media-card" style={{ height: 176, minHeight: 176 }}>
            <img
              src={item.imageUrl || fallbackImage(item.id)}
              alt={`Check-in de ${item.username}`}
              onError={(event) => {
                event.currentTarget.onerror = null;
                event.currentTarget.src = fallbackImage(item.id);
              }}
            />
            <div className="media-content">
              <span className="badge">{item.status === "Pending" ? "Pendiente del grupo" : item.status}</span>
            </div>
          </div>
          {item.userId === currentUserId ? (
            <div className="stack-tight">
              <p className="body-copy" style={{ color: "var(--secondary)" }}>
                Tu publicacion ya esta visible en Home. Otros miembros del grupo pueden validarla.
              </p>
              {item.status === "Pending" ? (
                <div className="stats-grid">
                  <Button
                    variant="secondary"
                    type="button"
                    onClick={() => removeOwnPendingCheckIn(item.id)}
                    disabled={pendingId === item.id || isDeleting}
                  >
                    <Trash2 size={18} /> Eliminar check-in
                  </Button>
                </div>
              ) : null}
            </div>
          ) : (
            <div className="stats-grid">
              <button className="btn btn-primary" type="button" onClick={() => vote(item.id, true)} disabled={Boolean(resolved[item.id]) || pendingId === item.id}>
                <Check size={18} /> Validar
              </button>
              <button className="btn btn-secondary" type="button" onClick={() => vote(item.id, false)} disabled={Boolean(resolved[item.id]) || pendingId === item.id}>
                <ThumbsDown size={18} /> Rechazar
              </button>
            </div>
          )}
          {resolved[item.id] ? (
            <p className="body-copy" style={{ color: "var(--secondary)" }}>
              {resolved[item.id]}. La API mantiene el minimo de 2 votos.
            </p>
          ) : null}
        </article>
      ))}
    </div>
  );
}
