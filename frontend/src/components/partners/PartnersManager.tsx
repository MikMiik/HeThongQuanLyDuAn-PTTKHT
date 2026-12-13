"use client";

import { useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Pencil, Plus, Trash2 } from "lucide-react";
import { toast } from "sonner";
import partnerService from "@/services/partnerService";
import type { ContractorResponse, InvestorResponse } from "@/types/partner";
import { useAuthStore } from "@/store/authStore";
import {
  contractorSchema,
  investorSchema,
  type ContractorFormValues,
  type InvestorFormValues,
} from "@/schemas/partnerSchema";
import SearchBar from "@/components/common/SearchBar";
import { ContractsSection } from "@/components/contracts/ContractsSection";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { cn } from "@/lib/utils";

type PartnerTab = "contracts" | "investors" | "contractors";

export function PartnersManager() {
  const searchParams = useSearchParams();
  const search = searchParams.get("search") ?? undefined;
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);
  const canManage = role === "TruongPhong";

  const [tab, setTab] = useState<PartnerTab>("contracts");
  const [investors, setInvestors] = useState<InvestorResponse[]>([]);
  const [contractors, setContractors] = useState<ContractorResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  const [investorModalOpen, setInvestorModalOpen] = useState(false);
  const [editingInvestor, setEditingInvestor] = useState<InvestorResponse | null>(null);

  const [contractorModalOpen, setContractorModalOpen] = useState(false);
  const [editingContractor, setEditingContractor] = useState<ContractorResponse | null>(null);

  const investorForm = useForm<InvestorFormValues>({
    resolver: zodResolver(investorSchema),
    defaultValues: {
      tenChuDauTu: "",
      maSoThue: "",
      diaChi: "",
      soDienThoai: "",
      email: "",
      nguoiDaiDien: "",
    },
  });

  const contractorForm = useForm<ContractorFormValues>({
    resolver: zodResolver(contractorSchema),
    defaultValues: {
      tenNhaThau: "",
      maSoThue: "",
      diaChi: "",
      soDienThoai: "",
      email: "",
      nguoiDaiDien: "",
      linhVuc: "",
    },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const [invRes, conRes] = await Promise.all([
        partnerService.getInvestors(tab === "investors" ? search : undefined),
        partnerService.getContractors(tab === "contractors" ? search : undefined),
      ]);
      if (!active) return;

      if (invRes.success && invRes.data) setInvestors(invRes.data);
      else toast.error(invRes.message || "Không tải được chủ đầu tư");

      if (conRes.success && conRes.data) setContractors(conRes.data);
      else toast.error(conRes.message || "Không tải được nhà thầu");

      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [tab, search, reloadKey]);

  function openCreateInvestor() {
    setEditingInvestor(null);
    investorForm.reset({
      tenChuDauTu: "",
      maSoThue: "",
      diaChi: "",
      soDienThoai: "",
      email: "",
      nguoiDaiDien: "",
    });
    setInvestorModalOpen(true);
  }

  function openEditInvestor(inv: InvestorResponse) {
    setEditingInvestor(inv);
    investorForm.reset({
      tenChuDauTu: inv.tenChuDauTu,
      maSoThue: inv.maSoThue,
      diaChi: inv.diaChi ?? "",
      soDienThoai: inv.soDienThoai ?? "",
      email: inv.email ?? "",
      nguoiDaiDien: inv.nguoiDaiDien ?? "",
    });
    setInvestorModalOpen(true);
  }

  async function onInvestorSubmit(values: InvestorFormValues) {
    const payload = {
      tenChuDauTu: values.tenChuDauTu,
      maSoThue: values.maSoThue,
      diaChi: values.diaChi || null,
      soDienThoai: values.soDienThoai || null,
      email: values.email || null,
      nguoiDaiDien: values.nguoiDaiDien || null,
    };
    const res = editingInvestor
      ? await partnerService.updateInvestor(editingInvestor.maChuDauTu, payload)
      : await partnerService.createInvestor(payload);

    if (!res.success) {
      toast.error(res.message || "Lưu chủ đầu tư thất bại");
      return;
    }
    toast.success(editingInvestor ? "Đã cập nhật chủ đầu tư" : "Đã thêm chủ đầu tư");
    setInvestorModalOpen(false);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteInvestor(inv: InvestorResponse) {
    if (!window.confirm(`Xóa chủ đầu tư ${inv.tenChuDauTu}?`)) return;
    const res = await partnerService.deleteInvestor(inv.maChuDauTu);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa chủ đầu tư");
      return;
    }
    toast.success("Đã xóa chủ đầu tư");
    setReloadKey((k) => k + 1);
  }

  function openCreateContractor() {
    setEditingContractor(null);
    contractorForm.reset({
      tenNhaThau: "",
      maSoThue: "",
      diaChi: "",
      soDienThoai: "",
      email: "",
      nguoiDaiDien: "",
      linhVuc: "",
    });
    setContractorModalOpen(true);
  }

  function openEditContractor(con: ContractorResponse) {
    setEditingContractor(con);
    contractorForm.reset({
      tenNhaThau: con.tenNhaThau,
      maSoThue: con.maSoThue,
      diaChi: con.diaChi ?? "",
      soDienThoai: con.soDienThoai ?? "",
      email: con.email ?? "",
      nguoiDaiDien: con.nguoiDaiDien ?? "",
      linhVuc: con.linhVuc ?? "",
    });
    setContractorModalOpen(true);
  }

  async function onContractorSubmit(values: ContractorFormValues) {
    const payload = {
      tenNhaThau: values.tenNhaThau,
      maSoThue: values.maSoThue,
      diaChi: values.diaChi || null,
      soDienThoai: values.soDienThoai || null,
      email: values.email || null,
      nguoiDaiDien: values.nguoiDaiDien || null,
      linhVuc: values.linhVuc || null,
    };
    const res = editingContractor
      ? await partnerService.updateContractor(editingContractor.maNhaThau, payload)
      : await partnerService.createContractor(payload);

    if (!res.success) {
      toast.error(res.message || "Lưu nhà thầu thất bại");
      return;
    }
    toast.success(editingContractor ? "Đã cập nhật nhà thầu" : "Đã thêm nhà thầu");
    setContractorModalOpen(false);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteContractor(con: ContractorResponse) {
    if (!window.confirm(`Xóa nhà thầu ${con.tenNhaThau}?`)) return;
    const res = await partnerService.deleteContractor(con.maNhaThau);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa nhà thầu");
      return;
    }
    toast.success("Đã xóa nhà thầu");
    setReloadKey((k) => k + 1);
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold">Đối tác &amp; Hợp đồng</h1>
        {canManage && tab === "investors" && (
          <Button onClick={openCreateInvestor}>
            <Plus className="size-4" />
            <span>Thêm chủ đầu tư</span>
          </Button>
        )}
        {canManage && tab === "contractors" && (
          <Button onClick={openCreateContractor}>
            <Plus className="size-4" />
            <span>Thêm nhà thầu</span>
          </Button>
        )}
      </div>

      <div className="flex items-center gap-2 border-b border-border">
        <button
          type="button"
          onClick={() => setTab("contracts")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "contracts"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Hợp đồng
        </button>
        <button
          type="button"
          onClick={() => setTab("investors")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "investors"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Chủ đầu tư ({investors.length})
        </button>
        <button
          type="button"
          onClick={() => setTab("contractors")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "contractors"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Nhà thầu ({contractors.length})
        </button>
      </div>

      {tab === "contracts" ? (
        <ContractsSection />
      ) : (
        <>
          <SearchBar
            placeholder={
              tab === "investors"
                ? "Tìm mã, tên chủ đầu tư, MST..."
                : "Tìm mã, tên nhà thầu, MST, lĩnh vực..."
            }
            containerClassName="w-full sm:w-80"
          />

          {tab === "investors" ? (
        <Card>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã CĐT</th>
                  <th className="px-4 py-3">Tên chủ đầu tư</th>
                  <th className="px-4 py-3">Mã số thuế</th>
                  <th className="px-4 py-3">Người đại diện</th>
                  <th className="px-4 py-3">Liên hệ</th>
                  <th className="px-4 py-3 text-right">Dự án</th>
                  {canManage && <th className="px-4 py-3 text-right">Thao tác</th>}
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={canManage ? 7 : 6} className="px-4 py-8 text-center text-muted-foreground">
                      Đang tải...
                    </td>
                  </tr>
                ) : investors.length === 0 ? (
                  <tr>
                    <td colSpan={canManage ? 7 : 6} className="px-4 py-8 text-center text-muted-foreground">
                      Không có dữ liệu
                    </td>
                  </tr>
                ) : (
                  investors.map((inv) => (
                    <tr
                      key={inv.maChuDauTu}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs">{inv.maChuDauTu}</td>
                      <td className="px-4 py-3">
                        <div className="font-medium">{inv.tenChuDauTu}</div>
                        {inv.diaChi && (
                          <div className="text-xs text-muted-foreground">{inv.diaChi}</div>
                        )}
                      </td>
                      <td className="px-4 py-3 font-mono text-xs">{inv.maSoThue}</td>
                      <td className="px-4 py-3 text-muted-foreground">
                        {inv.nguoiDaiDien || "—"}
                      </td>
                      <td className="px-4 py-3 text-xs text-muted-foreground">
                        <div>{inv.soDienThoai || "—"}</div>
                        {inv.email && <div>{inv.email}</div>}
                      </td>
                      <td className="px-4 py-3 text-right">{inv.soDuAn}</td>
                      {canManage && (
                        <td className="px-4 py-3">
                          <div className="flex items-center justify-end gap-1.5">
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => openEditInvestor(inv)}
                            >
                              <Pencil className="size-3.5" />
                              <span>Sửa</span>
                            </Button>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => handleDeleteInvestor(inv)}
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
      ) : (
        <Card>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã NT</th>
                  <th className="px-4 py-3">Tên nhà thầu</th>
                  <th className="px-4 py-3">Mã số thuế</th>
                  <th className="px-4 py-3">Lĩnh vực</th>
                  <th className="px-4 py-3">Liên hệ</th>
                  <th className="px-4 py-3 text-right">Hợp đồng</th>
                  {canManage && <th className="px-4 py-3 text-right">Thao tác</th>}
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={canManage ? 7 : 6} className="px-4 py-8 text-center text-muted-foreground">
                      Đang tải...
                    </td>
                  </tr>
                ) : contractors.length === 0 ? (
                  <tr>
                    <td colSpan={canManage ? 7 : 6} className="px-4 py-8 text-center text-muted-foreground">
                      Không có dữ liệu
                    </td>
                  </tr>
                ) : (
                  contractors.map((con) => (
                    <tr
                      key={con.maNhaThau}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs">{con.maNhaThau}</td>
                      <td className="px-4 py-3">
                        <div className="font-medium">{con.tenNhaThau}</div>
                        {con.nguoiDaiDien && (
                          <div className="text-xs text-muted-foreground">
                            Đại diện: {con.nguoiDaiDien}
                          </div>
                        )}
                      </td>
                      <td className="px-4 py-3 font-mono text-xs">{con.maSoThue}</td>
                      <td className="px-4 py-3 text-muted-foreground">
                        {con.linhVuc || "—"}
                      </td>
                      <td className="px-4 py-3 text-xs text-muted-foreground">
                        <div>{con.soDienThoai || "—"}</div>
                        {con.email && <div>{con.email}</div>}
                      </td>
                      <td className="px-4 py-3 text-right">{con.soHopDong}</td>
                      {canManage && (
                        <td className="px-4 py-3">
                          <div className="flex items-center justify-end gap-1.5">
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => openEditContractor(con)}
                            >
                              <Pencil className="size-3.5" />
                              <span>Sửa</span>
                            </Button>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => handleDeleteContractor(con)}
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
      )}
        </>
      )}

      <Modal
        open={investorModalOpen}
        onClose={() => setInvestorModalOpen(false)}
        title={editingInvestor ? "Sửa chủ đầu tư" : "Thêm chủ đầu tư"}
      >
        <form onSubmit={investorForm.handleSubmit(onInvestorSubmit)} className="space-y-3">
          <div className="space-y-1">
            <label htmlFor="tenChuDauTu" className="text-sm font-medium">
              Tên chủ đầu tư
            </label>
            <Input id="tenChuDauTu" {...investorForm.register("tenChuDauTu")} />
            {investorForm.formState.errors.tenChuDauTu && (
              <p className="text-xs text-destructive">
                {investorForm.formState.errors.tenChuDauTu.message}
              </p>
            )}
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="invMst" className="text-sm font-medium">
                Mã số thuế
              </label>
              <Input id="invMst" {...investorForm.register("maSoThue")} />
              {investorForm.formState.errors.maSoThue && (
                <p className="text-xs text-destructive">
                  {investorForm.formState.errors.maSoThue.message}
                </p>
              )}
            </div>
            <div className="space-y-1">
              <label htmlFor="invRep" className="text-sm font-medium">
                Người đại diện
              </label>
              <Input id="invRep" {...investorForm.register("nguoiDaiDien")} />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="invPhone" className="text-sm font-medium">
                Số điện thoại
              </label>
              <Input id="invPhone" {...investorForm.register("soDienThoai")} />
            </div>
            <div className="space-y-1">
              <label htmlFor="invEmail" className="text-sm font-medium">
                Email
              </label>
              <Input id="invEmail" type="email" {...investorForm.register("email")} />
              {investorForm.formState.errors.email && (
                <p className="text-xs text-destructive">
                  {investorForm.formState.errors.email.message}
                </p>
              )}
            </div>
          </div>

          <div className="space-y-1">
            <label htmlFor="invAddr" className="text-sm font-medium">
              Địa chỉ
            </label>
            <Input id="invAddr" {...investorForm.register("diaChi")} />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setInvestorModalOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={investorForm.formState.isSubmitting}>
              {investorForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={contractorModalOpen}
        onClose={() => setContractorModalOpen(false)}
        title={editingContractor ? "Sửa nhà thầu" : "Thêm nhà thầu"}
      >
        <form onSubmit={contractorForm.handleSubmit(onContractorSubmit)} className="space-y-3">
          <div className="space-y-1">
            <label htmlFor="tenNhaThau" className="text-sm font-medium">
              Tên nhà thầu
            </label>
            <Input id="tenNhaThau" {...contractorForm.register("tenNhaThau")} />
            {contractorForm.formState.errors.tenNhaThau && (
              <p className="text-xs text-destructive">
                {contractorForm.formState.errors.tenNhaThau.message}
              </p>
            )}
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="conMst" className="text-sm font-medium">
                Mã số thuế
              </label>
              <Input id="conMst" {...contractorForm.register("maSoThue")} />
              {contractorForm.formState.errors.maSoThue && (
                <p className="text-xs text-destructive">
                  {contractorForm.formState.errors.maSoThue.message}
                </p>
              )}
            </div>
            <div className="space-y-1">
              <label htmlFor="conField" className="text-sm font-medium">
                Lĩnh vực
              </label>
              <Input id="conField" {...contractorForm.register("linhVuc")} />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="conRep" className="text-sm font-medium">
                Người đại diện
              </label>
              <Input id="conRep" {...contractorForm.register("nguoiDaiDien")} />
            </div>
            <div className="space-y-1">
              <label htmlFor="conPhone" className="text-sm font-medium">
                Số điện thoại
              </label>
              <Input id="conPhone" {...contractorForm.register("soDienThoai")} />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="conEmail" className="text-sm font-medium">
                Email
              </label>
              <Input id="conEmail" type="email" {...contractorForm.register("email")} />
              {contractorForm.formState.errors.email && (
                <p className="text-xs text-destructive">
                  {contractorForm.formState.errors.email.message}
                </p>
              )}
            </div>
            <div className="space-y-1">
              <label htmlFor="conAddr" className="text-sm font-medium">
                Địa chỉ
              </label>
              <Input id="conAddr" {...contractorForm.register("diaChi")} />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setContractorModalOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={contractorForm.formState.isSubmitting}>
              {contractorForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
