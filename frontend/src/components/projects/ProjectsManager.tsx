"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Eye, Plus } from "lucide-react";
import { toast } from "sonner";
import projectService from "@/services/projectService";
import partnerService from "@/services/partnerService";
import type { InvestorResponse } from "@/types/partner";
import {
  PROJECT_STATUS_LABELS,
  PROJECT_STATUS_ORDER,
  PROJECT_STATUS_VARIANTS,
  type ProjectListItemResponse,
} from "@/types/project";
import { useAuthStore } from "@/store/authStore";
import {
  projectSchema,
  type ProjectFormInput,
  type ProjectFormValues,
} from "@/schemas/projectSchema";
import { formatDate, formatVnd } from "@/utils/format";
import SearchBar from "@/components/common/SearchBar";
import Filter from "@/components/common/Filter";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";

const STATUS_OPTIONS = PROJECT_STATUS_ORDER.map((st) => ({
  value: st,
  label: PROJECT_STATUS_LABELS[st],
}));

const YEAR_OPTIONS = ["2025", "2026", "2027", "2028"].map((y) => ({
  value: y,
  label: `Năm ${y}`,
}));

export function ProjectsManager() {
  const searchParams = useSearchParams();
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);
  const canCreate = role === "TruongPhong";

  const search = searchParams.get("search") ?? undefined;
  const maChuDauTu = searchParams.get("maChuDauTu") ?? undefined;
  const nam = searchParams.get("nam") ?? undefined;
  const trangThai = searchParams.get("trangThai") ?? undefined;

  const [projects, setProjects] = useState<ProjectListItemResponse[]>([]);
  const [investors, setInvestors] = useState<InvestorResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);
  const [openCreate, setOpenCreate] = useState(false);

  const form = useForm<ProjectFormInput, unknown, ProjectFormValues>({
    resolver: zodResolver(projectSchema),
    defaultValues: {
      tenDuAn: "",
      maChuDauTu: "",
      ngayBatDau: "",
      ngayKetThuc: "",
      diaDiem: "",
      tongVonDuToan: "",
    },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const [projRes, invRes] = await Promise.all([
        projectService.getAll({ search, maChuDauTu, nam, trangThai }),
        partnerService.getInvestors(),
      ]);
      if (!active) return;

      if (projRes.success && projRes.data) setProjects(projRes.data);
      else toast.error(projRes.message || "Không tải được danh sách dự án");

      if (invRes.success && invRes.data) setInvestors(invRes.data);
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [search, maChuDauTu, nam, trangThai, reloadKey]);

  async function onSubmit(values: ProjectFormValues) {
    const res = await projectService.create({
      tenDuAn: values.tenDuAn,
      maChuDauTu: values.maChuDauTu,
      ngayBatDau: values.ngayBatDau,
      ngayKetThuc: values.ngayKetThuc,
      diaDiem: values.diaDiem || null,
      tongVonDuToan: values.tongVonDuToan,
    });
    if (!res.success) {
      toast.error(res.message || "Tạo dự án thất bại");
      return;
    }
    toast.success("Đã tạo dự án");
    setOpenCreate(false);
    form.reset();
    setReloadKey((k) => k + 1);
  }

  const investorOptions = investors.map((inv) => ({
    value: inv.maChuDauTu,
    label: inv.tenChuDauTu,
  }));

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold">Dự án</h1>
        {canCreate && (
          <Button
            onClick={() => {
              form.reset({
                tenDuAn: "",
                maChuDauTu: investors[0]?.maChuDauTu ?? "",
                ngayBatDau: "2026-01-01",
                ngayKetThuc: "2027-12-31",
                diaDiem: "",
                tongVonDuToan: "",
              });
              setOpenCreate(true);
            }}
          >
            <Plus className="size-4" />
            <span>Tạo dự án</span>
          </Button>
        )}
      </div>

      <div className="flex flex-wrap items-center gap-3">
        <SearchBar
          placeholder="Tìm mã, tên dự án..."
          containerClassName="w-full sm:w-72"
        />
        <Filter
          paramName="maChuDauTu"
          placeholder="Tất cả chủ đầu tư"
          options={investorOptions}
        />
        <Filter paramName="nam" placeholder="Tất cả năm" options={YEAR_OPTIONS} />
        <Filter
          paramName="trangThai"
          placeholder="Tất cả trạng thái"
          options={STATUS_OPTIONS}
        />
      </div>

      <Card>
        <CardContent className="p-0 overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                <th className="px-4 py-3">Mã dự án</th>
                <th className="px-4 py-3">Tên dự án</th>
                <th className="px-4 py-3">Chủ đầu tư</th>
                <th className="px-4 py-3">Phòng ban</th>
                <th className="px-4 py-3 text-right">Tổng vốn dự toán</th>
                <th className="px-4 py-3">Thời gian</th>
                <th className="px-4 py-3">Trạng thái</th>
                <th className="px-4 py-3 text-right">Chi tiết</th>
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                    Đang tải...
                  </td>
                </tr>
              ) : projects.length === 0 ? (
                <tr>
                  <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                    Không có dự án phù hợp
                  </td>
                </tr>
              ) : (
                projects.map((p) => (
                  <tr
                    key={p.maDuAn}
                    className="border-b border-border last:border-0 hover:bg-muted/20"
                  >
                    <td className="px-4 py-3 font-mono text-xs">
                      <Link
                        href={`/projects/${p.maDuAn}`}
                        className="text-primary hover:underline font-medium"
                      >
                        {p.maDuAn}
                      </Link>
                    </td>
                    <td className="px-4 py-3 max-w-xs">
                      <Link
                        href={`/projects/${p.maDuAn}`}
                        className="font-medium hover:text-primary"
                      >
                        {p.tenDuAn}
                      </Link>
                      {p.diaDiem && (
                        <div className="text-xs text-muted-foreground truncate">
                          {p.diaDiem}
                        </div>
                      )}
                    </td>
                    <td className="px-4 py-3 text-muted-foreground">{p.tenChuDauTu}</td>
                    <td className="px-4 py-3 text-muted-foreground">{p.tenPhong}</td>
                    <td className="px-4 py-3 text-right font-medium whitespace-nowrap">
                      {formatVnd(p.tongVonDuToan)}
                    </td>
                    <td className="px-4 py-3 text-xs text-muted-foreground whitespace-nowrap">
                      {formatDate(p.ngayBatDau)} – {formatDate(p.ngayKetThuc)}
                    </td>
                    <td className="px-4 py-3 whitespace-nowrap">
                      <Badge variant={PROJECT_STATUS_VARIANTS[p.trangThai]}>
                        {PROJECT_STATUS_LABELS[p.trangThai]}
                      </Badge>
                    </td>
                    <td className="px-4 py-3 text-right">
                      <Link
                        href={`/projects/${p.maDuAn}`}
                        className="inline-flex items-center gap-1 rounded-md border border-border px-2.5 py-1 text-xs font-medium hover:bg-muted transition-colors"
                      >
                        <Eye className="size-3.5" />
                        <span>Xem</span>
                      </Link>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </CardContent>
      </Card>

      <Modal
        open={openCreate}
        onClose={() => setOpenCreate(false)}
        title="Tạo dự án"
      >
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-3">
          <div className="space-y-1">
            <label htmlFor="tenDuAn" className="text-sm font-medium">
              Tên dự án
            </label>
            <Input id="tenDuAn" {...form.register("tenDuAn")} />
            {form.formState.errors.tenDuAn && (
              <p className="text-xs text-destructive">
                {form.formState.errors.tenDuAn.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="maChuDauTu" className="text-sm font-medium">
              Chủ đầu tư
            </label>
            <Select id="maChuDauTu" {...form.register("maChuDauTu")}>
              <option value="">-- Chọn chủ đầu tư --</option>
              {investors.map((inv) => (
                <option key={inv.maChuDauTu} value={inv.maChuDauTu}>
                  {inv.maChuDauTu} - {inv.tenChuDauTu}
                </option>
              ))}
            </Select>
            {form.formState.errors.maChuDauTu && (
              <p className="text-xs text-destructive">
                {form.formState.errors.maChuDauTu.message}
              </p>
            )}
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="ngayBatDau" className="text-sm font-medium">
                Ngày bắt đầu
              </label>
              <Input id="ngayBatDau" type="date" {...form.register("ngayBatDau")} />
              {form.formState.errors.ngayBatDau && (
                <p className="text-xs text-destructive">
                  {form.formState.errors.ngayBatDau.message}
                </p>
              )}
            </div>
            <div className="space-y-1">
              <label htmlFor="ngayKetThuc" className="text-sm font-medium">
                Ngày kết thúc
              </label>
              <Input id="ngayKetThuc" type="date" {...form.register("ngayKetThuc")} />
              {form.formState.errors.ngayKetThuc && (
                <p className="text-xs text-destructive">
                  {form.formState.errors.ngayKetThuc.message}
                </p>
              )}
            </div>
          </div>

          <div className="space-y-1">
            <label htmlFor="tongVonDuToan" className="text-sm font-medium">
              Tổng vốn dự toán (VNĐ)
            </label>
            <Input
              id="tongVonDuToan"
              type="number"
              min={1}
              step="any"
              {...form.register("tongVonDuToan")}
            />
            {form.formState.errors.tongVonDuToan && (
              <p className="text-xs text-destructive">
                {form.formState.errors.tongVonDuToan.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="diaDiem" className="text-sm font-medium">
              Địa điểm
            </label>
            <Input id="diaDiem" {...form.register("diaDiem")} />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setOpenCreate(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={form.formState.isSubmitting}>
              {form.formState.isSubmitting ? "Đang tạo..." : "Tạo"}
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
