import { Suspense } from "react";
import { AuthGuard } from "@/components/layout/AuthGuard";
import { AccountsManager } from "@/components/accounts/AccountsManager";

export default function AccountsPage() {
  return (
    <AuthGuard allowedRoles={["Admin"]}>
      <Suspense fallback={<div className="text-sm text-muted-foreground">Đang tải...</div>}>
        <AccountsManager />
      </Suspense>
    </AuthGuard>
  );
}
