"use client";

import { useState, useEffect } from "react";
import type { User } from "@/lib/types";
import { getToken, parseToken, logout } from "@/lib/auth";

export function useAuth() {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const token = getToken();
    if (token) {
      const parsed = parseToken(token);
      setUser(parsed);
    }
    setLoading(false);
  }, []);

  return { user, loading, logout };
}
