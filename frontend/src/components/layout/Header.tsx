"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { KeyRound, LogOut } from "lucide-react";
import { toast } from "sonner";
import { useAuthStore } from "@/store/authStore";
import { ROLE_LABELS } from "@/types/auth";
import authService from "@/services/authService";
import {
  changePasswordSchema,
  type ChangePasswordFormValues,
} from "@/schemas/authSchema";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { ThemeMenu } from "@/components/layout/ThemeMenu";

export function Header() {
  const router = useRouter();
  const user = useAuthStore((state) => state.user);
  const logoutStore = useAuthStore((state) => state.logout);
  const [openChangePw, setOpenChangePw] = useState(false);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<ChangePasswordFormValues>({
    resolver: zodResolver(changePasswordSchema),
    defaultValues: {
      matKhauCu: "",
      matKhauMoi: "",
      xacNhanMatKhau: "",
    },
  });

  async function handleLogout() {
    await authService.logout();
    logoutStore();
    toast.success("Đã đăng xuất");
    router.replace("/login");
  }

  async function onSubmitPassword(values: ChangePasswordFormValues) {
    const response = await authService.changePassword({
      matKhauCu: values.matKhauCu,
      matKhauMoi: values.matKhauMoi,
    });

    if (!response.success) {
      toast.error(response.message || "Đổi mật khẩu thất bại");
      return;
    }

    toast.success("Đã đổi mật khẩu");
    reset();
    setOpenChangePw(false);
  }

  return (
    <>
      <header className="h-14 border-b border-border bg-card/95 backdrop-blur-md px-6 flex items-center justify-between">
        <span className="text-sm font-medium text-muted-foreground">
          {user?.tenPhongBan || "Hệ thống quản lý dự án đầu tư công"}
        </span>

        <div className="flex items-center gap-2.5">
          <ThemeMenu />
          {user && (
            <>
              <div className="flex items-center gap-2 pl-2 border-l border-border">
                <span className="text-sm font-medium">{user.hoTen}</span>
                <Badge>{ROLE_LABELS[user.vaiTroHeThong]}</Badge>
              </div>
              <Button
                variant="outline"
                size="sm"
                onClick={() => setOpenChangePw(true)}
                title="Đổi mật khẩu"
              >
                <KeyRound className="size-3.5" />
                <span className="hidden sm:inline">Đổi mật khẩu</span>
              </Button>
              <Button
                variant="ghost"
                size="sm"
                onClick={handleLogout}
                title="Đăng xuất"
              >
                <LogOut className="size-3.5" />
                <span className="hidden sm:inline">Đăng xuất</span>
              </Button>
            </>
          )}
        </div>
      </header>

      <Modal
        open={openChangePw}
        onClose={() => {
          setOpenChangePw(false);
          reset();
        }}
        title="Đổi mật khẩu"
      >
        <form onSubmit={handleSubmit(onSubmitPassword)} className="space-y-4">
          <div className="space-y-1.5">
            <label htmlFor="matKhauCu" className="text-sm font-medium">
              Mật khẩu hiện tại
            </label>
            <Input id="matKhauCu" type="password" {...register("matKhauCu")} />
            {errors.matKhauCu && (
              <p className="text-xs text-destructive">{errors.matKhauCu.message}</p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="matKhauMoi" className="text-sm font-medium">
              Mật khẩu mới
            </label>
            <Input id="matKhauMoi" type="password" {...register("matKhauMoi")} />
            {errors.matKhauMoi && (
              <p className="text-xs text-destructive">{errors.matKhauMoi.message}</p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="xacNhanMatKhau" className="text-sm font-medium">
              Xác nhận mật khẩu
            </label>
            <Input
              id="xacNhanMatKhau"
              type="password"
              {...register("xacNhanMatKhau")}
            />
            {errors.xacNhanMatKhau && (
              <p className="text-xs text-destructive">
                {errors.xacNhanMatKhau.message}
              </p>
            )}
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => {
                setOpenChangePw(false);
                reset();
              }}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>
    </>
  );
}
