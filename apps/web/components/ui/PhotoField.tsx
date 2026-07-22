"use client";

import type { ComponentPropsWithoutRef } from "react";
import { useRef, useState } from "react";
import { type MediaBucket, uploadMedia } from "@/lib/media-upload";

type PhotoFieldProps = Omit<ComponentPropsWithoutRef<"input">, "type" | "accept"> & {
  label: string;
  hint?: string;
  bucket: MediaBucket;
};

export function PhotoField({ label, hint, id, bucket, ...props }: PhotoFieldProps) {
  const inputId = id ?? label.toLowerCase().replace(/\s+/g, "-");
  const inputRef = useRef<HTMLInputElement>(null);
  const [state, setState] = useState<"idle" | "uploading" | "success" | "error">("idle");
  const [key, setKey] = useState("");
  const [error, setError] = useState("");

  async function onChange() {
    const file = inputRef.current?.files?.[0];
    if (!file) return;
    setState("uploading");
    setError("");
    try {
      setKey(await uploadMedia(file, bucket));
      setState("success");
    } catch (uploadError) {
      setKey("");
      setState("error");
      setError(uploadError instanceof Error ? uploadError.message : "No se pudo subir la imagen.");
    }
  }

  return (
    <div className="field">
      <label htmlFor={inputId}>{label}</label>
      <input ref={inputRef} accept="image/jpeg,image/png,image/webp" className="input" id={inputId} type="file" {...props} onChange={onChange} disabled={state === "uploading" || state === "success"} />
      <input name={`${props.name}Key`} type="hidden" value={key} />
      <input name={`${props.name}UploadState`} type="hidden" value={state} />
      {state === "uploading" ? <p className="body-copy">Subiendo imagen…</p> : null}
      {state === "success" ? <p className="body-copy">Imagen lista para guardar.</p> : null}
      {state === "error" ? <p className="body-copy" role="alert">{error}</p> : null}
      {hint ? <p className="body-copy">{hint} Máximo 5 MB; JPG, PNG o WebP.</p> : null}
    </div>
  );
}
