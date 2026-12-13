import type { TrangThaiDuAn } from "@/types/project";

export type TrangThaiKHV = "Nhap" | "ChoDuyet" | "DaDuyet" | "TuChoi";
export type TrangThaiGiaiNgan = "DangXuLy" | "ThanhCong" | "GiaoDichLoi";

export const KHV_STATUS_LABELS: Record<TrangThaiKHV, string> = {
  Nhap: "Nháp",
  ChoDuyet: "Chờ duyệt",
  DaDuyet: "Đã duyệt",
  TuChoi: "Từ chối",
};

export const KHV_STATUS_VARIANTS: Record<
  TrangThaiKHV,
  "default" | "success" | "warning" | "destructive" | "secondary"
> = {
  Nhap: "secondary",
  ChoDuyet: "warning",
  DaDuyet: "success",
  TuChoi: "destructive",
};

export const DISBURSEMENT_STATUS_LABELS: Record<TrangThaiGiaiNgan, string> = {
  DangXuLy: "Đang xử lý",
  ThanhCong: "Thành công",
  GiaoDichLoi: "Giao dịch lỗi",
};

export const DISBURSEMENT_STATUS_VARIANTS: Record<
  TrangThaiGiaiNgan,
  "default" | "success" | "warning" | "destructive" | "secondary"
> = {
  DangXuLy: "warning",
  ThanhCong: "success",
  GiaoDichLoi: "destructive",
};

export interface CapitalPlanResponse {
  maKeHoachVon: string;
  maDuAn: string;
  tenDuAn: string;
  nam: number;
  soVonPhanBo: number;
  trangThai: TrangThaiKHV;
  daGiaiNgan: number;
  hanMucConLai: number;
}

export interface CreateCapitalPlanPayload {
  maDuAn: string;
  nam: number;
  soVonPhanBo: number;
}

export interface EligibleAcceptanceResponse {
  maNghiemThu: string;
  maHangMuc: string;
  tenHangMuc: string;
  ngayNghiemThu: string;
  khoiLuongNT: number;
  donGiaDuToan: number;
  giaTriDuDieuKien: number;
  daPhanBo: number;
  conLaiCoThePhanBo: number;
}

export interface DisbursementBasisResponse {
  maNghiemThu: string;
  maHangMuc: string;
  tenHangMuc: string;
  soTienCanCu: number;
}

export interface DisbursementResponse {
  maGiaiNgan: string;
  maHopDong: string;
  tenHopDong: string;
  maDuAn: string;
  tenDuAn: string;
  trangThaiDuAn: TrangThaiDuAn;
  maKeHoachVon: string;
  namKeHoachVon: number;
  soTienGiaiNgan: number;
  phuongThucTT: string;
  trangThai: TrangThaiGiaiNgan;
  noiDung: string | null;
  ngayGiaiNgan: string;
  canCus: DisbursementBasisResponse[];
}

export interface CreateDisbursementPayload {
  maHopDong: string;
  maKeHoachVon: string;
  soTienGiaiNgan: number;
  phuongThucTT: string;
  noiDung: string | null;
  ngayGiaiNgan: string;
  canCus: { maNghiemThu: string; soTienCanCu: number }[];
}
