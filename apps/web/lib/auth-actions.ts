"use server";

import { createClient } from "@/lib/supabase/server";
import { getOAuthRedirectTo } from "@/lib/auth-redirect";
import { headers } from "next/headers";
import { redirect } from "next/navigation";

function text(formData: FormData, key: string) {
  const value = formData.get(key);
  return typeof value === "string" ? value.trim() : "";
}

function redirectWithMessage(path: string, message: string): never {
  redirect(`${path}?message=${encodeURIComponent(message)}`);
}

async function requireSupabase() {
  const supabase = await createClient();
  if (!supabase) {
    redirectWithMessage("/login", "Configura NEXT_PUBLIC_SUPABASE_URL y la publishable key de Supabase.");
  }

  return supabase;
}

export async function loginAction(formData: FormData) {
  const supabase = await requireSupabase();
  const email = text(formData, "email");
  const password = text(formData, "password");

  const { error } = await supabase.auth.signInWithPassword({ email, password });
  if (error) {
    redirectWithMessage("/login", error.message);
  }

  redirect("/home");
}

export async function registerAction(formData: FormData) {
  const supabase = await requireSupabase();
  const fullName = text(formData, "fullName");
  const email = text(formData, "email");
  const password = text(formData, "password");
  const requestHeaders = await headers();

  const { data, error } = await supabase.auth.signUp({
    email,
    password,
    options: {
      data: { full_name: fullName },
      emailRedirectTo: getOAuthRedirectTo(requestHeaders, "/home")
    }
  });

  if (error) {
    redirectWithMessage("/register", error.message);
  }

  if (data.session) {
    redirect("/home");
  }

  redirectWithMessage("/login", "Revisa tu correo para confirmar la cuenta antes de iniciar sesion.");
}

export async function googleSignInAction() {
  const supabase = await requireSupabase();
  const requestHeaders = await headers();
  const { data, error } = await supabase.auth.signInWithOAuth({
    provider: "google",
    options: {
      redirectTo: getOAuthRedirectTo(requestHeaders, "/home")
    }
  });

  if (error || !data.url) {
    redirectWithMessage("/login", error?.message ?? "No se pudo iniciar sesion con Google.");
  }

  redirect(data.url);
}

export async function logoutAction() {
  const supabase = await createClient();
  await supabase?.auth.signOut();
  redirect("/login");
}
