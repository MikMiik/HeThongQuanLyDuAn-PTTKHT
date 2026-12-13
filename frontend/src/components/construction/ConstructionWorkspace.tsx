"use client";

import { useEffect, useState } from "react";
import { useForm, useWatch } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import {
  BookOpen,
  ClipboardCheck,
  Pause,
  Pencil,
  Play,
  Plus,
  Trash2,
} from "lucide-react";
import { toast } from "sonner";
import contractService from "@/services/contractService";
import constructionService from "@/services/constructionService";
import type { ContractResponse } from "@/types/contract";
import {
  WORK_ITEM_STATUS_LABELS,
  WORK_ITEM_STATUS_VARIANTS,
  type AcceptanceResponse,
  type DailyLogResponse,
  type TrangThaiHangMuc,
  type WorkItemResponse,
} from "@/types/construction";
import { useAuthStore } from "@/store/authStore";
import {
  acceptanceSchema,
  dailyLogSchema,
  workItemSchema,
  type AcceptanceFormInput,
  type AcceptanceFormValues,
  type DailyLogFormValues,
  type WorkItemFormInput,
  type WorkItemFormValues,
} from "@/schemas/constructionSchema";
import { formatDate, formatVnd } from "@/utils/format";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";

interface ConstructionWorkspaceProps {
  projectId?: string;
}

