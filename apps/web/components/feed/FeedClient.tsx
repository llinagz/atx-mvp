"use client";

import type { FeedCheckIn } from "@/features/shared/mock-data";
import { Check, ThumbsDown } from "lucide-react";
import { useState } from "react";

export function FeedClient({ initialItems }: { initialItems: FeedCheckIn[] }) {
  const [items, setItems] = useState(initialItems);
  const [resolved, setResolved] = useState<Record<string, "validado" | "rechazado">>({});

  function vote(id: string, isPositive: boolean) {
    setItems((current) =>
      current.map((item) =>
        item.id === id
          ? {
              ...item,
              positiveVotes: item.positiveVotes + (isPositive ? 1 : 0),
              negativeVotes: item.negativeVotes + (isPositive ? 0 : 1)
            }
          : item
      )
    );
    setResolved((current) => ({ ...current, [id]: isPositive ? "validado" : "rechazado" }));
  }

  return (
    <div className="stack">
      {items.map((item) => (
        <article className="surface-panel stack" style={{ padding: 14 }} key={item.id}>
          <div className="between" style={{ paddingInline: 4 }}>
            <div>
              <span className="eyebrow">{item.crewName}</span>
              <h2 className="section-title">{item.userName}</h2>
              <p className="body-copy">
                {item.eventName} · {item.time}
              </p>
            </div>
            <span className="badge badge-primary">+{item.positiveVotes}</span>
          </div>
          <div className="media-card" style={{ height: 176, minHeight: 176 }}>
            <img src={item.imageUrl} alt={`Check-in de ${item.userName}`} />
            <div className="media-content">
              <span className="badge">Pendiente de crew</span>
            </div>
          </div>
          <div className="stats-grid">
            <button className="btn btn-primary" type="button" onClick={() => vote(item.id, true)} disabled={Boolean(resolved[item.id])}>
              <Check size={18} /> Validar
            </button>
            <button className="btn btn-secondary" type="button" onClick={() => vote(item.id, false)} disabled={Boolean(resolved[item.id])}>
              <ThumbsDown size={18} /> Rechazar
            </button>
          </div>
          {resolved[item.id] ? (
            <p className="body-copy" style={{ color: "var(--secondary)" }}>
              Voto {resolved[item.id]}. La API real mantiene el minimo de 2 votos.
            </p>
          ) : null}
        </article>
      ))}
    </div>
  );
}
