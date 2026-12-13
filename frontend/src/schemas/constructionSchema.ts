import { z } from "zod";

export const workItemSchema = z.object({
  tenHangMuc: z.string().trim().min(1, "Nhập tên hạng mục").max(150),
  khoiLuongDuToan: z.coerce.number().positive("Khối lượng phải lớn hơn 0"),
  donGiaDuToan: z.coerce.number().min(0, "Đơn giá không âm"),
});

export type WorkItemFormInput = z.input<typeof workItemSchema>;
export type WorkItemFormValues = z.output<typeof workItemSchema>;

export const dailyLogSchema = z.object({
  ngayGhi: z.string().min(1, "Chọn ngày ghi"),
  noiDung: z.string().trim().min(1, "Nhập nội dung thi công"),
});

export type DailyLogFormValues = z.infer<typeof dailyLogSchema>;

export const acceptanceSchema = z.object({
  ngayNghiemThu: z.string().min(1, "Chọn ngày nghiệm thu"),
  ketQua: z.enum(["Dat", "KhongDat"]),
  khoiLuongNT: z.coerce.number().positive("Khối lượng nghiệm thu phải lớn hơn 0"),
  haoHut: z.coerce.number().min(0, "Hao hụt không âm"),
});

export type AcceptanceFormInput = z.input<typeof acceptanceSchema>;
export type AcceptanceFormValues = z.output<typeof acceptanceSchema>;
