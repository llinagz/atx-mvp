import { ButtonLink } from "@/components/ui/Button";
import { TextField } from "@/components/ui/TextField";
import Link from "next/link";

export default function LoginPage() {
  return (
    <main className="auth-shell">
      <header className="stack-tight" style={{ justifyItems: "center", textAlign: "center" }}>
        <div className="brand-mark">ATX</div>
        <h1 className="hero-title">Bienvenido de nuevo</h1>
        <p className="body-copy">Explora el pulso urbano y la naturaleza.</p>
      </header>

      <section className="form-card stack">
        <TextField label="Email" type="email" placeholder="tu@email.com" />
        <div className="stack-tight">
          <div className="between">
            <span className="eyebrow">Contrasena</span>
            <Link href="/login" className="eyebrow muted">
              Olvidaste la clave?
            </Link>
          </div>
          <input className="input" type="password" placeholder="••••••••" aria-label="Contrasena" />
        </div>
        <ButtonLink href="/home">Iniciar sesion</ButtonLink>
        <div className="between muted" style={{ justifyContent: "center", gap: 12 }}>
          <span style={{ height: 1, flex: 1, background: "rgba(116,117,120,0.16)" }} />
          <span className="eyebrow muted">O continua con</span>
          <span style={{ height: 1, flex: 1, background: "rgba(116,117,120,0.16)" }} />
        </div>
        <ButtonLink href="/home" variant="secondary">
          G Entrar con Google
        </ButtonLink>
      </section>

      <p className="body-copy" style={{ textAlign: "center" }}>
        No tienes usuario?{" "}
        <Link href="/register" style={{ color: "var(--primary)", fontWeight: 900 }}>
          Crear cuenta
        </Link>
      </p>
    </main>
  );
}
