export interface HealthResponse {
  status: string;
  database: string;
  tableCount: number;
  accountCount: number;
  projectCount: number;
  timestamp: string;
}
