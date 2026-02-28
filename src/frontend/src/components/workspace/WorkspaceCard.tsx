import Link from "next/link";
import type { Workspace } from "@/lib/types";

export function WorkspaceCard({ workspace }: { workspace: Workspace }) {
  const statusColors: Record<string, string> = {
    Running: "bg-green-500",
    Stopped: "bg-gray-500",
    Creating: "bg-yellow-500",
    Error: "bg-red-500",
  };

  return (
    <Link
      href={`/workspace/${workspace.id}`}
      className="block bg-[var(--card)] border border-[var(--border)] rounded-xl p-5 hover:border-[var(--primary)] transition-colors"
    >
      <div className="flex items-start justify-between mb-3">
        <h3 className="font-semibold">{workspace.name}</h3>
        <span className={`w-2 h-2 rounded-full mt-1.5 ${statusColors[workspace.status] || "bg-gray-500"}`} />
      </div>
      <div className="flex items-center gap-3 text-xs text-[var(--muted)]">
        {workspace.language && (
          <span className="bg-[var(--secondary)] px-2 py-0.5 rounded">{workspace.language}</span>
        )}
        <span>{workspace.visibility}</span>
        <span>{new Date(workspace.createdAt).toLocaleDateString()}</span>
      </div>
    </Link>
  );
}
