import { z } from "zod";

export const investorSchema = z.object({
  tenChuDauTu: z.string().trim().min(1, "Nhập tên chủ đầu tư").max(100),
  maSoThue: z.string().trim().min(1, "Nhập mã số thuế").max(20),
  diaChi: z.string().trim().max(255).optional().or(z.literal("")),
  soDienThoai: z.string().trim().max(15).optional().or(z.literal("")),
  email: z
    .string()
    .trim()
    .email("Email không hợp lệ")
    .max(50)
    .optional()
    .or(z.literal("")),
  nguoiDaiDien: z.string().trim().max(50).optional().or(z.literal("")),
});

export type InvestorFormValues = z.infer<typeof investorSchema>;

export const contractorSchema = z.object({
  tenNhaThau: z.string().trim().min(1, "Nhập tên nhà thầu").max(100),
  maSoThue: z.string().trim().min(1, "Nhập mã số thuế").max(20),
  diaChi: z.string().trim().max(255).optional().or(z.literal("")),
  soDienThoai: z.string().trim().max(15).optional().or(z.literal("")),
  email: z
    .string()
    .trim()
    .email("Email không hợp lệ")
    .max(50)
    .optional()
    .or(z.literal("")),
  nguoiDaiDien: z.string().trim().max(50).optional().or(z.literal("")),
  linhVuc: z.string().trim().max(100).optional().or(z.literal("")),
});

export type ContractorFormValues = z.infer<typeof contractorSchema>;
