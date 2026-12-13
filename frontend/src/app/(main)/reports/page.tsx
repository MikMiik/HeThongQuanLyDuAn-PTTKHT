import { AuthGuard } from "@/components/layout/AuthGuard";
import { ReportsCenter } from "@/components/reports/ReportsCenter";

export default function ReportsPage() {
  return (
    <AuthGuard allowedRoles={["LanhDao", "TruongPhong"]}>
      <ReportsCenter />
    </AuthGuard>
  );
}
