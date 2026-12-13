import { Suspense } from "react";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { PartnersManager } from "@/components/partners/PartnersManager";

export default function ContractsPage() {
  return (
    <AuthGuard allowedRoles={["LanhDao", "TruongPhong", "CanBoDuAn"]}>
      <Suspense fallback={<div className="text-sm text-muted-foreground">Đang tải...</div>}>
        <PartnersManager />
      </Suspense>
    </AuthGuard>
  );
}
