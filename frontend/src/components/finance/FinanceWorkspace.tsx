"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  CheckCircle2,
  Pencil,
  Plus,
  RotateCcw,
  Send,
  XCircle,
} from "lucide-react";
import { toast } from "sonner";
import financeService from "@/services/financeService";
import projectService from "@/services/projectService";
import {
  DISBURSEMENT_STATUS_LABELS,
  DISBURSEMENT_STATUS_VARIANTS,
  KHV_STATUS_LABELS,
  KHV_STATUS_VARIANTS,
  type CapitalPlanResponse,
  type DisbursementResponse,
  type TrangThaiGiaiNgan,
  type TrangThaiKHV,
} from "@/types/finance";
import type { ProjectListItemResponse } from "@/types/project";
import { useAuthStore } from "@/store/authStore";
import {
  createCapitalPlanSchema,
  updateCapitalPlanSchema,
  type CreateCapitalPlanInput,
  type CreateCapitalPlanValues,
  type UpdateCapitalPlanInput,
  type UpdateCapitalPlanValues,
} from "@/schemas/financeSchema";
import { formatDate, formatVnd } from "@/utils/format";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { cn } from "@/lib/utils";

type FinanceTab = "plans" | "disbursements";

interface FinanceWorkspaceProps {
  projectId?: string;
  onChanged?: () => void;
}

