"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Pencil, Plus, Trash2 } from "lucide-react";
import { toast } from "sonner";
import contractService from "@/services/contractService";
import partnerService from "@/services/partnerService";
import projectService from "@/services/projectService";
import type { ContractResponse } from "@/types/contract";
import type { ContractorResponse } from "@/types/partner";
import type { ProjectListItemResponse } from "@/types/project";
import { useAuthStore } from "@/store/authStore";
import {
  contractSchema,
  type ContractFormInput,
  type ContractFormValues,
} from "@/schemas/contractSchema";
import { formatDate, formatVnd } from "@/utils/format";
import SearchBar from "@/components/common/SearchBar";
import Filter from "@/components/common/Filter";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";

const EXPIRY_OPTIONS = [
  { value: "SapHetHan", label: "Sắp hết hạn (≤ 30 ngày)" },
  { value: "QuaHan", label: "Quá hạn" },
];

interface ContractsSectionProps {
  projectId?: string;
  canSignInProject?: boolean;
  onChanged?: () => void;
}

export function ContractsSection({
  projectId,
  canSignInProject = true,
  onChanged,
}: ContractsSectionProps) {
  const searchParams = useSearchParams();
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);
  const canManage = role === "TruongPhong" && canSignInProject;

  const search = projectId ? undefined : (searchParams.get("search") ?? undefined);
  const maNhaThau = projectId ? undefined : (searchParams.get("maNhaThau") ?? undefined);
  const hanHopDong = projectId ? undefined : (searchParams.get("hanHopDong") ?? undefined);

  const [contracts, setContracts] = useState<ContractResponse[]>([]);
  const [contractors, setContractors] = useState<ContractorResponse[]>([]);
  const [projects, setProjects] = useState<ProjectListItemResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState<ContractResponse | null>(null);

  const form = useForm<ContractFormInput, unknown, ContractFormValues>({
    resolver: zodResolver(contractSchema),
    defaultValues: {
      maDuAn: projectId ?? "",
      maNhaThau: "",
      tenHopDong: "",
      giaTriHopDong: "",
      ngayKy: "",
      ngayHetHan: "",
    },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const [cRes, ntRes, pRes] = await Promise.all([
        contractService.getAll({
          search,
          maDuAn: projectId,
          maNhaThau,
          hanHopDong,
        }),
        partnerService.getContractors(),
        projectId ? Promise.resolve(null) : projectService.getAll(),
      ]);
      if (!active) return;

      if (cRes.success && cRes.data) setContracts(cRes.data);
      else toast.error(cRes.message || "Không tải được hợp đồng");

      if (ntRes.success && ntRes.data) setContractors(ntRes.data);
      if (pRes && pRes.success && pRes.data) setProjects(pRes.data);
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [projectId, search, maNhaThau, hanHopDong, reloadKey]);

  function openCreate() {
    setEditing(null);
    const eligibleProject = projects.find(
      (p) => p.trangThai === "PheDuyet" || p.trangThai === "DangThucHien",
    );
    form.reset({
      maDuAn: projectId ?? eligibleProject?.maDuAn ?? "",
      maNhaThau: contractors[0]?.maNhaThau ?? "",
      tenHopDong: "",
      giaTriHopDong: "",
      ngayKy: new Date().toISOString().slice(0, 10),
      ngayHetHan: "2027-12-31",
    });
    setModalOpen(true);
  }

  function openEdit(c: ContractResponse) {
    setEditing(c);
    form.reset({
      maDuAn: c.maDuAn,
      maNhaThau: c.maNhaThau,
      tenHopDong: c.tenHopDong,
      giaTriHopDong: String(c.giaTriHopDong),
      ngayKy: c.ngayKy,
      ngayHetHan: c.ngayHetHan,
    });
    setModalOpen(true);
  }

  async function onSubmit(values: ContractFormValues) {
    const res = editing
      ? await contractService.update(editing.maHopDong, {
          maNhaThau: values.maNhaThau,
          tenHopDong: values.tenHopDong,
          giaTriHopDong: values.giaTriHopDong,
          ngayKy: values.ngayKy,
          ngayHetHan: values.ngayHetHan,
        })
      : await contractService.create({
          maDuAn: projectId ?? values.maDuAn,
          maNhaThau: values.maNhaThau,
          tenHopDong: values.tenHopDong,
          giaTriHopDong: values.giaTriHopDong,
          ngayKy: values.ngayKy,
          ngayHetHan: values.ngayHetHan,
        });

    if (!res.success) {
      toast.error(res.message || "Lưu hợp đồng thất bại");
      return;
    }

    toast.success(editing ? "Đã cập nhật hợp đồng" : "Đã ký hợp đồng");
    setModalOpen(false);
    setReloadKey((k) => k + 1);
    onChanged?.();
  }

  async function handleDelete(c: ContractResponse) {
    if (!window.confirm(`Xóa hợp đồng ${c.maHopDong} - ${c.tenHopDong}?`)) return;
    const res = await contractService.delete(c.maHopDong);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa hợp đồng");
      return;
    }
    toast.success("Đã xóa hợp đồng");
    setReloadKey((k) => k + 1);
    onChanged?.();
  }

  const contractorOptions = contractors.map((nt) => ({
    value: nt.maNhaThau,
    label: nt.tenNhaThau,
  }));

  const eligibleProjects = projects.filter(
    (p) => p.trangThai === "PheDuyet" || p.trangThai === "DangThucHien",
  );

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        {!projectId ? (
          <div className="flex flex-wrap items-center gap-3">
            <SearchBar
              placeholder="Tìm mã, tên hợp đồng..."
              containerClassName="w-full sm:w-64"
            />
            <Filter
              paramName="maNhaThau"
              placeholder="Tất cả nhà thầu"
              options={contractorOptions}
            />
            <Filter
              paramName="hanHopDong"
              placeholder="Tất cả thời hạn"
              options={EXPIRY_OPTIONS}
            />
          </div>
        ) : (
          <h2 className="text-base font-semibold">
            Danh sách hợp đồng ({contracts.length})
          </h2>
        )}

        {canManage && (
          <Button size={projectId ? "sm" : "default"} onClick={openCreate}>
            <Plus className="size-4" />
            <span>Ký hợp đồng</span>
          </Button>
        )}
      </div>

      <Card>
        <CardContent className="p-0 overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                <th className="px-4 py-3">Mã HĐ</th>
                <th className="px-4 py-3">Tên hợp đồng</th>
                {!projectId && <th className="px-4 py-3">Dự án</th>}
                <th className="px-4 py-3">Nhà thầu</th>
                <th className="px-4 py-3 text-right">Giá trị HĐ</th>
                <th className="px-4 py-3 text-right">Còn lại</th>
                <th className="px-4 py-3">Thời hạn</th>
                {canManage && <th className="px-4 py-3 text-right">Thao tác</th>}
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                    Đang tải...
                  </td>
                </tr>
              ) : contracts.length === 0 ? (
                <tr>
                  <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                    Chưa có hợp đồng
                  </td>
                </tr>
              ) : (
                contracts.map((c) => (
                  <tr
                    key={c.maHopDong}
                    className="border-b border-border last:border-0 hover:bg-muted/20"
                  >
                    <td className="px-4 py-3 font-mono text-xs whitespace-nowrap">
                      {c.maHopDong}
                    </td>
                    <td className="px-4 py-3">
                      <div className="font-medium">{c.tenHopDong}</div>
                      <div className="text-xs text-muted-foreground">
                        {c.soHangMuc} hạng mục · Dự toán HM:{" "}
                        {formatVnd(c.tongThanhTienHangMuc)}
                      </div>
                    </td>
                    {!projectId && (
                      <td className="px-4 py-3">
                        <Link
                          href={`/projects/${c.maDuAn}`}
                          className="text-primary hover:underline text-xs font-mono"
                        >
                          {c.maDuAn}
                        </Link>
                      </td>
                    )}
                    <td className="px-4 py-3 text-muted-foreground">{c.tenNhaThau}</td>
                    <td className="px-4 py-3 text-right font-medium whitespace-nowrap">
                      {formatVnd(c.giaTriHopDong)}
                    </td>
                    <td className="px-4 py-3 text-right whitespace-nowrap text-muted-foreground">
                      {formatVnd(c.giaTriConLai)}
                    </td>
                    <td className="px-4 py-3 whitespace-nowrap">
                      <div className="text-xs">
                        {formatDate(c.ngayKy)} – {formatDate(c.ngayHetHan)}
                      </div>
                      <div className="mt-1">
                        {c.quaHan ? (
                          <Badge variant="destructive">Quá hạn</Badge>
                        ) : c.sapHetHan ? (
                          <Badge variant="warning">
                            Sắp hết hạn ({c.soNgayConLai} ngày)
                          </Badge>
                        ) : (
                          <Badge variant="success">Còn hiệu lực</Badge>
                        )}
                      </div>
                    </td>
                    {canManage && (
                      <td className="px-4 py-3">
                        <div className="flex items-center justify-end gap-1.5">
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => openEdit(c)}
                          >
                            <Pencil className="size-3.5" />
                            <span>Sửa</span>
                          </Button>
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleDelete(c)}
                            className="text-destructive hover:text-destructive"
                          >
                            <Trash2 className="size-3.5" />
                            <span>Xóa</span>
                          </Button>
                        </div>
                      </td>
                    )}
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </CardContent>
      </Card>

      <Modal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        title={editing ? "Sửa hợp đồng" : "Ký hợp đồng"}
      >
        <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-3">
          {!projectId && !editing && (
            <div className="space-y-1">
              <label htmlFor="hdMaDuAn" className="text-sm font-medium">
                Dự án
              </label>
              <Select id="hdMaDuAn" {...form.register("maDuAn")}>
                <option value="">-- Chọn dự án (Phê duyệt / Đang thực hiện) --</option>
                {eligibleProjects.map((p) => (
                  <option key={p.maDuAn} value={p.maDuAn}>
                    {p.maDuAn} - {p.tenDuAn}
                  </option>
                ))}
              </Select>
              {form.formState.errors.maDuAn && (
                <p className="text-xs text-destructive">
                  {form.formState.errors.maDuAn.message}
                </p>
              )}
            </div>
          )}

          <div className="space-y-1">
            <label htmlFor="hdTen" className="text-sm font-medium">
              Tên hợp đồng
            </label>
            <Input id="hdTen" {...form.register("tenHopDong")} />
            {form.formState.errors.tenHopDong && (
              <p className="text-xs text-destructive">
                {form.formState.errors.tenHopDong.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="hdNhaThau" className="text-sm font-medium">
              Nhà thầu
            </label>
            <Select id="hdNhaThau" {...form.register("maNhaThau")}>
              <option value="">-- Chọn nhà thầu --</option>
              {contractors.map((nt) => (
                <option key={nt.maNhaThau} value={nt.maNhaThau}>
                  {nt.maNhaThau} - {nt.tenNhaThau}
                </option>
              ))}
            </Select>
            {form.formState.errors.maNhaThau && (
              <p className="text-xs text-destructive">
                {form.formState.errors.maNhaThau.message}
              </p>
            )}
          </div>

          <div className="space-y-1">
            <label htmlFor="hdGiaTri" className="text-sm font-medium">
              Giá trị hợp đồng (VNĐ)
            </label>
            <Input
              id="hdGiaTri"
              type="number"
              min={1}
              step="any"
              {...form.register("giaTriHopDong")}
            />
            {form.formState.errors.giaTriHopDong && (
              <p className="text-xs text-destructive">
                {form.formState.errors.giaTriHopDong.message}
              </p>
            )}
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="hdNgayKy" className="text-sm font-medium">
                Ngày ký
              </label>
              <Input id="hdNgayKy" type="date" {...form.register("ngayKy")} />
            </div>
            <div className="space-y-1">
              <label htmlFor="hdNgayHetHan" className="text-sm font-medium">
                Ngày hết hạn
              </label>
              <Input
                id="hdNgayHetHan"
                type="date"
                {...form.register("ngayHetHan")}
              />
              {form.formState.errors.ngayHetHan && (
                <p className="text-xs text-destructive">
                  {form.formState.errors.ngayHetHan.message}
                </p>
              )}
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setModalOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={form.formState.isSubmitting}>
              {form.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
