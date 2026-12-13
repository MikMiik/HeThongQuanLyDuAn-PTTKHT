import {
  CapitalByInvestorResponse,
  ContractorCompletionReportResponse,
  DashboardResponse,
  ExpiringContractReportResponse,
  FailedWorkItemReportResponse,
  ProjectProgressReportResponse,
  QuarterlyDisbursementResponse,
} from "@/types/report";
import { get } from "@/utils/httpRequest";

const reportService = {
  getDashboard: () => get<DashboardResponse>("/api/reports/dashboard"),
  getCapitalByInvestor: () =>
    get<CapitalByInvestorResponse[]>("/api/reports/capital-by-investor"),
  getQuarterlyDisbursement: (year: number) =>
    get<QuarterlyDisbursementResponse[]>("/api/reports/quarterly-disbursement", {
      params: { year },
    }),
  getProjectProgress: (maChuDauTu?: string) =>
    get<ProjectProgressReportResponse[]>("/api/reports/project-progress", {
      params: maChuDauTu ? { maChuDauTu } : undefined,
    }),
  getFailedWorkItems: () =>
    get<FailedWorkItemReportResponse[]>("/api/reports/failed-work-items"),
  getContractorCompletion: () =>
    get<ContractorCompletionReportResponse[]>("/api/reports/contractor-completion"),
  getExpiringContracts: (days = 30) =>
    get<ExpiringContractReportResponse[]>("/api/reports/expiring-contracts", {
      params: { days },
    }),
};

export default reportService;
