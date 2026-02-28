import type { ChatMessage as ChatMessageType } from "@/lib/types";

export function ChatMessage({ message }: { message: ChatMessageType }) {
  const isUser = message.role === "user";

  return (
    <div className={`flex gap-3 ${isUser ? "flex-row-reverse" : ""}`}>
      <div className={`w-7 h-7 rounded-full flex items-center justify-center text-xs font-bold flex-shrink-0 ${
        isUser ? "bg-[var(--primary)]" : "bg-[var(--accent)]"
      }`}>
        {isUser ? "U" : "AI"}
      </div>
      <div className={`max-w-[85%] rounded-xl px-4 py-2.5 text-sm ${
        isUser
          ? "bg-[var(--primary)] text-white"
          : "bg-[var(--secondary)] border border-[var(--border)]"
      }`}>
        <pre className="whitespace-pre-wrap font-[inherit]">{message.content}</pre>
      </div>
    </div>
  );
}
