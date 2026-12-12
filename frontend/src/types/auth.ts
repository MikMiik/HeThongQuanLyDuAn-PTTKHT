export type VaiTroHeThong =
  | "Admin"
  | "LanhDao"
  | "TruongPhong"
  | "CanBoDuAn"
  | "ThanhVien";

export interface AuthUserResponse {
  maTaiKhoan: string;
  maThanhVien: string;
  tenDangNhap: string;
  hoTen: string;
  maPhongBan: string;
  vaiTroHeThong: VaiTroHeThong;
}

export interface AuthState {
  user: AuthUserResponse | null;
  token: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  _hasHydrated: boolean;
  setHasHydrated: (value: boolean) => void;
  login: (user: AuthUserResponse, token: string) => void;
  logout: () => void;
  updateUser: (userData: Partial<AuthUserResponse>) => void;
  setLoading: (isLoading: boolean) => void;
}
