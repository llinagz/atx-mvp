import { getVerifiedClaims } from "@/lib/supabase/server";
import { redirect } from "next/navigation";

export default async function AuthLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  const claims = await getVerifiedClaims();
  if (claims) {
    redirect("/home");
  }

  return children;
}
