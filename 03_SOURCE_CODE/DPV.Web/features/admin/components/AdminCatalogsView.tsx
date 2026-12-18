"use client";

import type { FormEvent } from "react";
import { useAdminCatalogs } from "../hooks/useAdminDashboard";
import { ADMIN_CATALOG_TABS } from "../types/admin-dashboard.types";
import { useAdminAuth } from "./AdminAuthContext";

export function AdminCatalogsView() {
  const { accessToken, reportForbidden } = useAdminAuth();
  const vm = useAdminCatalogs(accessToken, reportForbidden);

  const currentTab =
    ADMIN_CATALOG_TABS.find((t) => t.type === vm.catalogType) ??
    ADMIN_CATALOG_TABS[0];

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applySearch();
  };

  const hasFilters = Boolean(vm.appliedSearch || vm.statusFilter);

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-1">
          <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
            ADM-05 • Chỉ đọc (Read-only • 6 danh mục chuẩn Schema V2)
          </p>
          <h2 className="text-2xl font-bold tracking-tight text-slate-900">
            Danh mục quản trị hệ thống
          </h2>
          <p className="text-sm text-slate-600">
            Tra cứu dữ liệu danh mục thật từ MongoDB (LOAI_TOUR, BAN, QUOC_GIA, TINH_THANH, DIA_DIEM, NGON_NGU).
          </p>
        </div>

        <button
          type="button"
          onClick={vm.reload}
          disabled={vm.loading}
          className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
        >
          {vm.loading ? "Đang tải..." : "Làm mới"}
        </button>
      </div>

      {/* Tabs */}
      <div className="flex flex-wrap gap-2">
        {ADMIN_CATALOG_TABS.map((tab) => {
          const active = tab.type === vm.catalogType;
          return (
            <button
              key={tab.type}
              type="button"
              onClick={() => vm.selectTab(tab.type)}
              className={`dpv-btn rounded-xl px-3.5 py-2 text-xs font-semibold cursor-pointer ${
                active
                  ? "bg-blue-600 text-white shadow-xs"
                  : "border border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
              }`}
            >
              {tab.label}{" "}
              <span
                className={`ml-1 font-mono text-[10px] ${
                  active ? "text-blue-100" : "text-slate-400"
                }`}
              >
                ({tab.collectionName})
              </span>
            </button>
          );
        })}
      </div>

      {/* Filter Bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs space-y-3">
        <form onSubmit={handleSubmit} className="grid grid-cols-1 md:grid-cols-12 gap-3">
          <div className="md:col-span-6">
            <input
              type="text"
              value={vm.searchInput}
              onChange={(e) => vm.setSearchInput(e.target.value)}
              placeholder={`Tìm trong ${currentTab.label} (${currentTab.collectionName})...`}
              maxLength={100}
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm text-slate-900 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            />
          </div>

          <div className="md:col-span-3">
            <select
              value={vm.statusFilter}
              onChange={(e) => vm.setStatusFilter(e.target.value)}
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              <option value="">Tất cả trạng thái</option>
              <option value="HOAT_DONG">HOAT_DONG</option>
              <option value="NGUNG_HOAT_DONG">NGUNG_HOAT_DONG</option>
            </select>
          </div>

          <div className="md:col-span-3 flex items-center gap-2">
            <button
              type="submit"
              className="dpv-btn flex-1 rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
            >
              Tìm kiếm
            </button>
            {hasFilters ? (
              <button
                type="button"
                onClick={vm.resetFilters}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-600 cursor-pointer"
              >
                Xóa lọc
              </button>
            ) : null}
          </div>
        </form>

        <div className="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500 border-t border-slate-100 pt-2.5">
          <span>
            Tổng bản ghi trong <strong>{currentTab.collectionName}</strong>:{" "}
            <strong className="text-slate-900">
              {vm.data ? vm.data.totalCount : "—"}
            </strong>
          </span>
          <code className="font-mono text-[11px]">
            GET /api/v1/admin/catalogs/{vm.catalogType}
          </code>
        </div>
      </section>

      {/* Catalog Table */}
      <section className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
        {vm.error ? (
          <div className="p-8 text-center space-y-3">
            <p className="text-sm font-semibold text-red-700">{vm.error}</p>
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
            {[1, 2, 3, 4].map((row) => (
              <div key={row} className="dpv-skeleton h-11 rounded-xl" />
            ))}
          </div>
        ) : !vm.data || vm.data.items.length === 0 ? (
          <div className="p-10 text-center space-y-1.5">
            <p className="text-sm font-semibold text-slate-700">
              Chưa có bản ghi nào trong {currentTab.collectionName}.
            </p>
            <p className="text-xs text-slate-500">
              Với danh mục mở rộng (BAN, QUOC_GIA, TINH_THANH, DIA_DIEM, NGON_NGU), dữ liệu mẫu tùy chọn nằm tại 04_DATABASE/seed/03_seed_demo_catalog.js.
            </p>
          </div>
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse text-sm">
                <thead>
                  <tr className="border-b border-slate-200 bg-slate-50/80 text-[11px] font-bold uppercase tracking-wider text-slate-500">
                    <th className="px-5 py-3">Mã</th>
                    <th className="px-4 py-3">Tên danh mục</th>
                    <th className="px-4 py-3">Thuộc / Phân loại</th>
                    <th className="px-4 py-3">Mô tả / Địa chỉ</th>
                    <th className="px-5 py-3 text-right">Trạng thái</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {vm.data.items.map((item) => (
                    <tr key={item.id} className="dpv-row-hover">
                      <td className="px-5 py-3 font-mono text-xs font-semibold text-blue-700">
                        {item.code || "—"}
                      </td>
                      <td className="px-4 py-3 font-semibold text-slate-900">
                        {item.name}
                      </td>
                      <td className="px-4 py-3 text-xs text-slate-600">
                        {item.parentName || item.category || "—"}
                      </td>
                      <td className="px-4 py-3 text-xs text-slate-600">
                        {item.address ? `${item.address}${item.description ? ` — ${item.description}` : ""}` : item.description || "—"}
                      </td>
                      <td className="px-5 py-3 text-right">
                        <span
                          className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                            item.status === "HOAT_DONG"
                              ? "bg-emerald-100 text-emerald-800"
                              : "bg-slate-100 text-slate-700"
                          }`}
                        >
                          {item.status || "—"}
                        </span>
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
    </div>
  );
}
