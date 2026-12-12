"use client";

import type { ReactNode } from "react";
import { useEffect, useRef } from "react";
import { useAuthStore } from "@/store/authStore";
import authService from "@/services/authService";

export function UserProvider({ children }: { children: ReactNode }) {
  const hasInitialized = useRef(false);
  const hasHydrated = useAuthStore((state) => state._hasHydrated);
  const token = useAuthStore((state) => state.token);

  useEffect(() => {
    if (!hasHydrated || hasInitialized.current) return;
    hasInitialized.current = true;

    if (!token) return;

    async function syncCurrentUser() {
      useAuthStore.setState({ isLoading: true });
      const response = await authService.me();
      if (response.success && response.data) {
        useAuthStore.setState({
          user: response.data,
          isAuthenticated: true,
          isLoading: false,
        });
      } else {
        useAuthStore.setState({
          user: null,
          token: null,
          isAuthenticated: false,
          isLoading: false,
        });
      }
    }

    syncCurrentUser();
  }, [hasHydrated, token]);

  return <>{children}</>;
}
