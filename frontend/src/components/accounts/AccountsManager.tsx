"use client";

import { useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { KeyRound, Lock, Plus, Unlock } from "lucide-react";
import { toast } from "sonner";
import accountService from "@/services/accountService";
import hrService from "@/services/hrService";
import type { AccountResponse } from "@/types/account";
import type { MemberResponse } from "@/types/hr";
import { ALL_ROLES, ROLE_LABELS, type VaiTroHeThong } from "@/types/auth";
import { useAuthStore } from "@/store/authStore";
import {
  createAccountSchema,
  resetPasswordSchema,
  type CreateAccountFormValues,
  type ResetPasswordFormValues,
} from "@/schemas/accountSchema";
import SearchBar from "@/components/common/SearchBar";
import Filter from "@/components/common/Filter";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";

const ROLE_OPTIONS = ALL_ROLES.map((role) => ({
  value: role,
  label: ROLE_LABELS[role],
}));

const STATUS_OPTIONS = [
  { value: "true", label: "Hoạt động" },
  { value: "false", label: "Đã khóa" },
];

export function AccountsManager() {
  const searchParams = useSearchParams();
  const currentUser = useAuthStore((state) => state.user);

  const search = searchParams.get("search") ?? undefined;
  const vaiTro = searchParams.get("vaiTro") ?? undefined;
  const trangThai = searchParams.get("trangThai") ?? undefined;

  const [accounts, setAccounts] = useState<AccountResponse[]>([]);
  const [availableMembers, setAvailableMembers] = useState<MemberResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  const [openCreate, setOpenCreate] = useState(false);
  const [resetTarget, setResetTarget] = useState<AccountResponse | null>(null);

  const createForm = useForm<CreateAccountFormValues>({
    resolver: zodResolver(createAccountSchema),
    defaultValues: {
      maThanhVien: "",
      tenDangNhap: "",
      matKhau: "",
      vaiTroHeThong: "ThanhVien",
    },
  });

  const resetForm = useForm<ResetPasswordFormValues>({
    resolver: zodResolver(resetPasswordSchema),
    defaultValues: { matKhauMoi: "" },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const res = await accountService.getAll({ search, vaiTro, trangThai });
      if (!active) return;
      if (res.success && res.data) {
        setAccounts(res.data);
      } else {
        toast.error(res.message || "Không tải được danh sách tài khoản");
      }
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [search, vaiTro, trangThai, reloadKey]);

  async function openCreateModal() {
    const res = await hrService.getMembers({ chuaCoTaiKhoan: true });
    if (res.success && res.data) {
      setAvailableMembers(res.data);
    } else {
      setAvailableMembers([]);
    }
    createForm.reset({
      maThanhVien: "",
      tenDangNhap: "",
      matKhau: "",
      vaiTroHeThong: "ThanhVien",
    });
    setOpenCreate(true);
  }

  async function onCreateSubmit(values: CreateAccountFormValues) {
    const res = await accountService.create({
      maThanhVien: values.maThanhVien,
      tenDangNhap: values.tenDangNhap,
      matKhau: values.matKhau,
      vaiTroHeThong: values.vaiTroHeThong as VaiTroHeThong,
    });
    if (!res.success) {
      toast.error(res.message || "Cấp tài khoản thất bại");
      return;
    }
    toast.success("Đã cấp tài khoản");
    setOpenCreate(false);
    setReloadKey((k) => k + 1);
  }

  async function handleRoleChange(account: AccountResponse, nextRole: VaiTroHeThong) {
    if (account.vaiTroHeThong === nextRole) return;
    const res = await accountService.assignRole(account.maTaiKhoan, {
      vaiTroHeThong: nextRole,
    });
    if (!res.success) {
      toast.error(res.message || "Đổi vai trò thất bại");
      return;
    }
    toast.success("Đã cập nhật vai trò");
    setReloadKey((k) => k + 1);
  }

  async function handleToggleLock(account: AccountResponse) {
    const nextLocked = account.trangThai;
    const res = await accountService.setLock(account.maTaiKhoan, {
      locked: nextLocked,
    });
    if (!res.success) {
      toast.error(res.message || "Cập nhật trạng thái thất bại");
      return;
    }
    toast.success(nextLocked ? "Đã khóa tài khoản" : "Đã mở khóa tài khoản");
    setReloadKey((k) => k + 1);
  }

  async function onResetPasswordSubmit(values: ResetPasswordFormValues) {
    if (!resetTarget) return;
    const res = await accountService.resetPassword(resetTarget.maTaiKhoan, {
      matKhauMoi: values.matKhauMoi,
    });
    if (!res.success) {
      toast.error(res.message || "Đặt lại mật khẩu thất bại");
      return;
    }
    toast.success("Đã đặt lại mật khẩu");
    setResetTarget(null);
    resetForm.reset();
    setReloadKey((k) => k + 1);
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold">Tài khoản</h1>
        <Button onClick={openCreateModal}>
          <Plus className="size-4" />
          <span>Cấp tài khoản</span>
        </Button>
      </div>

      <div className="flex flex-wrap items-center gap-3">
        <SearchBar
          placeholder="Tìm mã, tên đăng nhập, họ tên..."
          containerClassName="w-full sm:w-72"
        />
        <Filter
          paramName="vaiTro"
          placeholder="Tất cả vai trò"
          options={ROLE_OPTIONS}
        />
        <Filter
          paramName="trangThai"
          placeholder="Tất cả trạng thái"
          options={STATUS_OPTIONS}
        />
      </div>

      <Card>
        <CardContent className="p-0 overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                <th className="px-4 py-3">Mã TK</th>
                <th className="px-4 py-3">Tên đăng nhập</th>
                <th className="px-4 py-3">Thành viên</th>
                <th className="px-4 py-3">Phòng ban</th>
                <th className="px-4 py-3">Vai trò</th>
                <th className="px-4 py-3">Trạng thái</th>
                <th className="px-4 py-3 text-right">Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={7} className="px-4 py-8 text-center text-muted-foreground">
                    Đang tải...
                  </td>
                </tr>
              ) : accounts.length === 0 ? (
                <tr>
                  <td colSpan={7} className="px-4 py-8 text-center text-muted-foreground">
                    Không có dữ liệu
                  </td>
                </tr>
              ) : (
                accounts.map((acc) => {
                  const isSelf = acc.maTaiKhoan === currentUser?.maTaiKhoan;
                  return (
                    <tr
                      key={acc.maTaiKhoan}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs">{acc.maTaiKhoan}</td>
                      <td className="px-4 py-3 font-medium">{acc.tenDangNhap}</td>
                      <td className="px-4 py-3">
                        <div>{acc.hoTen}</div>
                        <div className="text-xs text-muted-foreground">{acc.maThanhVien}</div>
                      </td>
                      <td className="px-4 py-3 text-muted-foreground">{acc.tenPhongBan}</td>
                      <td className="px-4 py-3">
                        <Select
                          value={acc.vaiTroHeThong}
                          disabled={isSelf}
                          onChange={(e) =>
                            handleRoleChange(acc, e.target.value as VaiTroHeThong)
                          }
                          className="h-8 w-36 text-xs"
                        >
                          {ALL_ROLES.map((role) => (
                            <option key={role} value={role}>
                              {ROLE_LABELS[role]}
                            </option>
                          ))}
                        </Select>
                      </td>
                      <td className="px-4 py-3">
                        {!acc.trangThai ? (
                          <Badge variant="destructive">Đã khóa</Badge>
                        ) : acc.dangBiKhoaTam ? (
                          <Badge variant="warning">Khóa tạm</Badge>
                        ) : (
                          <Badge variant="success">Hoạt động</Badge>
                        )}
                      </td>
                      <td className="px-4 py-3">
                        <div className="flex items-center justify-end gap-1.5">
                          <Button
                            size="sm"
                            variant="outline"
                            disabled={isSelf}
                            onClick={() => handleToggleLock(acc)}
                            title={acc.trangThai ? "Khóa tài khoản" : "Mở khóa"}
                          >
                            {acc.trangThai ? (
                              <>
                                <Lock className="size-3.5" />
                                <span>Khóa</span>
                              </>
                            ) : (
                              <>
                                <Unlock className="size-3.5" />
                                <span>Mở</span>
                              </>
                            )}
                          </Button>
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => {
                              setResetTarget(acc);
                              resetForm.reset({ matKhauMoi: "" });
                            }}
                            title="Đặt lại mật khẩu"
                          >
                            <KeyRound className="size-3.5" />
                            <span>Đặt lại MK</span>
                          </Button>
                        </div>
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </CardContent>
      </Card>

      <Modal
        open={openCreate}
        onClose={() => setOpenCreate(false)}
        title="Cấp tài khoản"
      >
        <form onSubmit={createForm.handleSubmit(onCreateSubmit)} className="space-y-4">
          <div className="space-y-1.5">
            <label htmlFor="maThanhVien" className="text-sm font-medium">
              Thành viên
            </label>
            <Select id="maThanhVien" {...createForm.register("maThanhVien")}>
              <option value="">-- Chọn thành viên --</option>
              {availableMembers.map((m) => (
                <option key={m.maThanhVien} value={m.maThanhVien}>
                  {m.maThanhVien} - {m.hoTen} ({m.tenPhongBan})
                </option>
              ))}
            </Select>
            {createForm.formState.errors.maThanhVien && (
              <p className="text-xs text-destructive">
                {createForm.formState.errors.maThanhVien.message}
              </p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="tenDangNhap" className="text-sm font-medium">
              Tên đăng nhập
            </label>
            <Input id="tenDangNhap" {...createForm.register("tenDangNhap")} />
            {createForm.formState.errors.tenDangNhap && (
              <p className="text-xs text-destructive">
                {createForm.formState.errors.tenDangNhap.message}
              </p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="matKhau" className="text-sm font-medium">
              Mật khẩu
            </label>
            <Input id="matKhau" type="password" {...createForm.register("matKhau")} />
            {createForm.formState.errors.matKhau && (
              <p className="text-xs text-destructive">
                {createForm.formState.errors.matKhau.message}
              </p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="vaiTroHeThong" className="text-sm font-medium">
              Vai trò
            </label>
            <Select id="vaiTroHeThong" {...createForm.register("vaiTroHeThong")}>
              {ALL_ROLES.map((role) => (
                <option key={role} value={role}>
                  {ROLE_LABELS[role]}
                </option>
              ))}
            </Select>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setOpenCreate(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={createForm.formState.isSubmitting}>
              {createForm.formState.isSubmitting ? "Đang tạo..." : "Tạo"}
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={Boolean(resetTarget)}
        onClose={() => setResetTarget(null)}
        title={`Đặt lại mật khẩu (${resetTarget?.tenDangNhap ?? ""})`}
      >
        <form
          onSubmit={resetForm.handleSubmit(onResetPasswordSubmit)}
          className="space-y-4"
        >
          <div className="space-y-1.5">
            <label htmlFor="resetMatKhauMoi" className="text-sm font-medium">
              Mật khẩu mới
            </label>
            <Input
              id="resetMatKhauMoi"
              type="password"
              {...resetForm.register("matKhauMoi")}
            />
            {resetForm.formState.errors.matKhauMoi && (
              <p className="text-xs text-destructive">
                {resetForm.formState.errors.matKhauMoi.message}
              </p>
            )}
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setResetTarget(null)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={resetForm.formState.isSubmitting}>
              {resetForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
