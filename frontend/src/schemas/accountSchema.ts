import { z } from "zod";
import { ALL_ROLES } from "@/types/auth";

export const createAccountSchema = z.object({
  maThanhVien: z.string().min(1, "Chọn thành viên"),
  tenDangNhap: z
    .string()
    .trim()
    .min(3, "Tối thiểu 3 ký tự")
    .max(50, "Tối đa 50 ký tự")
    .regex(/^[a-zA-Z0-9._-]+$/, "Chỉ gồm chữ, số và . _ -"),
  matKhau: z.string().min(6, "Mật khẩu tối thiểu 6 ký tự").max(100),
  vaiTroHeThong: z.enum(ALL_ROLES as [string, ...string[]]),
});

export type CreateAccountFormValues = z.infer<typeof createAccountSchema>;

export const resetPasswordSchema = z.object({
  matKhauMoi: z.string().min(6, "Mật khẩu tối thiểu 6 ký tự").max(100),
});

export type ResetPasswordFormValues = z.infer<typeof resetPasswordSchema>;
