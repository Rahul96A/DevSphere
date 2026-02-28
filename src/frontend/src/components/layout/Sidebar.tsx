"use client";

import Link from "next/link";
import { useAuth } from "@/hooks/useAuth";

export function Sidebar() {
  const { logout } = useAuth();

  const navItems = [
    { label: "Workspaces", href: "/dashboard", icon: "&#128193;" },
    { label: "Settings", href: "/dashboard/settings", icon: "&#9881;" },
    { label: "Billing", href: "/dashboard/billing", icon: "&#128179;" },
  ];

  return (
    <aside className="w-[var(--sidebar-width)] border-r border-[var(--border)] bg-[var(--card)] flex flex-col h-full">
      <div className="p-4 border-b border-[var(--border)]">
        <Link href="/dashboard" className="flex items-center gap-2">
          <div className="w-8 h-8 rounded-lg bg-[var(--primary)] flex items-center justify-center text-white font-bold">
            D
          </div>
          <span className="font-semibold">DevSphere</span>
        </Link>
      </div>

      <nav className="flex-1 p-3 space-y-1">
        {navItems.map((item) => (
          <Link
            key={item.href}
            href={item.href}
            className="flex items-center gap-3 px-3 py-2 rounded-lg text-sm text-[var(--muted)] hover:text-white hover:bg-[var(--secondary)] transition-colors"
          >
            <span dangerouslySetInnerHTML={{ __html: item.icon }} />
            {item.label}
          </Link>
        ))}
      </nav>

      <div className="p-3 border-t border-[var(--border)]">
        <button
          onClick={logout}
          className="w-full text-left px-3 py-2 rounded-lg text-sm text-[var(--muted)] hover:text-white hover:bg-[var(--secondary)] transition-colors"
        >
          Sign out
        </button>
      </div>
    </aside>
  );
}
