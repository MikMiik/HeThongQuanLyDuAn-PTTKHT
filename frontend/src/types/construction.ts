export type TrangThaiHangMuc =
  | "ChuaThiCong"
  | "DangThiCong"
  | "TamDung"
  | "HoanThanh";

export type KetQuaNghiemThu = "Dat" | "KhongDat";

export const WORK_ITEM_STATUS_LABELS: Record<TrangThaiHangMuc, string> = {
  ChuaThiCong: "Chưa thi công",
  DangThiCong: "Đang thi công",
  TamDung: "Tạm dừng",
  HoanThanh: "Hoàn thành",
};

export const WORK_ITEM_STATUS_VARIANTS: Record<
  TrangThaiHangMuc,
  "default" | "success" | "warning" | "destructive" | "secondary"
> = {
  ChuaThiCong: "secondary",
  DangThiCong: "default",
  TamDung: "warning",
  HoanThanh: "success",
};

export interface WorkItemResponse {
  maHangMuc: string;
  maHopDong: string;
  tenHangMuc: string;
  khoiLuongDuToan: number;
  donGiaDuToan: number;
  thanhTien: number;
  trangThai: TrangThaiHangMuc;
  tongKhoiLuongDat: number;
  tyLeHoanThanh: number;
  soNhatKy: number;
  soNghiemThu: number;
}

export interface WorkItemPayload {
  tenHangMuc: string;
  khoiLuongDuToan: number;
  donGiaDuToan: number;
}

export interface DailyLogResponse {
  maNhatKy: string;
  maHangMuc: string;
  ngayGhi: string;
  noiDung: string;
}

export interface CreateDailyLogPayload {
  ngayGhi: string;
  noiDung: string;
}

export interface AcceptanceResponse {
  maNghiemThu: string;
  maHangMuc: string;
  ngayNghiemThu: string;
  ketQua: KetQuaNghiemThu;
  khoiLuongNT: number;
  haoHut: number;
  giaTriDuDieuKien: number;
  daLamCanCu: boolean;
}

export interface AcceptancePayload {
  ngayNghiemThu: string;
  ketQua: KetQuaNghiemThu;
  khoiLuongNT: number;
  haoHut: number;
}
