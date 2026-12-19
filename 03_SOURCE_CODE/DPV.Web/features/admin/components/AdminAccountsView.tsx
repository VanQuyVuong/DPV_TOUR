"use client";

import { useState, type FormEvent } from "react";
import { useToast } from "@/components/ui/DpvToast";
import {
  OFFICIAL_ROLE_CODES,
  OFFICIAL_ROLE_LABELS,
  isOfficialRoleCode,
  type OfficialRoleCode,
} from "@/lib/api/auth-client";
import { useAdminAccounts } from "../hooks/useAdminAccounts";
import {
  ACCOUNT_STATUS_LABELS,
  type AccountStatusCode,
  type AdminAccountDetail,
  type AdminAccountSummary,
} from "../types/admin-accounts.types";
import { AccountDetailModal } from "./AccountDetailModal";
import { AdminAccountCrudModal } from "./AdminAccountCrudModal";
import { AdminRolesView } from "./AdminRolesView";
import { AccountStatusDialog } from "./AccountStatusDialog";
import { useAdminAuth } from "./AdminAuthContext";
import { deleteAdminAccount } from "../services/admin-accounts.service";

function formatShortDate(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "short",
  }).format(d);
}

function detailToSummary(detail: AdminAccountDetail): AdminAccountSummary {
  return {
    accountId: detail.accountId,
    username: detail.username,
    email: detail.email,
    status: detail.status,
    emailVerified: detail.emailVerified,
    phoneNumber: detail.phoneNumber,
    roles: detail.activeRoles.map((r) => r.roleCode),
    isTemporarilyLocked: detail.isTemporarilyLocked,
    lockedUntilUtc: detail.lockedUntilUtc,
    lastLoginAtUtc: detail.lastLoginAtUtc,
    createdAtUtc: detail.createdAtUtc,
    updatedAtUtc: detail.updatedAtUtc,
    staffName: detail.staffProfile?.fullName ?? null,
    departmentAssignments: detail.staffProfile?.departmentAssignments ?? [],
  };
}

