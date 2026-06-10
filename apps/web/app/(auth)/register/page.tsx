import { Button } from "@/components/ui/Button";
import { TextField } from "@/components/ui/TextField";
import { googleSignInAction, registerAction } from "@/lib/auth-actions";
import { ArrowRight, Lock, Mail, User } from "lucide-react";
import Link from "next/link";

export default async function RegisterPage({
  searchParams
}: {
  searchParams: Promise<{ message?: string; next?: string }>;
}) {
  const { message, next = "/home" } = await searchParams;

  return (
    <main className="auth-shell">
      <header className="stack-tight" style={{ justifyItems: "center", textAlign: "center" }}>
        <div className="brand-mark">ATX</div>
        <h1 className="hero-title">Crea tu cuenta</h1>
        <p className="body-copy">Unete al pulso urbano de la ciudad.</p>
      </header>

      <form action={registerAction} className="form-card stack">
        <input type="hidden" name="next" value={next} />
        {message ? <p className="auth-message">{message}</p> : null}
        <div className="cluster">
          <User color="var(--secondary)" />
          <TextField label="Nombre completo" name="fullName" placeholder="Marcos Almeria" autoComplete="name" required />
        </div>
        <div className="cluster">
          <Mail color="var(--secondary)" />
          <TextField label="Correo electronico" name="email" type="email" placeholder="tu@email.com" autoComplete="email" required />
        </div>
        <div className="cluster">
          <Lock color="var(--secondary)" />
          <TextField label="Contrasena" name="password" type="password" placeholder="••••••••" autoComplete="new-password" required />
        </div>
        <Button type="submit">
          Registrarse <ArrowRight size={18} />
        </Button>
        <Button formAction={googleSignInAction} formNoValidate variant="secondary">
          Google
        </Button>
      </form>

      <p className="body-copy" style={{ textAlign: "center" }}>
        Ya tienes una cuenta?{" "}
        <Link href={`/login?next=${encodeURIComponent(next)}`} style={{ color: "var(--primary)", fontWeight: 900 }}>
          Inicia sesion
        </Link>
      </p>
    </main>
  );
}
