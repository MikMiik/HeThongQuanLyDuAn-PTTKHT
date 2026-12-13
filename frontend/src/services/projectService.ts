import {
  ProjectDetailResponse,
  ProjectListItemResponse,
  ProjectPayload,
  TrangThaiDuAn,
} from "@/types/project";
import { get, post, put, remove } from "@/utils/httpRequest";

export interface ProjectQueryParams {
  search?: string;
  maChuDauTu?: string;
  nam?: string;
  trangThai?: string;
}

const projectService = {
  getAll: (params?: ProjectQueryParams) =>
    get<ProjectListItemResponse[]>("/api/projects", { params }),
  getById: (id: string) => get<ProjectDetailResponse>(`/api/projects/${id}`),
  create: (payload: ProjectPayload) =>
    post<ProjectDetailResponse>("/api/projects", payload),
  update: (id: string, payload: ProjectPayload) =>
    put<ProjectDetailResponse>(`/api/projects/${id}`, payload),
  delete: (id: string) => remove<void>(`/api/projects/${id}`),
  transition: (id: string, trangThaiDich: TrangThaiDuAn) =>
    post<ProjectDetailResponse>(`/api/projects/${id}/transition`, {
      trangThaiDich,
    }),
};

export default projectService;
