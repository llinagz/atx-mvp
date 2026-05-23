"use client";

import { CalendarCheck, Home, MapPin, User, Users } from "lucide-react";
import Link from "next/link";
import { usePathname } from "next/navigation";

const items = [
  { href: "/home", label: "Home", icon: Home },
  { href: "/groups", label: "Grupos", icon: Users },
  { href: "/checkins", label: "Check-In", icon: MapPin },
  { href: "/events", label: "Eventos", icon: CalendarCheck },
  { href: "/profile", label: "Perfil", icon: User }
];

export function BottomNav() {
  const pathname = usePathname() ?? "";

  return (
    <nav className="bottom-nav" aria-label="Navegacion principal">
      {items.map((item) => {
        const Icon = item.icon;
        const active = pathname === item.href || pathname.startsWith(`${item.href}/`);

        return (
          <Link className={`nav-item ${active ? "active" : ""}`} href={item.href} key={item.href}>
            <Icon aria-hidden="true" />
            <span>{item.label}</span>
          </Link>
        );
      })}
    </nav>
  );
}
