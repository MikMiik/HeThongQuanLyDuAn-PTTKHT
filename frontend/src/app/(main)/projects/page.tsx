import { Suspense } from "react";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { ProjectsManager } from "@/components/projects/ProjectsManager";

export default function ProjectsPage() {
  return (
    <AuthGuard allowedRoles={["LanhDao", "TruongPhong", "CanBoDuAn", "ThanhVien"]}>
      <Suspense fallback={<div className="text-sm text-muted-foreground">Đang tải...</div>}>
        <ProjectsManager />
      </Suspense>
    </AuthGuard>
  );
}
