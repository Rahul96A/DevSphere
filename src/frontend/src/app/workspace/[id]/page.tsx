"use client";

import { use, useState } from "react";
import { useWorkspace } from "@/hooks/useWorkspace";
import { Header } from "@/components/layout/Header";
import { FileTree } from "@/components/editor/FileTree";
import { CodeEditor, getLanguageFromPath } from "@/components/editor/CodeEditor";
import { TerminalPanel } from "@/components/editor/Terminal";
import { ChatPanel } from "@/components/ai/ChatPanel";

export default function WorkspacePage({ params }: { params: Promise<{ id: string }> }) {
  const { id } = use(params);
  const { workspace, files, activeFile, loading, openFile, saveFile } = useWorkspace(id);
  const [showTerminal, setShowTerminal] = useState(true);
  const [showChat, setShowChat] = useState(true);

  if (loading) {
    return (
      <div className="h-screen flex items-center justify-center">
        <div className="text-[var(--muted)]">Loading workspace...</div>
      </div>
    );
  }

  return (
    <div className="h-screen flex flex-col">
      {/* Top bar */}
      <div className="h-10 border-b border-[var(--border)] bg-[var(--card)] flex items-center px-3 gap-3">
        <a href="/dashboard" className="text-[var(--muted)] hover:text-white text-sm">
          &#8592; Back
        </a>
        <span className="text-sm font-medium">{workspace?.name}</span>
        <div className="flex-1" />
        <button
          onClick={() => setShowTerminal(!showTerminal)}
          className={`text-xs px-2 py-1 rounded ${showTerminal ? "bg-[var(--secondary)] text-white" : "text-[var(--muted)]"}`}
        >
          Terminal
        </button>
        <button
          onClick={() => setShowChat(!showChat)}
          className={`text-xs px-2 py-1 rounded ${showChat ? "bg-[var(--secondary)] text-white" : "text-[var(--muted)]"}`}
        >
          AI Chat
        </button>
      </div>

      {/* Main content */}
      <div className="flex-1 flex overflow-hidden">
        {/* File tree sidebar */}
        <div className="w-60 border-r border-[var(--border)] bg-[var(--card)] overflow-auto">
          <div className="p-3 border-b border-[var(--border)]">
            <span className="text-xs font-medium text-[var(--muted)] uppercase tracking-wider">Files</span>
          </div>
          <FileTree
            files={files}
            activeFilePath={activeFile?.path ?? null}
            onFileSelect={openFile}
          />
        </div>

        {/* Editor + Terminal */}
        <div className="flex-1 flex flex-col">
          {/* Editor */}
          <div className={`${showTerminal ? "flex-1" : "h-full"}`}>
            {activeFile ? (
              <CodeEditor
                value={activeFile.content}
                language={getLanguageFromPath(activeFile.path)}
                onChange={(val) => saveFile(activeFile.path, val)}
              />
            ) : (
              <div className="h-full flex items-center justify-center text-[var(--muted)] text-sm">
                Select a file to start editing
              </div>
            )}
          </div>

          {/* Terminal */}
          {showTerminal && (
            <div className="h-48 border-t border-[var(--border)]">
              <TerminalPanel workspaceId={id} />
            </div>
          )}
        </div>

        {/* AI Chat panel */}
        {showChat && (
          <div className="w-[var(--panel-width)] border-l border-[var(--border)] bg-[var(--card)]">
            <ChatPanel workspaceId={id} />
          </div>
        )}
      </div>
    </div>
  );
}
