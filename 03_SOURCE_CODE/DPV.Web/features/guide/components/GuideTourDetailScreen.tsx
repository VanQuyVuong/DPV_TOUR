"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import { calculateDepartureProgress, useGuideWorkspace } from "../hooks/useGuideWorkspace";
import {
  ASSIGNMENT_STATUS_META,
  DEPARTURE_EXECUTION_META,
  GUIDE_ROLE_META,
  INCIDENT_CATEGORY_META,
  INCIDENT_SEVERITY_META,
  INCIDENT_STATUS_META,
  MILESTONE_STATUS_META,
} from "../services/guide.mock";
import {
  GuideEmptyState,
  GuideIcon,
  GuideProgressBar,
  GuideStatusBadge,
} from "./GuideUiPrimitives";

type DetailTabKey = "info" | "itinerary" | "passengers" | "progress" | "incidents";

export function GuideTourDetailScreen({ departureId: rawDepartureId }: { departureId: string }) {
  const departureId = rawDepartureId ? decodeURIComponent(rawDepartureId) : "";

  const {
    profile,
    departures,
    incidents,
    confirmAssignment,
    togglePassengerCheckIn,
    checkInAllPassengers,
    pushToast,
  } = useGuideWorkspace();

  const [activeTab, setActiveTab] = useState<DetailTabKey>("info");
  const [passengerQuery, setPassengerQuery] = useState("");
  const [openDayNumbers, setOpenDayNumbers] = useState<number[]>([1, 2]);

  const departure = useMemo(
    () => departures.find((d) => d.id.toLowerCase() === departureId.toLowerCase()),
    [departures, departureId]
  );

  const relatedIncidents = useMemo(
    () =>
      departure
        ? incidents.filter((i) => i.departureId === departure.id)
        : [],
    [incidents, departure]
  );

  const filteredPassengers = useMemo(() => {
    if (!departure) return [];
    const term = passengerQuery.trim().toLowerCase();
    if (!term) return departure.passengers;
    return departure.passengers.filter((p) =>
      `${p.fullName} ${p.cabinOrSeat} ${p.specialNote} ${p.roleLabel}`.toLowerCase().includes(term)
    );
  }, [departure, passengerQuery]);

  if (!departure) {
    return (
      <div className="space-y-4">
        <Link
          href="/guide/assigned-tours"
          className="inline-flex items-center gap-1.5 text-xs sm:text-sm font-semibold text-blue-700 hover:underline"
        >
          ← Quay lại Tour được phân công
        </Link>
        <GuideEmptyState
          title="Không có quyền xem hoặc không tìm thấy đợt khởi hành"
          description={`Đợt khởi hành "${departureId || "không xác định"}" không nằm trong danh sách phân công của ${profile.fullName} (${profile.code}). HDV chỉ được xem các đoàn được phân công cho chính mình.`}
          action={
            <Link
              href="/guide/assigned-tours"
              className="rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
            >
              Về danh sách Tour của tôi
            </Link>
          }
        />
      </div>
    );
  }

  const execMeta = DEPARTURE_EXECUTION_META[departure.executionStatus];
  const roleMeta = GUIDE_ROLE_META[departure.guideRole];
  const assignMeta = ASSIGNMENT_STATUS_META[departure.assignmentStatus];
  const progress = calculateDepartureProgress(departure);
  const checkedInCount = departure.passengers.filter((p) => p.isCheckedIn).length;

  const toggleDay = (dayNumber: number) => {
    setOpenDayNumbers((prev) =>
      prev.includes(dayNumber) ? prev.filter((n) => n !== dayNumber) : [...prev, dayNumber]
    );
  };

  const tabs: { key: DetailTabKey; label: string; count?: number }[] = [
    { key: "info", label: "Thông tin & Điều phối" },
    { key: "itinerary", label: "Lịch trình", count: departure.itinerary.length },
    { key: "passengers", label: "Hành khách", count: departure.passengers.length },
    { key: "progress", label: "Tiến độ", count: departure.milestones.length },
    { key: "incidents", label: "Sự cố", count: relatedIncidents.length },
  ];

  return (
    <div className="space-y-5">
      {/* Breadcrumb & Back */}
      <div className="flex flex-wrap items-center justify-between gap-2">
        <Link
          href="/guide/assigned-tours"
          className="inline-flex items-center gap-1.5 text-xs sm:text-sm font-semibold text-blue-700 hover:underline"
        >
          ← Tour được phân công
        </Link>
        <span className="text-xs text-slate-500">
          Mã Tour gốc: <span className="font-semibold text-slate-700">{departure.tourCode}</span>
        </span>
      </div>

      {/* Tour Header Summary Card */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
          <div className="min-w-0">
            <div className="flex flex-wrap items-center gap-1.5">
              <span className="text-xs font-bold text-blue-700">{departure.departureCode}</span>
              <GuideStatusBadge label={execMeta.label} tone={execMeta.tone} />
              <GuideStatusBadge label={roleMeta.label} tone={roleMeta.tone} showDot={false} />
              <GuideStatusBadge label={assignMeta.label} tone={assignMeta.tone} />
            </div>
            <h2 className="mt-2 text-lg sm:text-xl font-bold text-slate-900 leading-snug">
              {departure.tourName}
            </h2>
            <p className="mt-1 text-xs sm:text-sm text-slate-600">
              {departure.startDate} – {departure.endDate} ({departure.durationLabel}) • {departure.regionLabel} •{" "}
              <span className="font-semibold text-slate-800">{departure.guestCount} khách</span>
            </p>
            <p className="mt-1 text-xs text-slate-500">
              Tập trung lúc <span className="font-semibold text-slate-700">{departure.meetingTime}</span> tại{" "}
              {departure.meetingPoint}
            </p>
          </div>

          <div className="flex flex-wrap gap-2 shrink-0">
            {departure.assignmentStatus === "CHO_XAC_NHAN" ? (
              <button
                type="button"
                onClick={() => confirmAssignment(departure.id)}
                className="inline-flex items-center gap-1.5 rounded-xl bg-emerald-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-emerald-700"
              >
                <GuideIcon name="check" className="h-4 w-4" />
                Xác nhận nhận đoàn
              </button>
            ) : null}
            <Link
              href={`/guide/progress?departure=${departure.id}`}
              className="inline-flex items-center gap-1.5 rounded-xl bg-blue-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-blue-700"
            >
              <GuideIcon name="progress" className="h-4 w-4" />
              Cập nhật tiến độ
            </Link>
            <Link
              href={`/guide/incidents?departure=${departure.id}`}
              className="inline-flex items-center gap-1.5 rounded-xl bg-red-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-red-700"
            >
              <GuideIcon name="incident" className="h-4 w-4" />
              Báo cáo sự cố
            </Link>
          </div>
        </div>

        <div className="mt-4 pt-3.5 border-t border-slate-100">
          <div className="flex items-center justify-between text-xs mb-1.5">
            <span className="font-semibold text-slate-700">
              Tiến độ hành trình: {progress.completed}/{progress.total} mốc hoàn thành
            </span>
            <span className="font-bold text-blue-700">{progress.percent}%</span>
          </div>
          <GuideProgressBar percent={progress.percent} />
        </div>
      </section>

      {/* Responsive Tab Switcher */}
      <div className="flex gap-1.5 overflow-x-auto pb-1" role="tablist" aria-label="Chi tiết tour được phân công">
        {tabs.map((tab) => {
          const active = activeTab === tab.key;
          return (
            <button
              key={tab.key}
              type="button"
              role="tab"
              aria-selected={active}
              onClick={() => setActiveTab(tab.key)}
              className={`inline-flex shrink-0 items-center gap-1.5 rounded-xl border px-3.5 py-2 text-xs sm:text-sm font-semibold transition-colors ${
                active
                  ? "border-blue-600 bg-blue-600 text-white shadow-xs"
                  : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
              }`}
            >
              <span>{tab.label}</span>
              {typeof tab.count === "number" ? (
                <span
                  className={`rounded-full px-1.5 py-0.5 text-[11px] font-bold ${
                    active ? "bg-white/20 text-white" : "bg-slate-100 text-slate-700"
                  }`}
                >
                  {tab.count}
                </span>
              ) : null}
            </button>
          );
        })}
      </div>

      {/* Tab 1: Overview & Coordination */}
      {activeTab === "info" ? (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
          <div className="lg:col-span-2 space-y-4">
            <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
              <h3 className="text-sm font-bold text-slate-900 uppercase tracking-wide">
                Thông tin hậu cần &amp; đón đoàn
              </h3>
              <dl className="mt-3.5 grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs sm:text-sm">
                <div className="rounded-xl bg-slate-50 p-3 border border-slate-100">
                  <dt className="text-[11px] font-bold text-slate-500 uppercase">Thời gian &amp; Điểm tập trung</dt>
                  <dd className="mt-1 font-semibold text-slate-900">{departure.meetingTime} — {departure.meetingPoint}</dd>
                </div>
                <div className="rounded-xl bg-slate-50 p-3 border border-slate-100">
                  <dt className="text-[11px] font-bold text-slate-500 uppercase">Quy mô hành khách</dt>
                  <dd className="mt-1 font-semibold text-slate-900">
                    {departure.guestCount} khách ({departure.adultCount} người lớn, {departure.childCount} trẻ em)
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 p-3 border border-slate-100">
                  <dt className="text-[11px] font-bold text-slate-500 uppercase">Phương tiện vận chuyển</dt>
                  <dd className="mt-1 font-medium text-slate-800">{departure.transportSummary}</dd>
                </div>
                <div className="rounded-xl bg-slate-50 p-3 border border-slate-100">
                  <dt className="text-[11px] font-bold text-slate-500 uppercase">Lưu trú / Du thuyền</dt>
                  <dd className="mt-1 font-medium text-slate-800">{departure.accommodationSummary}</dd>
                </div>
                <div className="sm:col-span-2 rounded-xl bg-slate-50 p-3 border border-slate-100">
                  <dt className="text-[11px] font-bold text-slate-500 uppercase">Đội ngũ HDV phối hợp</dt>
                  <dd className="mt-1 font-medium text-slate-800">
                    Vai trò của bạn: <span className="font-bold text-blue-700">{roleMeta.label}</span> • {departure.coGuideSummary}
                  </dd>
                </div>
              </dl>
            </section>

            {/* Special Notes */}
            <section className="rounded-2xl border border-amber-200 bg-amber-50/60 p-4 sm:p-5">
              <h3 className="text-sm font-bold text-amber-900 uppercase tracking-wide">
                Lưu ý đặc biệt của đoàn
              </h3>
              <ul className="mt-3 space-y-2 text-xs sm:text-sm text-amber-950">
                {departure.specialNotes.map((note) => (
                  <li key={note} className="flex items-start gap-2">
                    <span className="mt-1.5 h-1.5 w-1.5 shrink-0 rounded-full bg-amber-600" aria-hidden="true" />
                    <span className="leading-relaxed">{note}</span>
                  </li>
                ))}
              </ul>
            </section>
          </div>

          {/* Coordination Contacts */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs h-fit">
            <h3 className="text-sm font-bold text-slate-900 uppercase tracking-wide">
              Đầu mối liên hệ điều phối
            </h3>
            <p className="mt-1 text-xs text-slate-500">
              Liên hệ nhanh khi cần hỗ trợ dịch vụ hoặc phát sinh trên tuyến
            </p>
            <div className="mt-3.5 space-y-2.5">
              {departure.coordinators.map((c) => (
                <div
                  key={`${c.roleLabel}-${c.phone}`}
                  className="rounded-xl border border-slate-100 bg-slate-50 p-3 flex items-start justify-between gap-2.5"
                >
                  <div className="min-w-0">
                    <p className="text-[11px] font-bold text-blue-700 uppercase">{c.roleLabel}</p>
                    <p className="text-sm font-bold text-slate-900 mt-0.5">{c.name}</p>
                    <p className="text-xs font-semibold text-slate-700">{c.phone}</p>
                    <p className="text-[11px] text-slate-500 mt-0.5">{c.note}</p>
                  </div>
                  <button
                    type="button"
                    onClick={() => pushToast("Liên hệ điều phối (Demo)", `Đang gọi ${c.name} (${c.phone}).`, "INFO")}
                    className="shrink-0 inline-flex items-center gap-1 rounded-lg bg-white border border-slate-200 px-2.5 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-50"
                  >
                    <GuideIcon name="phone" className="h-3.5 w-3.5" />
                    Gọi
                  </button>
                </div>
              ))}
            </div>
          </section>
        </div>
      ) : null}

      {/* Tab 2: Itinerary & Attractions Accordion */}
      {activeTab === "itinerary" ? (
        <section className="space-y-3">
          {departure.itinerary.map((day) => {
            const isOpen = openDayNumbers.includes(day.dayNumber);
            return (
              <div key={day.dayNumber} className="rounded-2xl border border-slate-200 bg-white overflow-hidden shadow-xs">
                <button
                  type="button"
                  onClick={() => toggleDay(day.dayNumber)}
                  aria-expanded={isOpen}
                  className="w-full flex items-center justify-between gap-3 px-4 sm:px-5 py-3.5 text-left hover:bg-slate-50 transition-colors"
                >
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="rounded-lg bg-blue-600 px-2 py-0.5 text-xs font-bold text-white">
                        Ngày {day.dayNumber}
                      </span>
                      <span className="text-xs font-semibold text-slate-500">{day.dateLabel}</span>
                    </div>
                    <p className="mt-1 text-sm sm:text-base font-bold text-slate-900">{day.title}</p>
                  </div>
                  <span className="text-xs font-bold text-slate-500 shrink-0">{isOpen ? "Thu gọn ▲" : "Mở rộng ▼"}</span>
                </button>

                {isOpen ? (
                  <div className="px-4 sm:px-5 pb-4 pt-1 border-t border-slate-100 space-y-3">
                    <div className="flex flex-wrap items-center gap-1.5 pt-2">
                      <span className="text-[11px] font-bold text-slate-500 uppercase mr-1">Điểm tham quan:</span>
                      {day.attractions.map((place) => (
                        <span
                          key={place}
                          className="rounded-full bg-cyan-50 border border-cyan-200 px-2.5 py-0.5 text-xs font-semibold text-cyan-800"
                        >
                          {place}
                        </span>
                      ))}
                    </div>

                    <ol className="space-y-2.5 border-l-2 border-blue-100 pl-4 ml-1">
                      {day.activities.map((act) => (
                        <li key={`${act.time}-${act.title}`} className="relative">
                          <span
                            className="absolute -left-[21px] top-1.5 h-2.5 w-2.5 rounded-full bg-blue-600 ring-4 ring-white"
                            aria-hidden="true"
                          />
                          <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                            <div className="flex flex-wrap items-center gap-2">
                              <span className="text-xs font-bold text-blue-700">{act.time}</span>
                              <span className="text-xs sm:text-sm font-bold text-slate-900">{act.title}</span>
                            </div>
                            <p className="mt-0.5 text-xs text-slate-500">Địa điểm: {act.location}</p>
                            {act.note ? (
                              <p className="mt-1 text-xs text-amber-800 bg-amber-50 rounded-lg px-2.5 py-1.5 border border-amber-100">
                                {act.note}
                              </p>
                            ) : null}
                          </div>
                        </li>
                      ))}
                    </ol>
                  </div>
                ) : null}
              </div>
            );
          })}
        </section>
      ) : null}

      {/* Tab 3: Passenger Manifest (Scoped for Guide privacy) */}
      {activeTab === "passengers" ? (
        <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-4">
          <div className="rounded-xl bg-blue-50/70 border border-blue-100 px-3.5 py-2.5 text-xs text-blue-900 flex items-start gap-2">
            <GuideIcon name="shield" className="h-4 w-4 shrink-0 mt-0.5 text-blue-700" />
            <p>
              <strong>Phạm vi dữ liệu hành khách theo quyền HDV:</strong> Chỉ hiển thị thông tin phục vụ điểm danh &amp;
              chăm sóc đoàn (số CCCD/Hộ chiếu được che một phần, không hiển thị giá bán hay thông tin thanh toán).
            </p>
          </div>

          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2.5">
            <input
              type="search"
              value={passengerQuery}
              onChange={(e) => setPassengerQuery(e.target.value)}
              placeholder="Tìm tên khách, cabin/ghế, lưu ý ăn chay/dị ứng..."
              className="w-full sm:max-w-sm rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
            />
            <div className="flex items-center justify-between sm:justify-end gap-2">
              <GuideStatusBadge
                label={`Đã điểm danh ${checkedInCount}/${departure.passengers.length} mẫu`}
                tone={checkedInCount === departure.passengers.length ? "SUCCESS" : "WARNING"}
              />
              <button
                type="button"
                onClick={() => checkInAllPassengers(departure.id)}
                className="rounded-xl bg-blue-600 px-3 py-2 text-xs font-semibold text-white hover:bg-blue-700"
              >
                Điểm danh tất cả
              </button>
            </div>
          </div>

          {filteredPassengers.length === 0 ? (
            <GuideEmptyState
              title="Không có hành khách khớp từ khóa"
              description="Thử tìm theo tên khác hoặc xóa từ khóa tìm kiếm."
            />
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
              {filteredPassengers.map((p) => (
                <div
                  key={p.id}
                  className={`rounded-xl border p-3.5 transition-colors ${
                    p.isCheckedIn ? "border-emerald-200 bg-emerald-50/30" : "border-slate-200 bg-white"
                  }`}
                >
                  <div className="flex items-start justify-between gap-2">
                    <label className="flex items-start gap-2.5 cursor-pointer min-w-0">
                      <input
                        type="checkbox"
                        checked={p.isCheckedIn}
                        onChange={() => togglePassengerCheckIn(departure.id, p.id)}
                        className="mt-1 h-4 w-4 rounded border-slate-300 text-emerald-600"
                      />
                      <div className="min-w-0">
                        <div className="flex flex-wrap items-center gap-1.5">
                          <span className="text-sm font-bold text-slate-900">
                            {p.index}. {p.fullName}
                          </span>
                          <GuideStatusBadge
                            label={p.roleLabel}
                            tone={p.roleLabel.includes("Trưởng đoàn") ? "INFO" : "NEUTRAL"}
                            showDot={false}
                          />
                        </div>
                        <p className="mt-1 text-xs text-slate-600">
                          {p.cabinOrSeat} • {p.ageGroup} • Định danh: {p.maskedIdNumber}
                        </p>
                        {p.contactPhone ? (
                          <p className="mt-0.5 text-xs font-semibold text-blue-700">SĐT liên hệ: {p.contactPhone}</p>
                        ) : null}
                        <p className="mt-1.5 text-xs text-slate-700 bg-white/90 rounded-lg border border-slate-100 px-2.5 py-1.5">
                          Lưu ý: {p.specialNote}
                        </p>
                      </div>
                    </label>
                    <GuideStatusBadge
                      label={p.isCheckedIn ? "Có mặt" : "Chưa check-in"}
                      tone={p.isCheckedIn ? "SUCCESS" : "WARNING"}
                      showDot={false}
                    />
                  </div>
                </div>
              ))}
            </div>
          )}
        </section>
      ) : null}

      {/* Tab 4: Progress Stages */}
      {activeTab === "progress" ? (
        <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-4">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <div>
              <h3 className="text-sm font-bold text-slate-900 uppercase">Trạng thái thực hiện từng giai đoạn</h3>
              <p className="text-xs text-slate-500 mt-0.5">
                Cập nhật tiến độ chỉ ghi nhận mốc hiện trường, không làm thay đổi trạng thái đơn đặt (Booking).
              </p>
            </div>
            <Link
              href={`/guide/progress?departure=${departure.id}`}
              className="rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700"
            >
              Mở trang Cập nhật tiến độ →
            </Link>
          </div>

          <ol className="space-y-3">
            {departure.milestones.map((m) => {
              const meta = MILESTONE_STATUS_META[m.status];
              return (
                <li
                  key={m.id}
                  className={`rounded-xl border p-3.5 ${
                    m.status === "DANG_THUC_HIEN"
                      ? "border-cyan-300 bg-cyan-50/40"
                      : "border-slate-200 bg-slate-50/50"
                  }`}
                >
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <span className="text-xs font-bold text-blue-700">
                      Mốc {m.order} • {m.dayLabel} ({m.scheduledTime})
                    </span>
                    <GuideStatusBadge label={meta.label} tone={meta.tone} />
                  </div>
                  <p className="mt-1 text-sm font-bold text-slate-900">{m.title}</p>
                  <p className="text-xs text-slate-500 mt-0.5">Vị trí: {m.location}</p>
                  {m.guideNote ? (
                    <p className="mt-2 text-xs text-slate-700 bg-white rounded-lg border border-slate-100 p-2.5">
                      {m.guideNote}
                    </p>
                  ) : null}
                  {m.photos.length > 0 ? (
                    <p className="mt-1.5 text-[11px] font-semibold text-cyan-800">
                      Đã đính kèm {m.photos.length} ảnh minh họa hiện trường
                    </p>
                  ) : null}
                </li>
              );
            })}
          </ol>
        </section>
      ) : null}

      {/* Tab 5: Related Incidents */}
      {activeTab === "incidents" ? (
        <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-4">
          <div className="flex flex-wrap items-center justify-between gap-2">
            <div>
              <h3 className="text-sm font-bold text-slate-900 uppercase">Sự cố đã báo cáo trên đợt này</h3>
              <p className="text-xs text-slate-500 mt-0.5">
                Theo dõi phản hồi từ Quản lý tổng cho các báo cáo bạn đã gửi
              </p>
            </div>
            <Link
              href={`/guide/incidents?departure=${departure.id}`}
              className="rounded-xl bg-red-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-red-700"
            >
              + Tạo báo cáo sự cố mới
            </Link>
          </div>

          {relatedIncidents.length === 0 ? (
            <GuideEmptyState
              title="Chưa có sự cố nào trên đợt khởi hành này"
              description="Nếu có phát sinh về thời tiết, sức khỏe khách hoặc phương tiện, bấm tạo báo cáo để thông báo ngay cho Điều hành."
            />
          ) : (
            <div className="space-y-3">
              {relatedIncidents.map((inc) => {
                const catMeta = INCIDENT_CATEGORY_META[inc.category];
                const sevMeta = INCIDENT_SEVERITY_META[inc.severity];
                const statusMeta = INCIDENT_STATUS_META[inc.status];
                return (
                  <div key={inc.id} className="rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <span className="text-xs font-bold text-red-700">#{inc.code} • {catMeta.label}</span>
                      <div className="flex flex-wrap gap-1.5">
                        <GuideStatusBadge label={sevMeta.shortLabel} tone={sevMeta.tone} showDot={false} />
                        <GuideStatusBadge label={statusMeta.label} tone={statusMeta.tone} />
                      </div>
                    </div>
                    <p className="mt-1.5 text-xs text-slate-500">
                      Thời điểm: {inc.occurredAt} • Vị trí: {inc.location}
                    </p>
                    <p className="mt-2 text-xs sm:text-sm text-slate-800 leading-relaxed">{inc.description}</p>
                    {inc.managerFeedback ? (
                      <div className="mt-2.5 rounded-lg bg-blue-50 border border-blue-100 p-2.5 text-xs text-blue-950">
                        <span className="font-bold text-blue-800">Phản hồi Điều hành:</span> {inc.managerFeedback}
                      </div>
                    ) : null}
                  </div>
                );
              })}
            </div>
          )}
        </section>
      ) : null}
    </div>
  );
}
