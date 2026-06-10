import { Button } from "@/components/ui/Button";
import { TextField } from "@/components/ui/TextField";
import { googleSignInAction, loginAction } from "@/lib/auth-actions";
import Link from "next/link";

export default async function LoginPage({
  searchParams
}: {
  searchParams: Promise<{ message?: string; next?: string }>;
}) {
  const { message, next = "/home" } = await searchParams;

  return (
    <main className="auth-shell">
      <header className="stack-tight" style={{ justifyItems: "center", textAlign: "center" }}>
        <div className="brand-mark">ATX</div>
        <h1 className="hero-title">Bienvenido de nuevo</h1>
        <p className="body-copy">Explora el pulso urbano y la naturaleza.</p>
      </header>

      <form action={loginAction} className="form-card stack">
        <input type="hidden" name="next" value={next} />
        {message ? <p className="auth-message">{message}</p> : null}
        <TextField label="Email" name="email" type="email" placeholder="tu@email.com" autoComplete="email" required />
        <div className="stack-tight">
          <div className="between">
            <span className="eyebrow">Contrasena</span>
            <Link href="/login" className="eyebrow muted">
              Olvidaste la clave?
            </Link>
          </div>
          <input className="input" name="password" type="password" placeholder="••••••••" aria-label="Contrasena" autoComplete="current-password" required />
        </div>
        <Button type="submit">Iniciar sesion</Button>
        <div className="between muted" style={{ justifyContent: "center", gap: 12 }}>
          <span style={{ height: 1, flex: 1, background: "rgba(116,117,120,0.16)" }} />
          <span className="eyebrow muted">O continua con</span>
          <span style={{ height: 1, flex: 1, background: "rgba(116,117,120,0.16)" }} />
        </div>
        <Button formAction={googleSignInAction} formNoValidate variant="secondary">
          G Entrar con Google
        </Button>
      </form>

      <p className="body-copy" style={{ textAlign: "center" }}>
        No tienes usuario?{" "}
        <Link href={`/register?next=${encodeURIComponent(next)}`} style={{ color: "var(--primary)", fontWeight: 900 }}>
          Crear cuenta
        </Link>
      </p>
    </main>
  );
}
