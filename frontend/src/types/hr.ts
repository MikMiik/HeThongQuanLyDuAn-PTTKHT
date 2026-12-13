import { VaiTroHeThong } from "@/types/auth";

export interface DepartmentResponse {
  maPhong: string;
  tenPhong: string;
  truongPhong: string | null;
  tenTruongPhong: string | null;
  soThanhVien: number;
  soDuAn: number;
}

export interface DepartmentPayload {
  tenPhong: string;
  truongPhong: string | null;
}

export interface MemberResponse {
  maThanhVien: string;
  maPhongBan: string;
  tenPhongBan: string;
  hoTen: string;
  soDienThoai: string | null;
  daCoTaiKhoan: boolean;
  vaiTroHeThong: VaiTroHeThong | null;
  laTruongPhong: boolean;
}

export interface MemberPayload {
  maPhongBan: string;
  hoTen: string;
  soDienThoai: string | null;
}

export interface AssignmentResponse {
  maPhanBo: string;
  maDuAn: string;
  maThanhVien: string;
  hoTen: string;
  maPhongBan: string;
  tenPhongBan: string;
  vaiTroHeThong: VaiTroHeThong | null;
  vaiTro: string;
  ngayBatDau: string;
}

export interface CreateAssignmentPayload {
  maDuAn: string;
  maThanhVien: string;
  vaiTro: string;
  ngayBatDau?: string;
}
