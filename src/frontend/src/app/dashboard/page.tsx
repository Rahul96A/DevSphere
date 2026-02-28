"use client";

import { useState, useEffect } from "react";
import { Sidebar } from "@/components/layout/Sidebar";
import { WorkspaceCard } from "@/components/workspace/WorkspaceCard";
import { Modal } from "@/components/ui/Modal";
import { Button } from "@/components/ui/Button";
import { api } from "@/lib/api";
import type { Workspace } from "@/lib/types";

export default function DashboardPage() {
  const [workspaces, setWorkspaces] = useState<Workspace[]>([]);
  const [showCreate, setShowCreate] = useState(false);
  const [newName, setNewName] = useState("");
  const [newLang, setNewLang] = useState("javascript");

  useEffect(() => {
    api.get<Workspace[]>("/api/workspaces").then(setWorkspaces).catch(console.error);
  }, []);

  const handleCreate = async () => {
    try {
      const ws = await api.post<Workspace>("/api/workspaces", {
        name: newName,
        language: newLang,
        visibility: "private",
      });
      setWorkspaces((prev) => [ws, ...prev]);
      setShowCreate(false);
      setNewName("");
    } catch (err) {
      console.error(err);
    }
  };

  return (
    <div className="flex h-screen">
      <Sidebar />
      <main className="flex-1 overflow-auto">
        <div className="p-8 max-w-5xl">
          <div className="flex items-center justify-between mb-8">
            <div>
              <h1 className="text-2xl font-bold">Workspaces</h1>
              <p className="text-[var(--muted)] mt-1">Your development environments</p>
            </div>
            <Button onClick={() => setShowCreate(true)}>New Workspace</Button>
          </div>

          {workspaces.length === 0 ? (
            <div className="text-center py-20">
              <p className="text-[var(--muted)] mb-4">No workspaces yet</p>
              <Button onClick={() => setShowCreate(true)}>Create your first workspace</Button>
            </div>
          ) : (
            <div className="grid md:grid-cols-2 lg:grid-cols-3 gap-4">
              {workspaces.map((ws) => (
                <WorkspaceCard key={ws.id} workspace={ws} />
              ))}
            </div>
          )}
        </div>
      </main>

      <Modal open={showCreate} onClose={() => setShowCreate(false)} title="New Workspace">
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-1">Name</label>
            <input
              value={newName}
              onChange={(e) => setNewName(e.target.value)}
              className="w-full bg-[var(--background)] border border-[var(--border)] rounded-lg px-4 py-2.5 text-white focus:outline-none focus:border-[var(--primary)]"
              placeholder="My Project"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">Language</label>
            <select
              value={newLang}
              onChange={(e) => setNewLang(e.target.value)}
              className="w-full bg-[var(--background)] border border-[var(--border)] rounded-lg px-4 py-2.5 text-white focus:outline-none focus:border-[var(--primary)]"
            >
              <option value="javascript">JavaScript</option>
              <option value="typescript">TypeScript</option>
              <option value="python">Python</option>
              <option value="csharp">C#</option>
              <option value="go">Go</option>
              <option value="rust">Rust</option>
            </select>
          </div>
          <div className="flex gap-3 justify-end">
            <Button variant="secondary" onClick={() => setShowCreate(false)}>Cancel</Button>
            <Button onClick={handleCreate} disabled={!newName.trim()}>Create</Button>
          </div>
        </div>
      </Modal>
    </div>
  );
}
