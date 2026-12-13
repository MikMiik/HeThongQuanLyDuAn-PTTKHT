"use client";

import { useEffect, useState } from "react";
import { Download, Printer } from "lucide-react";
import { toast } from "sonner";
import reportService from "@/services/reportService";
import partnerService from "@/services/partnerService";
import type { InvestorResponse } from "@/types/partner";
import type {
  CapitalByInvestorResponse,
  ContractorCompletionReportResponse,
  ExpiringContractReportResponse,
  FailedWorkItemReportResponse,
  ProjectProgressReportResponse,
  QuarterlyDisbursementResponse,
} from "@/types/report";
import {
  PROJECT_STATUS_LABELS,
  PROJECT_STATUS_VARIANTS,
} from "@/types/project";
import { formatDate, formatVnd } from "@/utils/format";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Select } from "@/components/ui/select";
import { cn } from "@/lib/utils";

type ReportTab =
  | "investor"
  | "quarterly"
  | "progress"
  | "failed"
  | "contractor"
  | "expiring";

const REPORT_TABS: { id: ReportTab; label: string }[] = [
  { id: "investor", label: "1. Vốn theo Chủ đầu tư" },
  { id: "quarterly", label: "2. Giải ngân theo Quý" },
  { id: "progress", label: "3. Tiến độ dự án" },
  { id: "failed", label: "4. Nghiệm thu không đạt" },
  { id: "contractor", label: "5. Hoàn thành Nhà thầu" },
  { id: "expiring", label: "6. Hợp đồng sắp hết hạn" },
];

function downloadCsv(filename: string, headers: string[], rows: (string | number)[][]) {
  const escape = (val: string | number) => {
    const str = String(val ?? "");
    return `"${str.replace(/"/g, '""')}"`;
  };
  const csv = [headers.map(escape).join(","), ...rows.map((r) => r.map(escape).join(","))].join("\n");
  const blob = new Blob(["\uFEFF" + csv], { type: "text/csv;charset=utf-8;" });
  const url = URL.createObjectURL(blob);
  const a = document.createElement("a");
  a.href = url;
  a.download = filename;
  a.click();
  URL.revokeObjectURL(url);
}

