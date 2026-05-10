import { BottomNav } from "@/components/layout/BottomNav";

export default function MainLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return (
    <>
      <main className="app-shell">{children}</main>
      <BottomNav />
    </>
  );
}
