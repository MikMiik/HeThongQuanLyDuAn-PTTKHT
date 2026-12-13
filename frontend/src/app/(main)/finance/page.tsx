import { AuthGuard } from "@/components/layout/AuthGuard";
import { FinanceWorkspace } from "@/components/finance/FinanceWorkspace";

export default function FinancePage() {
  return (
    <AuthGuard allowedRoles={["LanhDao", "TruongPhong", "CanBoDuAn"]}>
      <FinanceWorkspace />
    </AuthGuard>
  );
}
