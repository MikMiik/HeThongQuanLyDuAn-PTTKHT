"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import {
  BarChart3,
  Briefcase,
  Building2,
  FileSignature,
  HardHat,
  LayoutDashboard,
  ShieldCheck,
  Wallet,
} from "lucide-react";
import { cn } from "@/lib/utils";

const NAV_ITEMS = [
  { href: "/", label: "Tổng quan", icon: LayoutDashboard },
  { href: "/projects", label: "Dự án", icon: Briefcase },
  { href: "/finance", label: "Vốn & Giải ngân", icon: Wallet },
  { href: "/contracts", label: "Đối tác & Hợp đồng", icon: FileSignature },
  { href: "/construction", label: "Thi công & Nghiệm thu", icon: HardHat },
  { href: "/hr", label: "Phòng ban & Nhân sự", icon: Building2 },
  { href: "/reports", label: "Báo cáo", icon: BarChart3 },
  { href: "/accounts", label: "Tài khoản", icon: ShieldCheck },
];

export function Sidebar() {
  const pathname = usePathname();

  return (
    <aside className="w-60 shrink-0 border-r border-border bg-card flex flex-col">
      <div className="h-14 px-4 border-b border-border flex items-center gap-2.5">
        <div className="size-8 rounded-md bg-primary text-primary-foreground flex items-center justify-center text-xs font-bold">
          QL
        </div>
        <div className="leading-tight">
          <p className="text-sm font-semibold">QLDA Đầu tư công</p>
          <p className="text-[11px] text-muted-foreground">Ban QLDA</p>
        </div>
      </div>

      <nav className="flex-1 p-3 space-y-1">
        {NAV_ITEMS.map((item) => {
          const Icon = item.icon;
          const active =
            item.href === "/"
              ? pathname === "/"
              : pathname.startsWith(item.href);

          return (
            <Link
              key={item.href}
              href={item.href}
              className={cn(
                "flex items-center gap-2.5 rounded-md px-3 py-2 text-sm transition-colors",
                active
                  ? "bg-primary text-primary-foreground font-medium"
                  : "text-muted-foreground hover:bg-muted hover:text-foreground",
              )}
            >
              <Icon className="size-4 shrink-0" />
              <span>{item.label}</span>
            </Link>
          );
        })}
      </nav>
    </aside>
  );
}
