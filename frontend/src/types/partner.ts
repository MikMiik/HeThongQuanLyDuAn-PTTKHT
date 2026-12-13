export interface InvestorResponse {
  maChuDauTu: string;
  tenChuDauTu: string;
  maSoThue: string;
  diaChi: string | null;
  soDienThoai: string | null;
  email: string | null;
  nguoiDaiDien: string | null;
  soDuAn: number;
}

export interface InvestorPayload {
  tenChuDauTu: string;
  maSoThue: string;
  diaChi: string | null;
  soDienThoai: string | null;
  email: string | null;
  nguoiDaiDien: string | null;
}

export interface ContractorResponse {
  maNhaThau: string;
  tenNhaThau: string;
  maSoThue: string;
  diaChi: string | null;
  soDienThoai: string | null;
  email: string | null;
  nguoiDaiDien: string | null;
  linhVuc: string | null;
  soHopDong: number;
}

export interface ContractorPayload {
  tenNhaThau: string;
  maSoThue: string;
  diaChi: string | null;
  soDienThoai: string | null;
  email: string | null;
  nguoiDaiDien: string | null;
  linhVuc: string | null;
}
