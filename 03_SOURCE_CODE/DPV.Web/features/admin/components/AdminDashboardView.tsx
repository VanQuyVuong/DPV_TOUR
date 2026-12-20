"use client";

import Link from "next/link";
import { useAdminDashboard } from "../hooks/useAdminDashboard";
import { useAdminAuth } from "./AdminAuthContext";
import { AdminHeroBanner } from "./AdminHeroBanner";

function formatDateTime(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "medium",
  }).format(d);
}

function StatusCountBadges({ map }: { map: Record<string, number> }) {
  const entries = Object.entries(map);
  if (entries.length === 0) {
    return <p className="text-xs text-slate-400 italic">Chưa có bản ghi nào.</p>;
  }

  return (
    <div className="flex flex-wrap gap-1.5">
      {entries.map(([status, count]) => (
        <span
          key={status}
          className="inline-flex items-center gap-1 rounded-md border border-slate-200 bg-slate-50 px-2 py-0.5 text-[11px] font-semibold text-slate-700"
        >
          <span>{status}:</span>
          <strong className="text-slate-900">{count}</strong>
        </span>
      ))}
    </div>
  );
}

export function AdminDashboardView() {
  const { accessToken, workspace, reportForbidden } = useAdminAuth();
  const vm = useAdminDashboard(accessToken, reportForbidden);

  return (
    <div className="dpv-fade-up space-y-6">
      <AdminHeroBanner>
        <section className="relative overflow-hidden rounded-2xl border border-sky-200/80 bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 p-5 sm:p-6 text-white shadow-md shadow-sky-600/20">
          {/* Animated clouds & gliding plane */}
          <div className="pointer-events-none absolute inset-0 overflow-hidden">
            <div className="dpv-cloud-drift absolute -right-10 -top-10 h-44 w-44 rounded-full bg-white/10 blur-2xl" />
            <div
              className="dpv-cloud-drift absolute left-1/3 -bottom-12 h-36 w-36 rounded-full bg-cyan-300/15 blur-2xl"
              style={{ animationDelay: "1.8s" }}
            />
            <div className="dpv-plane-glide absolute top-5 left-0 text-white/30 text-2xl select-none">
              ✈️ ┈┈┈
            </div>
          </div>

          <div className="relative flex flex-wrap items-start justify-between gap-5">
            <div className="space-y-1.5 max-w-2xl">
              <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-3 py-0.5 text-[11px] font-bold uppercase tracking-wider text-sky-100 backdrop-blur-xs border border-white/20">
                🌏 DPV TOUR • Trung tâm điều hành Quản trị viên
              </span>
              <h2 className="text-2xl sm:text-3xl font-extrabold tracking-tight text-white">
                Xin chào, {workspace.username}!
              </h2>
              <p className="text-sm text-sky-100/95 leading-relaxed">
                Quản lý toàn bộ hành trình du lịch, quốc gia &amp; điểm đến, tài khoản nhân sự và nhật ký vận hành theo thời gian thực từ MongoDB.
              </p>

              <div className="flex flex-wrap gap-2 pt-2">
                <Link
                  href="/role/admin/tours"
                  className="dpv-btn inline-flex items-center gap-1.5 rounded-xl bg-white px-4 py-2 text-xs font-bold text-blue-700 shadow-sm hover:bg-sky-50"
                >
                  ✈️ Quản lý Tour
                </Link>
                <Link
                  href="/role/admin/catalogs"
                  className="dpv-btn inline-flex items-center gap-1.5 rounded-xl bg-white/15 px-4 py-2 text-xs font-bold text-white border border-white/25 hover:bg-white/25 backdrop-blur-xs"
                >
                  🌏 Quốc gia &amp; Địa điểm
                </Link>
                <Link
                  href="/role/admin/accounts"
                  className="dpv-btn inline-flex items-center gap-1.5 rounded-xl bg-white/15 px-4 py-2 text-xs font-bold text-white border border-white/25 hover:bg-white/25 backdrop-blur-xs"
                >
                  👥 Tài khoản &amp; Vai trò
                </Link>
              </div>
            </div>

            <div className="flex flex-col items-end gap-2">
              <button
                type="button"
                onClick={vm.reload}
                disabled={vm.loading}
                className="dpv-btn rounded-xl border border-white/30 bg-white/15 px-4 py-2 text-xs font-bold text-white backdrop-blur-xs hover:bg-white/25 disabled:opacity-50 cursor-pointer"
              >
                {vm.loading ? "Đang tải..." : "↻ Làm mới số liệu"}
              </button>
              {vm.data ? (
                <p className="text-xs text-sky-100/85 text-right">
                  Cập nhật lúc:{" "}
                  <strong className="text-white">
                    {formatDateTime(vm.data.generatedAtUtc)}
                  </strong>
                </p>
              ) : null}
            </div>
          </div>
        </section>
      </AdminHeroBanner>

      {vm.error ? (
        <div className="dpv-fade-up rounded-2xl border border-red-200 bg-red-50 p-6 text-center space-y-3">
          <p className="text-sm font-semibold text-red-700">{vm.error}</p>
          <button
            type="button"
            onClick={vm.reload}
            className="dpv-btn rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white cursor-pointer"
          >
            Thử lại
          </button>
        </div>
      ) : vm.loading || !vm.data ? (
        <div className="dpv-fade-in space-y-4">
          <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
            {[1, 2, 3, 4].map((i) => (
              <div key={i} className="dpv-skeleton h-28 rounded-2xl border border-slate-200" />
            ))}
          </div>
          <div className="dpv-skeleton h-52 rounded-2xl border border-slate-200" />
        </div>
      ) : (
        <>
          {/* Top KPI Row: Accounts & Audit */}
          <section className="grid grid-cols-2 lg:grid-cols-4 gap-4">
            <div className="dpv-card dpv-fade-up dpv-stagger-1 rounded-2xl border border-sky-100 bg-gradient-to-br from-white via-white to-sky-50/80 p-5 shadow-sm hover:shadow-md transition-all">
              <div className="flex items-center justify-between">
                <p className="text-xs font-bold text-sky-700">Tổng tài khoản</p>
                <span className="flex h-8 w-8 items-center justify-center rounded-xl bg-sky-100 text-sm">👥</span>
              </div>
              <p className="text-3xl font-extrabold text-slate-900 mt-2">
                {vm.data.accounts.total}
              </p>
              <p className="text-xs text-emerald-700 font-semibold mt-1">
                ● Hoạt động: {vm.data.accounts.active}
              </p>
            </div>

            <div className="dpv-card dpv-fade-up dpv-stagger-2 rounded-2xl border border-rose-100 bg-gradient-to-br from-white via-white to-rose-50/70 p-5 shadow-sm hover:shadow-md transition-all">
              <div className="flex items-center justify-between">
                <p className="text-xs font-bold text-rose-700">Tài khoản bị khóa</p>
                <span className="flex h-8 w-8 items-center justify-center rounded-xl bg-rose-100 text-sm">🔒</span>
              </div>
              <p className="text-3xl font-extrabold text-rose-600 mt-2">
                {vm.data.accounts.locked}
              </p>
              <p className="text-xs text-amber-700 font-semibold mt-1">
                Tạm khóa đăng nhập: {vm.data.accounts.temporarilyLocked}
              </p>
            </div>

            <div className="dpv-card dpv-fade-up dpv-stagger-3 rounded-2xl border border-emerald-100 bg-gradient-to-br from-white via-white to-emerald-50/70 p-5 shadow-sm hover:shadow-md transition-all">
              <div className="flex items-center justify-between">
                <p className="text-xs font-bold text-emerald-700">
                  Phòng ban &amp; Loại tour
                </p>
                <span className="flex h-8 w-8 items-center justify-center rounded-xl bg-emerald-100 text-sm">🗺️</span>
              </div>
              <p className="text-3xl font-extrabold text-emerald-700 mt-2">
                {vm.data.organizationAndCatalogs.departmentsTotal} /{" "}
                {vm.data.organizationAndCatalogs.tourTypesTotal}
              </p>
              <p className="text-xs text-slate-600 mt-1">
                Hoạt động: {vm.data.organizationAndCatalogs.departmentsActive} ban •{" "}
                {vm.data.organizationAndCatalogs.tourTypesActive} loại tour
              </p>
            </div>

            <div className="dpv-card dpv-fade-up dpv-stagger-4 rounded-2xl border border-violet-100 bg-gradient-to-br from-white via-white to-violet-50/70 p-5 shadow-sm hover:shadow-md transition-all">
              <div className="flex items-center justify-between">
                <p className="text-xs font-bold text-violet-700">Nhật ký kiểm toán</p>
                <span className="flex h-8 w-8 items-center justify-center rounded-xl bg-violet-100 text-sm">📜</span>
              </div>
              <p className="text-3xl font-extrabold text-violet-900 mt-2">
                {vm.data.totalAuditLogs}
              </p>
              <Link
                href="/role/admin/audit-logs"
                className="inline-block text-xs font-semibold text-blue-600 hover:underline mt-1"
              >
                Mở tra cứu ADM-03 →
              </Link>
            </div>
          </section>

          {/* Accounts by 5 Official Roles + Reference Catalogs */}
          <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
            <section className="lg:col-span-7 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
              <div className="flex items-center justify-between gap-2">
                <h3 className="text-sm font-bold text-slate-900">
                  Phân bố tài khoản theo 5 vai trò chính thức (VAI_TRO)
                </h3>
                <Link
                  href="/role/admin/accounts"
                  className="text-xs font-semibold text-blue-600 hover:underline"
                >
                  Tài khoản & phân quyền →
                </Link>
              </div>
              <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
                {vm.data.accounts.byRole.map((r) => (
                  <div
                    key={r.roleCode}
                    className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5"
                  >
                    <p className="text-[11px] font-bold text-blue-700">{r.roleCode}</p>
                    <p className="text-xs text-slate-500 truncate">{r.roleName}</p>
                    <p className="text-2xl font-extrabold text-slate-900 mt-1">
                      {r.activeAccountCount}
                    </p>
                    <p className="text-[11px] text-slate-500">
                      Tổng gán: {r.totalAssignedCount}
                    </p>
                  </div>
                ))}
              </div>
            </section>

            <section className="lg:col-span-5 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
              <div className="flex items-center justify-between gap-2">
                <h3 className="text-sm font-bold text-slate-900">
                  Danh mục hệ thống (Schema V2)
                </h3>
                <Link
                  href="/role/admin/catalogs"
                  className="text-xs font-semibold text-blue-600 hover:underline"
                >
                  Xem 6 danh mục →
                </Link>
              </div>
              <dl className="grid grid-cols-2 gap-2.5 text-xs">
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">LOAI_TOUR</dt>
                  <dd className="text-lg font-bold text-slate-900">
                    {vm.data.organizationAndCatalogs.tourTypesTotal}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">BAN (Phòng ban)</dt>
                  <dd className="text-lg font-bold text-slate-900">
                    {vm.data.organizationAndCatalogs.departmentsTotal}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">QUOC_GIA / TINH_THANH</dt>
                  <dd className="text-lg font-bold text-slate-900">
                    {vm.data.organizationAndCatalogs.countriesTotal} /{" "}
                    {vm.data.organizationAndCatalogs.provincesTotal}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">DIA_DIEM / NGON_NGU</dt>
                  <dd className="text-lg font-bold text-slate-900">
                    {vm.data.organizationAndCatalogs.placesTotal} /{" "}
                    {vm.data.organizationAndCatalogs.languagesTotal}
                  </dd>
                </div>
              </dl>
            </section>
          </div>

          {/* Tour / Departure / Booking Status Counts (Strictly NO Revenue) */}
          <section className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-2.5">
              <div className="flex items-baseline justify-between">
                <h3 className="text-sm font-bold text-slate-900">Sản phẩm Tour</h3>
                <span className="text-xl font-extrabold text-slate-900">
                  {vm.data.operations.toursTotal}
                </span>
              </div>
              <StatusCountBadges map={vm.data.operations.toursByStatus} />
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-2.5">
              <div className="flex items-baseline justify-between">
                <h3 className="text-sm font-bold text-slate-900">Đợt khởi hành</h3>
                <span className="text-xl font-extrabold text-slate-900">
                  {vm.data.operations.departuresTotal}
                </span>
              </div>
              <StatusCountBadges map={vm.data.operations.departuresByStatus} />
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-2.5">
              <div className="flex items-baseline justify-between">
                <h3 className="text-sm font-bold text-slate-900">
                  Booking (chỉ đếm số lượng)
                </h3>
                <span className="text-xl font-extrabold text-slate-900">
                  {vm.data.operations.bookingsTotal}
                </span>
              </div>
              <StatusCountBadges map={vm.data.operations.bookingsByStatus} />
            </div>
          </section>

          {/* Recent Audit Logs */}
          <section className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
            <div className="border-b border-slate-200 px-5 py-4 flex items-center justify-between gap-2">
              <h3 className="text-sm font-bold text-slate-900">
                Nhật ký kiểm toán gần nhất (NHAT_KY_HE_THONG)
              </h3>
              <Link
                href="/role/admin/audit-logs"
                className="text-xs font-semibold text-blue-600 hover:underline"
              >
                Xem toàn bộ →
              </Link>
            </div>
            {vm.data.recentAuditLogs.length === 0 ? (
              <div className="p-6 text-center text-xs text-slate-500">
                Chưa có sự kiện kiểm toán nào được ghi nhận.
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-left border-collapse text-xs">
                  <thead>
                    <tr className="border-b border-slate-200 bg-slate-50 text-[10px] font-bold uppercase text-slate-500">
                      <th className="px-5 py-2.5">Thời điểm</th>
                      <th className="px-4 py-2.5">Hành động</th>
                      <th className="px-4 py-2.5">Người thao tác</th>
                      <th className="px-4 py-2.5">Bảng</th>
                      <th className="px-5 py-2.5">Kết quả</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-slate-100">
                    {vm.data.recentAuditLogs.map((log) => (
                      <tr key={log.auditLogId} className="dpv-row-hover">
                        <td className="px-5 py-2.5 whitespace-nowrap text-slate-600">
                          {formatDateTime(log.createdAtUtc)}
                        </td>
                        <td className="px-4 py-2.5 font-bold text-blue-700">
                          {log.action}
                        </td>
                        <td className="px-4 py-2.5 font-medium text-slate-800">
                          {log.actorUsername || "Hệ thống"}
                        </td>
                        <td className="px-4 py-2.5 font-mono text-slate-600">
                          {log.tableName || log.resourceType || "—"}
                        </td>
                        <td className="px-5 py-2.5 font-semibold text-emerald-700">
                          {log.result || "—"}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </section>

          {/* Quick Module Links */}
          <section className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3">
            {[
              { href: "/role/admin/accounts", code: "ADM-01/02", title: "Tài khoản, nhân sự & vai trò" },
              { href: "/role/admin/audit-logs", code: "ADM-03", title: "Nhật ký hệ thống" },
              { href: "/role/admin/profile", code: "ADM-04", title: "Hồ sơ quản trị" },
              { href: "/role/admin/catalogs", code: "ADM-05", title: "Danh mục quản trị" },
            ].map((item) => (
              <Link
                key={item.href}
                href={item.href}
                className="dpv-card dpv-card-press group rounded-xl border border-slate-200 bg-white p-4 shadow-xs hover:border-blue-400"
              >
                <span className="rounded bg-blue-50 border border-blue-200 px-2 py-0.5 text-[10px] font-bold text-blue-700">
                  {item.code}
                </span>
                <p className="text-sm font-bold text-slate-900 group-hover:text-blue-700 mt-2">
                  {item.title}
                </p>
              </Link>
            ))}
          </section>
        </>
      )}
    </div>
  );
}
