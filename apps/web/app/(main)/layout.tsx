import { BottomNav } from "@/components/layout/BottomNav";
import { getVerifiedClaims } from "@/lib/supabase/server";
import { redirect } from "next/navigation";

export default async function MainLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  const claims = await getVerifiedClaims();
  if (!claims) {
    redirect("/login");
  }

  return (
    <>
      <main className="app-shell">{children}</main>
      <BottomNav />
    </>
  );
}
