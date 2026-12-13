import { Suspense } from "react";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { HRManager } from "@/components/hr/HRManager";

export default function HRPage() {
  return (
    <AuthGuard allowedRoles={["LanhDao"]}>
      <Suspense fallback={<div className="text-sm text-muted-foreground">Đang tải...</div>}>
        <HRManager />
      </Suspense>
    </AuthGuard>
  );
}
