import Link from "next/link";
import type { ComponentPropsWithoutRef, ReactNode } from "react";
import { Spinner } from "./Spinner";

type ButtonProps = ComponentPropsWithoutRef<"button"> & {
  variant?: "primary" | "secondary" | "ghost";
  loading?: boolean;
  loadingText?: string;
};

export function Button({
  variant = "primary",
  className = "",
  loading = false,
  loadingText,
  children,
  disabled,
  ...props
}: ButtonProps) {
  const content = loading ? loadingText ?? children : children;

  return (
    <button className={`btn btn-${variant} ${className}`} disabled={disabled || loading} aria-busy={loading} {...props}>
      {loading ? <Spinner size="sm" label={typeof content === "string" ? content : "Cargando"} /> : null}
      {content}
    </button>
  );
}

export function ButtonLink({
  href,
  variant = "primary",
  className = "",
  children
}: {
  href: string;
  variant?: "primary" | "secondary" | "ghost";
  className?: string;
  children: ReactNode;
}) {
  return (
    <Link className={`btn btn-${variant} ${className}`} href={href}>
      {children}
    </Link>
  );
}
