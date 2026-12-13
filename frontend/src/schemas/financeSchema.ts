import { z } from "zod";

export const createCapitalPlanSchema = z.object({
  maDuAn: z.string().min(1, "Chọn dự án"),
  nam: z.coerce.number().int().min(2000, "Năm không hợp lệ").max(2100),
  soVonPhanBo: z.coerce.number().positive("Mức vốn phải lớn hơn 0"),
});

export type CreateCapitalPlanInput = z.input<typeof createCapitalPlanSchema>;
export type CreateCapitalPlanValues = z.output<typeof createCapitalPlanSchema>;

export const updateCapitalPlanSchema = z.object({
  soVonPhanBo: z.coerce.number().positive("Mức vốn phải lớn hơn 0"),
});

export type UpdateCapitalPlanInput = z.input<typeof updateCapitalPlanSchema>;
export type UpdateCapitalPlanValues = z.output<typeof updateCapitalPlanSchema>;

export const disbursementFormSchema = z.object({
  maHopDong: z.string().min(1, "Chọn hợp đồng"),
  maKeHoachVon: z.string().min(1, "Chọn kế hoạch vốn đã duyệt"),
  phuongThucTT: z.string().trim().min(1, "Nhập phương thức thanh toán").max(50),
  ngayGiaiNgan: z.string().min(1, "Chọn ngày giải ngân"),
  noiDung: z.string().trim().optional().or(z.literal("")),
});

export type DisbursementFormValues = z.infer<typeof disbursementFormSchema>;
