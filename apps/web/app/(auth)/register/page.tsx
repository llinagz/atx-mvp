import { ButtonLink } from "@/components/ui/Button";
import { TextField } from "@/components/ui/TextField";
import { ArrowRight, Lock, Mail, User } from "lucide-react";
import Link from "next/link";

export default function RegisterPage() {
  return (
    <main className="auth-shell">
      <header className="stack-tight" style={{ justifyItems: "center", textAlign: "center" }}>
        <div className="brand-mark">ATX</div>
        <h1 className="hero-title">Crea tu cuenta</h1>
        <p className="body-copy">Unete al pulso urbano de la ciudad.</p>
      </header>

      <section className="form-card stack">
        <div className="cluster">
          <User color="var(--secondary)" />
          <TextField label="Nombre completo" placeholder="Marcos Almeria" />
        </div>
        <div className="cluster">
          <Mail color="var(--secondary)" />
          <TextField label="Correo electronico" type="email" placeholder="tu@email.com" />
        </div>
        <div className="cluster">
          <Lock color="var(--secondary)" />
          <TextField label="Contrasena" type="password" placeholder="••••••••" />
        </div>
        <ButtonLink href="/home">
          Registrarse <ArrowRight size={18} />
        </ButtonLink>
        <ButtonLink href="/home" variant="secondary">
          Google
        </ButtonLink>
      </section>

      <p className="body-copy" style={{ textAlign: "center" }}>
        Ya tienes una cuenta?{" "}
        <Link href="/login" style={{ color: "var(--primary)", fontWeight: 900 }}>
          Inicia sesion
        </Link>
      </p>
    </main>
  );
}
