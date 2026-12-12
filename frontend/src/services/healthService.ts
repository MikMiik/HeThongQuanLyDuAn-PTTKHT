import { HealthResponse } from "@/types/health";
import { fetchAPI } from "@/utils/fetchApi";

export const healthService = {
  check: () => fetchAPI<HealthResponse>("/api/health", { cache: "no-store" }),
};