export function ReportsCenter() {
  const [tab, setTab] = useState<ReportTab>("investor");
  const [year, setYear] = useState<number>(new Date().getFullYear());
  const [investorId, setInvestorId] = useState<string>("");
  const [days, setDays] = useState<number>(30);
  const [loading, setLoading] = useState(true);

  const [investors, setInvestors] = useState<InvestorResponse[]>([]);
  const [byInvestor, setByInvestor] = useState<CapitalByInvestorResponse[]>([]);
  const [quarterly, setQuarterly] = useState<QuarterlyDisbursementResponse[]>([]);
  const [progress, setProgress] = useState<ProjectProgressReportResponse[]>([]);
  const [failed, setFailed] = useState<FailedWorkItemReportResponse[]>([]);
  const [contractor, setContractor] = useState<ContractorCompletionReportResponse[]>([]);
  const [expiring, setExpiring] = useState<ExpiringContractReportResponse[]>([]);

  useEffect(() => {
    partnerService.getInvestors().then((res) => {
      if (res.success && res.data) setInvestors(res.data);
    });
  }, []);

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      if (tab === "investor") {
        const res = await reportService.getCapitalByInvestor();
        if (active && res.success && res.data) setByInvestor(res.data);
        else if (active && !res.success) toast.error(res.message || "Lỗi tải báo cáo");
      } else if (tab === "quarterly") {
        const res = await reportService.getQuarterlyDisbursement(year);
        if (active && res.success && res.data) setQuarterly(res.data);
        else if (active && !res.success) toast.error(res.message || "Lỗi tải báo cáo");
      } else if (tab === "progress") {
        const res = await reportService.getProjectProgress(investorId || undefined);
        if (active && res.success && res.data) setProgress(res.data);
        else if (active && !res.success) toast.error(res.message || "Lỗi tải báo cáo");
      } else if (tab === "failed") {
        const res = await reportService.getFailedWorkItems();
        if (active && res.success && res.data) setFailed(res.data);
        else if (active && !res.success) toast.error(res.message || "Lỗi tải báo cáo");
      } else if (tab === "contractor") {
        const res = await reportService.getContractorCompletion();
        if (active && res.success && res.data) setContractor(res.data);
        else if (active && !res.success) toast.error(res.message || "Lỗi tải báo cáo");
      } else if (tab === "expiring") {
        const res = await reportService.getExpiringContracts(days);
        if (active && res.success && res.data) setExpiring(res.data);
        else if (active && !res.success) toast.error(res.message || "Lỗi tải báo cáo");
      }
      if (active) setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [tab, year, investorId, days]);

  function handleExportCsv() {
    if (tab === "investor") {
      downloadCsv(
        "bao-cao-von-chu-dau-tu.csv",
        ["Mã CĐT", "Tên chủ đầu tư", "Số dự án", "Tổng vốn dự toán", "Thực chi", "Đang xử lý"],
        byInvestor.map((r) => [
          r.maChuDauTu,
          r.tenChuDauTu,
          r.soDuAn,
          r.tongVonDuToan,
          r.tongThucChi,
          r.tongDangXuLy,
        ]),
      );
    } else if (tab === "quarterly") {
      downloadCsv(
        `bao-cao-giai-ngan-quy-${year}.csv`,
        ["Quý", "Năm", "Thành công", "Số đợt TC", "Đang xử lý", "Số đợt ĐXL"],
        quarterly.map((r) => [
          `Quý ${r.quy}`,
          r.nam,
          r.thanhCong,
          r.soDotThanhCong,
          r.dangXuLy,
          r.soDotDangXuLy,
        ]),
      );
    } else if (tab === "progress") {
      downloadCsv(
        "bao-cao-tien-do-du-an.csv",
        ["Mã DA", "Tên dự án", "Chủ đầu tư", "Trạng thái", "Tổng vốn", "Thực chi", "Đang xử lý", "Tỷ lệ (%)"],
        progress.map((r) => [
          r.maDuAn,
          r.tenDuAn,
          r.tenChuDauTu,
          PROJECT_STATUS_LABELS[r.trangThai],
          r.tongVonDuToan,
          r.daGiaiNganThanhCong,
          r.dangXuLy,
          r.tyLeThucChi,
        ]),
      );
    } else if (tab === "failed") {
      downloadCsv(
        "bao-cao-nghiem-thu-khong-dat.csv",
        ["Mã NT", "Ngày NT", "Dự án", "Hợp đồng", "Hạng mục", "Nhà thầu", "KL NT", "Hao hụt"],
        failed.map((r) => [
          r.maNghiemThu,
          r.ngayNghiemThu,
          r.maDuAn,
          r.maHopDong,
          r.tenHangMuc,
          r.tenNhaThau,
          r.khoiLuongNT,
          r.haoHut,
        ]),
      );
    } else if (tab === "contractor") {
      downloadCsv(
        "bao-cao-hoan-thanh-nha-thau.csv",
        ["Mã NT", "Nhà thầu", "Số HĐ", "HM hoàn thành", "Tổng HM", "Tỷ lệ (%)", "Ghi chú"],
        contractor.map((r) => [
          r.maNhaThau,
          r.tenNhaThau,
          r.soHopDong,
          r.soHangMucHoanThanh,
          r.tongSoHangMuc,
          r.tyLeHoanThanh,
          r.ghiChu ?? "",
        ]),
      );
    } else {
      downloadCsv(
        "bao-cao-hop-dong-sap-het-han.csv",
        ["Mã HĐ", "Tên hợp đồng", "Dự án", "Nhà thầu", "Giá trị HĐ", "Ngày hết hạn", "Còn lại (ngày)", "Tình trạng"],
        expiring.map((r) => [
          r.maHopDong,
          r.tenHopDong,
          r.maDuAn,
          r.tenNhaThau,
          r.giaTriHopDong,
          r.ngayHetHan,
          r.soNgayConLai,
          r.tinhTrang,
        ]),
      );
    }
  }

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold">Báo cáo</h1>
        <div className="flex items-center gap-2">
          <Button variant="outline" size="sm" onClick={handleExportCsv}>
            <Download className="size-4" />
            <span>Xuất CSV</span>
          </Button>
          <Button variant="outline" size="sm" onClick={() => window.print()}>
            <Printer className="size-4" />
            <span>In</span>
          </Button>
        </div>
      </div>

      <div className="flex items-center gap-1 border-b border-border overflow-x-auto">
        {REPORT_TABS.map((item) => (
          <button
            key={item.id}
            type="button"
            onClick={() => setTab(item.id)}
            className={cn(
              "px-3 py-2 text-xs sm:text-sm font-medium border-b-2 whitespace-nowrap transition-colors",
              tab === item.id
                ? "border-primary text-primary"
                : "border-transparent text-muted-foreground hover:text-foreground",
            )}
          >
            {item.label}
          </button>
        ))}
      </div>

      {tab === "quarterly" && (
        <div className="flex items-center gap-2">
          <Select
            value={String(year)}
            onChange={(e) => setYear(Number(e.target.value))}
            className="w-36"
          >
            {[2025, 2026, 2027, 2028].map((y) => (
              <option key={y} value={y}>
                Năm {y}
              </option>
            ))}
          </Select>
        </div>
      )}

      {tab === "progress" && (
        <div className="flex items-center gap-2">
          <Select
            value={investorId}
            onChange={(e) => setInvestorId(e.target.value)}
            className="w-72"
          >
            <option value="">Tất cả chủ đầu tư</option>
            {investors.map((inv) => (
              <option key={inv.maChuDauTu} value={inv.maChuDauTu}>
                {inv.tenChuDauTu}
              </option>
            ))}
          </Select>
        </div>
      )}

      {tab === "expiring" && (
        <div className="flex items-center gap-2">
          <Select
            value={String(days)}
            onChange={(e) => setDays(Number(e.target.value))}
            className="w-48"
          >
            <option value="15">Trong 15 ngày tới</option>
            <option value="30">Trong 30 ngày tới</option>
            <option value="60">Trong 60 ngày tới</option>
            <option value="90">Trong 90 ngày tới</option>
          </Select>
        </div>
      )}

      <Card>
        <CardContent className="p-0 overflow-x-auto">
          {loading ? (
            <div className="px-4 py-8 text-center text-sm text-muted-foreground">
              Đang tải báo cáo...
            </div>
          ) : tab === "investor" ? (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã CĐT</th>
                  <th className="px-4 py-3">Chủ đầu tư</th>
                  <th className="px-4 py-3 text-right">Số dự án</th>
                  <th className="px-4 py-3 text-right">Tổng vốn dự toán</th>
                  <th className="px-4 py-3 text-right">Thực chi</th>
                  <th className="px-4 py-3 text-right">Đang xử lý</th>
                </tr>
              </thead>
              <tbody>
                {byInvestor.map((r) => (
                  <tr key={r.maChuDauTu} className="border-b border-border last:border-0">
                    <td className="px-4 py-3 font-mono text-xs">{r.maChuDauTu}</td>
                    <td className="px-4 py-3 font-medium">{r.tenChuDauTu}</td>
                    <td className="px-4 py-3 text-right">{r.soDuAn}</td>
                    <td className="px-4 py-3 text-right font-medium">{formatVnd(r.tongVonDuToan)}</td>
                    <td className="px-4 py-3 text-right">{formatVnd(r.tongThucChi)}</td>
                    <td className="px-4 py-3 text-right text-muted-foreground">{formatVnd(r.tongDangXuLy)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : tab === "quarterly" ? (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Quý</th>
                  <th className="px-4 py-3 text-right">Thành công</th>
                  <th className="px-4 py-3 text-right">Số đợt TC</th>
                  <th className="px-4 py-3 text-right">Đang xử lý</th>
                  <th className="px-4 py-3 text-right">Số đợt ĐXL</th>
                </tr>
              </thead>
              <tbody>
                {quarterly.map((r) => (
                  <tr key={r.quy} className="border-b border-border last:border-0">
                    <td className="px-4 py-3 font-medium">Quý {r.quy}/{r.nam}</td>
                    <td className="px-4 py-3 text-right font-medium">{formatVnd(r.thanhCong)}</td>
                    <td className="px-4 py-3 text-right">{r.soDotThanhCong}</td>
                    <td className="px-4 py-3 text-right text-muted-foreground">{formatVnd(r.dangXuLy)}</td>
                    <td className="px-4 py-3 text-right">{r.soDotDangXuLy}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : tab === "progress" ? (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Dự án</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Tổng vốn</th>
                  <th className="px-4 py-3 text-right">Thực chi</th>
                  <th className="px-4 py-3 text-right">Đang xử lý</th>
                  <th className="px-4 py-3 text-right">Tỷ lệ thực chi</th>
                </tr>
              </thead>
              <tbody>
                {progress.map((r) => (
                  <tr key={r.maDuAn} className="border-b border-border last:border-0">
                    <td className="px-4 py-3">
                      <div className="font-medium">{r.tenDuAn}</div>
                      <div className="text-xs text-muted-foreground">
                        {r.maDuAn} · {r.tenChuDauTu}
                      </div>
                    </td>
                    <td className="px-4 py-3 whitespace-nowrap">
                      <Badge variant={PROJECT_STATUS_VARIANTS[r.trangThai]}>
                        {PROJECT_STATUS_LABELS[r.trangThai]}
                      </Badge>
                    </td>
                    <td className="px-4 py-3 text-right whitespace-nowrap">{formatVnd(r.tongVonDuToan)}</td>
                    <td className="px-4 py-3 text-right font-medium whitespace-nowrap">{formatVnd(r.daGiaiNganThanhCong)}</td>
                    <td className="px-4 py-3 text-right text-muted-foreground whitespace-nowrap">{formatVnd(r.dangXuLy)}</td>
                    <td className="px-4 py-3 text-right font-semibold">{r.tyLeThucChi}%</td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : tab === "failed" ? (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã NT</th>
                  <th className="px-4 py-3">Ngày NT</th>
                  <th className="px-4 py-3">Hạng mục / Hợp đồng</th>
                  <th className="px-4 py-3">Nhà thầu</th>
                  <th className="px-4 py-3 text-right">KL không đạt</th>
                </tr>
              </thead>
              <tbody>
                {failed.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="px-4 py-8 text-center text-muted-foreground">
                      Không có biên bản nghiệm thu không đạt
                    </td>
                  </tr>
                ) : (
                  failed.map((r) => (
                    <tr key={r.maNghiemThu} className="border-b border-border last:border-0">
                      <td className="px-4 py-3 font-mono text-xs">{r.maNghiemThu}</td>
                      <td className="px-4 py-3 text-xs">{formatDate(r.ngayNghiemThu)}</td>
                      <td className="px-4 py-3">
                        <div className="font-medium">{r.tenHangMuc}</div>
                        <div className="text-xs text-muted-foreground">
                          {r.maDuAn} · {r.maHopDong}
                        </div>
                      </td>
                      <td className="px-4 py-3 text-muted-foreground">{r.tenNhaThau}</td>
                      <td className="px-4 py-3 text-right">{r.khoiLuongNT}</td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          ) : tab === "contractor" ? (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã NT</th>
                  <th className="px-4 py-3">Nhà thầu</th>
                  <th className="px-4 py-3 text-right">Số HĐ</th>
                  <th className="px-4 py-3 text-right">HM hoàn thành</th>
                  <th className="px-4 py-3 text-right">Tỷ lệ</th>
                  <th className="px-4 py-3">Ghi chú</th>
                </tr>
              </thead>
              <tbody>
                {contractor.map((r) => (
                  <tr key={r.maNhaThau} className="border-b border-border last:border-0">
                    <td className="px-4 py-3 font-mono text-xs">{r.maNhaThau}</td>
                    <td className="px-4 py-3 font-medium">{r.tenNhaThau}</td>
                    <td className="px-4 py-3 text-right">{r.soHopDong}</td>
                    <td className="px-4 py-3 text-right">
                      {r.soHangMucHoanThanh}/{r.tongSoHangMuc}
                    </td>
                    <td className="px-4 py-3 text-right font-semibold">{r.tyLeHoanThanh}%</td>
                    <td className="px-4 py-3 text-xs text-muted-foreground">
                      {r.ghiChu || "—"}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : (
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã HĐ</th>
                  <th className="px-4 py-3">Hợp đồng / Dự án</th>
                  <th className="px-4 py-3">Nhà thầu</th>
                  <th className="px-4 py-3 text-right">Giá trị</th>
                  <th className="px-4 py-3">Hết hạn</th>
                  <th className="px-4 py-3">Tình trạng</th>
                </tr>
              </thead>
              <tbody>
                {expiring.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="px-4 py-8 text-center text-muted-foreground">
                      Không có hợp đồng sắp hết hạn hoặc quá hạn
                    </td>
                  </tr>
                ) : (
                  expiring.map((r) => (
                    <tr key={r.maHopDong} className="border-b border-border last:border-0">
                      <td className="px-4 py-3 font-mono text-xs">{r.maHopDong}</td>
                      <td className="px-4 py-3">
                        <div className="font-medium">{r.tenHopDong}</div>
                        <div className="text-xs text-muted-foreground">{r.maDuAn}</div>
                      </td>
                      <td className="px-4 py-3 text-muted-foreground">{r.tenNhaThau}</td>
                      <td className="px-4 py-3 text-right whitespace-nowrap">{formatVnd(r.giaTriHopDong)}</td>
                      <td className="px-4 py-3 text-xs whitespace-nowrap">{formatDate(r.ngayHetHan)}</td>
                      <td className="px-4 py-3 whitespace-nowrap">
                        {r.tinhTrang === "QuaHan" ? (
                          <Badge variant="destructive">Quá hạn ({Math.abs(r.soNgayConLai)} ngày)</Badge>
                        ) : (
                          <Badge variant="warning">Còn {r.soNgayConLai} ngày</Badge>
                        )}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
