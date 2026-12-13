import {
  AssignmentResponse,
  CreateAssignmentPayload,
  DepartmentPayload,
  DepartmentResponse,
  MemberPayload,
  MemberResponse,
} from "@/types/hr";
import { get, post, put, remove } from "@/utils/httpRequest";

export interface MemberQueryParams {
  search?: string;
  maPhongBan?: string;
  chuaCoTaiKhoan?: boolean;
}

const hrService = {
  getDepartments: (search?: string) =>
    get<DepartmentResponse[]>("/api/departments", {
      params: search ? { search } : undefined,
    }),
  createDepartment: (payload: DepartmentPayload) =>
    post<DepartmentResponse>("/api/departments", payload),
  updateDepartment: (id: string, payload: DepartmentPayload) =>
    put<DepartmentResponse>(`/api/departments/${id}`, payload),
  deleteDepartment: (id: string) => remove<void>(`/api/departments/${id}`),

  getMembers: (params?: MemberQueryParams) =>
    get<MemberResponse[]>("/api/members", { params }),
  createMember: (payload: MemberPayload) =>
    post<MemberResponse>("/api/members", payload),
  updateMember: (id: string, payload: MemberPayload) =>
    put<MemberResponse>(`/api/members/${id}`, payload),
  deleteMember: (id: string) => remove<void>(`/api/members/${id}`),

  getProjectAssignments: (duAnId: string) =>
    get<AssignmentResponse[]>(`/api/projects/${duAnId}/assignments`),
  createAssignment: (payload: CreateAssignmentPayload) =>
    post<AssignmentResponse>("/api/assignments", payload),
  deleteAssignment: (id: string) => remove<void>(`/api/assignments/${id}`),
};

export default hrService;