export function ConstructionWorkspace({ projectId }: ConstructionWorkspaceProps) {
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);
  const isCanBo = role === "CanBoDuAn";
  const isThanhVien = role === "ThanhVien";

  const [contracts, setContracts] = useState<ContractResponse[]>([]);
  const [selectedContractId, setSelectedContractId] = useState<string>("");
  const [workItems, setWorkItems] = useState<WorkItemResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  // WorkItem modal
  const [itemModalOpen, setItemModalOpen] = useState(false);
  const [editingItem, setEditingItem] = useState<WorkItemResponse | null>(null);

  // Logs modal
  const [logsItem, setLogsItem] = useState<WorkItemResponse | null>(null);
  const [logs, setLogs] = useState<DailyLogResponse[]>([]);

  // Acceptances modal
  const [accItem, setAccItem] = useState<WorkItemResponse | null>(null);
  const [acceptances, setAcceptances] = useState<AcceptanceResponse[]>([]);
  const [editingAcc, setEditingAcc] = useState<AcceptanceResponse | null>(null);

  const itemForm = useForm<WorkItemFormInput, unknown, WorkItemFormValues>({
    resolver: zodResolver(workItemSchema),
    defaultValues: { tenHangMuc: "", khoiLuongDuToan: "", donGiaDuToan: "" },
  });

  const logForm = useForm<DailyLogFormValues>({
    resolver: zodResolver(dailyLogSchema),
    defaultValues: { ngayGhi: "", noiDung: "" },
  });

  const accForm = useForm<AcceptanceFormInput, unknown, AcceptanceFormValues>({
    resolver: zodResolver(acceptanceSchema),
    defaultValues: {
      ngayNghiemThu: "",
      ketQua: "Dat",
      khoiLuongNT: "",
      haoHut: "0",
    },
  });

  useEffect(() => {
    let active = true;
    async function loadContracts() {
      const res = await contractService.getAll(
        projectId ? { maDuAn: projectId } : undefined,
      );
      if (!active) return;
      if (res.success && res.data) {
        setContracts(res.data);
        if (res.data.length > 0) {
          setSelectedContractId((prev) =>
            res.data!.some((c) => c.maHopDong === prev)
              ? prev
              : res.data![0].maHopDong,
          );
        } else {
          setSelectedContractId("");
          setWorkItems([]);
          setLoading(false);
        }
      }
    }
    loadContracts();
    return () => {
      active = false;
    };
  }, [projectId]);

  useEffect(() => {
    if (!selectedContractId) return;
    let active = true;
    async function loadWorkItems() {
      setLoading(true);
      const res = await constructionService.getWorkItems(selectedContractId);
      if (!active) return;
      if (res.success && res.data) setWorkItems(res.data);
      else toast.error(res.message || "Không tải được hạng mục");
      setLoading(false);
    }
    loadWorkItems();
    return () => {
      active = false;
    };
  }, [selectedContractId, reloadKey]);

  const selectedContract = contracts.find(
    (c) => c.maHopDong === selectedContractId,
  );

  function openCreateItem() {
    setEditingItem(null);
    itemForm.reset({ tenHangMuc: "", khoiLuongDuToan: "", donGiaDuToan: "" });
    setItemModalOpen(true);
  }

  function openEditItem(item: WorkItemResponse) {
    setEditingItem(item);
    itemForm.reset({
      tenHangMuc: item.tenHangMuc,
      khoiLuongDuToan: String(item.khoiLuongDuToan),
      donGiaDuToan: String(item.donGiaDuToan),
    });
    setItemModalOpen(true);
  }

  async function onItemSubmit(values: WorkItemFormValues) {
    if (!selectedContractId) return;
    const res = editingItem
      ? await constructionService.updateWorkItem(
          selectedContractId,
          editingItem.maHangMuc,
          values,
        )
      : await constructionService.createWorkItem(selectedContractId, values);

    if (!res.success) {
      toast.error(res.message || "Lưu hạng mục thất bại");
      return;
    }
    toast.success(editingItem ? "Đã cập nhật hạng mục" : "Đã thêm hạng mục");
    setItemModalOpen(false);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteItem(item: WorkItemResponse) {
    if (!selectedContractId) return;
    if (!window.confirm(`Xóa hạng mục ${item.tenHangMuc}?`)) return;
    const res = await constructionService.deleteWorkItem(
      selectedContractId,
      item.maHangMuc,
    );
    if (!res.success) {
      toast.error(res.message || "Không thể xóa hạng mục");
      return;
    }
    toast.success("Đã xóa hạng mục");
    setReloadKey((k) => k + 1);
  }

  async function handleUpdateStatus(
    item: WorkItemResponse,
    nextStatus: TrangThaiHangMuc,
  ) {
    const res = await constructionService.updateWorkItemStatus(
      item.maHangMuc,
      nextStatus,
    );
    if (!res.success) {
      toast.error(res.message || "Cập nhật trạng thái thất bại");
      return;
    }
    toast.success(`Đã chuyển sang: ${WORK_ITEM_STATUS_LABELS[nextStatus]}`);
    setReloadKey((k) => k + 1);
  }

  async function openLogsModal(item: WorkItemResponse) {
    setLogsItem(item);
    logForm.reset({
      ngayGhi: new Date().toISOString().slice(0, 10),
      noiDung: "",
    });
    const res = await constructionService.getDailyLogs(item.maHangMuc);
    if (res.success && res.data) setLogs(res.data);
    else setLogs([]);
  }

  async function onLogSubmit(values: DailyLogFormValues) {
    if (!logsItem) return;
    const res = await constructionService.createDailyLog(
      logsItem.maHangMuc,
      values,
    );
    if (!res.success) {
      toast.error(res.message || "Ghi nhật ký thất bại");
      return;
    }
    toast.success("Đã ghi nhật ký");
    logForm.reset({ ngayGhi: values.ngayGhi, noiDung: "" });
    const listRes = await constructionService.getDailyLogs(logsItem.maHangMuc);
    if (listRes.success && listRes.data) setLogs(listRes.data);
    setReloadKey((k) => k + 1);
  }

  async function openAcceptancesModal(item: WorkItemResponse) {
    setAccItem(item);
    setEditingAcc(null);
    accForm.reset({
      ngayNghiemThu: new Date().toISOString().slice(0, 10),
      ketQua: "Dat",
      khoiLuongNT: "",
      haoHut: "0",
    });
    const res = await constructionService.getAcceptances(item.maHangMuc);
    if (res.success && res.data) setAcceptances(res.data);
    else setAcceptances([]);
  }

  function startEditAcceptance(acc: AcceptanceResponse) {
    setEditingAcc(acc);
    accForm.reset({
      ngayNghiemThu: acc.ngayNghiemThu,
      ketQua: acc.ketQua,
      khoiLuongNT: String(acc.khoiLuongNT),
      haoHut: String(acc.haoHut),
    });
  }

  async function onAcceptanceSubmit(values: AcceptanceFormValues) {
    if (!accItem) return;
    const res = editingAcc
      ? await constructionService.updateAcceptance(
          editingAcc.maNghiemThu,
          values,
        )
      : await constructionService.createAcceptance(accItem.maHangMuc, values);

    if (!res.success) {
      toast.error(res.message || "Lưu biên bản nghiệm thu thất bại");
      return;
    }
    toast.success(
      editingAcc ? "Đã cập nhật biên bản nghiệm thu" : "Đã lập biên bản nghiệm thu",
    );
    setEditingAcc(null);
    accForm.reset({
      ngayNghiemThu: new Date().toISOString().slice(0, 10),
      ketQua: "Dat",
      khoiLuongNT: "",
      haoHut: "0",
    });
    const listRes = await constructionService.getAcceptances(accItem.maHangMuc);
    if (listRes.success && listRes.data) setAcceptances(listRes.data);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteAcceptance(acc: AcceptanceResponse) {
    if (!accItem) return;
    if (!window.confirm(`Xóa biên bản ${acc.maNghiemThu}?`)) return;
    const res = await constructionService.deleteAcceptance(acc.maNghiemThu);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa biên bản");
      return;
    }
    toast.success("Đã xóa biên bản");
    const listRes = await constructionService.getAcceptances(accItem.maHangMuc);
    if (listRes.success && listRes.data) setAcceptances(listRes.data);
    setReloadKey((k) => k + 1);
  }

  const [rawQty, rawPrice] = useWatch({
    control: itemForm.control,
    name: ["khoiLuongDuToan", "donGiaDuToan"],
  });
  const watchedQty = Number(rawQty) || 0;
  const watchedPrice = Number(rawPrice) || 0;
  const previewAmount = Math.round(watchedQty * watchedPrice * 100) / 100;

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap items-center gap-3">
          {!projectId && (
            <h1 className="text-xl font-semibold">Thi công &amp; Nghiệm thu</h1>
          )}
          <Select
            value={selectedContractId}
            onChange={(e) => setSelectedContractId(e.target.value)}
            className="w-80"
          >
            {contracts.length === 0 ? (
              <option value="">-- Chưa có hợp đồng --</option>
            ) : (
              contracts.map((c) => (
                <option key={c.maHopDong} value={c.maHopDong}>
                  {c.maHopDong} - {c.tenHopDong} ({c.maDuAn})
                </option>
              ))
            )}
          </Select>
        </div>

        {isCanBo && selectedContract && (
          <Button size="sm" onClick={openCreateItem}>
            <Plus className="size-4" />
            <span>Thêm hạng mục</span>
          </Button>
        )}
      </div>

      {selectedContract && (
        <div className="text-xs text-muted-foreground flex flex-wrap gap-4">
          <span>
            Giá trị HĐ:{" "}
            <strong className="text-foreground">
              {formatVnd(selectedContract.giaTriHopDong)}
            </strong>
          </span>
          <span>
            Hiệu lực:{" "}
            <strong className="text-foreground">
              {formatDate(selectedContract.ngayKy)} –{" "}
              {formatDate(selectedContract.ngayHetHan)}
            </strong>
          </span>
          <span>
            Tổng dự toán HM:{" "}
            <strong className="text-foreground">
              {formatVnd(workItems.reduce((s, i) => s + i.thanhTien, 0))}
            </strong>
          </span>
        </div>
      )}

      <Card>
        <CardContent className="p-0 overflow-x-auto">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                <th className="px-4 py-3">Mã HM</th>
                <th className="px-4 py-3">Tên hạng mục</th>
                <th className="px-4 py-3 text-right">KL dự toán</th>
                <th className="px-4 py-3 text-right">Đơn giá</th>
                <th className="px-4 py-3 text-right">Thành tiền</th>
                <th className="px-4 py-3">Tiến độ NT</th>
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
              ) : workItems.length === 0 ? (
                <tr>
                  <td colSpan={8} className="px-4 py-8 text-center text-muted-foreground">
                    Chưa có hạng mục
                  </td>
                </tr>
              ) : (
                workItems.map((item) => (
                  <tr
                    key={item.maHangMuc}
                    className="border-b border-border last:border-0 hover:bg-muted/20"
                  >
                    <td className="px-4 py-3 font-mono text-xs">{item.maHangMuc}</td>
                    <td className="px-4 py-3 font-medium">{item.tenHangMuc}</td>
                    <td className="px-4 py-3 text-right">{item.khoiLuongDuToan}</td>
                    <td className="px-4 py-3 text-right whitespace-nowrap">
                      {formatVnd(item.donGiaDuToan)}
                    </td>
                    <td className="px-4 py-3 text-right font-medium whitespace-nowrap">
                      {formatVnd(item.thanhTien)}
                    </td>
                    <td className="px-4 py-3 min-w-32">
                      <div className="flex items-center justify-between text-xs mb-1">
                        <span>
                          {item.tongKhoiLuongDat}/{item.khoiLuongDuToan}
                        </span>
                        <span className="font-medium">{item.tyLeHoanThanh}%</span>
                      </div>
                      <div className="h-1.5 w-full rounded-full bg-muted overflow-hidden">
                        <div
                          className="h-full bg-primary transition-all"
                          style={{ width: `${Math.min(100, item.tyLeHoanThanh)}%` }}
                        />
                      </div>
                    </td>
                    <td className="px-4 py-3 whitespace-nowrap">
                      <Badge variant={WORK_ITEM_STATUS_VARIANTS[item.trangThai]}>
                        {WORK_ITEM_STATUS_LABELS[item.trangThai]}
                      </Badge>
                    </td>
                    <td className="px-4 py-3">
                      <div className="flex items-center justify-end gap-1.5 flex-wrap">
                        {isThanhVien && item.trangThai === "ChuaThiCong" && (
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleUpdateStatus(item, "DangThiCong")}
                          >
                            <Play className="size-3.5" />
                            <span>Thi công</span>
                          </Button>
                        )}
                        {isThanhVien && item.trangThai === "DangThiCong" && (
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleUpdateStatus(item, "TamDung")}
                          >
                            <Pause className="size-3.5" />
                            <span>Tạm dừng</span>
                          </Button>
                        )}
                        {isThanhVien && item.trangThai === "TamDung" && (
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleUpdateStatus(item, "DangThiCong")}
                          >
                            <Play className="size-3.5" />
                            <span>Tiếp tục</span>
                          </Button>
                        )}
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() => openLogsModal(item)}
                        >
                          <BookOpen className="size-3.5" />
                          <span>Nhật ký ({item.soNhatKy})</span>
                        </Button>
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() => openAcceptancesModal(item)}
                        >
                          <ClipboardCheck className="size-3.5" />
                          <span>Nghiệm thu ({item.soNghiemThu})</span>
                        </Button>
                        {isCanBo && (
                          <>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => openEditItem(item)}
                            >
                              <Pencil className="size-3.5" />
                            </Button>
                            <Button
                              size="sm"
                              variant="outline"
                              onClick={() => handleDeleteItem(item)}
                              className="text-destructive hover:text-destructive"
                            >
                              <Trash2 className="size-3.5" />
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

      {/* Modal Hạng mục */}
      <Modal
        open={itemModalOpen}
        onClose={() => setItemModalOpen(false)}
        title={editingItem ? "Sửa hạng mục" : "Thêm hạng mục"}
      >
        <form onSubmit={itemForm.handleSubmit(onItemSubmit)} className="space-y-3">
          <div className="space-y-1">
            <label htmlFor="hmTen" className="text-sm font-medium">
              Tên hạng mục
            </label>
            <Input id="hmTen" {...itemForm.register("tenHangMuc")} />
            {itemForm.formState.errors.tenHangMuc && (
              <p className="text-xs text-destructive">
                {itemForm.formState.errors.tenHangMuc.message}
              </p>
            )}
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div className="space-y-1">
              <label htmlFor="hmKl" className="text-sm font-medium">
                Khối lượng dự toán
              </label>
              <Input
                id="hmKl"
                type="number"
                step="any"
                {...itemForm.register("khoiLuongDuToan")}
              />
              {itemForm.formState.errors.khoiLuongDuToan && (
                <p className="text-xs text-destructive">
                  {itemForm.formState.errors.khoiLuongDuToan.message}
                </p>
              )}
            </div>
            <div className="space-y-1">
              <label htmlFor="hmDg" className="text-sm font-medium">
                Đơn giá dự toán (VNĐ)
              </label>
              <Input
                id="hmDg"
                type="number"
                step="any"
                {...itemForm.register("donGiaDuToan")}
              />
              {itemForm.formState.errors.donGiaDuToan && (
                <p className="text-xs text-destructive">
                  {itemForm.formState.errors.donGiaDuToan.message}
                </p>
              )}
            </div>
          </div>

          <div className="rounded-md bg-muted/50 px-3 py-2 text-sm flex items-center justify-between">
            <span className="text-muted-foreground">Thành tiền dự toán:</span>
            <span className="font-semibold">{formatVnd(previewAmount)}</span>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setItemModalOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={itemForm.formState.isSubmitting}>
              {itemForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>

      {/* Modal Nhật ký thi công */}
      <Modal
        open={Boolean(logsItem)}
        onClose={() => setLogsItem(null)}
        title={`Nhật ký — ${logsItem?.tenHangMuc ?? ""}`}
      >
        <div className="space-y-4">
          {isThanhVien && (
            <form
              onSubmit={logForm.handleSubmit(onLogSubmit)}
              className="space-y-3 border-b border-border pb-4"
            >
              <div className="space-y-1">
                <label htmlFor="nkNgay" className="text-sm font-medium">
                  Ngày ghi
                </label>
                <Input id="nkNgay" type="date" {...logForm.register("ngayGhi")} />
              </div>
              <div className="space-y-1">
                <label htmlFor="nkNd" className="text-sm font-medium">
                  Nội dung
                </label>
                <Input id="nkNd" {...logForm.register("noiDung")} />
                {logForm.formState.errors.noiDung && (
                  <p className="text-xs text-destructive">
                    {logForm.formState.errors.noiDung.message}
                  </p>
                )}
              </div>
              <Button type="submit" size="sm" disabled={logForm.formState.isSubmitting}>
                Ghi nhật ký
              </Button>
            </form>
          )}

          <div className="max-h-64 overflow-y-auto space-y-2">
            {logs.length === 0 ? (
              <p className="text-xs text-muted-foreground text-center py-4">
                Chưa có nhật ký thi công
              </p>
            ) : (
              logs.map((l) => (
                <div
                  key={l.maNhatKy}
                  className="rounded-md border border-border p-2.5 text-sm"
                >
                  <div className="flex items-center justify-between text-xs text-muted-foreground mb-1">
                    <span className="font-mono">{l.maNhatKy}</span>
                    <span>{formatDate(l.ngayGhi)}</span>
                  </div>
                  <p>{l.noiDung}</p>
                </div>
              ))
            )}
          </div>
        </div>
      </Modal>

      {/* Modal Nghiệm thu */}
      <Modal
        open={Boolean(accItem)}
        onClose={() => {
          setAccItem(null);
          setEditingAcc(null);
        }}
        title={`Nghiệm thu — ${accItem?.tenHangMuc ?? ""}`}
      >
        <div className="space-y-4">
          {isCanBo && (
            <form
              onSubmit={accForm.handleSubmit(onAcceptanceSubmit)}
              className="space-y-3 border-b border-border pb-4"
            >
              <div className="grid grid-cols-2 gap-3">
                <div className="space-y-1">
                  <label htmlFor="ntNgay" className="text-sm font-medium">
                    Ngày nghiệm thu
                  </label>
                  <Input
                    id="ntNgay"
                    type="date"
                    {...accForm.register("ngayNghiemThu")}
                  />
                </div>
                <div className="space-y-1">
                  <label htmlFor="ntKq" className="text-sm font-medium">
                    Kết quả
                  </label>
                  <Select id="ntKq" {...accForm.register("ketQua")}>
                    <option value="Dat">Đạt</option>
                    <option value="KhongDat">Không đạt</option>
                  </Select>
                </div>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div className="space-y-1">
                  <label htmlFor="ntKl" className="text-sm font-medium">
                    Khối lượng NT
                  </label>
                  <Input
                    id="ntKl"
                    type="number"
                    step="any"
                    {...accForm.register("khoiLuongNT")}
                  />
                  {accForm.formState.errors.khoiLuongNT && (
                    <p className="text-xs text-destructive">
                      {accForm.formState.errors.khoiLuongNT.message}
                    </p>
                  )}
                </div>
                <div className="space-y-1">
                  <label htmlFor="ntHh" className="text-sm font-medium">
                    Hao hụt
                  </label>
                  <Input
                    id="ntHh"
                    type="number"
                    step="any"
                    {...accForm.register("haoHut")}
                  />
                </div>
              </div>
              <div className="flex items-center gap-2">
                <Button type="submit" size="sm" disabled={accForm.formState.isSubmitting}>
                  {editingAcc ? "Cập nhật biên bản" : "Lập biên bản"}
                </Button>
                {editingAcc && (
                  <Button
                    type="button"
                    size="sm"
                    variant="outline"
                    onClick={() => {
                      setEditingAcc(null);
                      accForm.reset({
                        ngayNghiemThu: new Date().toISOString().slice(0, 10),
                        ketQua: "Dat",
                        khoiLuongNT: "",
                        haoHut: "0",
                      });
                    }}
                  >
                    Hủy sửa
                  </Button>
                )}
              </div>
            </form>
          )}

          <div className="max-h-64 overflow-y-auto space-y-2">
            {acceptances.length === 0 ? (
              <p className="text-xs text-muted-foreground text-center py-4">
                Chưa có biên bản nghiệm thu
              </p>
            ) : (
              acceptances.map((a) => (
                <div
                  key={a.maNghiemThu}
                  className="rounded-md border border-border p-2.5 text-sm space-y-1"
                >
                  <div className="flex items-center justify-between gap-2">
                    <div className="flex items-center gap-2">
                      <span className="font-mono text-xs">{a.maNghiemThu}</span>
                      <Badge variant={a.ketQua === "Dat" ? "success" : "destructive"}>
                        {a.ketQua === "Dat" ? "Đạt" : "Không đạt"}
                      </Badge>
                    </div>
                    <span className="text-xs text-muted-foreground">
                      {formatDate(a.ngayNghiemThu)}
                    </span>
                  </div>
                  <div className="flex items-center justify-between text-xs text-muted-foreground">
                    <span>
                      KL: {a.khoiLuongNT} · Hao hụt: {a.haoHut} · Giá trị:{" "}
                      {formatVnd(a.giaTriDuDieuKien)}
                    </span>
                    {isCanBo && !a.daLamCanCu && (
                      <div className="flex items-center gap-1">
                        <Button
                          size="sm"
                          variant="ghost"
                          className="h-6 px-1.5"
                          onClick={() => startEditAcceptance(a)}
                        >
                          <Pencil className="size-3" />
                        </Button>
                        <Button
                          size="sm"
                          variant="ghost"
                          className="h-6 px-1.5 text-destructive"
                          onClick={() => handleDeleteAcceptance(a)}
                        >
                          <Trash2 className="size-3" />
                        </Button>
                      </div>
                    )}
                  </div>
                </div>
              ))
            )}
          </div>
        </div>
      </Modal>
    </div>
  );
}
