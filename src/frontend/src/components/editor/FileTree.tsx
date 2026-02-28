"use client";

import type { WorkspaceFile } from "@/lib/types";

interface FileTreeProps {
  files: WorkspaceFile[];
  activeFilePath: string | null;
  onFileSelect: (path: string) => void;
}

interface TreeNode {
  name: string;
  path: string;
  isFile: boolean;
  children: TreeNode[];
}

function buildTree(files: WorkspaceFile[]): TreeNode[] {
  const root: TreeNode[] = [];

  for (const file of files) {
    const parts = file.path.split("/");
    let current = root;

    for (let i = 0; i < parts.length; i++) {
      const name = parts[i];
      const isFile = i === parts.length - 1;
      const existing = current.find((n) => n.name === name);

      if (existing) {
        current = existing.children;
      } else {
        const node: TreeNode = {
          name,
          path: parts.slice(0, i + 1).join("/"),
          isFile,
          children: [],
        };
        current.push(node);
        current = node.children;
      }
    }
  }

  return root;
}

function TreeItem({ node, activeFilePath, onFileSelect, depth = 0 }: {
  node: TreeNode;
  activeFilePath: string | null;
  onFileSelect: (path: string) => void;
  depth?: number;
}) {
  const isActive = node.path === activeFilePath;

  return (
    <div>
      <button
        onClick={() => node.isFile && onFileSelect(node.path)}
        className={`w-full text-left px-2 py-1 text-sm flex items-center gap-1.5 rounded hover:bg-[var(--secondary)] transition-colors ${
          isActive ? "bg-[var(--secondary)] text-white" : "text-[var(--muted)]"
        }`}
        style={{ paddingLeft: `${depth * 16 + 8}px` }}
      >
        <span className="text-xs">{node.isFile ? "&#128196;" : "&#128193;"}</span>
        {node.name}
      </button>
      {node.children
        .sort((a, b) => (a.isFile === b.isFile ? a.name.localeCompare(b.name) : a.isFile ? 1 : -1))
        .map((child) => (
          <TreeItem key={child.path} node={child} activeFilePath={activeFilePath} onFileSelect={onFileSelect} depth={depth + 1} />
        ))}
    </div>
  );
}

export function FileTree({ files, activeFilePath, onFileSelect }: FileTreeProps) {
  const tree = buildTree(files);

  return (
    <div className="py-2">
      {tree
        .sort((a, b) => (a.isFile === b.isFile ? a.name.localeCompare(b.name) : a.isFile ? 1 : -1))
        .map((node) => (
          <TreeItem key={node.path} node={node} activeFilePath={activeFilePath} onFileSelect={onFileSelect} />
        ))}
    </div>
  );
}
