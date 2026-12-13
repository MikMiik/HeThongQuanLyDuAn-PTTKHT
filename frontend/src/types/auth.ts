export type VaiTroHeThong =
  | "Admin"
  | "LanhDao"
  | "TruongPhong"
  | "CanBoDuAn"
  | "ThanhVien";

export const ROLE_LABELS: Record<VaiTroHeThong, string> = {
  Admin: "Quản trị",
  LanhDao: "Lãnh đạo",
  TruongPhong: "Trưởng phòng",
  CanBoDuAn: "Cán bộ dự án",
  ThanhVien: "Thành viên",
};

export const ALL_ROLES: VaiTroHeThong[] = [
  "Admin",
  "LanhDao",
  "TruongPhong",
  "CanBoDuAn",
  "ThanhVien",
];

export interface AuthUserResponse {
  maTaiKhoan: string;
  maThanhVien: string;
  tenDangNhap: string;
  hoTen: string;
  maPhongBan: string;
  tenPhongBan: string;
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
