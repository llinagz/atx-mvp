import type { ComponentPropsWithoutRef } from "react";

type PhotoFieldProps = Omit<ComponentPropsWithoutRef<"input">, "type" | "accept"> & {
  label: string;
  hint?: string;
};

export function PhotoField({ label, hint, id, ...props }: PhotoFieldProps) {
  const inputId = id ?? label.toLowerCase().replace(/\s+/g, "-");

  return (
    <div className="field">
      <label htmlFor={inputId}>{label}</label>
      <input accept="image/*" className="input" id={inputId} type="file" {...props} />
      {hint ? <p className="body-copy">{hint}</p> : null}
    </div>
  );
}
