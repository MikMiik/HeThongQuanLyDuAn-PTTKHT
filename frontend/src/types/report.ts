import type { TrangThaiDuAn } from "@/types/project";

export interface StatusCountResponse {
  trangThai: TrangThaiDuAn;
  soLuong: number;
}

export interface RecentProjectSummaryResponse {
  maDuAn: string;
  tenDuAn: string;
  tenChuDauTu: string;
  trangThai: TrangThaiDuAn;
  tongVonDuToan: number;
  daGiaiNganThanhCong: number;
}

export interface QuarterlyDisbursementResponse {
  quy: number;
  nam: number;
  thanhCong: number;
  dangXuLy: number;
  soDotThanhCong: number;
  soDotDangXuLy: number;
}

export interface ExpiringContractReportResponse {
  maHopDong: string;
  tenHopDong: string;
  maDuAn: string;
  tenDuAn: string;
  tenNhaThau: string;
  giaTriHopDong: number;
  ngayHetHan: string;
  soNgayConLai: number;
  tinhTrang: "SapHetHan" | "QuaHan";
}

export interface DashboardResponse {
  tongSoDuAn: number;
  tongVonDuToan: number;
  tongThucChi: number;
  tongDangXuLy: number;
  soHopDongSapHetHan: number;
  soHopDongQuaHan: number;
  duAnTheoTrangThai: StatusCountResponse[];
  giaiNganTheoQuy: QuarterlyDisbursementResponse[];
  duAnGanDay: RecentProjectSummaryResponse[];
  hopDongCanhBao: ExpiringContractReportResponse[];
}

export interface CapitalByInvestorResponse {
  maChuDauTu: string;
  tenChuDauTu: string;
  soDuAn: number;
  tongVonDuToan: number;
  tongThucChi: number;
  tongDangXuLy: number;
}

export interface ProjectProgressReportResponse {
  maDuAn: string;
  tenDuAn: string;
  tenChuDauTu: string;
  trangThai: TrangThaiDuAn;
  tongVonDuToan: number;
  daGiaiNganThanhCong: number;
  dangXuLy: number;
  tyLeThucChi: number;
}

export interface FailedWorkItemReportResponse {
  maNghiemThu: string;
  ngayNghiemThu: string;
  maHangMuc: string;
  tenHangMuc: string;
  maHopDong: string;
  maDuAn: string;
  tenDuAn: string;
  tenNhaThau: string;
  khoiLuongNT: number;
  haoHut: number;
}

export interface ContractorCompletionReportResponse {
  maNhaThau: string;
  tenNhaThau: string;
  soHopDong: number;
  soHangMucHoanThanh: number;
  tongSoHangMuc: number;
  tyLeHoanThanh: number;
  ghiChu: string | null;
}
