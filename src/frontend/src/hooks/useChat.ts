"use client";

import { useState, useCallback } from "react";
import { api } from "@/lib/api";
import type { ChatMessage } from "@/lib/types";

export function useChat(workspaceId: string) {
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [loading, setLoading] = useState(false);
  const [conversationId, setConversationId] = useState<string | null>(null);

  const sendMessage = useCallback(async (content: string) => {
    const userMessage: ChatMessage = {
      id: crypto.randomUUID(),
      role: "user",
      content,
      timestamp: new Date().toISOString(),
    };

    setMessages((prev) => [...prev, userMessage]);
    setLoading(true);

    const assistantMessage: ChatMessage = {
      id: crypto.randomUUID(),
      role: "assistant",
      content: "",
      timestamp: new Date().toISOString(),
    };

    setMessages((prev) => [...prev, assistantMessage]);

    try {
      await api.stream(
        "/api/chat/stream",
        {
          workspaceId,
          conversationId,
          message: content,
          provider: "Claude",
        },
        (chunk) => {
          assistantMessage.content += chunk;
          setMessages((prev) => [...prev.slice(0, -1), { ...assistantMessage }]);
        }
      );
    } catch (err) {
      console.error("Chat error:", err);
      assistantMessage.content = "Sorry, an error occurred. Please try again.";
      setMessages((prev) => [...prev.slice(0, -1), { ...assistantMessage }]);
    } finally {
      setLoading(false);
    }
  }, [workspaceId, conversationId]);

  const clearMessages = useCallback(() => {
    setMessages([]);
    setConversationId(null);
  }, []);

  return { messages, loading, sendMessage, clearMessages };
}
