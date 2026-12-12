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

const authService = {
  me: () => get<AuthUserResponse>("/api/auth/me"),
  login: (payload: LoginPayload) => post<LoginResponse>("/api/auth/login", payload),
  logout: () => post<void>("/api/auth/logout"),
};

export default authService;
