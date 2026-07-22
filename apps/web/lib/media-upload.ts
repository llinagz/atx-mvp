"use client";

import { createClient } from "@/lib/supabase/client";

export const mediaBuckets = ["avatars", "crew-images", "event-images", "check-in-images"] as const;
export type MediaBucket = (typeof mediaBuckets)[number];
const maxBytes = 5 * 1024 * 1024;
const extensions: Record<string, string> = { "image/jpeg": "jpg", "image/png": "png", "image/webp": "webp" };

export function validateImageFile(file: File) {
  if (!(file.type in extensions)) throw new Error("Elige una imagen JPG, PNG o WebP.");
  if (file.size > maxBytes) throw new Error("La imagen no puede superar 5 MB.");
}

export async function uploadMedia(file: File, bucket: MediaBucket) {
  validateImageFile(file);
  const supabase = createClient();
  if (!supabase) throw new Error("No se pudo iniciar la subida de imagen.");
  const { data, error: userError } = await supabase.auth.getUser();
  if (userError || !data.user) throw new Error("Tu sesión ha caducado. Vuelve a iniciar sesión.");
  const key = `${data.user.id}/${crypto.randomUUID()}.${extensions[file.type]}`;
  const { error } = await supabase.storage.from(bucket).upload(key, file, { contentType: file.type, upsert: false });
  if (error) throw new Error("No se pudo subir la imagen. Inténtalo de nuevo.");
  return `storage://${bucket}/${key}`;
}
