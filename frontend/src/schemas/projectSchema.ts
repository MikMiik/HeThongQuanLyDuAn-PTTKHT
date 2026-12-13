import { z } from "zod";

export const projectSchema = z
  .object({
    tenDuAn: z.string().trim().min(1, "Nhập tên dự án").max(150),
    maChuDauTu: z.string().min(1, "Chọn chủ đầu tư"),
    ngayBatDau: z.string().min(1, "Chọn ngày bắt đầu"),
    ngayKetThuc: z.string().min(1, "Chọn ngày kết thúc"),
    diaDiem: z.string().trim().max(255).optional().or(z.literal("")),
    tongVonDuToan: z.coerce
      .number()
      .positive("Tổng vốn phải lớn hơn 0"),
  })
  .refine((data) => data.ngayKetThuc >= data.ngayBatDau, {
    message: "Ngày kết thúc phải sau hoặc bằng ngày bắt đầu",
    path: ["ngayKetThuc"],
  });

export type ProjectFormInput = z.input<typeof projectSchema>;
export type ProjectFormValues = z.output<typeof projectSchema>;

export const assignmentSchema = z.object({
  maThanhVien: z.string().min(1, "Chọn thành viên"),
  vaiTro: z.string().trim().min(1, "Nhập vai trò trong dự án").max(50),
  ngayBatDau: z.string().optional().or(z.literal("")),
});

export type AssignmentFormValues = z.infer<typeof assignmentSchema>;
