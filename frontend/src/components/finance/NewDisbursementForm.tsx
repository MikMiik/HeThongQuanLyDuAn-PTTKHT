"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useForm, useWatch } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { ArrowLeft } from "lucide-react";
import { toast } from "sonner";
import contractService from "@/services/contractService";
import financeService from "@/services/financeService";
import type { ContractResponse } from "@/types/contract";
import type {
  CapitalPlanResponse,
  EligibleAcceptanceResponse,
} from "@/types/finance";
import {
  disbursementFormSchema,
  type DisbursementFormValues,
} from "@/schemas/financeSchema";
import { formatDate, formatVnd } from "@/utils/format";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Select } from "@/components/ui/select";

export function NewDisbursementForm() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const initialProjectId = searchParams.get("maDuAn") ?? undefined;

  const [contracts, setContracts] = useState<ContractResponse[]>([]);
  const [plans, setPlans] = useState<CapitalPlanResponse[]>([]);
  const [acceptances, setAcceptances] = useState<EligibleAcceptanceResponse[]>([]);
  const [allocations, setAllocations] = useState<Record<string, string>>({});
  const [loading, setLoading] = useState(true);

  const form = useForm<DisbursementFormValues>({
    resolver: zodResolver(disbursementFormSchema),
    defaultValues: {
      maHopDong: "",
      maKeHoachVon: "",
      phuongThucTT: "Chuyển khoản Kho bạc",
      ngayGiaiNgan: new Date().toISOString().slice(0, 10),
      noiDung: "",
    },
  });

  const selectedContractId = useWatch({
    control: form.control,
    name: "maHopDong",
  });
  const selectedPlanId = useWatch({
    control: form.control,
    name: "maKeHoachVon",
  });

  useEffect(() => {
    let active = true;
    async function loadContracts() {
      setLoading(true);
      const res = await contractService.getAll(
        initialProjectId ? { maDuAn: initialProjectId } : undefined,
      );
      if (!active) return;
      if (res.success && res.data) {
        const activeContracts = res.data.filter(
          (c) => c.trangThaiDuAn === "DangThucHien",
        );
        setContracts(activeContracts);
        if (activeContracts.length > 0) {
          form.setValue("maHopDong", activeContracts[0].maHopDong);
        }
      }
      setLoading(false);
    }
    loadContracts();
    return () => {
      active = false;
    };
  }, [initialProjectId, form]);

  const selectedContract = contracts.find(
    (c) => c.maHopDong === selectedContractId,
  );

  useEffect(() => {
    if (!selectedContract) return;

    let active = true;
    async function loadContractContext() {
      const [planRes, accRes] = await Promise.all([
        financeService.getCapitalPlans({
          maDuAn: selectedContract!.maDuAn,
          trangThai: "DaDuyet",
        }),
        financeService.getEligibleAcceptances(selectedContract!.maHopDong),
      ]);
      if (!active) return;

      if (planRes.success && planRes.data) {
        setPlans(planRes.data);
        form.setValue("maKeHoachVon", planRes.data[0]?.maKeHoachVon ?? "");
      } else {
        setPlans([]);
        form.setValue("maKeHoachVon", "");
      }

      if (accRes.success && accRes.data) {
        setAcceptances(accRes.data);
        setAllocations({});
      } else {
        setAcceptances([]);
        setAllocations({});
      }
    }
    loadContractContext();
    return () => {
      active = false;
    };
  }, [selectedContract, form]);

  const activePlans = selectedContract ? plans : [];
  const activeAcceptances = selectedContract ? acceptances : [];
  const selectedPlan = activePlans.find((p) => p.maKeHoachVon === selectedPlanId);

  const selectedBasisItems = activeAcceptances
    .map((acc) => ({
      maNghiemThu: acc.maNghiemThu,
      soTienCanCu: Number(allocations[acc.maNghiemThu] || 0),
    }))
    .filter((item) => item.soTienCanCu > 0);

  const totalAmount =
    Math.round(
      selectedBasisItems.reduce((sum, item) => sum + item.soTienCanCu, 0) * 100,
    ) / 100;

  async function onSubmit(values: DisbursementFormValues) {
    if (selectedBasisItems.length === 0 || totalAmount <= 0) {
      toast.error("Chọn ít nhất một biên bản nghiệm thu và nhập số tiền phân bổ");
      return;
    }

    const res = await financeService.createDisbursement({
      maHopDong: values.maHopDong,
      maKeHoachVon: values.maKeHoachVon,
      soTienGiaiNgan: totalAmount,
      phuongThucTT: values.phuongThucTT,
      noiDung: values.noiDung || null,
      ngayGiaiNgan: values.ngayGiaiNgan,
      canCus: selectedBasisItems,
    });

    if (!res.success) {
      toast.error(res.message || "Ghi nhận giải ngân thất bại");
      return;
    }

    toast.success("Đã lập đợt giải ngân");
    router.replace(
      initialProjectId ? `/projects/${initialProjectId}` : "/finance",
    );
  }

  if (loading) {
    return <p className="text-sm text-muted-foreground">Đang tải dữ liệu...</p>;
  }

  return (
    <div className="space-y-5 max-w-4xl">
      <div>
        <Link
          href={initialProjectId ? `/projects/${initialProjectId}` : "/finance"}
          className="inline-flex items-center gap-1 text-xs text-muted-foreground hover:text-foreground"
        >
          <ArrowLeft className="size-3.5" />
          <span>Quay lại</span>
        </Link>
        <h1 className="text-xl font-semibold mt-1">Ghi nhận giải ngân</h1>
      </div>

      <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-5">
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Thông tin đợt giải ngân</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="space-y-1">
                <label htmlFor="gnHd" className="text-sm font-medium">
                  Hợp đồng
                </label>
                <Select id="gnHd" {...form.register("maHopDong")}>
                  <option value="">-- Chọn hợp đồng (Dự án Đang thực hiện) --</option>
                  {contracts.map((c) => (
                    <option key={c.maHopDong} value={c.maHopDong}>
                      {c.maHopDong} - {c.tenHopDong} ({c.maDuAn})
                    </option>
                  ))}
                </Select>
                {form.formState.errors.maHopDong && (
                  <p className="text-xs text-destructive">
                    {form.formState.errors.maHopDong.message}
                  </p>
                )}
              </div>

              <div className="space-y-1">
                <label htmlFor="gnKhv" className="text-sm font-medium">
                  Kế hoạch vốn đã duyệt
                </label>
                <Select id="gnKhv" {...form.register("maKeHoachVon")}>
                  <option value="">-- Chọn kế hoạch vốn --</option>
                  {activePlans.map((p) => (
                    <option key={p.maKeHoachVon} value={p.maKeHoachVon}>
                      {p.maKeHoachVon} - Năm {p.nam} (Còn{" "}
                      {formatVnd(p.hanMucConLai)})
                    </option>
                  ))}
                </Select>
                {form.formState.errors.maKeHoachVon && (
                  <p className="text-xs text-destructive">
                    {form.formState.errors.maKeHoachVon.message}
                  </p>
                )}
              </div>
            </div>

            {(selectedContract || selectedPlan) && (
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 rounded-md bg-muted/50 p-3 text-sm">
                <div>
                  <span className="text-xs text-muted-foreground">Số dư hợp đồng</span>
                  <p className="font-semibold">
                    {selectedContract ? formatVnd(selectedContract.giaTriConLai) : "—"}
                  </p>
                </div>
                <div>
                  <span className="text-xs text-muted-foreground">
                    Hạn mức KHV năm còn lại
                  </span>
                  <p className="font-semibold">
                    {selectedPlan ? formatVnd(selectedPlan.hanMucConLai) : "—"}
                  </p>
                </div>
              </div>
            )}

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="space-y-1">
                <label htmlFor="gnNgay" className="text-sm font-medium">
                  Ngày giải ngân
                </label>
                <Input id="gnNgay" type="date" {...form.register("ngayGiaiNgan")} />
              </div>
              <div className="space-y-1">
                <label htmlFor="gnPt" className="text-sm font-medium">
                  Phương thức thanh toán
                </label>
                <Input id="gnPt" {...form.register("phuongThucTT")} />
              </div>
            </div>

            <div className="space-y-1">
              <label htmlFor="gnNd" className="text-sm font-medium">
                Nội dung
              </label>
              <Input id="gnNd" {...form.register("noiDung")} />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0">
            <CardTitle className="text-base">
              Căn cứ nghiệm thu đạt ({activeAcceptances.length})
            </CardTitle>
            <div className="text-sm">
              Tổng giải ngân:{" "}
              <span className="font-semibold text-primary">
                {formatVnd(totalAmount)}
              </span>
            </div>
          </CardHeader>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-y border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-2.5">Mã NT</th>
                  <th className="px-4 py-2.5">Hạng mục</th>
                  <th className="px-4 py-2.5">Ngày NT</th>
                  <th className="px-4 py-2.5 text-right">Còn có thể phân bổ</th>
                  <th className="px-4 py-2.5 text-right w-48">Số tiền căn cứ (VNĐ)</th>
                </tr>
              </thead>
              <tbody>
                {activeAcceptances.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="px-4 py-6 text-center text-muted-foreground">
                      Không có biên bản nghiệm thu đạt còn hạn mức cho hợp đồng này
                    </td>
                  </tr>
                ) : (
                  activeAcceptances.map((acc) => (
                    <tr
                      key={acc.maNghiemThu}
                      className="border-b border-border last:border-0"
                    >
                      <td className="px-4 py-2.5 font-mono text-xs">
                        {acc.maNghiemThu}
                      </td>
                      <td className="px-4 py-2.5">
                        <div className="font-medium">{acc.tenHangMuc}</div>
                        <div className="text-xs text-muted-foreground">
                          KL: {acc.khoiLuongNT} × {formatVnd(acc.donGiaDuToan)}
                        </div>
                      </td>
                      <td className="px-4 py-2.5 text-xs text-muted-foreground">
                        {formatDate(acc.ngayNghiemThu)}
                      </td>
                      <td className="px-4 py-2.5 text-right font-medium whitespace-nowrap">
                        {formatVnd(acc.conLaiCoThePhanBo)}
                      </td>
                      <td className="px-4 py-2.5">
                        <Input
                          type="number"
                          min={0}
                          max={acc.conLaiCoThePhanBo}
                          step="any"
                          placeholder="0"
                          value={allocations[acc.maNghiemThu] ?? ""}
                          onChange={(e) =>
                            setAllocations((prev) => ({
                              ...prev,
                              [acc.maNghiemThu]: e.target.value,
                            }))
                          }
                        />
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </CardContent>
        </Card>

        <div className="flex justify-end gap-2">
          <Link
            href={initialProjectId ? `/projects/${initialProjectId}` : "/finance"}
            className="inline-flex items-center rounded-md border border-border px-4 py-2 text-sm font-medium hover:bg-muted transition-colors"
          >
            Hủy
          </Link>
          <Button type="submit" disabled={form.formState.isSubmitting}>
            {form.formState.isSubmitting ? "Đang xử lý..." : "Ghi nhận giải ngân"}
          </Button>
        </div>
      </form>
    </div>
  );
}
