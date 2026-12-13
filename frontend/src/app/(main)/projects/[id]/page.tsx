import { AuthGuard } from "@/components/layout/AuthGuard";
import { ProjectDetailView } from "@/components/projects/ProjectDetailView";

interface ProjectDetailPageProps {
  params: Promise<{ id: string }>;
}

export default async function ProjectDetailPage({ params }: ProjectDetailPageProps) {
  const { id } = await params;
  return (
    <AuthGuard allowedRoles={["LanhDao", "TruongPhong", "CanBoDuAn", "ThanhVien"]}>
      <ProjectDetailView projectId={id} />
    </AuthGuard>
  );
}
