"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import { calculateDepartureProgress, useGuideWorkspace } from "../hooks/useGuideWorkspace";
import {
  ASSIGNMENT_STATUS_META,
  DEPARTURE_EXECUTION_META,
  GUIDE_ROLE_META,
} from "../services/guide.mock";
import type {
  AssignmentConfirmStatus,
  DepartureExecutionStatus,
  GuideAssignmentRole,
} from "../types/guide.types";
import {
  GuideEmptyState,
  GuideIcon,
  GuideProgressBar,
  GuideSectionHeader,
  GuideStatusBadge,
} from "./GuideUiPrimitives";

type ExecutionFilter = "ALL" | DepartureExecutionStatus;
type RoleFilter = "ALL" | GuideAssignmentRole;
type ConfirmFilter = "ALL" | AssignmentConfirmStatus;
type TimeFilter = "ALL" | "ACTIVE_UPCOMING" | "PAST";

const SOP_PREP_ITEMS = [
  {
    title: "Liên hệ tài xế & nhà xe trước 24 giờ",
    detail: "Xác nhận biển số xe, SĐT tài xế và điểm đón khách chính xác.",
  },
  {
    title: "Kiểm tra Thẻ HDV còn hiệu lực",
    detail: "Đảm bảo mang theo thẻ HDV Nội địa/Quốc tế suốt toàn tuyến.",
  },
  {
    title: "Đối soát danh sách bảo hiểm du khách",
    detail: "Kiểm tra số lượng khách và các lưu ý y tế/dị ứng đặc biệt.",
  },
  {
    title: "Nhận bộ y tế & vật dụng đoàn",
    detail: "Kiểm tra túi sơ cứu tiêu chuẩn và cờ/bảng đón đoàn DPV.",
  },
];

