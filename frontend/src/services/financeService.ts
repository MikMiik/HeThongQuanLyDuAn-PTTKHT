import {
  CapitalPlanResponse,
  CreateCapitalPlanPayload,
  CreateDisbursementPayload,
  DisbursementResponse,
  EligibleAcceptanceResponse,
  TrangThaiGiaiNgan,
  TrangThaiKHV,
} from "@/types/finance";
import { get, patch, post, put } from "@/utils/httpRequest";

const financeService = {
  getCapitalPlans: (params?: { maDuAn?: string; nam?: string; trangThai?: string }) =>
    get<CapitalPlanResponse[]>("/api/capital-plans", { params }),
  getProjectCapitalPlans: (duAnId: string) =>
    get<CapitalPlanResponse[]>(`/api/projects/${duAnId}/capital-plans`),
  createCapitalPlan: (payload: CreateCapitalPlanPayload) =>
    post<CapitalPlanResponse>("/api/capital-plans", payload),
  updateCapitalPlan: (id: string, soVonPhanBo: number) =>
    put<CapitalPlanResponse>(`/api/capital-plans/${id}`, { soVonPhanBo }),
  updateCapitalPlanStatus: (id: string, trangThaiDich: TrangThaiKHV) =>
    patch<CapitalPlanResponse>(`/api/capital-plans/${id}/status`, { trangThaiDich }),

  getDisbursements: (params?: {
    maDuAn?: string;
    maHopDong?: string;
    maKeHoachVon?: string;
    trangThai?: string;
  }) => get<DisbursementResponse[]>("/api/disbursements", { params }),
  getDisbursementById: (id: string) =>
    get<DisbursementResponse>(`/api/disbursements/${id}`),
  getEligibleAcceptances: (hdId: string) =>
    get<EligibleAcceptanceResponse[]>(`/api/contracts/${hdId}/eligible-acceptances`),
  createDisbursement: (payload: CreateDisbursementPayload) =>
    post<DisbursementResponse>("/api/disbursements", payload),
  updateDisbursementStatus: (id: string, trangThaiDich: TrangThaiGiaiNgan) =>
    patch<DisbursementResponse>(`/api/disbursements/${id}/status`, { trangThaiDich }),
};

export default financeService;
