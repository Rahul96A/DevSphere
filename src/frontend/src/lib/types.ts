export interface User {
  id: string;
  email: string;
  displayName: string;
  avatarUrl: string | null;
  role: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}

export interface Workspace {
  id: string;
  name: string;
  slug: string;
  language: string | null;
  visibility: string;
  status: string;
  createdAt: string;
  lastAccessedAt: string | null;
}

export interface WorkspaceFile {
  id: string;
  path: string;
  sizeBytes: number;
  updatedAt: string;
}

export interface FileContent {
  id: string;
  path: string;
  content: string;
  sizeBytes: number;
}

export interface ChatMessage {
  id: string;
  role: "user" | "assistant" | "system";
  content: string;
  timestamp: string;
}

export interface ChatResponse {
  conversationId: string;
  messageId: string;
  content: string;
  model: string;
  inputTokens: number;
  outputTokens: number;
}

export interface SubscriptionInfo {
  planName: string;
  status: string;
  currentPeriodEnd: string | null;
  usage: UsageSummary;
}

export interface UsageSummary {
  aiTokensUsed: number;
  aiTokensLimit: number;
  computeMinutesUsed: number;
  computeMinutesLimit: number;
  storageBytesUsed: number;
  storageBytesLimit: number;
}
