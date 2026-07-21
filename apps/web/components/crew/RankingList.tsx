import { fallbackImage, roleLabel, type GroupMemberDto } from "@/lib/api";
import { Medal } from "lucide-react";

export function RankingList({ members }: { members: GroupMemberDto[] }) {
  return (
    <section className="surface-panel stack" style={{ padding: 18 }}>
      <div className="between">
        <h2 className="section-title">Ranking del grupo</h2>
        <span className="badge badge-primary">
          <Medal size={15} /> Elite
        </span>
      </div>
      {members.map((member, index) => (
        <div className="between surface-card" style={{ padding: 14, borderRadius: 16 }} key={member.userId}>
          <div className="cluster">
            <strong style={{ color: index === 0 ? "var(--tertiary)" : "var(--on-muted)", width: 26 }}>#{index + 1}</strong>
            <img
              className="ranking-avatar"
              src={member.avatarUrl ?? fallbackImage(member.userId)}
              alt={`Foto de perfil de ${member.username}`}
            />
            <div>
              <strong>{member.username}</strong>
              <p className="body-copy">{roleLabel(member.role)}</p>
            </div>
          </div>
          <span className="badge">{member.totalPoints.toLocaleString("es-ES")} pts</span>
        </div>
      ))}
    </section>
  );
}
