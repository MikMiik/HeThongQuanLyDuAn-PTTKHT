import { VaiTroHeThong } from "@/types/auth";

export interface AccountResponse {
  maTaiKhoan: string;
  maThanhVien: string;
  hoTen: string;
  maPhongBan: string;
  tenPhongBan: string;
  tenDangNhap: string;
  vaiTroHeThong: VaiTroHeThong;
  trangThai: boolean;
  soLanSai: number;
  khoaDen: string | null;
  dangBiKhoaTam: boolean;
}

export interface CreateAccountPayload {
  maThanhVien: string;
  tenDangNhap: string;
  matKhau: string;
  vaiTroHeThong: VaiTroHeThong;
}

export interface UpdateAccountRolePayload {
  vaiTroHeThong: VaiTroHeThong;
}

export interface SetAccountLockPayload {
  locked: boolean;
}

export interface ResetPasswordPayload {
  matKhauMoi: string;
}
