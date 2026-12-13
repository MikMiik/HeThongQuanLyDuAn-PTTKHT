import { Suspense } from "react";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { ConstructionWorkspace } from "@/components/construction/ConstructionWorkspace";

export default function ConstructionPage() {
  return (
    <AuthGuard allowedRoles={["LanhDao", "TruongPhong", "CanBoDuAn", "ThanhVien"]}>
      <Suspense fallback={<div className="text-sm text-muted-foreground">Đang tải...</div>}>
        <ConstructionWorkspace />
      </Suspense>
    </AuthGuard>
  );
}
