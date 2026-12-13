import { z } from "zod";

export const contractSchema = z
  .object({
    maDuAn: z.string().min(1, "Chọn dự án"),
    maNhaThau: z.string().min(1, "Chọn nhà thầu"),
    tenHopDong: z.string().trim().min(1, "Nhập tên hợp đồng").max(150),
    giaTriHopDong: z.coerce.number().positive("Giá trị hợp đồng phải lớn hơn 0"),
    ngayKy: z.string().min(1, "Chọn ngày ký"),
    ngayHetHan: z.string().min(1, "Chọn ngày hết hạn"),
  })
  .refine((data) => data.ngayHetHan >= data.ngayKy, {
    message: "Ngày hết hạn phải sau hoặc bằng ngày ký",
    path: ["ngayHetHan"],
  });

export type ContractFormInput = z.input<typeof contractSchema>;
export type ContractFormValues = z.output<typeof contractSchema>;
