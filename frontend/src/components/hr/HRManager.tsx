"use client";

import { useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Pencil, Plus, Trash2 } from "lucide-react";
import { toast } from "sonner";
import hrService from "@/services/hrService";
import type { DepartmentResponse, MemberResponse } from "@/types/hr";
import { ROLE_LABELS } from "@/types/auth";
import {
  departmentSchema,
  memberSchema,
  type DepartmentFormValues,
  type MemberFormValues,
} from "@/schemas/hrSchema";
import SearchBar from "@/components/common/SearchBar";
import Filter from "@/components/common/Filter";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Modal } from "@/components/ui/modal";
import { Select } from "@/components/ui/select";
import { cn } from "@/lib/utils";

type HRTab = "departments" | "members";

export function HRManager() {
  const searchParams = useSearchParams();
  const search = searchParams.get("search") ?? undefined;
  const maPhongBan = searchParams.get("maPhongBan") ?? undefined;

  const [tab, setTab] = useState<HRTab>("departments");
  const [departments, setDepartments] = useState<DepartmentResponse[]>([]);
  const [members, setMembers] = useState<MemberResponse[]>([]);
  const [allMembers, setAllMembers] = useState<MemberResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [reloadKey, setReloadKey] = useState(0);

  const [deptModalOpen, setDeptModalOpen] = useState(false);
  const [editingDept, setEditingDept] = useState<DepartmentResponse | null>(null);

  const [memberModalOpen, setMemberModalOpen] = useState(false);
  const [editingMember, setEditingMember] = useState<MemberResponse | null>(null);

  const deptForm = useForm<DepartmentFormValues>({
    resolver: zodResolver(departmentSchema),
    defaultValues: { tenPhong: "", truongPhong: "" },
  });

  const memberForm = useForm<MemberFormValues>({
    resolver: zodResolver(memberSchema),
    defaultValues: { maPhongBan: "", hoTen: "", soDienThoai: "" },
  });

  useEffect(() => {
    let active = true;
    async function load() {
      setLoading(true);
      const [deptRes, memberRes, allMemberRes] = await Promise.all([
        hrService.getDepartments(tab === "departments" ? search : undefined),
        hrService.getMembers(
          tab === "members" ? { search, maPhongBan } : undefined,
        ),
        hrService.getMembers(),
      ]);
      if (!active) return;

      if (deptRes.success && deptRes.data) setDepartments(deptRes.data);
      else toast.error(deptRes.message || "Không tải được phòng ban");

      if (memberRes.success && memberRes.data) setMembers(memberRes.data);
      else toast.error(memberRes.message || "Không tải được thành viên");

      if (allMemberRes.success && allMemberRes.data) setAllMembers(allMemberRes.data);
      setLoading(false);
    }
    load();
    return () => {
      active = false;
    };
  }, [tab, search, maPhongBan, reloadKey]);

  function openCreateDept() {
    setEditingDept(null);
    deptForm.reset({ tenPhong: "", truongPhong: "" });
    setDeptModalOpen(true);
  }

  function openEditDept(dept: DepartmentResponse) {
    setEditingDept(dept);
    deptForm.reset({
      tenPhong: dept.tenPhong,
      truongPhong: dept.truongPhong ?? "",
    });
    setDeptModalOpen(true);
  }

  async function onDeptSubmit(values: DepartmentFormValues) {
    const payload = {
      tenPhong: values.tenPhong,
      truongPhong: values.truongPhong ? values.truongPhong : null,
    };
    const res = editingDept
      ? await hrService.updateDepartment(editingDept.maPhong, payload)
      : await hrService.createDepartment(payload);

    if (!res.success) {
      toast.error(res.message || "Lưu phòng ban thất bại");
      return;
    }
    toast.success(editingDept ? "Đã cập nhật phòng ban" : "Đã tạo phòng ban");
    setDeptModalOpen(false);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteDept(dept: DepartmentResponse) {
    if (!window.confirm(`Xóa phòng ban ${dept.tenPhong}?`)) return;
    const res = await hrService.deleteDepartment(dept.maPhong);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa phòng ban");
      return;
    }
    toast.success("Đã xóa phòng ban");
    setReloadKey((k) => k + 1);
  }

  function openCreateMember() {
    setEditingMember(null);
    memberForm.reset({
      maPhongBan: departments[0]?.maPhong ?? "",
      hoTen: "",
      soDienThoai: "",
    });
    setMemberModalOpen(true);
  }

  function openEditMember(member: MemberResponse) {
    setEditingMember(member);
    memberForm.reset({
      maPhongBan: member.maPhongBan,
      hoTen: member.hoTen,
      soDienThoai: member.soDienThoai ?? "",
    });
    setMemberModalOpen(true);
  }

  async function onMemberSubmit(values: MemberFormValues) {
    const payload = {
      maPhongBan: values.maPhongBan,
      hoTen: values.hoTen,
      soDienThoai: values.soDienThoai ? values.soDienThoai : null,
    };
    const res = editingMember
      ? await hrService.updateMember(editingMember.maThanhVien, payload)
      : await hrService.createMember(payload);

    if (!res.success) {
      toast.error(res.message || "Lưu thành viên thất bại");
      return;
    }
    toast.success(editingMember ? "Đã cập nhật thành viên" : "Đã tạo thành viên");
    setMemberModalOpen(false);
    setReloadKey((k) => k + 1);
  }

  async function handleDeleteMember(member: MemberResponse) {
    if (!window.confirm(`Xóa thành viên ${member.hoTen}?`)) return;
    const res = await hrService.deleteMember(member.maThanhVien);
    if (!res.success) {
      toast.error(res.message || "Không thể xóa thành viên");
      return;
    }
    toast.success("Đã xóa thành viên");
    setReloadKey((k) => k + 1);
  }

  const departmentOptions = departments.map((d) => ({
    value: d.maPhong,
    label: d.tenPhong,
  }));

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-xl font-semibold">Phòng ban &amp; Nhân sự</h1>
        {tab === "departments" ? (
          <Button onClick={openCreateDept}>
            <Plus className="size-4" />
            <span>Thêm phòng ban</span>
          </Button>
        ) : (
          <Button onClick={openCreateMember}>
            <Plus className="size-4" />
            <span>Thêm thành viên</span>
          </Button>
        )}
      </div>

      <div className="flex items-center gap-2 border-b border-border">
        <button
          type="button"
          onClick={() => setTab("departments")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "departments"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Phòng ban ({departments.length})
        </button>
        <button
          type="button"
          onClick={() => setTab("members")}
          className={cn(
            "px-4 py-2 text-sm font-medium border-b-2 transition-colors",
            tab === "members"
              ? "border-primary text-primary"
              : "border-transparent text-muted-foreground hover:text-foreground",
          )}
        >
          Thành viên ({allMembers.length})
        </button>
      </div>

      <div className="flex flex-wrap items-center gap-3">
        <SearchBar
          placeholder={
            tab === "departments"
              ? "Tìm mã, tên phòng ban..."
              : "Tìm mã, họ tên, số điện thoại..."
          }
          containerClassName="w-full sm:w-72"
        />
        {tab === "members" && (
          <Filter
            paramName="maPhongBan"
            placeholder="Tất cả phòng ban"
            options={departmentOptions}
          />
        )}
      </div>

      {tab === "departments" ? (
        <Card>
          <CardContent className="p-0 overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-border bg-muted/40 text-left text-xs font-medium text-muted-foreground">
                  <th className="px-4 py-3">Mã phòng</th>
                  <th className="px-4 py-3">Tên phòng ban</th>
                  <th className="px-4 py-3">Trưởng phòng</th>
                  <th className="px-4 py-3 text-right">Thành viên</th>
                  <th className="px-4 py-3 text-right">Dự án</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={6} className="px-4 py-8 text-center text-muted-foreground">
                      Đang tải...
                    </td>
                  </tr>
                ) : departments.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="px-4 py-8 text-center text-muted-foreground">
                      Không có dữ liệu
                    </td>
                  </tr>
                ) : (
                  departments.map((dept) => (
                    <tr
                      key={dept.maPhong}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs">{dept.maPhong}</td>
                      <td className="px-4 py-3 font-medium">{dept.tenPhong}</td>
                      <td className="px-4 py-3 text-muted-foreground">
                        {dept.tenTruongPhong ? (
                          `${dept.tenTruongPhong} (${dept.truongPhong})`
                        ) : (
                          <span>Chưa gán</span>
                        )}
                      </td>
                      <td className="px-4 py-3 text-right">{dept.soThanhVien}</td>
                      <td className="px-4 py-3 text-right">{dept.soDuAn}</td>
                      <td className="px-4 py-3">
                        <div className="flex items-center justify-end gap-1.5">
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => openEditDept(dept)}
                          >
                            <Pencil className="size-3.5" />
                            <span>Sửa</span>
                          </Button>
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleDeleteDept(dept)}
                            className="text-destructive hover:text-destructive"
                          >
                            <Trash2 className="size-3.5" />
                            <span>Xóa</span>
                          </Button>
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
                  <th className="px-4 py-3">Mã TV</th>
                  <th className="px-4 py-3">Họ tên</th>
                  <th className="px-4 py-3">Phòng ban</th>
                  <th className="px-4 py-3">Số điện thoại</th>
                  <th className="px-4 py-3">Tài khoản</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={6} className="px-4 py-8 text-center text-muted-foreground">
                      Đang tải...
                    </td>
                  </tr>
                ) : members.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="px-4 py-8 text-center text-muted-foreground">
                      Không có dữ liệu
                    </td>
                  </tr>
                ) : (
                  members.map((m) => (
                    <tr
                      key={m.maThanhVien}
                      className="border-b border-border last:border-0 hover:bg-muted/20"
                    >
                      <td className="px-4 py-3 font-mono text-xs">{m.maThanhVien}</td>
                      <td className="px-4 py-3 font-medium">
                        {m.hoTen}
                        {m.laTruongPhong && (
                          <Badge variant="default" className="ml-2">
                            Trưởng phòng
                          </Badge>
                        )}
                      </td>
                      <td className="px-4 py-3 text-muted-foreground">{m.tenPhongBan}</td>
                      <td className="px-4 py-3 text-muted-foreground">
                        {m.soDienThoai || "—"}
                      </td>
                      <td className="px-4 py-3">
                        {m.daCoTaiKhoan && m.vaiTroHeThong ? (
                          <Badge variant="success">{ROLE_LABELS[m.vaiTroHeThong]}</Badge>
                        ) : (
                          <Badge variant="secondary">Chưa cấp</Badge>
                        )}
                      </td>
                      <td className="px-4 py-3">
                        <div className="flex items-center justify-end gap-1.5">
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => openEditMember(m)}
                          >
                            <Pencil className="size-3.5" />
                            <span>Sửa</span>
                          </Button>
                          <Button
                            size="sm"
                            variant="outline"
                            onClick={() => handleDeleteMember(m)}
                            className="text-destructive hover:text-destructive"
                          >
                            <Trash2 className="size-3.5" />
                            <span>Xóa</span>
                          </Button>
                        </div>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </CardContent>
        </Card>
      )}

      <Modal
        open={deptModalOpen}
        onClose={() => setDeptModalOpen(false)}
        title={editingDept ? "Sửa phòng ban" : "Thêm phòng ban"}
      >
        <form onSubmit={deptForm.handleSubmit(onDeptSubmit)} className="space-y-4">
          <div className="space-y-1.5">
            <label htmlFor="tenPhong" className="text-sm font-medium">
              Tên phòng ban
            </label>
            <Input id="tenPhong" {...deptForm.register("tenPhong")} />
            {deptForm.formState.errors.tenPhong && (
              <p className="text-xs text-destructive">
                {deptForm.formState.errors.tenPhong.message}
              </p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="truongPhong" className="text-sm font-medium">
              Trưởng phòng
            </label>
            <Select id="truongPhong" {...deptForm.register("truongPhong")}>
              <option value="">-- Chưa gán --</option>
              {allMembers.map((m) => (
                <option key={m.maThanhVien} value={m.maThanhVien}>
                  {m.maThanhVien} - {m.hoTen} ({m.tenPhongBan})
                </option>
              ))}
            </Select>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setDeptModalOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={deptForm.formState.isSubmitting}>
              {deptForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={memberModalOpen}
        onClose={() => setMemberModalOpen(false)}
        title={editingMember ? "Sửa thành viên" : "Thêm thành viên"}
      >
        <form onSubmit={memberForm.handleSubmit(onMemberSubmit)} className="space-y-4">
          <div className="space-y-1.5">
            <label htmlFor="memberPhongBan" className="text-sm font-medium">
              Phòng ban
            </label>
            <Select id="memberPhongBan" {...memberForm.register("maPhongBan")}>
              <option value="">-- Chọn phòng ban --</option>
              {departments.map((d) => (
                <option key={d.maPhong} value={d.maPhong}>
                  {d.maPhong} - {d.tenPhong}
                </option>
              ))}
            </Select>
            {memberForm.formState.errors.maPhongBan && (
              <p className="text-xs text-destructive">
                {memberForm.formState.errors.maPhongBan.message}
              </p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="hoTen" className="text-sm font-medium">
              Họ tên
            </label>
            <Input id="hoTen" {...memberForm.register("hoTen")} />
            {memberForm.formState.errors.hoTen && (
              <p className="text-xs text-destructive">
                {memberForm.formState.errors.hoTen.message}
              </p>
            )}
          </div>

          <div className="space-y-1.5">
            <label htmlFor="soDienThoai" className="text-sm font-medium">
              Số điện thoại
            </label>
            <Input id="soDienThoai" {...memberForm.register("soDienThoai")} />
            {memberForm.formState.errors.soDienThoai && (
              <p className="text-xs text-destructive">
                {memberForm.formState.errors.soDienThoai.message}
              </p>
            )}
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setMemberModalOpen(false)}
            >
              Hủy
            </Button>
            <Button type="submit" disabled={memberForm.formState.isSubmitting}>
              {memberForm.formState.isSubmitting ? "Đang lưu..." : "Lưu"}
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
