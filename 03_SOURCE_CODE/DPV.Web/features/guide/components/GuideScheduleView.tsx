"use client";

import Link from "next/link";
import type { FormEvent } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { useGuideDepartures } from "../hooks/useGuideDepartures";
import type { GuideScheduleScope } from "../types/guide-api.types";
import { useGuideAuth } from "./GuideAuthContext";
import {
  formatUtcDate,
  getAssignmentStatusBadge,
  getDepartureStatusBadge,
  getGuideRoleBadge,
} from "./guide-status-meta";

const SCOPE_TABS: { value: GuideScheduleScope; label: string }[] = [
  { value: "ACTIVE_UPCOMING", label: "Đang & sắp khởi hành" },
  { value: "COMPLETED", label: "Đã hoàn thành" },
  { value: "ALL", label: "Tất cả phân công" },
];

export function GuideScheduleView() {
  const { showToast } = useToast();
  const { accessToken, workspace, reportForbidden } = useGuideAuth();
  const vm = useGuideDepartures(accessToken, reportForbidden);

  const handleReload = () => {
    showToast({ variant: "info", title: "Đang cập nhật lịch phân công..." });
    vm.reload();
  };

  const handleSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applySearch();
  };

  const hasActiveFilters =
    Boolean(vm.appliedSearch) || Boolean(vm.departureStatus) || Boolean(vm.guideRole);

  return (
    <div className="dpv-fade-up space-y-6 max-w-6xl">
      {/* Header Banner */}
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-1">
          <p className="text-xs font-bold uppercase tracking-wider text-cyan-700">
            HDV-01 • Dữ liệu thật từ MongoDB (PHAN_CONG_HDV)
          </p>
          <h2 className="text-2xl font-bold tracking-tight text-slate-900">
            Lịch phân công đợt khởi hành
          </h2>
          <p className="text-sm text-slate-600">
            {vm.data?.guideProfile ? (
              <>
                Hướng dẫn viên:{" "}
                <strong className="text-slate-900">
                  {vm.data.guideProfile.fullName}
                </strong>{" "}
                ({vm.data.guideProfile.staffCode}) • Chỉ hiển thị các đoàn được phân công cho bạn.
              </>
            ) : (
              <>
                Tài khoản <strong className="text-slate-900">{workspace.username}</strong> • Tra cứu các đợt khởi hành được phân công.
              </>
            )}
          </p>
        </div>

        <button
          type="button"
          onClick={handleReload}
          disabled={vm.loading}
          className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
        >
          {vm.loading ? "Đang tải..." : "Làm mới dữ liệu"}
        </button>
      </div>

      {/* Scope Tabs */}
      <div className="flex flex-wrap gap-2" role="tablist" aria-label="Phạm vi lịch phân công">
        {SCOPE_TABS.map((tab) => {
          const active = vm.scope === tab.value;
          return (
            <button
              key={tab.value}
              type="button"
              role="tab"
              aria-selected={active}
              onClick={() => vm.changeScope(tab.value)}
              className={`dpv-btn rounded-full border px-4 py-1.5 text-xs sm:text-sm font-semibold cursor-pointer ${
                active
                  ? "border-blue-600 bg-blue-600 text-white shadow-xs"
                  : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
              }`}
            >
              {tab.label}
            </button>
          );
        })}
      </div>

      {/* Search & Filters */}
      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-3">
        <form onSubmit={handleSearchSubmit} className="grid grid-cols-1 md:grid-cols-12 gap-3">
          <div className="md:col-span-5">
            <label htmlFor="hdv01-search" className="sr-only">
              Tìm theo mã đợt, mã tour hoặc tên tour
            </label>
            <input
              id="hdv01-search"
              type="search"
              value={vm.searchInput}
              onChange={(e) => vm.setSearchInput(e.target.value)}
              placeholder="Tìm mã đợt, mã tour hoặc tên tour..."
              className="w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          <div className="md:col-span-3">
            <select
              aria-label="Lọc theo trạng thái đợt khởi hành"
              value={vm.departureStatus}
              onChange={(e) => vm.changeDepartureStatus(e.target.value)}
              className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="">Tất cả trạng thái đợt</option>
              <option value="DANG_DI">Đang diễn ra</option>
              <option value="DA_KHOI_HANH">Đã khởi hành</option>
              <option value="MO_DANG_KY">Mở đăng ký</option>
              <option value="DA_DAY">Đã đầy chỗ</option>
              <option value="DONG_DANG_KY">Đóng đăng ký</option>
              <option value="DA_HOAN_THANH">Đã hoàn thành</option>
            </select>
          </div>

          <div className="md:col-span-2">
            <select
              aria-label="Lọc theo vai trò phân công"
              value={vm.guideRole}
              onChange={(e) => vm.changeGuideRole(e.target.value)}
              className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="">Mọi vai trò</option>
              <option value="HDV_CHINH">HDV Chính</option>
              <option value="HDV_PHU">HDV Phụ</option>
              <option value="HDV">HDV</option>
            </select>
          </div>

          <div className="md:col-span-2 flex gap-2">
            <button
              type="submit"
              className="dpv-btn flex-1 rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
            >
              Tìm kiếm
            </button>
            {hasActiveFilters ? (
              <button
                type="button"
                onClick={vm.resetFilters}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                Xóa
              </button>
            ) : null}
          </div>
        </form>
      </section>

      {/* Error State */}
      {vm.error ? (
        <section className="dpv-fade-up rounded-2xl border border-red-200 bg-red-50 p-6 text-center space-y-3">
          <p className="text-sm font-bold text-red-800">Không thể tải lịch phân công</p>
          <p className="text-sm text-red-700">{vm.error}</p>
          <button
            type="button"
            onClick={handleReload}
            className="dpv-btn rounded-xl bg-red-600 px-4 py-2 text-xs font-semibold text-white hover:bg-red-700 cursor-pointer"
          >
            Thử lại
          </button>
        </section>
      ) : null}

      {/* Loading State */}
      {vm.loading && !vm.data ? (
        <div className="dpv-fade-in grid grid-cols-1 md:grid-cols-2 gap-4" aria-busy="true">
          {[1, 2, 3, 4].map((item) => (
            <div key={item} className="dpv-skeleton h-56 rounded-2xl border border-slate-200" />
          ))}
        </div>
      ) : null}

      {/* Unlinked Staff Profile Friendly Empty State */}
      {!vm.loading && !vm.error && vm.data && !vm.data.hasStaffProfile ? (
        <section className="rounded-2xl border border-amber-200 bg-amber-50/70 p-8 text-center space-y-2.5">
          <p className="text-xs font-bold uppercase tracking-wider text-amber-800">
            Chưa liên kết hồ sơ nhân sự (HO_SO_NHAN_SU)
          </p>
          <h3 className="text-lg font-bold text-slate-900">
            Tài khoản HDV chưa có hồ sơ nhân sự
          </h3>
          <p className="text-sm text-slate-700 max-w-xl mx-auto leading-relaxed">
            Tài khoản <strong className="text-slate-900">{workspace.username}</strong> đã được xác thực vai trò{" "}
            <strong>HDV</strong>, nhưng chưa có bản ghi hồ sơ trong <code className="font-mono">HO_SO_NHAN_SU</code> để đối chiếu phân công đoàn. Vui lòng liên hệ Quản trị viên hoặc Quản lý tổng để hoàn tất hồ sơ nhân sự.
          </p>
        </section>
      ) : null}

      {/* Empty Assigned Departures State */}
      {!vm.loading && !vm.error && vm.data && vm.data.hasStaffProfile && vm.data.items.length === 0 ? (
        <section className="rounded-2xl border border-slate-200 bg-white p-10 text-center space-y-3">
          <h3 className="text-base font-bold text-slate-900">
            {hasActiveFilters
              ? "Không có đợt khởi hành khớp bộ lọc"
              : "Chưa có đợt khởi hành nào được phân công"}
          </h3>
          <p className="text-sm text-slate-600 max-w-lg mx-auto">
            {hasActiveFilters
              ? "Thử thay đổi từ khóa tìm kiếm, phạm vi thời gian hoặc xóa bộ lọc hiện tại."
              : "Khi Quản lý tổng phân công bạn dẫn đoàn trong phạm vi đang chọn, lịch khởi hành sẽ xuất hiện tại đây."}
          </p>
          {hasActiveFilters ? (
            <button
              type="button"
              onClick={vm.resetFilters}
              className="rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              Xóa bộ lọc
            </button>
          ) : null}
        </section>
      ) : null}

      {/* Assigned Departures List */}
      {!vm.error && vm.data && vm.data.hasStaffProfile && vm.data.items.length > 0 ? (
        <div className="space-y-4">
          <div className="flex items-center justify-between text-xs text-slate-600">
            <span>
              Hiển thị <strong>{vm.data.items.length}</strong> trên tổng{" "}
              <strong>{vm.data.totalCount}</strong> đợt được phân công
            </span>
            {vm.loading ? <span className="text-blue-600 font-medium">Đang cập nhật...</span> : null}
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {vm.data.items.map((dep) => {
              const depBadge = getDepartureStatusBadge(dep.departureStatus);
              const assignBadge = getAssignmentStatusBadge(dep.assignmentStatus);
              const roleBadge = getGuideRoleBadge(dep.guideRole);

              return (
                <article
                  key={dep.departureId}
                  className="dpv-card dpv-card-press dpv-fade-up rounded-2xl border border-slate-200 bg-white p-5 shadow-xs hover:border-blue-300 flex flex-col justify-between gap-4"
                >
                  <div className="space-y-3">
                    <div className="flex flex-wrap items-center gap-1.5">
                      <span className="rounded-md bg-slate-100 px-2 py-0.5 text-xs font-bold text-slate-800">
                        {dep.departureCode}
                      </span>
                      <span className={`rounded-full border px-2.5 py-0.5 text-[11px] font-semibold ${depBadge.className}`}>
                        {depBadge.label}
                      </span>
                      <span className={`rounded-full border px-2.5 py-0.5 text-[11px] font-semibold ${roleBadge.className}`}>
                        {roleBadge.label}
                      </span>
                      <span className={`rounded-full border px-2.5 py-0.5 text-[11px] font-semibold ${assignBadge.className}`}>
                        {assignBadge.label}
                      </span>
                    </div>

                    <div>
                      <p className="text-xs font-medium text-slate-500">
                        {dep.tourCode}
                        {dep.tourTypeName ? ` • ${dep.tourTypeName}` : ""}
                        {dep.departmentName ? ` • ${dep.departmentName}` : ""}
                      </p>
                      <h3 className="mt-1 text-base font-bold text-slate-900 leading-snug">
                        {dep.tourName}
                      </h3>
                    </div>

                    <dl className="grid grid-cols-2 gap-2.5 rounded-xl bg-slate-50 border border-slate-100 p-3 text-xs">
                      <div>
                        <dt className="text-[11px] text-slate-500 font-medium">Thời gian</dt>
                        <dd className="mt-0.5 font-semibold text-slate-800">
                          {formatUtcDate(dep.startDateUtc)} – {formatUtcDate(dep.endDateUtc)}
                        </dd>
                      </div>
                      <div>
                        <dt className="text-[11px] text-slate-500 font-medium">Thời lượng &amp; Số chỗ</dt>
                        <dd className="mt-0.5 font-semibold text-slate-800">
                          {dep.durationDays}N{dep.durationNights}Đ • {dep.bookedCount}/{dep.maxCapacity} chỗ
                        </dd>
                      </div>
                    </dl>

                    {dep.assignmentNote ? (
                      <p className="rounded-xl border border-amber-100 bg-amber-50/60 px-3 py-2 text-xs text-amber-900">
                        <span className="font-bold">Ghi chú phân công:</span> {dep.assignmentNote}
                      </p>
                    ) : null}
                  </div>

                  <div className="flex items-center justify-between pt-2 border-t border-slate-100">
                    <span className="text-[11px] text-slate-500">
                      Phân công ngày {formatUtcDate(dep.assignedAtUtc)}
                    </span>
                    <Link
                      href={`/role/hdv/departures/${dep.departureId}`}
                      className="dpv-btn rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700"
                    >
                      Chi tiết &amp; Hành khách →
                    </Link>
                  </div>
                </article>
              );
            })}
          </div>

          {vm.data.totalPages > 1 ? (
            <div className="flex items-center justify-between rounded-2xl border border-slate-200 bg-white px-4 py-3 text-xs">
              <span className="text-slate-600">
                Trang <strong>{vm.data.page}</strong> / <strong>{vm.data.totalPages}</strong>
              </span>
              <div className="flex gap-2">
                <button
                  type="button"
                  disabled={vm.page <= 1 || vm.loading}
                  onClick={() => vm.setPage((p) => Math.max(1, p - 1))}
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
                >
                  Trang trước
                </button>
                <button
                  type="button"
                  disabled={vm.page >= vm.data.totalPages || vm.loading}
                  onClick={() => vm.setPage((p) => p + 1)}
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
                >
                  Trang sau
                </button>
              </div>
            </div>
          ) : null}
        </div>
      ) : null}
    </div>
  );
}
