"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  ArrowLeft,
  ArrowRightLeft,
  Pencil,
  Plus,
  Trash2,
} from "lucide-react";
import { toast } from "sonner";
import projectService from "@/services/projectService";
import partnerService from "@/services/partnerService";
import hrService from "@/services/hrService";
import type { InvestorResponse } from "@/types/partner";
import type { MemberResponse } from "@/types/hr";
import { ROLE_LABELS } from "@/types/auth";
import {
  getTransitionLabel,
  PROJECT_STATUS_LABELS,
  PROJECT_STATUS_ORDER,
  PROJECT_STATUS_VARIANTS,
  type ProjectDetailResponse,
  type TrangThaiDuAn,
} from "@/types/project";
import { useAuthStore } from "@/store/authStore";
import {
  assignmentSchema,
  projectSchema,
  type AssignmentFormValues,
  type ProjectFormInput,
  type ProjectFormValues,
} from "@/schemas/projectSchema";
import { formatDate, formatVnd } from "@/utils/format";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { cn } from "@/lib/utils";

type DetailTab = "overview" | "contracts" | "construction" | "finance";

interface ProjectDetailViewProps {
  projectId: string;
}

export function ProjectDetailView({ projectId }: ProjectDetailViewProps) {
  const router = useRouter();
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);
  const canAssignHR = role === "LanhDao";

  const [project, setProject] = useState<ProjectDetailResponse | null>(null);
  const [investors, setInvestors] = useState<InvestorResponse[]>([]);
  const [members, setMembers] = useState<MemberResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [reloadKey, setReloadKey] = useState(0);
  const [tab, setTab] = useState<DetailTab>("overview");
  const [transitioning, setTransitioning] = useState<TrangThaiDuAn | null>(null);

  const [editOpen, setEditOpen] = useState(false);
  const [assignOpen, setAssignOpen] = useState(false);

  const editForm = useForm<ProjectFormInput, unknown, ProjectFormValues>({
    resolver: zodResolver(projectSchema),
  });

  const assignForm = useForm<AssignmentFormValues>({
    resolver: zodResolver(assignmentSchema),
    defaultValues: { maThanhVien: "", vaiTro: "", ngayBatDau: "" },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      setErrorMsg(null);
      const res = await projectService.getById(projectId);
      if (!active) return;
      if (res.success && res.data) {
        setProject(res.data);
      } else {
        setErrorMsg(res.message || "Không tìm thấy dự án");
      }
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [projectId, reloadKey]);

  async function openEditModal() {
    if (!project) return;
    const invRes = await partnerService.getInvestors();
    if (invRes.success && invRes.data) setInvestors(invRes.data);

    editForm.reset({
      tenDuAn: project.tenDuAn,
      maChuDauTu: project.maChuDauTu,
      ngayBatDau: project.ngayBatDau,
      ngayKetThuc: project.ngayKetThuc,
      diaDiem: project.diaDiem ?? "",
      tongVonDuToan: String(project.tongVonDuToan),
    });
    setEditOpen(true);
  }

  async function onEditSubmit(values: ProjectFormValues) {
    if (!project) return;
    const res = await projectService.update(project.maDuAn, {
      tenDuAn: values.tenDuAn,
      maChuDauTu: values.maChuDauTu,
      ngayBatDau: values.ngayBatDau,
      ngayKetThuc: values.ngayKetThuc,
      diaDiem: values.diaDiem || null,
      tongVonDuToan: values.tongVonDuToan,
    });
    if (!res.success || !res.data) {
      toast.error(res.message || "Cập nhật dự án thất bại");
      return;
    }
    toast.success("Đã cập nhật dự án");
    setProject(res.data);
    setEditOpen(false);
  }

  async function handleDelete() {
    if (!project) return;
    if (!window.confirm(`Xóa dự án ${project.maDuAn} - ${project.tenDuAn}?`)) return;
    const res = await projectService.delete(project.maDuAn);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa dự án");
      return;
    }
    toast.success("Đã xóa dự án");
    router.replace("/projects");
  }

  async function handleTransition(target: TrangThaiDuAn) {
    if (!project) return;
    const label = getTransitionLabel(project.trangThai, target);
    if (!window.confirm(`Xác nhận chuyển trạng thái dự án: ${label}?`)) return;

    setTransitioning(target);
    const res = await projectService.transition(project.maDuAn, target);
    setTransitioning(null);

    if (!res.success || !res.data) {
      toast.error(res.message || "Chuyển trạng thái thất bại");
      return;
    }
    toast.success(`Đã chuyển sang: ${PROJECT_STATUS_LABELS[target]}`);
    setProject(res.data);
  }

  async function openAssignModal() {
    const res = await hrService.getMembers();
    if (res.success && res.data) setMembers(res.data);
    assignForm.reset({
      maThanhVien: "",
      vaiTro: "",
      ngayBatDau: new Date().toISOString().slice(0, 10),
    });
    setAssignOpen(true);
  }

  async function onAssignSubmit(values: AssignmentFormValues) {
    if (!project) return;
    const res = await hrService.createAssignment({
      maDuAn: project.maDuAn,
      maThanhVien: values.maThanhVien,
      vaiTro: values.vaiTro,
      ngayBatDau: values.ngayBatDau || undefined,
    });
    if (!res.success) {
      toast.error(res.message || "Phân bổ nhân sự thất bại");
      return;
    }
    toast.success("Đã phân bổ nhân sự");
    setAssignOpen(false);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteAssignment(maPhanBo: string, hoTen: string) {
    if (!window.confirm(`Gỡ phân bổ của ${hoTen}?`)) return;
    const res = await hrService.deleteAssignment(maPhanBo);
    if (!res.success) {
      toast.error(res.message || "Không thể gỡ phân bổ");
      return;
    }
    toast.success("Đã gỡ phân bổ");
    setReloadKey((k) => k + 1);
  }

  if (loading) {
    return <p className="text-sm text-muted-foreground">Đang tải chi tiết dự án...</p>;
  }

  if (errorMsg || !project) {
    return (
      <div className="space-y-3">
        <Link
          href="/projects"
          className="inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground"
        >
          <ArrowLeft className="size-4" />
          <span>Quay lại danh sách dự án</span>
        </Link>
        <Card>
          <CardContent className="py-8 text-center text-sm text-destructive">
            {errorMsg || "Không tìm thấy dự án"}
          </CardContent>
        </Card>
      </div>
    );
  }

  const currentIdx = PROJECT_STATUS_ORDER.indexOf(project.trangThai);

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-1">
          <Link
            href="/projects"
            className="inline-flex items-center gap-1 text-xs text-muted-foreground hover:text-foreground"
          >
            <ArrowLeft className="size-3.5" />
            <span>Danh sách dự án</span>
          </Link>
          <div className="flex flex-wrap items-center gap-2.5">
            <span className="font-mono text-sm text-muted-foreground">
              {project.maDuAn}
            </span>
            <Badge variant={PROJECT_STATUS_VARIANTS[project.trangThai]}>
              {PROJECT_STATUS_LABELS[project.trangThai]}
            </Badge>
          </div>
          <h1 className="text-xl font-semibold">{project.tenDuAn}</h1>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          {project.allowedTransitions.map((target) => (
            <Button
              key={target}
              size="sm"
              variant={
                target === "ChuanBi" || target === "TamDung" ? "outline" : "default"
              }
              disabled={transitioning !== null}
              onClick={() => handleTransition(target)}
            >
              <ArrowRightLeft className="size-3.5" />
              <span>
                {transitioning === target
                  ? "Đang chuyển..."
                  : getTransitionLabel(project.trangThai, target)}
              </span>
            </Button>
          ))}
          {project.canEdit && (
            <Button size="sm" variant="outline" onClick={openEditModal}>
              <Pencil className="size-3.5" />
              <span>Sửa</span>
            </Button>
          )}
          {project.canDelete && (
            <Button
              size="sm"
              variant="outline"
              onClick={handleDelete}
              className="text-destructive hover:text-destructive"
            >
              <Trash2 className="size-3.5" />
              <span>Xóa</span>
            </Button>
          )}
        </div>
      </div>

      {/* Thanh tiến trình vòng đời 8 trạng thái */}
      <Card>
        <CardContent className="py-3 px-4 overflow-x-auto">
          <div className="flex items-center gap-1.5 min-w-max">
            {PROJECT_STATUS_ORDER.map((st, idx) => {
              const isCurrent = st === project.trangThai;
              const isPassed = idx < currentIdx && project.trangThai !== "TamDung";
              return (
                <div key={st} className="flex items-center gap-1.5">
                  <span
                    className={cn(
                      "rounded-md px-2.5 py-1 text-xs font-medium transition-colors",
                      isCurrent
                        ? "bg-primary text-primary-foreground"
                        : isPassed
                          ? "bg-emerald-500/15 text-emerald-700 dark:text-emerald-400"
                          : "bg-muted text-muted-foreground",
                    )}
                  >
                    {PROJECT_STATUS_LABELS[st]}
                  </span>
                  {idx < PROJECT_STATUS_ORDER.length - 1 && (
                    <span className="text-xs text-muted-foreground">→</span>
                  )}
                </div>
              );
            })}
          </div>
        </CardContent>
      </Card>

      {/* 4 Tab chuẩn UI-04 */}
      <div className="flex items-center gap-2 border-b border-border overflow-x-auto">
        {(
          [
            { id: "overview", label: "Tổng quan" },
            { id: "contracts", label: `Hợp đồng (${project.soHopDong})` },
            { id: "construction", label: "Hạng mục & Nghiệm thu" },
            { id: "finance", label: "Vốn & Giải ngân" },
          ] as { id: DetailTab; label: string }[]
        ).map((item) => (
          <button
            key={item.id}
            type="button"
            onClick={() => setTab(item.id)}
            className={cn(
              "px-4 py-2 text-sm font-medium border-b-2 whitespace-nowrap transition-colors",
              tab === item.id
                ? "border-primary text-primary"
                : "border-transparent text-muted-foreground hover:text-foreground",
            )}
          >
            {item.label}
          </button>
        ))}
      </div>

      {tab === "overview" && (
        <div className="space-y-5">
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
            <Card>
              <CardHeader className="pb-1">
                <CardTitle className="text-xs font-medium text-muted-foreground">
                  Tổng vốn dự toán
                </CardTitle>
              </CardHeader>
              <CardContent className="text-lg font-semibold">
                {formatVnd(project.tongVonDuToan)}
              </CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-1">
                <CardTitle className="text-xs font-medium text-muted-foreground">
                  Tổng giá trị hợp đồng
                </CardTitle>
              </CardHeader>
              <CardContent className="text-lg font-semibold">
                {formatVnd(project.tongGiaTriHopDong)}
              </CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-1">
                <CardTitle className="text-xs font-medium text-muted-foreground">
                  Kế hoạch vốn
                </CardTitle>
              </CardHeader>
              <CardContent className="text-lg font-semibold">
                {formatVnd(project.tongKeHoachVon)}
              </CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-1">
                <CardTitle className="text-xs font-medium text-muted-foreground">
                  Đã giải ngân
                </CardTitle>
              </CardHeader>
              <CardContent className="text-lg font-semibold">
                {formatVnd(project.tongDaGiaiNgan)}
              </CardContent>
            </Card>
          </div>

          <Card>
            <CardHeader>
              <CardTitle className="text-base">Thông tin chung</CardTitle>
            </CardHeader>
            <CardContent className="grid grid-cols-1 md:grid-cols-2 gap-4 text-sm">
              <div>
                <p className="text-xs text-muted-foreground">Chủ đầu tư</p>
                <p className="font-medium">
                  {project.tenChuDauTu} ({project.maChuDauTu})
                </p>
              </div>
              <div>
                <p className="text-xs text-muted-foreground">Phòng ban phụ trách</p>
                <p className="font-medium">
                  {project.tenPhong} ({project.maPhong})
                </p>
              </div>
              <div>
                <p className="text-xs text-muted-foreground">Thời gian thực hiện</p>
                <p className="font-medium">
                  {formatDate(project.ngayBatDau)} – {formatDate(project.ngayKetThuc)}
                </p>
              </div>
              <div>
                <p className="text-xs text-muted-foreground">Địa điểm</p>
                <p className="font-medium">{project.diaDiem || "—"}</p>
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0">
              <CardTitle className="text-base">
                Nhân sự tham gia ({project.phanBos.length})
              </CardTitle>
              {canAssignHR && (
                <Button size="sm" onClick={openAssignModal}>
                  <Plus className="size-3.5" />
                  <span>Phân bổ</span>
                </Button>
              )}
            </CardHeader>
            <CardContent className="p-0 overflow-x-auto">
              <table className="w-full text-sm">
                <thead>
                  <tr className="border-y border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                    <th className="px-4 py-2.5">Mã PB</th>
                    <th className="px-4 py-2.5">Thành viên</th>
                    <th className="px-4 py-2.5">Phòng ban</th>
                    <th className="px-4 py-2.5">Vai trò dự án</th>
                    <th className="px-4 py-2.5">Vai trò hệ thống</th>
                    <th className="px-4 py-2.5">Ngày bắt đầu</th>
                    {canAssignHR && <th className="px-4 py-2.5 text-right">Thao tác</th>}
                  </tr>
                </thead>
                <tbody>
                  {project.phanBos.length === 0 ? (
                    <tr>
                      <td
                        colSpan={canAssignHR ? 7 : 6}
                        className="px-4 py-6 text-center text-muted-foreground"
                      >
                        Chưa có nhân sự được phân bổ
                      </td>
                    </tr>
                  ) : (
                    project.phanBos.map((pb) => (
                      <tr
                        key={pb.maPhanBo}
                        className="border-b border-border last:border-0 hover:bg-muted/20"
                      >
                        <td className="px-4 py-2.5 font-mono text-xs">{pb.maPhanBo}</td>
                        <td className="px-4 py-2.5 font-medium">
                          {pb.hoTen}{" "}
                          <span className="text-xs text-muted-foreground">
                            ({pb.maThanhVien})
                          </span>
                        </td>
                        <td className="px-4 py-2.5 text-muted-foreground">
                          {pb.tenPhongBan}
                        </td>
                        <td className="px-4 py-2.5">{pb.vaiTro}</td>
                        <td className="px-4 py-2.5">
                          {pb.vaiTroHeThong ? (
                            <Badge variant="secondary">
                              {ROLE_LABELS[pb.vaiTroHeThong]}
                            </Badge>
                          ) : (
                            "—"
                          )}
                        </td>
                        <td className="px-4 py-2.5 text-muted-foreground">
                          {formatDate(pb.ngayBatDau)}
                        </td>
                        {canAssignHR && (
                          <td className="px-4 py-2.5 text-right">
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() =>
                                handleDeleteAssignment(pb.maPhanBo, pb.hoTen)
                              }
                              className="text-destructive hover:text-destructive"
                            >
                              <Trash2 className="size-3.5" />
                              <span>Gỡ</span>
                            </Button>
                          </td>
                        )}
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            </CardContent>
          </Card>
        </div>
      )}

      {tab === "contracts" && (
        <Card>
          <CardContent className="py-10 text-center text-sm text-muted-foreground">
            Quản lý hợp đồng theo dự án sẽ được kích hoạt ở Phase 4.
          </CardContent>
        </Card>
      )}

      {tab === "construction" && (
        <Card>
          <CardContent className="py-10 text-center text-sm text-muted-foreground">
            Hạng mục, nhật ký thi công và nghiệm thu sẽ được kích hoạt ở Phase 4.
          </CardContent>
        </Card>
      )}

      {tab === "finance" && (
        <Card>
          <CardContent className="py-10 text-center text-sm text-muted-foreground">
            Kế hoạch vốn năm và giải ngân sẽ được kích hoạt ở Phase 5.
          </CardContent>
        </Card>
      )}

      <Modal
        open={editOpen}
        onClose={() => setEditOpen(false)}
        title="Sửa dự án"
      >
        <form onSubmit={editForm.handleSubmit(onEditSubmit)} className="space-y-3">
          <div className="space-y-1">
            <label htmlFor="editTenDuAn" className="text-sm font-medium">
              Tên dự án
            </label>
            <Input id="editTenDuAn" {...editForm.register("tenDuAn")} />
            {editForm.formState.errors.tenDuAn && (
              <p className="text-xs text-destructive">
                {editForm.formState.errors.tenDuAn.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="editMaChuDauTu" className="text-sm font-medium">
              Chủ đầu tư
            </label>
            <Select id="editMaChuDauTu" {...editForm.register("maChuDauTu")}>
              {investors.map((inv) => (
                <option key={inv.maChuDauTu} value={inv.maChuDauTu}>
                  {inv.maChuDauTu} - {inv.tenChuDauTu}
                </option>
              ))}
            </Select>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="editNgayBatDau" className="text-sm font-medium">
                Ngày bắt đầu
              </label>
              <Input
                id="editNgayBatDau"
                type="date"
                {...editForm.register("ngayBatDau")}
              />
            </div>
            <div className="space-y-1">
              <label htmlFor="editNgayKetThuc" className="text-sm font-medium">
                Ngày kết thúc
              </label>
              <Input
                id="editNgayKetThuc"
                type="date"
                {...editForm.register("ngayKetThuc")}
              />
              {editForm.formState.errors.ngayKetThuc && (
                <p className="text-xs text-destructive">
                  {editForm.formState.errors.ngayKetThuc.message}
                </p>
              )}
            </div>
          </div>

          <div className="space-y-1">
            <label htmlFor="editTongVon" className="text-sm font-medium">
              Tổng vốn dự toán (VNĐ)
            </label>
            <Input
              id="editTongVon"
              type="number"
              min={1}
              step="any"
              {...editForm.register("tongVonDuToan")}
            />
            {editForm.formState.errors.tongVonDuToan && (
              <p className="text-xs text-destructive">
                {editForm.formState.errors.tongVonDuToan.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="editDiaDiem" className="text-sm font-medium">
              Địa điểm
            </label>
            <Input id="editDiaDiem" {...editForm.register("diaDiem")} />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setEditOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={editForm.formState.isSubmitting}>
              {editForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={assignOpen}
        onClose={() => setAssignOpen(false)}
        title="Phân bổ nhân sự"
      >
        <form onSubmit={assignForm.handleSubmit(onAssignSubmit)} className="space-y-3">
          <div className="space-y-1">
            <label htmlFor="assignMember" className="text-sm font-medium">
              Thành viên
            </label>
            <Select id="assignMember" {...assignForm.register("maThanhVien")}>
              <option value="">-- Chọn thành viên --</option>
              {members.map((m) => (
                <option key={m.maThanhVien} value={m.maThanhVien}>
                  {m.maThanhVien} - {m.hoTen} ({m.tenPhongBan})
                </option>
              ))}
            </Select>
            {assignForm.formState.errors.maThanhVien && (
              <p className="text-xs text-destructive">
                {assignForm.formState.errors.maThanhVien.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="assignRole" className="text-sm font-medium">
              Vai trò trong dự án
            </label>
            <Input
              id="assignRole"
              placeholder="Cán bộ quản lý, Kỹ sư giám sát..."
              {...assignForm.register("vaiTro")}
            />
            {assignForm.formState.errors.vaiTro && (
              <p className="text-xs text-destructive">
                {assignForm.formState.errors.vaiTro.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="assignDate" className="text-sm font-medium">
              Ngày bắt đầu
            </label>
            <Input id="assignDate" type="date" {...assignForm.register("ngayBatDau")} />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setAssignOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={assignForm.formState.isSubmitting}>
              {assignForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
