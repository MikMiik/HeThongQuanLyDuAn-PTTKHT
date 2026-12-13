import { z } from "zod";

export const loginSchema = z.object({
  tenDangNhap: z.string().trim().min(1, "Nhập tên đăng nhập"),
  matKhau: z.string().min(1, "Nhập mật khẩu"),
});

export type LoginFormValues = z.infer<typeof loginSchema>;

export const changePasswordSchema = z
  .object({
    matKhauCu: z.string().min(1, "Nhập mật khẩu hiện tại"),
    matKhauMoi: z.string().min(6, "Mật khẩu mới tối thiểu 6 ký tự"),
    xacNhanMatKhau: z.string().min(1, "Xác nhận mật khẩu mới"),
  })
  .refine((data) => data.matKhauMoi === data.xacNhanMatKhau, {
    message: "Mật khẩu xác nhận không khớp",
    path: ["xacNhanMatKhau"],
  });

export type ChangePasswordFormValues = z.infer<typeof changePasswordSchema>;
