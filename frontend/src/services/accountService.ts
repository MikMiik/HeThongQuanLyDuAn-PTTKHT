import {
  AccountResponse,
  CreateAccountPayload,
  ResetPasswordPayload,
  SetAccountLockPayload,
  UpdateAccountRolePayload,
} from "@/types/account";
import { get, patch, post, put } from "@/utils/httpRequest";

export interface AccountQueryParams {
  search?: string;
  vaiTro?: string;
  trangThai?: string;
}

const accountService = {
  getAll: (params?: AccountQueryParams) =>
    get<AccountResponse[]>("/api/accounts", { params }),
  create: (payload: CreateAccountPayload) =>
    post<AccountResponse>("/api/accounts", payload),
  assignRole: (id: string, payload: UpdateAccountRolePayload) =>
    put<AccountResponse>(`/api/accounts/${id}/role`, payload),
  setLock: (id: string, payload: SetAccountLockPayload) =>
    patch<AccountResponse>(`/api/accounts/${id}/lock`, payload),
  resetPassword: (id: string, payload: ResetPasswordPayload) =>
    post<void>(`/api/accounts/${id}/reset-password`, payload),
};

export default accountService;
