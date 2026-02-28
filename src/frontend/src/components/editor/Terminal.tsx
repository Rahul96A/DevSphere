"use client";

import { useRef, useEffect } from "react";
import { useTerminal } from "@/hooks/useTerminal";

interface TerminalProps {
  workspaceId: string;
}

export function TerminalPanel({ workspaceId }: TerminalProps) {
  const containerRef = useRef<HTMLDivElement>(null);
  const { initTerminal } = useTerminal(workspaceId);
  const initialized = useRef(false);

  useEffect(() => {
    if (containerRef.current && !initialized.current) {
      initialized.current = true;
      initTerminal(containerRef.current);
    }
  }, [initTerminal]);

  return (
    <div className="h-full bg-[var(--background)] p-1">
      <div ref={containerRef} className="h-full" />
    </div>
  );
}
