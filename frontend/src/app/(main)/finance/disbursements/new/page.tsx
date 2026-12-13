import { Suspense } from "react";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { NewDisbursementForm } from "@/components/finance/NewDisbursementForm";

export default function NewDisbursementPage() {
  return (
    <AuthGuard allowedRoles={["CanBoDuAn"]}>
      <Suspense fallback={<div className="text-sm text-muted-foreground">Đang tải...</div>}>
        <NewDisbursementForm />
      </Suspense>
    </AuthGuard>
  );
}
