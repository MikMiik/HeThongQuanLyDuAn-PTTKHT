"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { AlertTriangle, Briefcase, CheckCircle2, Wallet } from "lucide-react";
import { toast } from "sonner";
import reportService from "@/services/reportService";
import type { DashboardResponse } from "@/types/report";
import {
  PROJECT_STATUS_LABELS,
  PROJECT_STATUS_VARIANTS,
} from "@/types/project";
import { formatDate, formatVnd } from "@/utils/format";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";

export function DashboardView() {
  const [data, setData] = useState<DashboardResponse | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const res = await reportService.getDashboard();
      if (!active) return;
      if (res.success && res.data) setData(res.data);
      else toast.error(res.message || "Không tải được dữ liệu tổng quan");
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, []);

  if (loading || !data) {
    return <p className="text-sm text-muted-foreground">Đang tải tổng quan...</p>;
  }

  const maxQuarterValue = Math.max(
    1,
    ...data.giaiNganTheoQuy.map((q) => Math.max(q.thanhCong, q.dangXuLy)),
  );
  const overallRate =
    data.tongVonDuToan > 0
      ? Math.round((data.tongThucChi / data.tongVonDuToan) * 10000) / 100
      : 0;

  return (
    <div className="space-y-6">
      <h1 className="text-xl font-semibold">Tổng quan</h1>

      {/* 4 thẻ KPI */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-1 space-y-0">
            <CardTitle className="text-xs font-medium text-muted-foreground">
              Tổng số dự án
            </CardTitle>
            <Briefcase className="size-4 text-primary" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">{data.tongSoDuAn}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-1 space-y-0">
            <CardTitle className="text-xs font-medium text-muted-foreground">
              Tổng vốn dự toán
            </CardTitle>
            <Wallet className="size-4 text-primary" />
          </CardHeader>
          <CardContent>
            <div className="text-lg font-bold">{formatVnd(data.tongVonDuToan)}</div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-1 space-y-0">
            <CardTitle className="text-xs font-medium text-muted-foreground">
              Thực chi ({overallRate}%)
            </CardTitle>
            <CheckCircle2 className="size-4 text-emerald-600" />
          </CardHeader>
          <CardContent>
            <div className="text-lg font-bold">{formatVnd(data.tongThucChi)}</div>
            <p className="text-xs text-muted-foreground mt-0.5">
              Đang xử lý: {formatVnd(data.tongDangXuLy)}
            </p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-1 space-y-0">
            <CardTitle className="text-xs font-medium text-muted-foreground">
              Cảnh báo hợp đồng
            </CardTitle>
            <AlertTriangle className="size-4 text-amber-500" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl font-bold">
              {data.soHopDongSapHetHan + data.soHopDongQuaHan}
            </div>
            <p className="text-xs text-muted-foreground mt-0.5">
              {data.soHopDongSapHetHan} sắp hết hạn · {data.soHopDongQuaHan} quá hạn
            </p>
          </CardContent>
        </Card>
      </div>

      {/* Biểu đồ giải ngân theo quý & Trạng thái dự án */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-4">
        <Card className="lg:col-span-2">
          <CardHeader>
            <CardTitle className="text-base">
              Giải ngân theo quý ({data.giaiNganTheoQuy[0]?.nam ?? new Date().getFullYear()})
            </CardTitle>
          </CardHeader>
          <CardContent>
            <div className="grid grid-cols-4 gap-4 items-end h-48 pt-4">
              {data.giaiNganTheoQuy.map((q) => {
                const paidHeight = Math.round((q.thanhCong / maxQuarterValue) * 100);
                const pendingHeight = Math.round((q.dangXuLy / maxQuarterValue) * 100);
                return (
                  <div key={q.quy} className="flex flex-col items-center gap-2 h-full">
                    <div className="flex-1 w-full flex items-end justify-center gap-1.5">
                      <div
                        className="w-6 rounded-t bg-primary transition-all"
                        style={{ height: `${Math.max(4, paidHeight)}%` }}
                        title={`Thành công: ${formatVnd(q.thanhCong)}`}
                      />
                      <div
                        className="w-6 rounded-t bg-amber-500/70 transition-all"
                        style={{ height: `${Math.max(4, pendingHeight)}%` }}
                        title={`Đang xử lý: ${formatVnd(q.dangXuLy)}`}
                      />
                    </div>
                    <div className="text-center">
                      <div className="text-xs font-medium">Quý {q.quy}</div>
                      <div className="text-[11px] text-muted-foreground">
                        {formatVnd(q.thanhCong)}
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
            <div className="flex items-center gap-4 mt-4 text-xs text-muted-foreground">
              <span className="inline-flex items-center gap-1.5">
                <span className="size-2.5 rounded-xs bg-primary" />
                Thành công
              </span>
              <span className="inline-flex items-center gap-1.5">
                <span className="size-2.5 rounded-xs bg-amber-500/70" />
                Đang xử lý
              </span>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle className="text-base">Trạng thái dự án</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {data.duAnTheoTrangThai.map((item) => (
              <div
                key={item.trangThai}
                className="flex items-center justify-between text-sm"
              >
                <Badge variant={PROJECT_STATUS_VARIANTS[item.trangThai]}>
                  {PROJECT_STATUS_LABELS[item.trangThai]}
                </Badge>
                <span className="font-semibold">{item.soLuong}</span>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>

      {/* Dự án gần đây & Hợp đồng cảnh báo */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0">
            <CardTitle className="text-base">Dự án gần đây</CardTitle>
            <Link href="/projects" className="text-xs text-primary hover:underline">
              Xem tất cả
            </Link>
          </CardHeader>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-y border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-2.5">Dự án</th>
                  <th className="px-4 py-2.5 text-right">Tổng vốn</th>
                  <th className="px-4 py-2.5">Trạng thái</th>
                </tr>
              </thead>
              <tbody>
                {data.duAnGanDay.length === 0 ? (
                  <tr>
                    <td colSpan={3} className="px-4 py-6 text-center text-muted-foreground">
                      Chưa có dự án
                    </td>
                  </tr>
                ) : (
                  data.duAnGanDay.map((p) => (
                    <tr
                      key={p.maDuAn}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-2.5">
                        <Link
                          href={`/projects/${p.maDuAn}`}
                          className="font-medium hover:text-primary"
                        >
                          {p.maDuAn}
                        </Link>
                        <div className="text-xs text-muted-foreground truncate max-w-60">
                          {p.tenDuAn}
                        </div>
                      </td>
                      <td className="px-4 py-2.5 text-right whitespace-nowrap text-xs font-medium">
                        {formatVnd(p.tongVonDuToan)}
                      </td>
                      <td className="px-4 py-2.5 whitespace-nowrap">
                        <Badge variant={PROJECT_STATUS_VARIANTS[p.trangThai]}>
                          {PROJECT_STATUS_LABELS[p.trangThai]}
                        </Badge>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0">
            <CardTitle className="text-base">Hợp đồng sắp hết hạn / quá hạn</CardTitle>
            <Link href="/contracts" className="text-xs text-primary hover:underline">
              Xem hợp đồng
            </Link>
          </CardHeader>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-y border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-2.5">Hợp đồng</th>
                  <th className="px-4 py-2.5">Hết hạn</th>
                  <th className="px-4 py-2.5">Tình trạng</th>
                </tr>
              </thead>
              <tbody>
                {data.hopDongCanhBao.length === 0 ? (
                  <tr>
                    <td colSpan={3} className="px-4 py-6 text-center text-muted-foreground">
                      Không có hợp đồng cảnh báo
                    </td>
                  </tr>
                ) : (
                  data.hopDongCanhBao.map((c) => (
                    <tr
                      key={c.maHopDong}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-2.5">
                        <div className="font-medium text-xs">{c.maHopDong}</div>
                        <div className="text-xs text-muted-foreground truncate max-w-56">
                          {c.tenHopDong}
                        </div>
                      </td>
                      <td className="px-4 py-2.5 text-xs text-muted-foreground whitespace-nowrap">
                        {formatDate(c.ngayHetHan)}
                      </td>
                      <td className="px-4 py-2.5 whitespace-nowrap">
                        {c.tinhTrang === "QuaHan" ? (
                          <Badge variant="destructive">Quá hạn</Badge>
                        ) : (
                          <Badge variant="warning">Còn {c.soNgayConLai} ngày</Badge>
                        )}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
