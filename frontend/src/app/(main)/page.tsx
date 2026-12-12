import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { healthService } from "@/services/healthService";

export const dynamic = "force-dynamic";

export default async function HomePage() {
  const healthRes = await healthService.check();
  const isHealthy = healthRes.success && Boolean(healthRes.data);
  const health = healthRes.data;

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <h1 className="text-xl font-semibold">Tổng quan hệ thống</h1>
        <Badge variant={isHealthy ? "success" : "destructive"}>
          {isHealthy ? "Kết nối ổn định" : "Chưa kết nối Backend"}
        </Badge>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Card>
          <CardHeader>
            <CardTitle className="text-sm text-muted-foreground">
              Backend API
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-1">
            <p className="text-2xl font-semibold">:5001</p>
            <p className="text-xs text-muted-foreground">
              {isHealthy ? health?.status : healthRes.message}
            </p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-sm text-muted-foreground">
              MySQL 8.0
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-1">
            <p className="text-2xl font-semibold">
              {isHealthy ? `${health?.tableCount} bảng` : "---"}
            </p>
            <p className="text-xs text-muted-foreground">Cổng 5306 (3NF)</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-sm text-muted-foreground">
              Tài khoản mẫu
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-1">
            <p className="text-2xl font-semibold">
              {isHealthy ? health?.accountCount : "---"}
            </p>
            <p className="text-xs text-muted-foreground">5 vai trò RBAC</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-sm text-muted-foreground">
              Dự án mẫu
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-1">
            <p className="text-2xl font-semibold">
              {isHealthy ? health?.projectCount : "---"}
            </p>
            <p className="text-xs text-muted-foreground">Phase 1 Seed</p>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
