import type { AssignmentResponse } from "@/types/hr";

export type TrangThaiDuAn =
  | "ChuanBi"
  | "DeXuat"
  | "LapKeHoach"
  | "PheDuyet"
  | "DangThucHien"
  | "TamDung"
  | "HoanThanh"
  | "DongDuAn";

export const PROJECT_STATUS_ORDER: TrangThaiDuAn[] = [
  "ChuanBi",
  "DeXuat",
  "LapKeHoach",
  "PheDuyet",
  "DangThucHien",
  "TamDung",
  "HoanThanh",
  "DongDuAn",
];

export const PROJECT_STATUS_LABELS: Record<TrangThaiDuAn, string> = {
  ChuanBi: "Chuẩn bị",
  DeXuat: "Đề xuất",
  LapKeHoach: "Lập kế hoạch",
  PheDuyet: "Phê duyệt",
  DangThucHien: "Đang thực hiện",
  TamDung: "Tạm dừng",
  HoanThanh: "Hoàn thành",
  DongDuAn: "Đóng dự án",
};

export const PROJECT_STATUS_VARIANTS: Record<
  TrangThaiDuAn,
  "default" | "success" | "warning" | "destructive" | "secondary"
> = {
  ChuanBi: "secondary",
  DeXuat: "default",
  LapKeHoach: "default",
  PheDuyet: "default",
  DangThucHien: "success",
  TamDung: "warning",
  HoanThanh: "success",
  DongDuAn: "secondary",
};

export function getTransitionLabel(
  current: TrangThaiDuAn,
  target: TrangThaiDuAn,
): string {
  if (current === "LapKeHoach" && target === "ChuanBi") return "Trả về Chuẩn bị";
  if (current === "TamDung" && target === "DangThucHien") return "Tiếp tục thực hiện";
  switch (target) {
    case "DeXuat":
      return "Trình đề xuất";
    case "LapKeHoach":
      return "Lập kế hoạch";
    case "PheDuyet":
      return "Phê duyệt";
    case "DangThucHien":
      return "Khởi công";
    case "TamDung":
      return "Tạm dừng";
    case "HoanThanh":
      return "Hoàn thành";
    case "DongDuAn":
      return "Đóng dự án";
    default:
      return PROJECT_STATUS_LABELS[target];
  }
}

export interface ProjectListItemResponse {
  maDuAn: string;
  tenDuAn: string;
  ngayBatDau: string;
  ngayKetThuc: string;
  diaDiem: string | null;
  trangThai: TrangThaiDuAn;
  tongVonDuToan: number;
  maChuDauTu: string;
  tenChuDauTu: string;
  maPhong: string;
  tenPhong: string;
  soHopDong: number;
  soPhanBo: number;
}

export interface ProjectDetailResponse {
  maDuAn: string;
  tenDuAn: string;
  ngayBatDau: string;
  ngayKetThuc: string;
  diaDiem: string | null;
  trangThai: TrangThaiDuAn;
  tongVonDuToan: number;
  maChuDauTu: string;
  tenChuDauTu: string;
  maPhong: string;
  tenPhong: string;
  soHopDong: number;
  tongGiaTriHopDong: number;
  tongKeHoachVon: number;
  tongDaGiaiNgan: number;
  canEdit: boolean;
  canDelete: boolean;
  canPlanCapitalAndSignContract: boolean;
  canConstructAndAccept: boolean;
  canDisburse: boolean;
  allowedTransitions: TrangThaiDuAn[];
  phanBos: AssignmentResponse[];
}

export interface ProjectPayload {
  tenDuAn: string;
  ngayBatDau: string;
  ngayKetThuc: string;
  diaDiem: string | null;
  tongVonDuToan: number;
  maChuDauTu: string;
}
