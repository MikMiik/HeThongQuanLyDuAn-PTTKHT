import { AuthUserResponse } from "@/types/auth";
import { get, post } from "@/utils/httpRequest";

export interface LoginPayload {
  tenDangNhap: string;
  matKhau: string;
}

export interface LoginResponse {
  token: string;
  user: AuthUserResponse;
}

export interface ChangePasswordPayload {
  matKhauCu: string;
  matKhauMoi: string;
}

const authService = {
  me: () => get<AuthUserResponse>("/api/auth/me"),
  login: (payload: LoginPayload) => post<LoginResponse>("/api/auth/login", payload),
  changePassword: (payload: ChangePasswordPayload) =>
    post<void>("/api/auth/change-password", payload),
  logout: () => post<void>("/api/auth/logout"),
};

export default authService;
