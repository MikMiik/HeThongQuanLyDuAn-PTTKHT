import {
  ContractorPayload,
  ContractorResponse,
  InvestorPayload,
  InvestorResponse,
} from "@/types/partner";
import { get, post, put, remove } from "@/utils/httpRequest";

const partnerService = {
  getInvestors: (search?: string) =>
    get<InvestorResponse[]>("/api/investors", {
      params: search ? { search } : undefined,
    }),
  createInvestor: (payload: InvestorPayload) =>
    post<InvestorResponse>("/api/investors", payload),
  updateInvestor: (id: string, payload: InvestorPayload) =>
    put<InvestorResponse>(`/api/investors/${id}`, payload),
  deleteInvestor: (id: string) => remove<void>(`/api/investors/${id}`),

  getContractors: (search?: string) =>
    get<ContractorResponse[]>("/api/contractors", {
      params: search ? { search } : undefined,
    }),
  createContractor: (payload: ContractorPayload) =>
    post<ContractorResponse>("/api/contractors", payload),
  updateContractor: (id: string, payload: ContractorPayload) =>
    put<ContractorResponse>(`/api/contractors/${id}`, payload),
  deleteContractor: (id: string) => remove<void>(`/api/contractors/${id}`),
};

export default partnerService;
