"use client";

import { useState, useEffect, useCallback } from "react";
import { api } from "@/lib/api";
import type { Workspace, WorkspaceFile, FileContent } from "@/lib/types";

export function useWorkspace(workspaceId: string) {
  const [workspace, setWorkspace] = useState<Workspace | null>(null);
  const [files, setFiles] = useState<WorkspaceFile[]>([]);
  const [activeFile, setActiveFile] = useState<FileContent | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function load() {
      try {
        const [ws, fileList] = await Promise.all([
          api.get<Workspace>(`/api/workspaces/${workspaceId}`),
          api.get<WorkspaceFile[]>(`/api/workspaces/${workspaceId}/files`),
        ]);
        setWorkspace(ws);
        setFiles(fileList);
      } catch (err) {
        console.error("Failed to load workspace:", err);
      } finally {
        setLoading(false);
      }
    }
    load();
  }, [workspaceId]);

  const openFile = useCallback(async (path: string) => {
    try {
      const content = await api.get<FileContent>(
        `/api/workspaces/${workspaceId}/files/${encodeURIComponent(path)}`
      );
      setActiveFile(content);
    } catch (err) {
      console.error("Failed to open file:", err);
    }
  }, [workspaceId]);

  const saveFile = useCallback(async (path: string, content: string) => {
    try {
      await api.put(
        `/api/workspaces/${workspaceId}/files/${encodeURIComponent(path)}`,
        { content }
      );
    } catch (err) {
      console.error("Failed to save file:", err);
    }
  }, [workspaceId]);

  return { workspace, files, activeFile, loading, openFile, saveFile, setActiveFile };
}
