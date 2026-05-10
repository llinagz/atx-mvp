import { Bell, ChevronLeft, Settings } from "lucide-react";
import Link from "next/link";

export function AppHeader({
  backHref,
  settingsHref
}: {
  backHref?: string;
  settingsHref?: string;
}) {
  return (
    <header className="between" style={{ marginBottom: 26 }}>
      <div className="cluster">
        {backHref ? (
          <Link href={backHref} className="icon-button" aria-label="Volver">
            <ChevronLeft size={22} />
          </Link>
        ) : (
          <div className="brand-mark" style={{ width: 48, height: 48, borderRadius: 16, fontSize: "1.15rem" }}>
            ATX
          </div>
        )}
        {backHref ? <strong>ATX</strong> : null}
      </div>
      <div className="cluster">
        {settingsHref ? (
          <Link href={settingsHref} className="icon-button" aria-label="Configurar">
            <Settings size={20} />
          </Link>
        ) : null}
        <button className="icon-button" aria-label="Notificaciones" type="button">
          <Bell size={20} />
        </button>
      </div>
    </header>
  );
}
