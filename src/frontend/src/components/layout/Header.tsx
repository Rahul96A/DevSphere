"use client";

import { useAuth } from "@/hooks/useAuth";
import { Avatar } from "@/components/ui/Avatar";
import Link from "next/link";

export function Header() {
  const { user } = useAuth();

  return (
    <header className="h-12 border-b border-[var(--border)] bg-[var(--card)] flex items-center justify-between px-4">
      <div className="flex items-center gap-3">
        <Link href="/dashboard" className="flex items-center gap-2">
          <div className="w-6 h-6 rounded bg-[var(--primary)] flex items-center justify-center text-white text-xs font-bold">
            D
          </div>
          <span className="font-semibold text-sm">DevSphere</span>
        </Link>
      </div>

      <div className="flex items-center gap-3">
        {user && (
          <>
            <Link href="/dashboard/settings" className="text-[var(--muted)] hover:text-white text-sm">
              Settings
            </Link>
            <Avatar name={user.displayName || user.email} size="sm" />
          </>
        )}
      </div>
    </header>
  );
}
