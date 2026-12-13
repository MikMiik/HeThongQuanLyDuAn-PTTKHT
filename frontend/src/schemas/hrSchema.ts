import { z } from "zod";

export const departmentSchema = z.object({
  tenPhong: z.string().trim().min(1, "Nhập tên phòng ban").max(100),
  truongPhong: z.string().optional(),
});

export type DepartmentFormValues = z.infer<typeof departmentSchema>;

export const memberSchema = z.object({
  maPhongBan: z.string().min(1, "Chọn phòng ban"),
  hoTen: z.string().trim().min(1, "Nhập họ tên").max(100),
  soDienThoai: z
    .string()
    .trim()
    .max(15, "Tối đa 15 ký tự")
    .optional()
    .or(z.literal("")),
});

export type MemberFormValues = z.infer<typeof memberSchema>;
