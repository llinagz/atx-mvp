import { Buffer } from "node:buffer";

const fallbackMimeType = "image/jpeg";

function text(formData: FormData, key: string) {
  const value = formData.get(key);
  return typeof value === "string" ? value.trim() : "";
}

export async function imageUrlFromFormData(formData: FormData, fileKey: string, fallbackKey?: string) {
  const value = formData.get(fileKey);

  if (value instanceof File && value.size > 0) {
    if (!value.type.startsWith("image/")) {
      throw new Error("El archivo seleccionado debe ser una imagen.");
    }

    const buffer = Buffer.from(await value.arrayBuffer());
    const mimeType = value.type || fallbackMimeType;
    return `data:${mimeType};base64,${buffer.toString("base64")}`;
  }

  if (!fallbackKey) {
    return null;
  }

  const fallback = text(formData, fallbackKey);
  return fallback.length > 0 ? fallback : null;
}
