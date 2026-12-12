"use client";

import Link from "next/link";
import { LogIn } from "lucide-react";
import { useAuthStore } from "@/store/authStore";
import { Badge } from "@/components/ui/badge";
import { ThemeMenu } from "@/components/layout/ThemeMenu";

export function Header() {
  const user = useAuthStore((state) => state.user);

  return (
    <header className="h-14 border-b border-border bg-card/95 backdrop-blur-md px-6 flex items-center justify-between">
      <span className="text-sm font-medium text-muted-foreground">
        Hệ thống quản lý dự án đầu tư công
      </span>

      <div className="flex items-center gap-3">
        <ThemeMenu />
        {user ? (
          <>
            <span className="text-sm font-medium">{user.hoTen}</span>
            <Badge>{user.vaiTroHeThong}</Badge>
          </>
        ) : (
          <Link
            href="/login"
            className="inline-flex items-center gap-1.5 rounded-md border border-border px-3 py-1.5 text-sm font-medium hover:bg-muted transition-colors"
          >
            <LogIn className="size-4" />
            <span>Đăng nhập</span>
          </Link>
        )}
      </div>
    </header>
  );
}
