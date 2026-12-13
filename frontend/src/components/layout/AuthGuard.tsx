"use client";

import type { ReactNode } from "react";
import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { ShieldAlert } from "lucide-react";
import { useAuthStore } from "@/store/authStore";
import type { VaiTroHeThong } from "@/types/auth";
import { Card, CardContent } from "@/components/ui/card";

interface AuthGuardProps {
  children: ReactNode;
  allowedRoles?: VaiTroHeThong[];
}

export function AuthGuard({ children, allowedRoles }: AuthGuardProps) {
  const router = useRouter();
  const hasHydrated = useAuthStore((state) => state._hasHydrated);
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated);
  const isLoading = useAuthStore((state) => state.isLoading);
  const user = useAuthStore((state) => state.user);

  useEffect(() => {
    if (hasHydrated && !isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [hasHydrated, isLoading, isAuthenticated, router]);

  if (!hasHydrated || isLoading || !isAuthenticated || !user) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-background">
        <p className="text-sm text-muted-foreground">Đang tải phiên làm việc...</p>
      </div>
    );
  }

  if (allowedRoles && !allowedRoles.includes(user.vaiTroHeThong)) {
    return (
      <div className="flex items-center justify-center py-16">
        <Card className="w-full max-w-md">
          <CardContent className="flex flex-col items-center gap-3 py-8 text-center">
            <ShieldAlert className="size-10 text-destructive" />
            <h2 className="text-lg font-semibold">Không có quyền truy cập</h2>
            <p className="text-sm text-muted-foreground">
              Vai trò hiện tại không được phép sử dụng chức năng này.
            </p>
          </CardContent>
        </Card>
      </div>
    );
  }

  return <>{children}</>;
}
