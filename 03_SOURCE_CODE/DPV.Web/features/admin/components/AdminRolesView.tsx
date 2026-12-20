"use client";

import { useEffect, useState, type FormEvent } from "react";
import { DpvConfirmDialog } from "@/components/ui/DpvConfirmDialog";
import { useToast } from "@/components/ui/DpvToast";
import {
  assignAdminAccountDepartment,
  fetchAdminCatalog,
} from "../services/admin-dashboard.service";
import type { AdminCatalogItem } from "../types/admin-dashboard.types";
import {
  OFFICIAL_ROLE_CODES,
  OFFICIAL_ROLE_LABELS,
  type OfficialRoleCode,
} from "@/lib/api/auth-client";
import { useAdminRoles } from "../hooks/useAdminRoles";
import { useAdminAuth } from "./AdminAuthContext";
import { AdminRoleCrudModal } from "./AdminRoleCrudModal";
import { deleteAdminRole } from "../services/admin-roles.service";
import type { AdminRoleCatalogItem } from "../types/admin-roles.types";

function formatDateTime(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "short",
  }).format(d);
}

export function AdminRolesView() {
  const { showToast } = useToast();
  const { accessToken, workspace, reportForbidden } = useAdminAuth();
  const vm = useAdminRoles(accessToken, reportForbidden);

  const [assignRoleCode, setAssignRoleCode] = useState<OfficialRoleCode>("HDV");
  const [assignReason, setAssignReason] = useState("");
  const [assignDepartmentId, setAssignDepartmentId] = useState("");
  const [departments, setDepartments] = useState<AdminCatalogItem[]>([]);
  const [deptError, setDeptError] = useState<string | null>(null);

  useEffect(() => {
    if (!accessToken) return;
    let active = true;
    void fetchAdminCatalog(accessToken, "departments", { status: "HOAT_DONG", pageSize: 100 })
      .then((res) => {
        if (active) setDepartments(res.items);
      })
      .catch(() => {});
    return () => {
      active = false;
    };
  }, [accessToken]);
  const [revokeTargetRole, setRevokeTargetRole] = useState<string | null>(null);
  const [revokeReason, setRevokeReason] = useState("");
  const [roleModalOpen, setRoleModalOpen] = useState(false);
  const [editRoleTarget, setEditRoleTarget] = useState<AdminRoleCatalogItem | null>(null);
  const [deleteRoleTarget, setDeleteRoleTarget] = useState<AdminRoleCatalogItem | null>(null);
  const [deletingRoleId, setDeletingRoleId] = useState<string | null>(null);

  const handleDeleteRole = (role: AdminRoleCatalogItem) => {
    setDeleteRoleTarget(role);
  };

  const handleConfirmDeleteRole = async () => {
    const role = deleteRoleTarget;
    if (!role) return;
    setDeletingRoleId(role.roleId);
    try {
      await deleteAdminRole(accessToken, role.roleId);
      setDeleteRoleTarget(null);
      showToast({ variant: "success", title: `Đã xóa vai trò ${role.roleCode}` });
      vm.refreshAll();
    } catch (err) {
      showToast({
        variant: "error",
        title: err instanceof Error ? err.message : "Không thể xóa vai trò.",
      });
    } finally {
      setDeletingRoleId(null);
    }
  };

  const handleAccountSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applyAccountSearch();
  };

  const assignedCodes = new Set(
    vm.selectedAssignments?.activeRoles.map((r) => r.roleCode) ?? []
  );
  const availableToAssign = OFFICIAL_ROLE_CODES.filter((c) => !assignedCodes.has(c));
  const effectiveAssignRoleCode = availableToAssign.includes(assignRoleCode)
    ? assignRoleCode
    : (availableToAssign[0] ?? assignRoleCode);

  const assignNeedsDepartment =
    effectiveAssignRoleCode === "TRUONG_BAN" || effectiveAssignRoleCode === "HDV";

  const handleAssignSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setDeptError(null);
    if (!vm.selectedAccountId || availableToAssign.length === 0) return;
    if (assignNeedsDepartment && !assignDepartmentId) {
      setDeptError("Khi tăng quyền lên Trưởng ban hoặc HDV, bắt buộc phải chọn Phòng ban phù hợp.");
      return;
    }
    const ok = await vm.handleAssignRole(
      vm.selectedAccountId,
      effectiveAssignRoleCode,
      assignReason
    );
    if (ok) {
      if (assignNeedsDepartment && assignDepartmentId) {
        try {
          await assignAdminAccountDepartment(accessToken, vm.selectedAccountId, {
            departmentId: assignDepartmentId,
            position: effectiveAssignRoleCode,
            fullName: vm.selectedAssignments?.username ?? null,
          });
        } catch (err) {
          showToast({
            variant: "error",
            title: "Đã gán vai trò nhưng chưa gán được phòng ban",
            description: err instanceof Error ? err.message : undefined,
          });
        }
      }
      showToast({
        variant: "success",
        title: `Đã gán vai trò ${effectiveAssignRoleCode}`,
        description: assignNeedsDepartment
          ? "Phân quyền và phân công phòng ban đã được cập nhật vào MongoDB."
          : "Phân quyền hiệu lực và lịch sử vai trò đã được ghi nhận.",
      });
      setAssignReason("");
      setAssignDepartmentId("");
    }
  };

  const handleConfirmRevoke = async () => {
    if (!vm.selectedAccountId || !revokeTargetRole) return;
    const roleRemoved = revokeTargetRole;
    const ok = await vm.handleRevokeRole(vm.selectedAccountId, roleRemoved, revokeReason);
    if (ok) {
      showToast({
        variant: "info",
        title: `Đã thu hồi vai trò ${roleRemoved}`,
        description: "Phiên và nhật ký vai trò đã được cập nhật.",
      });
      setRevokeTargetRole(null);
      setRevokeReason("");
    }
  };

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-1">
          <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
            ADM-02 • Schema V2 (VAI_TRO • TAI_KHOAN_VAI_TRO • LICH_SU_VAI_TRO)
          </p>
          <h2 className="text-2xl font-bold tracking-tight text-slate-900">
            Quản lý vai trò & phân quyền tài khoản
          </h2>
          <p className="text-sm text-slate-600">
            Tra cứu 5 vai trò chính thức, gán hoặc thu hồi vai trò có bảo vệ ADMIN cuối cùng và lưu vết lịch sử đồng bộ.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={() => {
              setEditRoleTarget(null);
              setRoleModalOpen(true);
            }}
            className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 shadow-xs cursor-pointer"
          >
            + Thêm vai trò
          </button>
          <button
            type="button"
            onClick={vm.refreshAll}
            disabled={vm.catalogLoading}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
          >
            {vm.catalogLoading ? "Đang tải..." : "Làm mới dữ liệu"}
          </button>
        </div>
      </div>

      {vm.banner ? (
        <div
          className={`dpv-fade-in flex items-start justify-between gap-4 rounded-xl border px-4 py-3 text-sm ${
            vm.banner.kind === "success"
              ? "border-emerald-200 bg-emerald-50 text-emerald-800"
              : "border-red-200 bg-red-50 text-red-800"
          }`}
        >
          <p className="font-medium break-words">{vm.banner.text}</p>
          <button
            type="button"
            onClick={vm.dismissBanner}
            className="shrink-0 text-xs font-bold underline cursor-pointer"
          >
            Đóng
          </button>
        </div>
      ) : null}

      {/* Role Catalog */}
      <section className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
        <div className="border-b border-slate-200 px-5 py-4 flex items-center justify-between gap-2">
          <div>
            <h3 className="text-sm font-bold text-slate-900">
              Danh mục vai trò chính thức (VAI_TRO)
            </h3>
            <p className="text-xs text-slate-500">
              Dữ liệu thật từ MongoDB; danh sách quyền đọc nguyên trạng từ QUYEN / VAI_TRO_QUYEN.
            </p>
          </div>
          <code className="hidden sm:inline font-mono text-[11px] text-slate-500">
            GET /api/v1/admin/roles
          </code>
        </div>

        {vm.catalogError ? (
          <div className="p-6 text-center space-y-2">
            <p className="text-sm font-semibold text-red-700">{vm.catalogError}</p>
            <button
              type="button"
              onClick={vm.refreshAll}
              className="rounded-lg bg-slate-900 px-3 py-1.5 text-xs font-semibold text-white cursor-pointer"
            >
              Thử lại
            </button>
          </div>
        ) : vm.catalogLoading ? (
          <div className="p-8 text-center text-sm text-slate-500">
            Đang tải danh mục vai trò...
          </div>
        ) : vm.catalog.length === 0 ? (
          <div className="p-8 text-center text-sm text-slate-500">
            Chưa có dữ liệu vai trò trong collection VAI_TRO.
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-left border-collapse">
              <thead>
                <tr className="border-b border-slate-200 bg-slate-50/80 text-[11px] font-bold uppercase tracking-wider text-slate-500">
                  <th className="px-5 py-3">Mã vai trò</th>
                  <th className="px-4 py-3">Tên vai trò</th>
                  <th className="px-4 py-3">Mô tả</th>
                  <th className="px-4 py-3 text-right">TK hoạt động</th>
                  <th className="px-4 py-3 text-right">Tổng gán hiệu lực</th>
                  <th className="px-5 py-3">Quyền gắn kèm (QUYEN)</th>
                  <th className="px-5 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 text-sm">
                {vm.catalog.map((role) => {
                  const isSystemRole = (OFFICIAL_ROLE_CODES as readonly string[]).includes(role.roleCode);
                  return (
                  <tr key={role.roleId} className="dpv-row-hover">
                    <td className="px-5 py-3">
                      <span className="inline-flex rounded-md border border-blue-200 bg-blue-50 px-2 py-0.5 text-xs font-bold text-blue-700">
                        {role.roleCode}
                      </span>
                    </td>
                    <td className="px-4 py-3 font-semibold text-slate-900">
                      {role.roleName}
                    </td>
                    <td className="px-4 py-3 text-xs text-slate-600">
                      {role.description || "—"}
                    </td>
                    <td className="px-4 py-3 text-right font-bold text-emerald-700">
                      {role.activeAccountCount}
                    </td>
                    <td className="px-4 py-3 text-right font-semibold text-slate-700">
                      {role.totalAssignedCount}
                    </td>
                    <td className="px-5 py-3 text-xs text-slate-500">
                      {role.permissions.length === 0 ? (
                        <span className="italic text-slate-400">
                          Chưa seed quyền chi tiết
                        </span>
                      ) : (
                        <div className="flex flex-wrap gap-1">
                          {role.permissions.map((p) => (
                            <span
                              key={p.permissionId}
                              title={p.description || p.name}
                              className="rounded bg-slate-100 px-1.5 py-0.5 text-[11px] font-mono text-slate-700"
                            >
                              {p.code}
                            </span>
                          ))}
                        </div>
                      )}
                    </td>
                    <td className="whitespace-nowrap px-5 py-3 text-right">
                      <div className="inline-flex items-center gap-2">
                        <button
                          type="button"
                          onClick={() => {
                            setEditRoleTarget(role);
                            setRoleModalOpen(true);
                          }}
                          className="dpv-btn rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1 text-xs font-semibold text-blue-700 hover:bg-blue-100 cursor-pointer"
                        >
                          Sửa
                        </button>
                        <button
                          type="button"
                          disabled={isSystemRole || deletingRoleId === role.roleId}
                          title={isSystemRole ? "Không thể xóa vai trò cốt lõi của hệ thống" : "Xóa vai trò"}
                          onClick={() => void handleDeleteRole(role)}
                          className={`dpv-btn rounded-lg px-2.5 py-1 text-xs font-semibold ${
                            isSystemRole
                              ? "bg-slate-100 text-slate-400 cursor-not-allowed"
                              : "bg-red-50 border border-red-200 text-red-700 hover:bg-red-100 cursor-pointer"
                          }`}
                        >
                          {deletingRoleId === role.roleId ? "..." : "Xóa"}
                        </button>
                      </div>
                    </td>
                  </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </section>

      {/* Account Role Assignment Workspace */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        {/* Left: Account Picker */}
        <section className="lg:col-span-5 rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
          <div className="border-b border-slate-200 p-4 space-y-3">
            <div>
              <h3 className="text-sm font-bold text-slate-900">
                Chọn tài khoản để gán / thu hồi vai trò
              </h3>
              <p className="text-xs text-slate-500">
                Tìm theo tên đăng nhập hoặc email.
              </p>
            </div>
            <form onSubmit={handleAccountSearchSubmit} className="flex gap-2">
              <input
                type="text"
                value={vm.accountSearchInput}
                onChange={(e) => vm.setAccountSearchInput(e.target.value)}
                placeholder="Tìm tài khoản..."
                maxLength={100}
                className="flex-1 rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
              />
              <button
                type="submit"
                className="dpv-btn rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
              >
                Tìm
              </button>
            </form>
          </div>

          {vm.accountsError ? (
            <div className="p-5 text-sm text-red-700">{vm.accountsError}</div>
          ) : vm.accountsLoading ? (
            <div className="p-6 text-center text-sm text-slate-500">
              Đang tải tài khoản...
            </div>
          ) : vm.accounts.length === 0 ? (
            <div className="p-6 text-center text-sm text-slate-500">
              Không có tài khoản khớp điều kiện.
            </div>
          ) : (
            <ul className="divide-y divide-slate-100 max-h-[460px] overflow-y-auto">
              {vm.accounts.map((acc) => {
                const selected = vm.selectedAccountId === acc.accountId;
                return (
                  <li key={acc.accountId}>
                    <button
                      type="button"
                      onClick={() => vm.selectAccount(acc.accountId)}
                      className={`dpv-row-hover w-full text-left px-4 py-3 cursor-pointer ${
                        selected ? "bg-blue-50/90" : ""
                      }`}
                    >
                      <div className="flex items-center justify-between gap-2">
                        <span className="font-semibold text-sm text-slate-900 truncate">
                          {acc.username}
                        </span>
                        <span
                          className={`rounded-full px-2 py-0.5 text-[10px] font-bold ${
                            acc.status === "HOAT_DONG"
                              ? "bg-emerald-100 text-emerald-800"
                              : "bg-red-100 text-red-800"
                          }`}
                        >
                          {acc.status}
                        </span>
                      </div>
                      <p className="text-xs text-slate-500 truncate mt-0.5">
                        {acc.email}
                      </p>
                      <div className="flex flex-wrap gap-1 mt-1.5">
                        {acc.roles.map((r) => (
                          <span
                            key={r}
                            className="rounded bg-slate-100 border border-slate-200 px-1.5 py-0.5 text-[10px] font-semibold text-slate-700"
                          >
                            {r}
                          </span>
                        ))}
                      </div>
                    </button>
                  </li>
                );
              })}
            </ul>
          )}
        </section>

        {/* Right: Selected Account Assignments & History */}
        <section className="lg:col-span-7 rounded-2xl border border-slate-200 bg-white shadow-xs p-5 space-y-5">
          {!vm.selectedAccountId ? (
            <div className="py-12 text-center space-y-1.5">
              <p className="text-sm font-semibold text-slate-700">
                Chọn một tài khoản ở danh sách bên trái
              </p>
              <p className="text-xs text-slate-500">
                Xem vai trò hiệu lực, gán thêm vai trò, thu hồi vai trò hoặc tra cứu lịch sử LICH_SU_VAI_TRO.
              </p>
            </div>
          ) : vm.detailLoading ? (
            <div className="py-12 text-center text-sm text-slate-500">
              Đang tải thông tin phân quyền...
            </div>
          ) : vm.detailError ? (
            <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
              {vm.detailError}
            </div>
          ) : vm.selectedAssignments ? (
            <>
              <div className="flex flex-wrap items-start justify-between gap-2 border-b border-slate-100 pb-4">
                <div>
                  <h3 className="text-base font-bold text-slate-900">
                    {vm.selectedAssignments.username}
                    {vm.selectedAssignments.accountId === workspace.accountId ? (
                      <span className="ml-2 rounded-md bg-blue-50 border border-blue-200 px-1.5 py-0.5 text-[10px] font-bold text-blue-700">
                        Bạn
                      </span>
                    ) : null}
                  </h3>
                  <p className="text-xs text-slate-500">
                    {vm.selectedAssignments.email} • Trạng thái:{" "}
                    <strong>{vm.selectedAssignments.status}</strong>
                  </p>
                </div>
                <span className="font-mono text-[11px] text-slate-400">
                  {vm.selectedAssignments.accountId}
                </span>
              </div>

              {vm.actionError ? (
                <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-xs font-medium text-red-700 flex items-center justify-between gap-2">
                  <span>{vm.actionError}</span>
                  <button
                    type="button"
                    onClick={vm.clearActionError}
                    className="underline font-bold cursor-pointer"
                  >
                    Đóng
                  </button>
                </div>
              ) : null}

              {/* Active Roles List */}
              <div className="space-y-2.5">
                <h4 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                  Vai trò đang hiệu lực ({vm.selectedAssignments.activeRoles.length})
                </h4>
                {vm.selectedAssignments.activeRoles.length === 0 ? (
                  <p className="text-xs text-slate-500">Chưa có vai trò hiệu lực.</p>
                ) : (
                  <div className="space-y-2">
                    {vm.selectedAssignments.activeRoles.map((role) => {
                      const isSelfAdmin =
                        vm.selectedAssignments!.accountId === workspace.accountId &&
                        role.roleCode === "ADMIN";
                      const isLastRole = vm.selectedAssignments!.activeRoles.length <= 1;
                      const disabledRevoke = vm.submitting || isSelfAdmin || isLastRole;

                      return (
                        <div
                          key={role.assignmentId}
                          className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-slate-200 bg-slate-50/60 px-4 py-3"
                        >
                          <div className="space-y-0.5">
                            <div className="flex items-center gap-2">
                              <span className="rounded-md bg-blue-50 border border-blue-200 px-2 py-0.5 text-xs font-bold text-blue-700">
                                {role.roleCode}
                              </span>
                              <span className="text-sm font-semibold text-slate-900">
                                {role.roleName}
                              </span>
                            </div>
                            <p className="text-[11px] text-slate-500">
                              Gán lúc: {formatDateTime(role.assignedAtUtc)}
                              {role.assignedByUsername ? ` • Bởi: ${role.assignedByUsername}` : ""}
                              {role.reason ? ` • Lý do: ${role.reason}` : ""}
                            </p>
                          </div>

                          <button
                            type="button"
                            disabled={disabledRevoke}
                            title={
                              isSelfAdmin
                                ? "Không thể tự thu hồi vai trò ADMIN của chính mình"
                                : isLastRole
                                  ? "Không thể thu hồi vai trò cuối cùng của tài khoản"
                                  : "Thu hồi vai trò này"
                            }
                            onClick={() => {
                              setRevokeTargetRole(role.roleCode);
                              setRevokeReason("");
                              vm.clearActionError();
                            }}
                            className={`dpv-btn rounded-lg px-3 py-1.5 text-xs font-semibold ${
                              disabledRevoke
                                ? "bg-slate-100 text-slate-400 cursor-not-allowed"
                                : "border border-red-200 bg-red-50 text-red-700 hover:bg-red-100 cursor-pointer"
                            }`}
                          >
                            Thu hồi
                          </button>
                        </div>
                      );
                    })}
                  </div>
                )}
              </div>

              {/* Inline Revoke Confirmation */}
              {revokeTargetRole ? (
                <div className="dpv-scale-in rounded-xl border border-red-200 bg-red-50/70 p-4 space-y-3">
                  <p className="text-xs font-bold text-red-800">
                    Xác nhận thu hồi vai trò {revokeTargetRole} khỏi{" "}
                    {vm.selectedAssignments.username}
                  </p>
                  <input
                    type="text"
                    value={revokeReason}
                    onChange={(e) => setRevokeReason(e.target.value)}
                    placeholder="Lý do thu hồi (tùy chọn, tối đa 500 ký tự)..."
                    maxLength={500}
                    className="w-full rounded-lg border border-red-200 bg-white px-3 py-2 text-xs text-slate-900"
                  />
                  <div className="flex items-center gap-2">
                    <button
                      type="button"
                      disabled={vm.submitting}
                      onClick={() => void handleConfirmRevoke()}
                      className="dpv-btn rounded-lg bg-red-600 px-3.5 py-1.5 text-xs font-semibold text-white hover:bg-red-700 disabled:opacity-50 cursor-pointer"
                    >
                      {vm.submitting ? "Đang xử lý..." : "Xác nhận thu hồi"}
                    </button>
                    <button
                      type="button"
                      disabled={vm.submitting}
                      onClick={() => setRevokeTargetRole(null)}
                      className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 cursor-pointer"
                    >
                      Hủy
                    </button>
                  </div>
                </div>
              ) : null}

              {/* Assign New Role Form */}
              <form
                onSubmit={(e) => void handleAssignSubmit(e)}
                className="rounded-xl border border-slate-200 bg-slate-50/60 p-4 space-y-3"
              >
                <h4 className="text-xs font-bold uppercase tracking-wider text-slate-600">
                  Gán thêm vai trò mới
                </h4>
                {vm.selectedAssignments.status !== "HOAT_DONG" ? (
                  <p className="text-xs text-amber-700 font-medium">
                    Tài khoản đang ở trạng thái {vm.selectedAssignments.status}. Backend chỉ cho phép gán vai trò cho tài khoản HOAT_DONG.
                  </p>
                ) : availableToAssign.length === 0 ? (
                  <p className="text-xs text-slate-500">
                    Tài khoản đã giữ đầy đủ 5 vai trò chính thức.
                  </p>
                ) : (
                  <div className="space-y-2.5">
                    <div className="grid grid-cols-1 sm:grid-cols-12 gap-2.5">
                      <select
                        value={effectiveAssignRoleCode}
                        onChange={(e) => {
                          setDeptError(null);
                          setAssignRoleCode(e.target.value as OfficialRoleCode);
                        }}
                        className="sm:col-span-5 rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900"
                      >
                        {availableToAssign.map((code) => (
                          <option key={code} value={code}>
                            {OFFICIAL_ROLE_LABELS[code]} ({code})
                          </option>
                        ))}
                      </select>
                      <input
                        type="text"
                        value={assignReason}
                        onChange={(e) => setAssignReason(e.target.value)}
                        placeholder="Lý do gán vai trò (tùy chọn)..."
                        maxLength={500}
                        className="sm:col-span-5 rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900"
                      />
                      <button
                        type="submit"
                        disabled={vm.submitting}
                        className="dpv-btn sm:col-span-2 rounded-lg bg-blue-600 px-3 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-50 cursor-pointer"
                      >
                        {vm.submitting ? "..." : "Gán"}
                      </button>
                    </div>

                    {assignNeedsDepartment ? (
                      <div className="rounded-lg border border-sky-200 bg-sky-50/80 p-3 space-y-1.5">
                        <label className="block text-[11px] font-bold text-sky-900">
                          Chọn Phòng ban trực thuộc (Bắt buộc cho {OFFICIAL_ROLE_LABELS[effectiveAssignRoleCode]}) *
                        </label>
                        <select
                          required
                          value={assignDepartmentId}
                          onChange={(e) => {
                            setDeptError(null);
                            setAssignDepartmentId(e.target.value);
                          }}
                          className="w-full rounded-lg border border-sky-300 bg-white px-3 py-2 text-xs text-slate-900"
                        >
                          <option value="">-- Chọn phòng ban phù hợp --</option>
                          {departments.map((dep) => (
                            <option key={dep.id} value={dep.id}>
                              {dep.name} {dep.code ? `(${dep.code})` : ""}
                            </option>
                          ))}
                        </select>
                        {deptError ? (
                          <p className="text-[11px] font-semibold text-rose-600">{deptError}</p>
                        ) : null}
                      </div>
                    ) : null}
                  </div>
                )}
              </form>

              {/* Role History (LICH_SU_VAI_TRO) */}
              <div className="space-y-2.5">
                <h4 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                  Lịch sử thay đổi vai trò (LICH_SU_VAI_TRO)
                </h4>
                {vm.selectedAssignments.roleHistory.length === 0 ? (
                  <p className="text-xs text-slate-500">
                    Chưa có bản ghi lịch sử gán/thu hồi vai trò nào.
                  </p>
                ) : (
                  <div className="overflow-x-auto rounded-xl border border-slate-200">
                    <table className="w-full text-left border-collapse text-xs">
                      <thead>
                        <tr className="border-b border-slate-200 bg-slate-50 text-[10px] font-bold uppercase text-slate-500">
                          <th className="px-3 py-2">Thời điểm</th>
                          <th className="px-3 py-2">Hành động</th>
                          <th className="px-3 py-2">Vai trò</th>
                          <th className="px-3 py-2">Người thực hiện</th>
                          <th className="px-3 py-2">Lý do</th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-slate-100">
                        {vm.selectedAssignments.roleHistory.map((h) => (
                          <tr key={h.historyId}>
                            <td className="px-3 py-2 whitespace-nowrap text-slate-600">
                              {formatDateTime(h.createdAtUtc)}
                            </td>
                            <td className="px-3 py-2">
                              <span
                                className={`rounded px-1.5 py-0.5 text-[10px] font-bold ${
                                  h.action === "ASSIGN_ROLE"
                                    ? "bg-emerald-50 text-emerald-700"
                                    : "bg-red-50 text-red-700"
                                }`}
                              >
                                {h.action}
                              </span>
                            </td>
                            <td className="px-3 py-2 font-semibold text-slate-800">
                              {h.roleCode}
                            </td>
                            <td className="px-3 py-2 text-slate-600">
                              {h.performedByUsername || "—"}
                            </td>
                            <td className="px-3 py-2 text-slate-600">
                              {h.reason || "—"}
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </div>
            </>
          ) : null}
        </section>
      </div>

      {roleModalOpen ? (
        <AdminRoleCrudModal
          key={editRoleTarget?.roleId ?? "new"}
          open={roleModalOpen}
          accessToken={accessToken}
          editTarget={editRoleTarget}
          onClose={() => setRoleModalOpen(false)}
          onSaved={vm.refreshAll}
        />
      ) : null}

      <DpvConfirmDialog
        open={Boolean(deleteRoleTarget)}
        title={`Xóa vai trò "${deleteRoleTarget?.roleCode ?? ""}"?`}
        description={`Tên vai trò: ${deleteRoleTarget?.roleName ?? "—"}\nVai trò đang được gán cho tài khoản hoặc vai trò cốt lõi sẽ được bảo vệ không cho xóa.`}
        confirmLabel="Xác nhận xóa"
        variant="danger"
        busy={Boolean(deletingRoleId)}
        onCancel={() => setDeleteRoleTarget(null)}
        onConfirm={handleConfirmDeleteRole}
      />
    </div>
  );
}