export function AdminAccountsView() {
  const [activeManagementTab, setActiveManagementTab] = useState<"accounts" | "roles">("accounts");
  const [crudModalOpen, setCrudModalOpen] = useState(false);
  const [editAccountTarget, setEditAccountTarget] = useState<AdminAccountSummary | null>(null);
  const [deletingAccountId, setDeletingAccountId] = useState<string | null>(null);
  const { showToast } = useToast();
  const { accessToken, workspace, reportForbidden } = useAdminAuth();
  const vm = useAdminAccounts(accessToken, reportForbidden);

  const handleDeleteAccount = async (account: AdminAccountSummary) => {
    if (!window.confirm(`Bạn có chắc chắn muốn xóa tài khoản "${account.username}" (${account.email}) không?`)) {
      return;
    }
    setDeletingAccountId(account.accountId);
    try {
      await deleteAdminAccount(accessToken, account.accountId);
      showToast({ variant: "success", title: `Đã xóa tài khoản ${account.username}` });
      void vm.reload();
    } catch (err) {
      showToast({
        variant: "error",
        title: err instanceof Error ? err.message : "Không thể xóa tài khoản.",
      });
    } finally {
      setDeletingAccountId(null);
    }
  };

  const handleConfirmStatusChange = async (reason: string) => {
    const target = vm.statusTarget;
    const ok = await vm.confirmStatusChange(reason);
    if (ok && target) {
      showToast({
        variant: target.targetStatus === "DA_KHOA" ? "info" : "success",
        title:
          target.targetStatus === "DA_KHOA"
            ? `Đã khóa tài khoản ${target.account.username}`
            : `Đã mở khóa tài khoản ${target.account.username}`,
        description: "Trạng thái và nhật ký hệ thống đã được cập nhật.",
      });
    }
  };

  const handleSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applySearch();
  };

  const hasActiveFilters =
    Boolean(vm.appliedSearch) || Boolean(vm.roleFilter) || Boolean(vm.statusFilter);

  return (
    <div className="dpv-fade-up space-y-6">
      <div
        role="tablist"
        aria-label="Quản lý tài khoản và vai trò"
        className="inline-flex flex-wrap gap-2 rounded-xl border border-slate-200 bg-white p-1.5"
      >
        <button
          type="button"
          role="tab"
          id="adm-account-tab"
          aria-controls="adm-account-panel"
          aria-selected={activeManagementTab === "accounts"}
          onClick={() => setActiveManagementTab("accounts")}
          className={`rounded-lg px-4 py-2 text-sm font-semibold transition-colors cursor-pointer ${
            activeManagementTab === "accounts"
              ? "bg-blue-600 text-white shadow-xs"
              : "text-slate-600 hover:bg-slate-100"
          }`}
        >
          Tài khoản & nhân sự
        </button>
        <button
          type="button"
          role="tab"
          id="adm-role-tab"
          aria-controls="adm-account-panel"
          aria-selected={activeManagementTab === "roles"}
          onClick={() => setActiveManagementTab("roles")}
          className={`rounded-lg px-4 py-2 text-sm font-semibold transition-colors cursor-pointer ${
            activeManagementTab === "roles"
              ? "bg-blue-600 text-white shadow-xs"
              : "text-slate-600 hover:bg-slate-100"
          }`}
        >
          Vai trò & phân quyền
        </button>
      </div>

      <div
        id="adm-account-panel"
        role="tabpanel"
        aria-labelledby={activeManagementTab === "roles" ? "adm-role-tab" : "adm-account-tab"}
      >
      {activeManagementTab === "roles" ? <AdminRolesView /> : (
      <>
      {/* Header Banner */}
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-1">
          <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
            ADM-01 • Dữ liệu thật từ MongoDB (TAI_KHOAN)
          </p>
          <h2 className="text-2xl font-bold tracking-tight text-slate-900">
            Quản lý tài khoản hệ thống
          </h2>
          <p className="text-sm text-slate-600">
            Tra cứu danh sách, xem hồ sơ liên kết và thực hiện khóa/mở khóa hành chính có ghi nhật ký kiểm toán.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <button
            type="button"
            onClick={() => {
              setEditAccountTarget(null);
              setCrudModalOpen(true);
            }}
            className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 shadow-xs cursor-pointer"
          >
            + Thêm tài khoản
          </button>
          <button
            type="button"
            onClick={() => void vm.reload()}
            disabled={vm.loading}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
          >
            {vm.loading ? "Đang tải..." : "Làm mới dữ liệu"}
          </button>
        </div>
      </div>

      {/* Feedback Toast Banner */}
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

      {/* Filter & Search Bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-4">
        <form
          onSubmit={handleSearchSubmit}
          className="grid grid-cols-1 md:grid-cols-12 gap-3"
        >
          <div className="md:col-span-5">
            <label htmlFor="adm01-search" className="sr-only">
              Tìm theo tên đăng nhập hoặc email
            </label>
            <input
              id="adm01-search"
              type="text"
              value={vm.searchInput}
              onChange={(e) => vm.setSearchInput(e.target.value)}
              placeholder="Tìm theo tên đăng nhập hoặc email..."
              maxLength={100}
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            />
          </div>

          <div className="md:col-span-3">
            <label htmlFor="adm01-role-filter" className="sr-only">
              Lọc theo vai trò
            </label>
            <select
              id="adm01-role-filter"
              value={vm.roleFilter}
              onChange={(e) =>
                vm.changeRoleFilter(e.target.value as OfficialRoleCode | "")
              }
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-800 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            >
              <option value="">Tất cả vai trò</option>
              {OFFICIAL_ROLE_CODES.map((code) => (
                <option key={code} value={code}>
                  {OFFICIAL_ROLE_LABELS[code]} ({code})
                </option>
              ))}
            </select>
          </div>

          <div className="md:col-span-2">
            <label htmlFor="adm01-status-filter" className="sr-only">
              Lọc theo trạng thái
            </label>
            <select
              id="adm01-status-filter"
              value={vm.statusFilter}
              onChange={(e) =>
                vm.changeStatusFilter(e.target.value as AccountStatusCode | "")
              }
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-800 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            >
              <option value="">Tất cả trạng thái</option>
              <option value="HOAT_DONG">Hoạt động (HOAT_DONG)</option>
              <option value="DA_KHOA">Đã khóa (DA_KHOA)</option>
            </select>
          </div>

          <div className="md:col-span-2 flex items-center gap-2">
            <button
              type="submit"
              className="dpv-btn flex-1 rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-blue-700 cursor-pointer"
            >
              Tìm kiếm
            </button>
            {hasActiveFilters ? (
              <button
                type="button"
                onClick={vm.resetFilters}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-xs font-semibold text-slate-600 hover:bg-slate-50 cursor-pointer"
              >
                Xóa lọc
              </button>
            ) : null}
          </div>
        </form>

        <div className="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500 border-t border-slate-100 pt-3">
          <span>
            Tổng số tài khoản khớp điều kiện:{" "}
            <strong className="text-slate-900">
              {vm.data ? vm.data.totalCount : "—"}
            </strong>
          </span>
          <span>
            API nguồn: <code className="font-mono text-[11px]">GET /api/v1/admin/accounts</code>
          </span>
        </div>
      </section>

      {/* Accounts Table Card */}
      <section className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
        {vm.listError ? (
          <div className="p-8 text-center space-y-3">
            <p className="text-sm font-semibold text-red-700">{vm.listError}</p>
            <button
              type="button"
              onClick={() => void vm.reload()}
              className="rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white hover:bg-slate-800 cursor-pointer"
            >
              Thử lại
            </button>
          </div>
        ) : vm.loading ? (
          <div className="p-6 space-y-3" aria-busy="true">
            {[1, 2, 3, 4, 5].map((row) => (
              <div key={row} className="dpv-skeleton h-12 rounded-xl" />
            ))}
          </div>
        ) : !vm.data || vm.data.items.length === 0 ? (
          <div className="p-10 text-center space-y-2">
            <p className="text-sm font-semibold text-slate-700">
              Không tìm thấy tài khoản nào phù hợp.
            </p>
            <p className="text-xs text-slate-500">
              Thử thay đổi từ khóa tìm kiếm hoặc bộ lọc vai trò/trạng thái.
            </p>
          </div>
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="w-full min-w-[1360px] table-fixed text-left border-collapse">
                <colgroup>
                  <col className="w-[250px]" />
                  <col className="w-[240px]" />
                  <col className="w-[180px]" />
                  <col className="w-[140px]" />
                  <col className="w-[180px]" />
                  <col className="w-[150px]" />
                  <col className="w-[220px]" />
                </colgroup>
                <thead>
                  <tr className="border-b border-slate-200 bg-slate-50/80 text-[11px] font-bold uppercase tracking-wider text-slate-500">
                    <th className="px-5 py-3.5">Tài khoản</th>
                    <th className="px-4 py-3.5">Nhân sự / Phòng ban</th>
                    <th className="px-4 py-3.5">Vai trò hiệu lực</th>
                    <th className="px-4 py-3.5">Trạng thái</th>
                    <th className="px-4 py-3.5">Đăng nhập gần nhất</th>
                    <th className="px-4 py-3.5">Ngày tạo</th>
                    <th className="px-5 py-3.5 text-right">Thao tác</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100 text-sm">
                  {vm.data.items.map((account) => {
                    const isSelf = account.accountId === workspace.accountId;
                    const isLocked = account.status === "DA_KHOA";

                    return (
                      <tr
                        key={account.accountId}
                        className="dpv-row-hover"
                      >
                        <td className="px-5 py-3.5 align-top">
                          <div className="flex min-h-6 items-center gap-2">
                            <span className="max-w-full truncate font-semibold text-slate-900" title={account.username}>
                              {account.username}
                            </span>
                            {isSelf ? (
                              <span className="rounded-md bg-blue-50 border border-blue-200 px-1.5 py-0.5 text-[10px] font-bold text-blue-700">
                                Bạn
                              </span>
                            ) : null}
                          </div>
                          <p className="mt-0.5 truncate text-xs text-slate-500" title={account.email}>
                            {account.email}
                            {account.emailVerified ? (
                              <span className="ml-1.5 text-emerald-600 font-medium">
                                • Đã xác minh
                              </span>
                            ) : null}
                          </p>
                          {account.staffName ? (
                            <p className="mt-1 truncate text-xs font-medium text-indigo-700" title={account.staffName}>
                              Nhân sự: {account.staffName}
                            </p>
                          ) : null}
                        </td>

                        <td className="px-4 py-3.5 align-top">
                          {account.departmentAssignments?.length ? (
                            <div className="space-y-1.5">
                              {account.departmentAssignments.map((assignment) => (
                                <div
                                  key={`${assignment.departmentId}-${assignment.position}`}
                                  className="flex flex-col items-start"
                                >
                                  <span className="text-xs font-semibold text-slate-800">
                                    {assignment.departmentName}
                                  </span>
                                  <span className="text-[11px] text-slate-500">
                                    {assignment.departmentCode ? `${assignment.departmentCode} · ` : ""}
                                    {assignment.position === "TRUONG_BAN"
                                      ? "Trưởng ban"
                                      : assignment.position === "HDV"
                                        ? "Hướng dẫn viên"
                                        : assignment.position}
                                  </span>
                                </div>
                              ))}
                            </div>
                          ) : account.staffName ? (
                            <span className="text-xs text-amber-700">Chưa được phân ban</span>
                          ) : (
                            <span className="text-xs text-slate-400">—</span>
                          )}
                        </td>

                        <td className="px-4 py-3.5 align-top">
                          <div className="flex flex-wrap gap-1.5">
                            {account.roles.length === 0 ? (
                              <span className="text-xs text-slate-400">Chưa gán</span>
                            ) : (
                              account.roles.map((code) => (
                                <span
                                  key={code}
                                  title={
                                    isOfficialRoleCode(code)
                                      ? `${OFFICIAL_ROLE_LABELS[code]} (${code})`
                                      : code
                                  }
                                  className="inline-flex items-center rounded-md bg-slate-100 border border-slate-200 px-2 py-0.5 text-xs font-semibold text-slate-700"
                                >
                                  {isOfficialRoleCode(code)
                                    ? OFFICIAL_ROLE_LABELS[code]
                                    : code}
                                </span>
                              ))
                            )}
                          </div>
                        </td>

                        <td className="px-4 py-3.5 align-top">
                          <div className="flex flex-col items-start gap-1">
                            <span
                              className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                                account.status === "HOAT_DONG"
                                  ? "bg-emerald-100 text-emerald-800"
                                  : "bg-red-100 text-red-800"
                              }`}
                            >
                              {account.status === "HOAT_DONG" ||
                              account.status === "DA_KHOA"
                                ? ACCOUNT_STATUS_LABELS[account.status]
                                : account.status}
                            </span>
                            {account.isTemporarilyLocked ? (
                              <span className="inline-flex items-center rounded-full bg-amber-100 px-2 py-0.5 text-[10px] font-semibold text-amber-800">
                                Tạm khóa đến {formatShortDate(account.lockedUntilUtc)}
                              </span>
                            ) : null}
                          </div>
                        </td>

                        <td className="whitespace-nowrap px-4 py-3.5 align-top text-xs text-slate-600">
                          {formatShortDate(account.lastLoginAtUtc)}
                        </td>

                        <td className="whitespace-nowrap px-4 py-3.5 align-top text-xs text-slate-600">
                          {formatShortDate(account.createdAtUtc)}
                        </td>

                        <td className="whitespace-nowrap px-5 py-3.5 text-right align-top">
                          <div className="inline-flex items-center gap-2">
                            <button
                              type="button"
                              onClick={() => void vm.openDetail(account.accountId)}
                              className="dpv-btn rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100 cursor-pointer"
                            >
                              Chi tiết
                            </button>
                            <button
                              type="button"
                              onClick={() => {
                                setEditAccountTarget(account);
                                setCrudModalOpen(true);
                              }}
                              className="dpv-btn rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-100 cursor-pointer"
                            >
                              Sửa
                            </button>
                            <button
                              type="button"
                              disabled={isSelf && !isLocked}
                              title={
                                isSelf && !isLocked
                                  ? "Không thể tự khóa tài khoản đang đăng nhập"
                                  : undefined
                              }
                              onClick={() => vm.openStatusDialog(account)}
                              className={`dpv-btn rounded-lg px-2.5 py-1.5 text-xs font-semibold ${
                                isSelf && !isLocked
                                  ? "bg-slate-100 text-slate-400 cursor-not-allowed"
                                  : isLocked
                                    ? "bg-emerald-50 border border-emerald-200 text-emerald-700 hover:bg-emerald-100 cursor-pointer"
                                    : "bg-amber-50 border border-amber-200 text-amber-800 hover:bg-amber-100 cursor-pointer"
                              }`}
                            >
                              {isLocked ? "Mở khóa" : "Khóa"}
                            </button>
                            <button
                              type="button"
                              disabled={isSelf || deletingAccountId === account.accountId}
                              title={isSelf ? "Không thể tự xóa tài khoản đang đăng nhập" : "Xóa tài khoản"}
                              onClick={() => void handleDeleteAccount(account)}
                              className={`dpv-btn rounded-lg px-2.5 py-1.5 text-xs font-semibold ${
                                isSelf
                                  ? "bg-slate-100 text-slate-400 cursor-not-allowed"
                                  : "bg-red-50 border border-red-200 text-red-700 hover:bg-red-100 cursor-pointer"
                              }`}
                            >
                              {deletingAccountId === account.accountId ? "..." : "Xóa"}
                            </button>
                          </div>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>

            {/* Pagination Footer */}
            <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-slate-50/70 px-5 py-3.5 text-xs text-slate-600">
              <span>
                Trang <strong>{vm.data.page}</strong> /{" "}
                <strong>{Math.max(1, vm.data.totalPages)}</strong> (
                {vm.data.totalCount} tài khoản)
              </span>

              <div className="flex items-center gap-2">
                <button
                  type="button"
                  disabled={vm.data.page <= 1}
                  onClick={() => vm.setPage(Math.max(1, vm.page - 1))}
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-40 cursor-pointer"
                >
                  Trang trước
                </button>
                <button
                  type="button"
                  disabled={vm.data.page >= vm.data.totalPages}
                  onClick={() => vm.setPage(vm.page + 1)}
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-40 cursor-pointer"
                >
                  Trang sau
                </button>
              </div>
            </div>
          </>
        )}
      </section>

      <AccountDetailModal
        open={vm.detailOpen}
        loading={vm.detailLoading}
        error={vm.detailError}
        refreshWarning={vm.detailRefreshWarning}
        detail={vm.selectedDetail}
        currentAdminAccountId={workspace.accountId}
        onClose={vm.closeDetail}
        onRetryDetail={() => void vm.reloadDetail()}
        onRequestToggleStatus={(detail) => vm.openStatusDialog(detailToSummary(detail))}
      />

      <AccountStatusDialog
        key={vm.statusTarget ? `${vm.statusTarget.account.accountId}-${vm.statusTarget.targetStatus}` : "closed"}
        target={vm.statusTarget}
        submitting={vm.submittingStatus}
        error={vm.statusDialogError}
        onCancel={vm.closeStatusDialog}
        onConfirm={handleConfirmStatusChange}
      />

      {crudModalOpen ? (
        <AdminAccountCrudModal
          key={editAccountTarget?.accountId ?? "new"}
          open={crudModalOpen}
          accessToken={accessToken}
          editTarget={editAccountTarget}
          onClose={() => setCrudModalOpen(false)}
          onSaved={() => void vm.reload()}
        />
      ) : null}
      </>
      )}
      </div>
    </div>
  );
}