export function GuideAssignedToursScreen() {
  const { profile, departures, confirmAssignment, pushToast } = useGuideWorkspace();

  const [searchText, setSearchText] = useState("");
  const [executionFilter, setExecutionFilter] = useState<ExecutionFilter>("ALL");
  const [roleFilter, setRoleFilter] = useState<RoleFilter>("ALL");
  const [confirmFilter, setConfirmFilter] = useState<ConfirmFilter>("ALL");
  const [timeFilter, setTimeFilter] = useState<TimeFilter>("ALL");

  const counts = useMemo(
    () => ({
      all: departures.length,
      running: departures.filter((d) => d.executionStatus === "DANG_DI").length,
      upcoming: departures.filter((d) => d.executionStatus === "MO_DANG_KY").length,
      done: departures.filter((d) => d.executionStatus === "DA_HOAN_THANH").length,
    }),
    [departures]
  );

  const filteredDepartures = useMemo(() => {
    const term = searchText.trim().toLowerCase();
    return departures.filter((dep) => {
      if (executionFilter !== "ALL" && dep.executionStatus !== executionFilter) return false;
      if (roleFilter !== "ALL" && dep.guideRole !== roleFilter) return false;
      if (confirmFilter !== "ALL" && dep.assignmentStatus !== confirmFilter) return false;
      if (timeFilter === "ACTIVE_UPCOMING" && dep.executionStatus === "DA_HOAN_THANH") return false;
      if (timeFilter === "PAST" && dep.executionStatus !== "DA_HOAN_THANH") return false;
      if (term) {
        const hay = `${dep.tourName} ${dep.tourCode} ${dep.departureCode} ${dep.meetingPoint} ${dep.regionLabel}`.toLowerCase();
        if (!hay.includes(term)) return false;
      }
      return true;
    });
  }, [departures, executionFilter, roleFilter, confirmFilter, timeFilter, searchText]);

  const resetFilters = () => {
    setSearchText("");
    setExecutionFilter("ALL");
    setRoleFilter("ALL");
    setConfirmFilter("ALL");
    setTimeFilter("ALL");
  };

  return (
    <div className="space-y-5">
      <GuideSectionHeader
        eyebrow={`PHÂN CÔNG CỦA ${profile.code} • ${profile.fullName}`}
        title="Tour & Đợt Khởi Hành Được Phân Công"
        subtitle="Chỉ hiển thị các đợt khởi hành mà bạn được phân công làm HDV Chính hoặc HDV Phụ."
        actions={
          <Link
            href="/guide/progress"
            className="inline-flex items-center gap-1.5 rounded-xl bg-blue-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700 transition-colors"
          >
            <GuideIcon name="progress" className="h-4 w-4" />
            Vào cập nhật tiến độ
          </Link>
        }
      />

      {/* Status quick filter pills */}
      <div className="flex flex-wrap gap-2">
        {(
          [
            { key: "ALL", label: "Tất cả", count: counts.all },
            { key: "DANG_DI", label: "Đang chạy", count: counts.running },
            { key: "MO_DANG_KY", label: "Sắp khởi hành", count: counts.upcoming },
            { key: "DA_HOAN_THANH", label: "Đã hoàn thành", count: counts.done },
          ] as const
        ).map((tab) => {
          const active = executionFilter === tab.key;
          return (
            <button
              key={tab.key}
              type="button"
              onClick={() => setExecutionFilter(tab.key)}
              className={`inline-flex items-center gap-2 rounded-full border px-3.5 py-1.5 text-xs sm:text-sm font-semibold transition-colors ${
                active
                  ? "border-blue-600 bg-blue-600 text-white shadow-xs"
                  : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
              }`}
            >
              <span>{tab.label}</span>
              <span
                className={`rounded-full px-2 py-0.5 text-[11px] font-bold ${
                  active ? "bg-white/20 text-white" : "bg-slate-100 text-slate-700"
                }`}
              >
                {tab.count}
              </span>
            </button>
          );
        })}
      </div>

      {/* Filter Bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-3.5 sm:p-4 shadow-xs">
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-12 gap-2.5">
          <div className="sm:col-span-2 lg:col-span-4">
            <label htmlFor="guide-tour-search" className="sr-only">
              Tìm kiếm tour được phân công
            </label>
            <input
              id="guide-tour-search"
              type="search"
              value={searchText}
              onChange={(e) => setSearchText(e.target.value)}
              placeholder="Tìm tên tour, mã tour, mã đợt, điểm tập trung..."
              className="w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          <div className="lg:col-span-2">
            <select
              aria-label="Lọc theo vai trò HDV"
              value={roleFilter}
              onChange={(e) => setRoleFilter(e.target.value as RoleFilter)}
              className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="ALL">Tất cả vai trò</option>
              <option value="HDV_CHINH">HDV Chính</option>
              <option value="HDV_PHU">HDV Phụ</option>
            </select>
          </div>

          <div className="lg:col-span-3">
            <select
              aria-label="Lọc theo trạng thái phân công"
              value={confirmFilter}
              onChange={(e) => setConfirmFilter(e.target.value as ConfirmFilter)}
              className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="ALL">Mọi trạng thái phân công</option>
              <option value="DA_XAC_NHAN">Đã xác nhận phân công</option>
              <option value="CHO_XAC_NHAN">Chờ HDV xác nhận</option>
            </select>
          </div>

          <div className="lg:col-span-2">
            <select
              aria-label="Lọc theo mốc thời gian"
              value={timeFilter}
              onChange={(e) => setTimeFilter(e.target.value as TimeFilter)}
              className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
            >
              <option value="ALL">Mọi thời gian</option>
              <option value="ACTIVE_UPCOMING">Đang &amp; sắp khởi hành</option>
              <option value="PAST">Các đoàn đã xong</option>
            </select>
          </div>

          <div className="lg:col-span-1 flex justify-end">
            <button
              type="button"
              onClick={resetFilters}
              className="w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-100 transition-colors"
            >
              Đặt lại
            </button>
          </div>
        </div>
      </section>

      {/* Main content + Right SOP column */}
      <div className="grid grid-cols-1 xl:grid-cols-3 gap-5">
        {/* Left 2 cols: Responsive Departure Cards */}
        <div className="xl:col-span-2 space-y-4">
          {filteredDepartures.length === 0 ? (
            <GuideEmptyState
              title="Không tìm thấy đợt khởi hành phù hợp"
              description="Thử xóa từ khóa hoặc đặt lại bộ lọc để xem toàn bộ các đợt khởi hành đã được phân công cho bạn."
              action={
                <button
                  type="button"
                  onClick={resetFilters}
                  className="rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
                >
                  Đặt lại bộ lọc
                </button>
              }
            />
          ) : (
            filteredDepartures.map((dep) => {
              const execMeta = DEPARTURE_EXECUTION_META[dep.executionStatus];
              const roleMeta = GUIDE_ROLE_META[dep.guideRole];
              const assignMeta = ASSIGNMENT_STATUS_META[dep.assignmentStatus];
              const progress = calculateDepartureProgress(dep);

              return (
                <article
                  key={dep.id}
                  className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs hover:border-blue-200 transition-colors"
                >
                  {/* Top Badges Row */}
                  <div className="flex flex-wrap items-center justify-between gap-2 pb-3 border-b border-slate-100">
                    <div className="flex flex-wrap items-center gap-1.5">
                      <GuideStatusBadge label={execMeta.label} tone={execMeta.tone} />
                      <GuideStatusBadge label={roleMeta.label} tone={roleMeta.tone} showDot={false} />
                      <GuideStatusBadge label={assignMeta.label} tone={assignMeta.tone} />
                    </div>
                    <span className="text-xs font-bold text-blue-700">{dep.departureCode}</span>
                  </div>

                  {/* Tour Title & Meta */}
                  <div className="mt-3">
                    <h3 className="text-base sm:text-lg font-bold text-slate-900 leading-snug">
                      {dep.tourName}
                    </h3>
                    <p className="mt-1 text-xs text-slate-500">
                      Mã Tour: <span className="font-semibold text-slate-700">{dep.tourCode}</span> •{" "}
                      {dep.regionLabel} • {dep.durationLabel}
                    </p>
                  </div>

                  {/* Key Operational Grid */}
                  <div className="mt-3.5 grid grid-cols-1 sm:grid-cols-3 gap-2.5 text-xs">
                    <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                      <p className="text-[11px] font-bold text-slate-500 uppercase">Thời gian chạy</p>
                      <p className="mt-1 font-bold text-slate-900">
                        {dep.startDate} – {dep.endDate}
                      </p>
                      <p className="text-slate-500 mt-0.5">Đón lúc {dep.meetingTime}</p>
                    </div>
                    <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                      <p className="text-[11px] font-bold text-slate-500 uppercase">Điểm tập trung</p>
                      <p className="mt-1 font-semibold text-slate-900 line-clamp-2">{dep.meetingPoint}</p>
                    </div>
                    <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                      <p className="text-[11px] font-bold text-slate-500 uppercase">Số lượng khách</p>
                      <p className="mt-1 font-bold text-slate-900">{dep.guestCount} hành khách</p>
                      <p className="text-slate-500 mt-0.5">
                        {dep.adultCount} người lớn • {dep.childCount} trẻ em
                      </p>
                    </div>
                  </div>

                  {/* Progress summary */}
                  <div className="mt-3.5">
                    <div className="flex items-center justify-between text-xs mb-1.5">
                      <span className="font-medium text-slate-600">
                        Tiến độ mốc thực hiện: {progress.completed}/{progress.total} mốc
                      </span>
                      <span className="font-bold text-blue-700">{progress.percent}%</span>
                    </div>
                    <GuideProgressBar percent={progress.percent} />
                  </div>

                  {/* Special operational note if pending or running */}
                  {dep.specialNotes[0] ? (
                    <div className="mt-3 rounded-xl bg-amber-50/70 border border-amber-200/80 px-3 py-2 text-xs text-amber-900">
                      <span className="font-bold">Lưu ý điều phối:</span> {dep.specialNotes[0]}
                    </div>
                  ) : null}

                  {dep.ratingSummary ? (
                    <p className="mt-3 text-xs font-semibold text-emerald-700">
                      Đánh giá sau chuyến đi: ★ {dep.ratingSummary}
                    </p>
                  ) : null}

                  {/* Action Buttons */}
                  <div className="mt-4 pt-3 border-t border-slate-100 flex flex-wrap items-center gap-2">
                    <Link
                      href={`/guide/assigned-tours/${dep.id}`}
                      className="inline-flex flex-1 sm:flex-none items-center justify-center gap-1.5 rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700 transition-colors"
                    >
                      Xem chi tiết đoàn →
                    </Link>

                    {dep.executionStatus !== "DA_HOAN_THANH" ? (
                      <Link
                        href={`/guide/progress?departure=${dep.id}`}
                        className="inline-flex flex-1 sm:flex-none items-center justify-center gap-1.5 rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-xs sm:text-sm font-semibold text-slate-800 hover:bg-slate-50 transition-colors"
                      >
                        Cập nhật tiến độ
                      </Link>
                    ) : null}

                    {dep.assignmentStatus === "CHO_XAC_NHAN" ? (
                      <button
                        type="button"
                        onClick={() => confirmAssignment(dep.id)}
                        className="inline-flex flex-1 sm:flex-none items-center justify-center gap-1.5 rounded-xl bg-emerald-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-emerald-700 transition-colors"
                      >
                        <GuideIcon name="check" className="h-4 w-4" />
                        Xác nhận nhận tour
                      </button>
                    ) : null}

                    <Link
                      href={`/guide/incidents?departure=${dep.id}`}
                      className="inline-flex items-center justify-center gap-1 rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-xs font-semibold text-red-700 hover:bg-red-100 transition-colors"
                    >
                      Báo sự cố
                    </Link>
                  </div>
                </article>
              );
            })
          )}
        </div>

        {/* Right column: Field SOP & 24/7 Support */}
        <aside className="space-y-4">
          <div className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <h3 className="text-sm font-bold text-slate-900">Quy chuẩn chuẩn bị trước giờ G</h3>
            <p className="mt-0.5 text-xs text-slate-500">Danh mục bắt buộc cho HDV trước khi đón đoàn</p>
            <ul className="mt-3.5 space-y-3">
              {SOP_PREP_ITEMS.map((item) => (
                <li key={item.title} className="flex items-start gap-2.5">
                  <span className="mt-0.5 flex h-5 w-5 shrink-0 items-center justify-center rounded-full bg-cyan-50 text-cyan-700 border border-cyan-200">
                    <GuideIcon name="check" className="h-3 w-3" />
                  </span>
                  <div>
                    <p className="text-xs font-bold text-slate-900">{item.title}</p>
                    <p className="text-xs text-slate-500 mt-0.5 leading-relaxed">{item.detail}</p>
                  </div>
                </li>
              ))}
            </ul>
          </div>

          <div className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <h3 className="text-sm font-bold text-slate-900">Hỗ trợ hiện trường 24/7</h3>
            <div className="mt-3 space-y-2.5">
              {[
                { label: "Trực ban Điều hành hiện trường", phone: "1900 6868 (Ext 3)", tone: "bg-blue-600" },
                { label: "Bộ phận Quản lý đội xe", phone: "0904.551.882", tone: "bg-slate-800" },
                { label: "Bác sĩ tư vấn y tế đoàn", phone: "1900 6868 (Ext 9)", tone: "bg-red-600" },
              ].map((contact) => (
                <div
                  key={contact.label}
                  className="flex items-center justify-between gap-2 rounded-xl border border-slate-100 bg-slate-50 p-3"
                >
                  <div className="min-w-0">
                    <p className="text-xs font-bold text-slate-900">{contact.label}</p>
                    <p className="text-xs text-slate-500">{contact.phone}</p>
                  </div>
                  <button
                    type="button"
                    onClick={() =>
                      pushToast("Gọi hỗ trợ (Demo)", `Đang kết nối ${contact.label}: ${contact.phone}.`, "INFO")
                    }
                    className={`shrink-0 rounded-lg px-2.5 py-1.5 text-xs font-semibold text-white ${contact.tone} hover:opacity-90`}
                  >
                    Gọi
                  </button>
                </div>
              ))}
            </div>
          </div>
        </aside>
      </div>
    </div>
  );
}
