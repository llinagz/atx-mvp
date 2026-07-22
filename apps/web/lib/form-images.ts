function text(formData: FormData, key: string) {
  const value = formData.get(key);
  return typeof value === "string" ? value.trim() : "";
}

export function imageUrlFromFormData(formData: FormData, fileKey: string, fallbackKey?: string) {
  const state = text(formData, `${fileKey}UploadState`);
  if (state === "uploading") throw new Error("Espera a que termine la subida de la imagen.");
  if (state === "error") throw new Error("Corrige el error de la imagen antes de guardar.");
  const key = text(formData, `${fileKey}Key`);
  if (key) return key;
  const value = formData.get(fileKey);
  if (value instanceof File && value.size > 0) throw new Error("La imagen debe subirse antes de guardar.");

  if (!fallbackKey) {
    return null;
  }

  const fallback = text(formData, fallbackKey);
  return fallback.length > 0 ? fallback : null;
}
