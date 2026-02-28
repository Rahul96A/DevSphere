"use client";

import { Sidebar } from "@/components/layout/Sidebar";
import { Button } from "@/components/ui/Button";
import { useAuth } from "@/hooks/useAuth";

export default function SettingsPage() {
  const { user } = useAuth();

  return (
    <div className="flex h-screen">
      <Sidebar />
      <main className="flex-1 overflow-auto">
        <div className="p-8 max-w-2xl">
          <h1 className="text-2xl font-bold mb-6">Settings</h1>

          <div className="space-y-6">
            <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-6">
              <h2 className="text-lg font-semibold mb-4">Profile</h2>
              <div className="space-y-4">
                <div>
                  <label className="block text-sm font-medium mb-1 text-[var(--muted)]">Email</label>
                  <input
                    value={user?.email || ""}
                    disabled
                    className="w-full bg-[var(--background)] border border-[var(--border)] rounded-lg px-4 py-2.5 text-[var(--muted)]"
                  />
                </div>
                <div>
                  <label className="block text-sm font-medium mb-1 text-[var(--muted)]">Display Name</label>
                  <input
                    defaultValue={user?.displayName || ""}
                    className="w-full bg-[var(--background)] border border-[var(--border)] rounded-lg px-4 py-2.5 text-white focus:outline-none focus:border-[var(--primary)]"
                  />
                </div>
                <Button>Save Changes</Button>
              </div>
            </div>

            <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-6">
              <h2 className="text-lg font-semibold mb-4">AI Provider</h2>
              <div className="space-y-3">
                <label className="flex items-center gap-3 p-3 rounded-lg border border-[var(--border)] cursor-pointer hover:bg-[var(--secondary)]">
                  <input type="radio" name="provider" value="claude" defaultChecked className="accent-[var(--primary)]" />
                  <div>
                    <div className="font-medium text-sm">Claude (Anthropic)</div>
                    <div className="text-xs text-[var(--muted)]">Best for code generation and reasoning</div>
                  </div>
                </label>
                <label className="flex items-center gap-3 p-3 rounded-lg border border-[var(--border)] cursor-pointer hover:bg-[var(--secondary)]">
                  <input type="radio" name="provider" value="openai" className="accent-[var(--primary)]" />
                  <div>
                    <div className="font-medium text-sm">GPT-4o (OpenAI)</div>
                    <div className="text-xs text-[var(--muted)]">Versatile and widely supported</div>
                  </div>
                </label>
                <label className="flex items-center gap-3 p-3 rounded-lg border border-[var(--border)] cursor-pointer hover:bg-[var(--secondary)]">
                  <input type="radio" name="provider" value="ollama" className="accent-[var(--primary)]" />
                  <div>
                    <div className="font-medium text-sm">Ollama (Self-hosted)</div>
                    <div className="text-xs text-[var(--muted)]">Run open-source models locally</div>
                  </div>
                </label>
              </div>
            </div>

            <div className="bg-[var(--card)] border border-[var(--border)] rounded-xl p-6">
              <h2 className="text-lg font-semibold mb-2 text-[var(--destructive)]">Danger Zone</h2>
              <p className="text-sm text-[var(--muted)] mb-4">Permanently delete your account and all data</p>
              <Button variant="destructive">Delete Account</Button>
            </div>
          </div>
        </div>
      </main>
    </div>
  );
}
