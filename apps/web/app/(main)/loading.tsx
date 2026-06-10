import { Spinner } from "@/components/ui/Spinner";

export default function Loading() {
  return (
    <div
      className="surface-panel stack"
      style={{
        minHeight: "calc(100dvh - 140px)",
        alignContent: "center",
        justifyItems: "center",
        padding: 28,
        textAlign: "center"
      }}
    >
      <Spinner size="lg" label="Cargando contenido" style={{ color: "var(--primary)" }} />
      <div className="stack-tight" style={{ justifyItems: "center" }}>
        <span className="badge badge-primary">ATX</span>
        <h1 className="section-title">Cargando...</h1>
        <p className="body-copy">Estamos preparando la siguiente pantalla para ti.</p>
      </div>
    </div>
  );
}
