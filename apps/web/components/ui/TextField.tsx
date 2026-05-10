import type { ComponentPropsWithoutRef } from "react";

type TextFieldProps = ComponentPropsWithoutRef<"input"> & {
  label: string;
};

export function TextField({ label, id, ...props }: TextFieldProps) {
  const inputId = id ?? label.toLowerCase().replace(/\s+/g, "-");

  return (
    <div className="field">
      <label htmlFor={inputId}>{label}</label>
      <input className="input" id={inputId} {...props} />
    </div>
  );
}

type TextAreaProps = ComponentPropsWithoutRef<"textarea"> & {
  label: string;
};

export function TextArea({ label, id, ...props }: TextAreaProps) {
  const inputId = id ?? label.toLowerCase().replace(/\s+/g, "-");

  return (
    <div className="field">
      <label htmlFor={inputId}>{label}</label>
      <textarea className="textarea" id={inputId} {...props} />
    </div>
  );
}
