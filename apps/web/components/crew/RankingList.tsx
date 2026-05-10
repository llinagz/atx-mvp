import { members } from "@/features/shared/mock-data";
import { Medal } from "lucide-react";

export function RankingList() {
  return (
    <section className="surface-panel stack" style={{ padding: 18 }}>
      <div className="between">
        <h2 className="section-title">Ranking del Crew</h2>
        <span className="badge badge-primary">
          <Medal size={15} /> Elite
        </span>
      </div>
      {members.map((member, index) => (
        <div className="between surface-card" style={{ padding: 14, borderRadius: 16 }} key={member.name}>
          <div className="cluster">
            <strong style={{ color: index === 0 ? "var(--tertiary)" : "var(--on-muted)", width: 26 }}>#{index + 1}</strong>
            <div>
              <strong>{member.name}</strong>
              <p className="body-copy">{member.label}</p>
            </div>
          </div>
          <span className="badge">{member.points.toLocaleString("es-ES")} pts</span>
        </div>
      ))}
    </section>
  );
}
