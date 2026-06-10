import type { ComponentPropsWithoutRef } from "react";

type SpinnerProps = Omit<ComponentPropsWithoutRef<"span">, "children"> & {
  size?: "sm" | "md" | "lg";
  label?: string;
};

export function Spinner({ size = "md", label = "Cargando", className = "", ...props }: SpinnerProps) {
  const rootClassName = ["spinner-root", className].filter(Boolean).join(" ");

  return (
    <span className={rootClassName} role="status" aria-live="polite" {...props}>
      <span aria-hidden="true" className={`spinner spinner-${size}`} />
      <span className="sr-only">{label}</span>
    </span>
  );
}
