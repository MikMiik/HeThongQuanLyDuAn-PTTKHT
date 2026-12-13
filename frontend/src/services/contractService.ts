import {
  ContractResponse,
  CreateContractPayload,
  UpdateContractPayload,
} from "@/types/contract";
import { get, post, put, remove } from "@/utils/httpRequest";

export interface ContractQueryParams {
  search?: string;
  maDuAn?: string;
  maNhaThau?: string;
  hanHopDong?: string;
}

const contractService = {
  getAll: (params?: ContractQueryParams) =>
    get<ContractResponse[]>("/api/contracts", { params }),
  create: (payload: CreateContractPayload) =>
    post<ContractResponse>("/api/contracts", payload),
  update: (id: string, payload: UpdateContractPayload) =>
    put<ContractResponse>(`/api/contracts/${id}`, payload),
  delete: (id: string) => remove<void>(`/api/contracts/${id}`),
};

export default contractService;
