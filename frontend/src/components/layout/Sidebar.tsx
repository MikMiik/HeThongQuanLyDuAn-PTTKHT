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
import { useAuthStore } from "@/store/authStore";
import type { VaiTroHeThong } from "@/types/auth";

interface NavItem {
  href: string;
  label: string;
  icon: typeof LayoutDashboard;
  roles: VaiTroHeThong[];
}

const NAV_ITEMS: NavItem[] = [
  {
    href: "/",
    label: "Tổng quan",
    icon: LayoutDashboard,
    roles: ["Admin", "LanhDao", "TruongPhong", "CanBoDuAn", "ThanhVien"],
  },
  {
    href: "/projects",
    label: "Dự án",
    icon: Briefcase,
    roles: ["LanhDao", "TruongPhong", "CanBoDuAn", "ThanhVien"],
  },
  {
    href: "/finance",
    label: "Vốn & Giải ngân",
    icon: Wallet,
    roles: ["LanhDao", "TruongPhong", "CanBoDuAn"],
  },
  {
    href: "/contracts",
    label: "Đối tác & Hợp đồng",
    icon: FileSignature,
    roles: ["LanhDao", "TruongPhong", "CanBoDuAn"],
  },
  {
    href: "/construction",
    label: "Thi công & Nghiệm thu",
    icon: HardHat,
    roles: ["LanhDao", "TruongPhong", "CanBoDuAn", "ThanhVien"],
  },
  {
    href: "/hr",
    label: "Phòng ban & Nhân sự",
    icon: Building2,
    roles: ["LanhDao"],
  },
  {
    href: "/reports",
    label: "Báo cáo",
    icon: BarChart3,
    roles: ["LanhDao", "TruongPhong"],
  },
  {
    href: "/accounts",
    label: "Tài khoản",
    icon: ShieldCheck,
    roles: ["Admin"],
  },
];

export function Sidebar() {
  const pathname = usePathname();
  const role = useAuthStore((state) => state.user?.vaiTroHeThong);

  const visibleItems = role
    ? NAV_ITEMS.filter((item) => item.roles.includes(role))
    : [];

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
        {visibleItems.map((item) => {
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
