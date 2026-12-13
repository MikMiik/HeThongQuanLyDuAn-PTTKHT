import type { TrangThaiDuAn } from "@/types/project";

export interface ContractResponse {
  maHopDong: string;
  maDuAn: string;
  tenDuAn: string;
  trangThaiDuAn: TrangThaiDuAn;
  maNhaThau: string;
  tenNhaThau: string;
  tenHopDong: string;
  giaTriHopDong: number;
  ngayKy: string;
  ngayHetHan: string;
  tongThanhTienHangMuc: number;
  daGiaiNgan: number;
  giaTriConLai: number;
  soHangMuc: number;
  sapHetHan: boolean;
  quaHan: boolean;
  soNgayConLai: number;
}

export interface CreateContractPayload {
  maDuAn: string;
  maNhaThau: string;
  tenHopDong: string;
  giaTriHopDong: number;
  ngayKy: string;
  ngayHetHan: string;
}

export interface UpdateContractPayload {
  maNhaThau: string;
  tenHopDong: string;
  giaTriHopDong: number;
  ngayKy: string;
  ngayHetHan: string;
}
