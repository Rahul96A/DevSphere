"use client";

import { useRef, useEffect, useCallback } from "react";

export function useTerminal(workspaceId: string) {
  const terminalRef = useRef<HTMLDivElement | null>(null);
  const xtermRef = useRef<any>(null);

  const initTerminal = useCallback(async (container: HTMLDivElement) => {
    const { Terminal } = await import("@xterm/xterm");
    const { FitAddon } = await import("@xterm/addon-fit");

    const terminal = new Terminal({
      theme: {
        background: "#0a0a0a",
        foreground: "#ededed",
        cursor: "#3b82f6",
      },
      fontFamily: "'JetBrains Mono', 'Fira Code', monospace",
      fontSize: 14,
      cursorBlink: true,
    });

    const fitAddon = new FitAddon();
    terminal.loadAddon(fitAddon);
    terminal.open(container);
    fitAddon.fit();

    terminal.writeln("Welcome to DevSphere Terminal");
    terminal.writeln(`Workspace: ${workspaceId}`);
    terminal.writeln("---");
    terminal.write("$ ");

    // Handle input (placeholder — real impl connects to SignalR)
    let currentLine = "";
    terminal.onData((data) => {
      if (data === "\r") {
        terminal.writeln("");
        terminal.writeln(`> ${currentLine}`);
        currentLine = "";
        terminal.write("$ ");
      } else if (data === "\u007f") {
        if (currentLine.length > 0) {
          currentLine = currentLine.slice(0, -1);
          terminal.write("\b \b");
        }
      } else {
        currentLine += data;
        terminal.write(data);
      }
    });

    xtermRef.current = terminal;

    const observer = new ResizeObserver(() => fitAddon.fit());
    observer.observe(container);

    return () => {
      observer.disconnect();
      terminal.dispose();
    };
  }, [workspaceId]);

  return { terminalRef, initTerminal };
}
