"use client";

import { AdminHeroBanner } from "./AdminHeroBanner";

import type { FormEvent } from "react";
import { useAdminAuditLogs } from "../hooks/useAdminAuditLogs";
import { KNOWN_AUDIT_ACTIONS } from "../types/admin-audit-logs.types";
import { useAdminAuth } from "./AdminAuthContext";
import { AuditLogDetailModal } from "./AuditLogDetailModal";

function formatShortDate(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "medium",
  }).format(d);
}

export function AdminAuditLogsView() {
  const { accessToken, reportForbidden } = useAdminAuth();
  const vm = useAdminAuditLogs(accessToken, reportForbidden);

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applySearch();
  };

  const hasFilters = Boolean(
    vm.appliedSearch ||
      vm.actionFilter ||
      vm.resourceTypeFilter ||
      vm.resultFilter ||
      vm.fromDate ||
      vm.toDate
  );

  return (
    <div className="dpv-fade-up space-y-6">
      <AdminHeroBanner>
        <div className="relative overflow-hidden rounded-2xl border border-sky-200/80 bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 p-5 sm:p-6 text-white shadow-md shadow-sky-600/20">
          <div className="relative flex flex-wrap items-start justify-between gap-4">
            <div className="space-y-1 max-w-2xl">
              <p className="text-[11px] font-bold uppercase tracking-wider text-sky-100">
                ADM-03 • Chỉ đọc (Append-only • NHAT_KY_HE_THONG)
              </p>
              <h2 className="text-2xl font-extrabold tracking-tight text-white">
                Nhật ký hệ thống &amp; kiểm toán
              </h2>
              <p className="text-sm text-sky-100/95">
                Tra cứu lịch sử thao tác quản trị (khóa/mở khóa, gán/thu hồi vai trò, cập nhật hồ sơ). Mọi dữ liệu nhạy cảm được lọc ẩn tại Backend.
              </p>
            </div>

            <button
              type="button"
              onClick={vm.reload}
              disabled={vm.loading}
              className="dpv-btn rounded-xl border border-white/30 bg-white/15 px-4 py-2 text-xs font-bold text-white backdrop-blur-xs hover:bg-white/25 disabled:opacity-50 cursor-pointer"
            >
              {vm.loading ? "Đang tải..." : "↻ Làm mới dữ liệu"}
            </button>
          </div>
        </div>
      </AdminHeroBanner>

      {/* Filters */}
      <section className="sticky top-[84px] z-10 rounded-2xl border border-slate-200 bg-white/95 backdrop-blur p-4 sm:p-5 shadow-sm space-y-3">
        <form onSubmit={handleSubmit} className="grid grid-cols-1 md:grid-cols-12 gap-3">
          <div className="md:col-span-4">
            <input
              type="text"
              value={vm.searchInput}
              onChange={(e) => vm.setSearchInput(e.target.value)}
              placeholder="Tìm theo người thao tác, hành động, IP, correlationId..."
              maxLength={100}
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm text-slate-900 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            />
          </div>

          <div className="md:col-span-2">
            <select
              value={vm.actionFilter}
              onChange={(e) => vm.setActionFilter(e.target.value)}
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              <option value="">Tất cả hành động</option>
              {KNOWN_AUDIT_ACTIONS.map((act) => (
                <option key={act} value={act}>
                  {act}
                </option>
              ))}
            </select>
          </div>

          <div className="md:col-span-2">
            <select
              value={vm.resourceTypeFilter}
              onChange={(e) => vm.setResourceTypeFilter(e.target.value)}
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              <option value="">Tất cả đối tượng</option>
              <option value="TAI_KHOAN">TAI_KHOAN</option>
              <option value="TAI_KHOAN_VAI_TRO">TAI_KHOAN_VAI_TRO</option>
            </select>
          </div>

          <div className="md:col-span-2">
            <input
              type="date"
              value={vm.fromDate}
              onChange={(e) => vm.setFromDate(e.target.value)}
              aria-label="Từ ngày"
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs text-slate-800"
            />
          </div>

          <div className="md:col-span-2 flex items-center gap-2">
            <button
              type="submit"
              className="dpv-btn flex-1 rounded-xl bg-blue-600 px-3 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
            >
              Lọc
            </button>
            {hasFilters ? (
              <button
                type="button"
                onClick={vm.resetFilters}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-2.5 py-2 text-xs font-semibold text-slate-600 hover:bg-slate-50 cursor-pointer"
              >
                Xóa
              </button>
            ) : null}
          </div>
        </form>

        <div className="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500 border-t border-slate-100 pt-2.5">
          <span>
            Tổng bản ghi khớp điều kiện:{" "}
            <strong className="text-slate-900">
              {vm.data ? vm.data.totalCount : "—"}
            </strong>
          </span>
          <div className="flex items-center gap-3">
            <label className="flex items-center gap-1.5">
              <span>Đến ngày:</span>
              <input
                type="date"
                value={vm.toDate}
                onChange={(e) => vm.setToDate(e.target.value)}
                className="rounded-lg border border-slate-300 px-2 py-1 text-xs text-slate-700"
              />
            </label>
            <code className="hidden sm:inline font-mono text-[11px]">
              GET /api/v1/admin/audit-logs
            </code>
          </div>
        </div>
      </section>

      {/* Audit Logs Table */}
      <section className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
        {vm.listError ? (
          <div className="p-8 text-center space-y-3">
            <p className="text-sm font-semibold text-red-700">{vm.listError}</p>
            <button
              type="button"
              onClick={vm.reload}
              className="rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white cursor-pointer"
            >
              Thử lại
            </button>
          </div>
        ) : vm.loading ? (
          <div className="p-6 space-y-3" aria-busy="true">
            {[1, 2, 3, 4, 5].map((row) => (
              <div key={row} className="dpv-skeleton h-11 rounded-xl" />
            ))}
          </div>
        ) : !vm.data || vm.data.items.length === 0 ? (
          <div className="p-10 text-center space-y-1.5">
            <p className="text-sm font-semibold text-slate-700">
              Chưa có bản ghi nhật ký nào phù hợp.
            </p>
            <p className="text-xs text-slate-500">
              Thử thực hiện thao tác quản trị (khóa/mở khóa hoặc gán/thu hồi vai trò) hoặc mở rộng bộ lọc.
            </p>
          </div>
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="border-b border-slate-200 bg-slate-50/80 text-[11px] font-bold uppercase tracking-wider text-slate-500">
                    <th className="px-5 py-3">Thời điểm</th>
                    <th className="px-4 py-3">Hành động</th>
                    <th className="px-4 py-3">Người thao tác</th>
                    <th className="px-4 py-3">Bảng / Đối tượng</th>
                    <th className="px-4 py-3">Kết quả</th>
                    <th className="px-5 py-3 text-right">Chi tiết</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100 text-sm">
                  {vm.data.items.map((log) => (
                    <tr
                      key={log.auditLogId}
                      onClick={() => void vm.openDetail(log.auditLogId)}
                      className="dpv-row-hover cursor-pointer hover:bg-sky-50/70 transition-colors"
                    >
                      <td className="px-5 py-3 text-xs text-slate-600 whitespace-nowrap">
                        {formatShortDate(log.createdAtUtc)}
                      </td>
                      <td className="px-4 py-3">
                        <span className="inline-flex rounded-md border border-blue-200 bg-blue-50 px-2 py-0.5 text-xs font-bold text-blue-700">
                          {log.action}
                        </span>
                      </td>
                      <td className="px-4 py-3">
                        <p className="text-xs font-semibold text-slate-900">
                          {log.actorUsername || "Hệ thống"}
                        </p>
                        {log.actorEmail ? (
                          <p className="text-[11px] text-slate-500">{log.actorEmail}</p>
                        ) : null}
                      </td>
                      <td className="px-4 py-3 text-xs font-mono text-slate-700">
                        {log.tableName || log.resourceType || "—"}
                      </td>
                      <td className="px-4 py-3">
                        <span className="inline-flex rounded-full bg-emerald-100 px-2.5 py-0.5 text-[11px] font-semibold text-emerald-800">
                          {log.result || "—"}
                        </span>
                      </td>
                      <td className="px-5 py-3 text-right">
                        <button
                          type="button"
                          onClick={() => void vm.openDetail(log.auditLogId)}
                          className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-100 cursor-pointer"
                        >
                          Xem chi tiết
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-slate-50/70 px-5 py-3 text-xs text-slate-600">
              <span>
                Trang <strong>{vm.data.page}</strong> /{" "}
                <strong>{Math.max(1, vm.data.totalPages)}</strong> ({vm.data.totalCount} bản ghi)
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

      <AuditLogDetailModal
        open={vm.detailOpen}
        loading={vm.detailLoading}
        error={vm.detailError}
        detail={vm.selectedDetail}
        onClose={vm.closeDetail}
      />
    </div>
  );
}