export function FinanceWorkspace({ projectId, onChanged }: FinanceWorkspaceProps) {
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);
  const isTruongPhong = role === "TruongPhong";
  const isLanhDao = role === "LanhDao";
  const isCanBo = role === "CanBoDuAn";

  const [tab, setTab] = useState<FinanceTab>("plans");
  const [plans, setPlans] = useState<CapitalPlanResponse[]>([]);
  const [disbursements, setDisbursements] = useState<DisbursementResponse[]>([]);
  const [projects, setProjects] = useState<ProjectListItemResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  const [createPlanOpen, setCreatePlanOpen] = useState(false);
  const [editingPlan, setEditingPlan] = useState<CapitalPlanResponse | null>(null);

  const createPlanForm = useForm<
    CreateCapitalPlanInput,
    unknown,
    CreateCapitalPlanValues
  >({
    resolver: zodResolver(createCapitalPlanSchema),
    defaultValues: {
      maDuAn: projectId ?? "",
      nam: String(new Date().getFullYear()),
      soVonPhanBo: "",
    },
  });

  const editPlanForm = useForm<
    UpdateCapitalPlanInput,
    unknown,
    UpdateCapitalPlanValues
  >({
    resolver: zodResolver(updateCapitalPlanSchema),
    defaultValues: { soVonPhanBo: "" },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const [planRes, disbRes, projRes] = await Promise.all([
        projectId
          ? financeService.getProjectCapitalPlans(projectId)
          : financeService.getCapitalPlans(),
        financeService.getDisbursements(projectId ? { maDuAn: projectId } : undefined),
        projectId ? Promise.resolve(null) : projectService.getAll(),
      ]);
      if (!active) return;

      if (planRes.success && planRes.data) setPlans(planRes.data);
      else toast.error(planRes.message || "Không tải được kế hoạch vốn");

      if (disbRes.success && disbRes.data) setDisbursements(disbRes.data);
      else toast.error(disbRes.message || "Không tải được danh sách giải ngân");

      if (projRes && projRes.success && projRes.data) setProjects(projRes.data);
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [projectId, reloadKey]);

  function openCreatePlan() {
    const eligible = projects.find(
      (p) => p.trangThai === "PheDuyet" || p.trangThai === "DangThucHien",
    );
    createPlanForm.reset({
      maDuAn: projectId ?? eligible?.maDuAn ?? "",
      nam: String(new Date().getFullYear()),
      soVonPhanBo: "",
    });
    setCreatePlanOpen(true);
  }

  async function onCreatePlan(values: CreateCapitalPlanValues) {
    const res = await financeService.createCapitalPlan({
      maDuAn: projectId ?? values.maDuAn,
      nam: values.nam,
      soVonPhanBo: values.soVonPhanBo,
    });
    if (!res.success) {
      toast.error(res.message || "Tạo kế hoạch vốn thất bại");
      return;
    }
    toast.success("Đã tạo kế hoạch vốn");
    setCreatePlanOpen(false);
    setReloadKey((k) => k + 1);
    onChanged?.();
  }

  function openEditPlan(plan: CapitalPlanResponse) {
    setEditingPlan(plan);
    editPlanForm.reset({ soVonPhanBo: String(plan.soVonPhanBo) });
  }

  async function onEditPlan(values: UpdateCapitalPlanValues) {
    if (!editingPlan) return;
    const res = await financeService.updateCapitalPlan(
      editingPlan.maKeHoachVon,
      values.soVonPhanBo,
    );
    if (!res.success) {
      toast.error(res.message || "Điều chỉnh kế hoạch vốn thất bại");
      return;
    }
    toast.success("Đã cập nhật kế hoạch vốn");
    setEditingPlan(null);
    setReloadKey((k) => k + 1);
    onChanged?.();
  }

  async function handlePlanStatus(plan: CapitalPlanResponse, target: TrangThaiKHV) {
    const res = await financeService.updateCapitalPlanStatus(
      plan.maKeHoachVon,
      target,
    );
    if (!res.success) {
      toast.error(res.message || "Cập nhật trạng thái thất bại");
      return;
    }
    toast.success(`Đã chuyển sang: ${KHV_STATUS_LABELS[target]}`);
    setReloadKey((k) => k + 1);
    onChanged?.();
  }

  async function handleDisbursementStatus(
    gn: DisbursementResponse,
    target: TrangThaiGiaiNgan,
  ) {
    const label = DISBURSEMENT_STATUS_LABELS[target];
    if (!window.confirm(`Xác nhận chốt đợt giải ngân ${gn.maGiaiNgan}: ${label}?`)) {
      return;
    }
    const res = await financeService.updateDisbursementStatus(
      gn.maGiaiNgan,
      target,
    );
    if (!res.success) {
      toast.error(res.message || "Cập nhật trạng thái giải ngân thất bại");
      return;
    }
    toast.success(`Đã xác nhận: ${label}`);
    setReloadKey((k) => k + 1);
    onChanged?.();
  }

  const eligibleProjects = projects.filter(
    (p) => p.trangThai === "PheDuyet" || p.trangThai === "DangThucHien",
  );

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        {!projectId ? (
          <h1 className="text-xl font-semibold">Vốn &amp; Giải ngân</h1>
        ) : (
          <h2 className="text-base font-semibold">Kế hoạch vốn &amp; Giải ngân</h2>
        )}

        <div className="flex items-center gap-2">
          {isTruongPhong && tab === "plans" && (
            <Button size={projectId ? "sm" : "default"} onClick={openCreatePlan}>
              <Plus className="size-4" />
              <span>Lập kế hoạch vốn</span>
            </Button>
          )}
          {isCanBo && (
            <Link
              href={
                projectId
                  ? `/finance/disbursements/new?maDuAn=${projectId}`
                  : "/finance/disbursements/new"
              }
              className="inline-flex items-center gap-1.5 rounded-md bg-primary px-3.5 py-2 text-sm font-medium text-primary-foreground hover:bg-primary/90 transition-colors"
            >
              <Plus className="size-4" />
              <span>Ghi nhận giải ngân</span>
            </Link>
          )}
        </div>
      </div>

      <div className="flex items-center gap-2 border-b border-border">
        <button
          type="button"
          onClick={() => setTab("plans")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "plans"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Kế hoạch vốn ({plans.length})
        </button>
        <button
          type="button"
          onClick={() => setTab("disbursements")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "disbursements"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Đợt giải ngân ({disbursements.length})
        </button>
      </div>

      {tab === "plans" ? (
        <Card>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã KHV</th>
                  {!projectId && <th className="px-4 py-3">Dự án</th>}
                  <th className="px-4 py-3">Năm</th>
                  <th className="px-4 py-3 text-right">Vốn phân bổ</th>
                  <th className="px-4 py-3 text-right">Đã giữ chỗ / chi</th>
                  <th className="px-4 py-3 text-right">Hạn mức còn lại</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                      Đang tải...
                    </td>
                  </tr>
                ) : plans.length === 0 ? (
                  <tr>
                    <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                      Chưa có kế hoạch vốn
                    </td>
                  </tr>
                ) : (
                  plans.map((p) => (
                    <tr
                      key={p.maKeHoachVon}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs">{p.maKeHoachVon}</td>
                      {!projectId && (
                        <td className="px-4 py-3">
                          <Link
                            href={`/projects/${p.maDuAn}`}
                            className="text-primary hover:underline font-mono text-xs"
                          >
                            {p.maDuAn}
                          </Link>
                          <div className="text-xs text-muted-foreground truncate max-w-52">
                            {p.tenDuAn}
                          </div>
                        </td>
                      )}
                      <td className="px-4 py-3 font-medium">{p.nam}</td>
                      <td className="px-4 py-3 text-right font-medium whitespace-nowrap">
                        {formatVnd(p.soVonPhanBo)}
                      </td>
                      <td className="px-4 py-3 text-right text-muted-foreground whitespace-nowrap">
                        {formatVnd(p.daGiaiNgan)}
                      </td>
                      <td className="px-4 py-3 text-right font-medium whitespace-nowrap">
                        {formatVnd(p.hanMucConLai)}
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap">
                        <Badge variant={KHV_STATUS_VARIANTS[p.trangThai]}>
                          {KHV_STATUS_LABELS[p.trangThai]}
                        </Badge>
                      </td>
                      <td className="px-4 py-3">
                        <div className="flex items-center justify-end gap-1.5 flex-wrap">
                          {isTruongPhong && p.trangThai !== "TuChoi" && (
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => openEditPlan(p)}
                            >
                              <Pencil className="size-3.5" />
                              <span>Sửa</span>
                            </Button>
                          )}
                          {isTruongPhong && p.trangThai === "Nhap" && (
                            <Button
                              size="sm"
                              onClick={() => handlePlanStatus(p, "ChoDuyet")}
                            >
                              <Send className="size-3.5" />
                              <span>Trình duyệt</span>
                            </Button>
                          )}
                          {isTruongPhong && p.trangThai === "TuChoi" && (
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => handlePlanStatus(p, "Nhap")}
                            >
                              <RotateCcw className="size-3.5" />
                              <span>Mở lại</span>
                            </Button>
                          )}
                          {isLanhDao && p.trangThai === "ChoDuyet" && (
                            <>
                              <Button
                                size="sm"
                                onClick={() => handlePlanStatus(p, "DaDuyet")}
                              >
                                <CheckCircle2 className="size-3.5" />
                                <span>Duyệt</span>
                              </Button>
                              <Button
                                size="sm"
                                variant="outline"
                                onClick={() => handlePlanStatus(p, "TuChoi")}
                                className="text-destructive hover:text-destructive"
                              >
                                <XCircle className="size-3.5" />
                                <span>Từ chối</span>
                              </Button>
                            </>
                          )}
                        </div>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </CardContent>
        </Card>
      ) : (
        <Card>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã GN</th>
                  <th className="px-4 py-3">Hợp đồng / KHV</th>
                  <th className="px-4 py-3">Ngày giải ngân</th>
                  <th className="px-4 py-3 text-right">Số tiền</th>
                  <th className="px-4 py-3">Căn cứ NT</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  {isCanBo && <th className="px-4 py-3 text-right">Xác nhận</th>}
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={7} className="px-4 py-8 text-center text-muted-foreground">
                      Đang tải...
                    </td>
                  </tr>
                ) : disbursements.length === 0 ? (
                  <tr>
                    <td colSpan={7} className="px-4 py-8 text-center text-muted-foreground">
                      Chưa có đợt giải ngân
                    </td>
                  </tr>
                ) : (
                  disbursements.map((gn) => (
                    <tr
                      key={gn.maGiaiNgan}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs whitespace-nowrap">
                        <div>{gn.maGiaiNgan}</div>
                        <div className="text-muted-foreground">{gn.phuongThucTT}</div>
                      </td>
                      <td className="px-4 py-3">
                        <div className="font-medium text-xs">
                          {gn.maHopDong} · {gn.tenHopDong}
                        </div>
                        <div className="text-xs text-muted-foreground">
                          {gn.maKeHoachVon} (Năm {gn.namKeHoachVon})
                        </div>
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap text-xs text-muted-foreground">
                        {formatDate(gn.ngayGiaiNgan)}
                      </td>
                      <td className="px-4 py-3 text-right font-medium whitespace-nowrap">
                        {formatVnd(gn.soTienGiaiNgan)}
                      </td>
                      <td className="px-4 py-3 text-xs text-muted-foreground">
                        {gn.canCus.map((cc) => (
                          <div key={cc.maNghiemThu}>
                            {cc.maNghiemThu}: {formatVnd(cc.soTienCanCu)}
                          </div>
                        ))}
                      </td>
                      <td className="px-4 py-3 whitespace-nowrap">
                        <Badge variant={DISBURSEMENT_STATUS_VARIANTS[gn.trangThai]}>
                          {DISBURSEMENT_STATUS_LABELS[gn.trangThai]}
                        </Badge>
                      </td>
                      {isCanBo && (
                        <td className="px-4 py-3">
                          {gn.trangThai === "DangXuLy" && (
                            <div className="flex items-center justify-end gap-1.5">
                              <Button
                                size="sm"
                                onClick={() =>
                                  handleDisbursementStatus(gn, "ThanhCong")
                                }
                              >
                                <CheckCircle2 className="size-3.5" />
                                <span>Thành công</span>
                              </Button>
                              <Button
                                size="sm"
                                variant="outline"
                                onClick={() =>
                                  handleDisbursementStatus(gn, "GiaoDichLoi")
                                }
                                className="text-destructive hover:text-destructive"
                              >
                                <XCircle className="size-3.5" />
                                <span>Lỗi</span>
                              </Button>
                            </div>
                          )}
                        </td>
                      )}
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </CardContent>
        </Card>
      )}

      <Modal
        open={createPlanOpen}
        onClose={() => setCreatePlanOpen(false)}
        title="Lập kế hoạch vốn năm"
      >
        <form
          onSubmit={createPlanForm.handleSubmit(onCreatePlan)}
          className="space-y-3"
        >
          {!projectId && (
            <div className="space-y-1">
              <label htmlFor="khvDuAn" className="text-sm font-medium">
                Dự án
              </label>
              <Select id="khvDuAn" {...createPlanForm.register("maDuAn")}>
                <option value="">-- Chọn dự án --</option>
                {eligibleProjects.map((p) => (
                  <option key={p.maDuAn} value={p.maDuAn}>
                    {p.maDuAn} - {p.tenDuAn}
                  </option>
                ))}
              </Select>
              {createPlanForm.formState.errors.maDuAn && (
                <p className="text-xs text-destructive">
                  {createPlanForm.formState.errors.maDuAn.message}
                </p>
              )}
            </div>
          )}

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="khvNam" className="text-sm font-medium">
                Năm
              </label>
              <Input
                id="khvNam"
                type="number"
                {...createPlanForm.register("nam")}
              />
            </div>
            <div className="space-y-1">
              <label htmlFor="khvVon" className="text-sm font-medium">
                Vốn phân bổ (VNĐ)
              </label>
              <Input
                id="khvVon"
                type="number"
                step="any"
                {...createPlanForm.register("soVonPhanBo")}
              />
              {createPlanForm.formState.errors.soVonPhanBo && (
                <p className="text-xs text-destructive">
                  {createPlanForm.formState.errors.soVonPhanBo.message}
                </p>
              )}
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setCreatePlanOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={createPlanForm.formState.isSubmitting}>
              Lưu
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={Boolean(editingPlan)}
        onClose={() => setEditingPlan(null)}
        title={`Điều chỉnh KHV ${editingPlan?.maKeHoachVon ?? ""}`}
      >
        <form
          onSubmit={editPlanForm.handleSubmit(onEditPlan)}
          className="space-y-3"
        >
          <div className="space-y-1">
            <label htmlFor="editKhvVon" className="text-sm font-medium">
              Vốn phân bổ mới (VNĐ)
            </label>
            <Input
              id="editKhvVon"
              type="number"
              step="any"
              {...editPlanForm.register("soVonPhanBo")}
            />
            {editPlanForm.formState.errors.soVonPhanBo && (
              <p className="text-xs text-destructive">
                {editPlanForm.formState.errors.soVonPhanBo.message}
              </p>
            )}
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setEditingPlan(null)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={editPlanForm.formState.isSubmitting}>
              Lưu
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
