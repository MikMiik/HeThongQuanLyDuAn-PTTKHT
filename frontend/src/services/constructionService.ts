import {
  AcceptancePayload,
  AcceptanceResponse,
  CreateDailyLogPayload,
  DailyLogResponse,
  TrangThaiHangMuc,
  WorkItemPayload,
  WorkItemResponse,
} from "@/types/construction";
import { get, patch, post, put, remove } from "@/utils/httpRequest";

const constructionService = {
  getWorkItems: (hdId: string) =>
    get<WorkItemResponse[]>(`/api/contracts/${hdId}/work-items`),
  createWorkItem: (hdId: string, payload: WorkItemPayload) =>
    post<WorkItemResponse>(`/api/contracts/${hdId}/work-items`, payload),
  updateWorkItem: (hdId: string, id: string, payload: WorkItemPayload) =>
    put<WorkItemResponse>(`/api/contracts/${hdId}/work-items/${id}`, payload),
  deleteWorkItem: (hdId: string, id: string) =>
    remove<void>(`/api/contracts/${hdId}/work-items/${id}`),
  updateWorkItemStatus: (hmId: string, trangThai: TrangThaiHangMuc) =>
    patch<WorkItemResponse>(`/api/work-items/${hmId}/status`, { trangThai }),

  getDailyLogs: (hmId: string) =>
    get<DailyLogResponse[]>(`/api/work-items/${hmId}/logs`),
  createDailyLog: (hmId: string, payload: CreateDailyLogPayload) =>
    post<DailyLogResponse>(`/api/work-items/${hmId}/logs`, payload),

  getAcceptances: (hmId: string) =>
    get<AcceptanceResponse[]>(`/api/work-items/${hmId}/acceptances`),
  createAcceptance: (hmId: string, payload: AcceptancePayload) =>
    post<AcceptanceResponse>(`/api/work-items/${hmId}/acceptances`, payload),
  updateAcceptance: (id: string, payload: AcceptancePayload) =>
    put<AcceptanceResponse>(`/api/acceptances/${id}`, payload),
  deleteAcceptance: (id: string) => remove<void>(`/api/acceptances/${id}`),
};

export default constructionService;
