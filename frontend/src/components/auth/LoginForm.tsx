"use client";

import { useEffect } from "react";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { toast } from "sonner";
import { loginSchema, type LoginFormValues } from "@/schemas/authSchema";
import authService from "@/services/authService";
import { useAuthStore } from "@/store/authStore";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";

export function LoginForm() {
  const router = useRouter();
  const hasHydrated = useAuthStore((state) => state._hasHydrated);
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated);
  const login = useAuthStore((state) => state.login);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      tenDangNhap: "",
      matKhau: "",
    },
  });

  useEffect(() => {
    if (hasHydrated && isAuthenticated) {
      router.replace("/");
    }
  }, [hasHydrated, isAuthenticated, router]);

  async function onSubmit(values: LoginFormValues) {
    const response = await authService.login(values);
    if (!response.success || !response.data) {
      toast.error(response.message || "Đăng nhập thất bại");
      return;
    }

    login(response.data.user, response.data.token);
    toast.success("Đăng nhập thành công");
    router.replace("/");
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <div className="space-y-1.5">
        <label htmlFor="tenDangNhap" className="text-sm font-medium">
          Tên đăng nhập
        </label>
        <Input
          id="tenDangNhap"
          autoComplete="username"
          placeholder="admin"
          {...register("tenDangNhap")}
        />
        {errors.tenDangNhap && (
          <p className="text-xs text-destructive">{errors.tenDangNhap.message}</p>
        )}
      </div>

      <div className="space-y-1.5">
        <label htmlFor="matKhau" className="text-sm font-medium">
          Mật khẩu
        </label>
        <Input
          id="matKhau"
          type="password"
          autoComplete="current-password"
          placeholder="••••••••"
          {...register("matKhau")}
        />
        {errors.matKhau && (
          <p className="text-xs text-destructive">{errors.matKhau.message}</p>
        )}
      </div>

      <Button type="submit" className="w-full" disabled={isSubmitting}>
        {isSubmitting ? "Đang xử lý..." : "Đăng nhập"}
      </Button>
    </form>
  );
}
