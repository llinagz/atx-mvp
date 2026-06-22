"use client";

import { Button } from "@/components/ui/Button";
import { deleteCheckInAction } from "@/lib/actions";
import { castValidation, withdrawValidation } from "@/lib/api-client";
import { fallbackImage, formatShortDateTime, type CheckInDto } from "@/lib/api-shared";
import { getFeedValidationAction } from "@/lib/feed-validation";
import { Check, Trash2, Undo2 } from "lucide-react";
import { useRouter } from "next/navigation";
import { useState, useTransition } from "react";

export function FeedClient({ initialItems, currentUserId }: { initialItems: CheckInDto[]; currentUserId: string }) {
  const [items, setItems] = useState(initialItems);
  const [resolved, setResolved] = useState<Record<string, string>>({});
  const [pendingState, setPendingState] = useState<{ id: string; action: "approve" | "withdraw" | "delete" } | null>(null);
  const [isDeleting, startDeleteTransition] = useTransition();
  const router = useRouter();

  async function vote(id: string) {
    setPendingState({ id, action: "approve" });
    setResolved((current) => ({ ...current, [id]: "" }));

    try {
      const updated = await castValidation(id, true);
      setItems((current) => current.map((item) => (item.id === id ? updated : item)));
      setResolved((current) => ({ ...current, [id]: "Voto validado" }));
    } catch (error) {
      setResolved((current) => ({
        ...current,
        [id]: error instanceof Error ? error.message : "No se pudo registrar el voto"
      }));
    } finally {
      setPendingState(null);
    }
  }

  async function removeVote(id: string) {
    setPendingState({ id, action: "withdraw" });
    setResolved((current) => ({ ...current, [id]: "" }));

    try {
      const updated = await withdrawValidation(id);
      setItems((current) => current.map((item) => (item.id === id ? updated : item)));
      setResolved((current) => ({ ...current, [id]: "Voto retirado" }));
    } catch (error) {
      setResolved((current) => ({
        ...current,
        [id]: error instanceof Error ? error.message : "No se pudo retirar el voto"
      }));
    } finally {
      setPendingState(null);
    }
  }

  function removeOwnPendingCheckIn(id: string) {
    if (!window.confirm("Quieres eliminar este check-in pendiente? Esta accion no se puede deshacer.")) {
      return;
    }

    setPendingState({ id, action: "delete" });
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
        setPendingState(null);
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
      {items.map((item) => {
        const validationAction = getFeedValidationAction(item, currentUserId);

        return (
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
                  Tu publicacion ya esta visible en Home. Los administradores y/o el credor pueden validarla.
                </p>
                {item.status === "Pending" ? (
                  <div className="stats-grid">
                    <Button
                      variant="secondary"
                      type="button"
                      onClick={() => removeOwnPendingCheckIn(item.id)}
                      disabled={isDeleting}
                      loading={pendingState?.id === item.id && pendingState.action === "delete"}
                      loadingText="Eliminando..."
                    >
                      <Trash2 size={18} /> Eliminar check-in
                    </Button>
                  </div>
                ) : null}
              </div>
            ) : validationAction === "vote" ? (
              <div className="stats-grid">
                <Button
                  type="button"
                  onClick={() => vote(item.id)}
                  disabled={pendingState?.id === item.id}
                  loading={pendingState?.id === item.id && pendingState.action === "approve"}
                  loadingText="Validando..."
                >
                  <Check size={18} /> Validar
                </Button>
              </div>
            ) : validationAction === "withdraw" ? (
              <div className="stats-grid">
                <Button
                  variant="secondary"
                  type="button"
                  onClick={() => removeVote(item.id)}
                  disabled={pendingState?.id === item.id}
                  loading={pendingState?.id === item.id && pendingState.action === "withdraw"}
                  loadingText="Retirando..."
                >
                  <Undo2 size={18} /> Retirar voto
                </Button>
              </div>
            ) : null}
            {resolved[item.id] ? (
              <p className="body-copy" style={{ color: "var(--secondary)" }}>
                {resolved[item.id]}. La API mantiene el minimo de 2 votos.
              </p>
            ) : null}
          </article>
        );
      })}
    </div>
  );
}
