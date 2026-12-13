"use client";

import Link from "next/link";
import { calculateDepartureProgress, useGuideWorkspace } from "../hooks/useGuideWorkspace";
import {
  ASSIGNMENT_STATUS_META,
  DEPARTURE_EXECUTION_META,
  GUIDE_ROLE_META,
  INCIDENT_SEVERITY_META,
  INCIDENT_STATUS_META,
  MILESTONE_STATUS_META,
} from "../services/guide.mock";
import {
  GuideEmptyState,
  GuideIcon,
  GuideKpiCard,
  GuideProgressBar,
  GuideStatusBadge,
} from "./GuideUiPrimitives";

export function GuideDashboardScreen() {
  const {
    profile,
    activeDeparture,
    upcomingDepartures,
    tasks,
    pendingTasks,
    openIncidents,
    notifications,
    toggleTaskDone,
    confirmAssignment,
    markAllNotificationsRead,
    markNotificationRead,
  } = useGuideWorkspace();

  const activeProgress = calculateDepartureProgress(activeDeparture);
  const currentMilestone =
    activeDeparture.milestones.find((m) => m.status === "DANG_THUC_HIEN") ??
    activeDeparture.milestones[0];
  const completedTasksCount = tasks.length - pendingTasks.length;

  return (
    <div className="space-y-5">
      {/* Greeting & Field Quick Actions */}
      <section className="rounded-2xl border border-blue-100 bg-gradient-to-br from-white via-blue-50/40 to-cyan-50/50 p-4 sm:p-5 shadow-xs">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div className="flex items-start gap-3.5 min-w-0">
            <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-2xl bg-cyan-700 text-base font-bold text-white shadow-xs">
              {profile.initials}
            </div>
            <div className="min-w-0">
              <div className="flex flex-wrap items-center gap-2">
                <h2 className="text-lg sm:text-xl font-bold text-slate-900">
                  Chào Hướng dẫn viên {profile.fullName}
                </h2>
                <GuideStatusBadge label={`${profile.rating.toFixed(2)} ★ (${profile.completedTours} đoàn)`} tone="TEAL" showDot={false} />
              </div>
              <p className="mt-1 text-xs sm:text-sm text-slate-600">
                Mã thẻ: <span className="font-semibold text-slate-800">{profile.cardNumber}</span> •{" "}
                {profile.cardType} • {profile.departmentName}
              </p>
              <p className="mt-1 text-[11px] text-slate-500">
                Phạm vi truy cập: Chỉ hiển thị các đợt khởi hành được phân công cho {profile.code}.
              </p>
            </div>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 lg:flex lg:flex-wrap gap-2">
            <Link
              href="/guide/progress"
              className="inline-flex items-center justify-center gap-1.5 rounded-xl bg-blue-600 px-3.5 py-2.5 text-xs sm:text-sm font-semibold text-white shadow-xs hover:bg-blue-700 transition-colors"
            >
              <GuideIcon name="progress" className="h-4 w-4" />
              Cập nhật tiến độ
            </Link>
            <Link
              href={`/guide/assigned-tours/${activeDeparture.id}`}
              className="inline-flex items-center justify-center gap-1.5 rounded-xl border border-slate-200 bg-white px-3.5 py-2.5 text-xs sm:text-sm font-semibold text-slate-800 hover:bg-slate-50 transition-colors"
            >
              <GuideIcon name="users" className="h-4 w-4" />
              Chi tiết đoàn ({activeDeparture.guestCount} khách)
            </Link>
            <Link
              href="/guide/incidents"
              className="inline-flex items-center justify-center gap-1.5 rounded-xl bg-red-600 px-3.5 py-2.5 text-xs sm:text-sm font-semibold text-white shadow-xs hover:bg-red-700 transition-colors"
            >
              <GuideIcon name="incident" className="h-4 w-4" />
              Báo cáo sự cố
            </Link>
          </div>
        </div>
      </section>

      {/* 4 Field KPI Cards */}
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4">
        <GuideKpiCard
          label="Đoàn đang dẫn"
          value={activeDeparture.executionStatus === "DANG_DI" ? "01" : "00"}
          subtitle={`${activeDeparture.departureCode} • ${activeDeparture.currentDayLabel ?? activeDeparture.durationLabel}`}
          tone="TEAL"
          icon={<GuideIcon name="tours" />}
        />
        <GuideKpiCard
          label="Đợt sắp khởi hành"
          value={String(upcomingDepartures.length).padStart(2, "0")}
          subtitle={
            upcomingDepartures[0]
              ? `Kế tiếp: ${upcomingDepartures[0].startDate} (${upcomingDepartures[0].departureCode})`
              : "Chưa có đợt sắp tới"
          }
          tone="INFO"
          icon={<GuideIcon name="calendar" />}
        />
        <GuideKpiCard
          label="Tiến độ đoàn hiện tại"
          value={`${activeProgress.completed}/${activeProgress.total} mốc`}
          subtitle={`Đạt ${activeProgress.percent}% lịch trình • ${pendingTasks.length} việc cần làm`}
          tone="SUCCESS"
          icon={<GuideIcon name="progress" />}
        />
        <GuideKpiCard
          label="Sự cố đang xử lý"
          value={String(openIncidents.length).padStart(2, "0")}
          subtitle={
            openIncidents.length > 0
              ? `Đang theo dõi #${openIncidents[0].code}`
              : "Không có sự cố tồn đọng"
          }
          tone={openIncidents.length > 0 ? "ERROR" : "SUCCESS"}
          icon={<GuideIcon name="incident" />}
        />
      </section>

      {/* Main Responsive 2-column content */}
      <div className="grid grid-cols-1 xl:grid-cols-3 gap-5">
        {/* Left column: Active Departure + Upcoming Assignments */}
        <div className="xl:col-span-2 space-y-5">
          {/* Active departure card */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <div className="flex flex-wrap items-center justify-between gap-2 pb-3 border-b border-slate-100">
              <div className="flex flex-wrap items-center gap-2">
                <GuideStatusBadge
                  label={DEPARTURE_EXECUTION_META[activeDeparture.executionStatus].label}
                  tone={DEPARTURE_EXECUTION_META[activeDeparture.executionStatus].tone}
                />
                <GuideStatusBadge
                  label={GUIDE_ROLE_META[activeDeparture.guideRole].label}
                  tone={GUIDE_ROLE_META[activeDeparture.guideRole].tone}
                  showDot={false}
                />
                <span className="text-xs font-bold text-blue-700">{activeDeparture.departureCode}</span>
              </div>
              <span className="text-xs font-medium text-slate-500">
                {activeDeparture.startDate} – {activeDeparture.endDate}
              </span>
            </div>

            <div className="mt-3.5">
              <h3 className="text-base sm:text-lg font-bold text-slate-900">{activeDeparture.tourName}</h3>
              <p className="mt-1 text-xs text-slate-500">
                Mã Tour: {activeDeparture.tourCode} • {activeDeparture.regionLabel} • {activeDeparture.durationLabel}
              </p>
            </div>

            <div className="mt-4 grid grid-cols-1 sm:grid-cols-3 gap-3">
              <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                <p className="text-[11px] font-bold text-slate-500 uppercase">Quy mô đoàn</p>
                <p className="mt-1 text-sm font-bold text-slate-900">{activeDeparture.guestCount} hành khách</p>
                <p className="text-xs text-slate-500">
                  {activeDeparture.adultCount} người lớn • {activeDeparture.childCount} trẻ em
                </p>
              </div>
              <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                <p className="text-[11px] font-bold text-slate-500 uppercase">Điểm tập trung</p>
                <p className="mt-1 text-sm font-semibold text-slate-900">{activeDeparture.meetingTime}</p>
                <p className="text-xs text-slate-600 line-clamp-2">{activeDeparture.meetingPoint}</p>
              </div>
              <div className="rounded-xl bg-slate-50 border border-slate-100 p-3">
                <p className="text-[11px] font-bold text-slate-500 uppercase">Phương tiện &amp; Lưu trú</p>
                <p className="mt-1 text-xs font-semibold text-slate-800 line-clamp-1">{activeDeparture.transportSummary}</p>
                <p className="text-xs text-slate-500 line-clamp-1 mt-0.5">{activeDeparture.accommodationSummary}</p>
              </div>
            </div>

            {/* Current milestone & progress bar */}
            <div className="mt-4 rounded-xl border border-blue-100 bg-blue-50/50 p-3.5">
              <div className="flex items-center justify-between gap-2 text-xs">
                <span className="font-bold text-blue-900">
                  Tiến độ chặng hiện tại ({activeProgress.completed}/{activeProgress.total} mốc)
                </span>
                <span className="font-bold text-blue-700">{activeProgress.percent}%</span>
              </div>
              <div className="mt-2">
                <GuideProgressBar percent={activeProgress.percent} />
              </div>

              {currentMilestone ? (
                <div className="mt-3 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2 pt-2.5 border-t border-blue-100">
                  <div className="min-w-0">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="text-xs font-bold text-slate-900">
                        Mốc {currentMilestone.order}: {currentMilestone.title}
                      </span>
                      <GuideStatusBadge
                        label={MILESTONE_STATUS_META[currentMilestone.status].label}
                        tone={MILESTONE_STATUS_META[currentMilestone.status].tone}
                      />
                    </div>
                    <p className="text-xs text-slate-600 mt-0.5">
                      {currentMilestone.scheduledTime} • {currentMilestone.location}
                    </p>
                  </div>
                  <Link
                    href="/guide/progress"
                    className="inline-flex shrink-0 items-center justify-center rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 transition-colors"
                  >
                    Cập nhật mốc này →
                  </Link>
                </div>
              ) : null}
            </div>
          </section>

          {/* Upcoming assigned departures */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <div className="flex items-center justify-between gap-2 mb-3.5">
              <div>
                <h3 className="text-base font-bold text-slate-900">Đợt khởi hành sắp tới</h3>
                <p className="text-xs text-slate-500">Các lịch phân công tiếp theo thuộc trách nhiệm của bạn</p>
              </div>
              <Link
                href="/guide/assigned-tours"
                className="text-xs font-semibold text-blue-700 hover:underline whitespace-nowrap"
              >
                Xem tất cả →
              </Link>
            </div>

            {upcomingDepartures.length === 0 ? (
              <GuideEmptyState
                title="Chưa có đợt khởi hành sắp tới"
                description="Khi Quản lý tổng hoặc Trưởng ban phân công đợt mới, lịch sẽ hiển thị tại đây."
              />
            ) : (
              <div className="space-y-3">
                {upcomingDepartures.map((dep) => {
                  const roleMeta = GUIDE_ROLE_META[dep.guideRole];
                  const assignMeta = ASSIGNMENT_STATUS_META[dep.assignmentStatus];
                  return (
                    <div
                      key={dep.id}
                      className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3"
                    >
                      <div className="min-w-0">
                        <div className="flex flex-wrap items-center gap-1.5">
                          <span className="text-xs font-bold text-blue-700">{dep.departureCode}</span>
                          <GuideStatusBadge label={roleMeta.label} tone={roleMeta.tone} showDot={false} />
                          <GuideStatusBadge label={assignMeta.label} tone={assignMeta.tone} />
                        </div>
                        <p className="mt-1 text-sm font-bold text-slate-900">{dep.tourName}</p>
                        <p className="mt-0.5 text-xs text-slate-600">
                          {dep.startDate} – {dep.endDate} • {dep.guestCount} khách • Đón lúc {dep.meetingTime}
                        </p>
                      </div>

                      <div className="flex flex-wrap items-center gap-2 shrink-0">
                        {dep.assignmentStatus === "CHO_XAC_NHAN" ? (
                          <button
                            type="button"
                            onClick={() => confirmAssignment(dep.id)}
                            className="rounded-xl bg-blue-600 px-3 py-2 text-xs font-semibold text-white hover:bg-blue-700 transition-colors"
                          >
                            Xác nhận nhận tour
                          </button>
                        ) : null}
                        <Link
                          href={`/guide/assigned-tours/${dep.id}`}
                          className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-100 transition-colors"
                        >
                          Chi tiết
                        </Link>
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </section>
        </div>

        {/* Right column: Daily Tasks, Active Incidents, Notifications */}
        <div className="space-y-5">
          {/* Tasks checklist */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <div className="flex items-center justify-between gap-2 mb-3">
              <h3 className="text-base font-bold text-slate-900">Công việc cần thực hiện</h3>
              <GuideStatusBadge label={`${completedTasksCount}/${tasks.length} xong`} tone="INFO" showDot={false} />
            </div>

            <ul className="space-y-2.5">
              {tasks.map((task) => (
                <li
                  key={task.id}
                  className={`rounded-xl border p-3 transition-colors ${
                    task.isDone ? "border-slate-100 bg-slate-50/70" : "border-slate-200 bg-white"
                  }`}
                >
                  <label className="flex items-start gap-2.5 cursor-pointer">
                    <input
                      type="checkbox"
                      checked={task.isDone}
                      onChange={() => toggleTaskDone(task.id)}
                      className="mt-0.5 h-4 w-4 rounded border-slate-300 text-blue-600 focus:ring-blue-500"
                    />
                    <div className="min-w-0 flex-1">
                      <p
                        className={`text-xs sm:text-sm font-semibold ${
                          task.isDone ? "text-slate-400 line-through" : "text-slate-900"
                        }`}
                      >
                        {task.title}
                      </p>
                      <p className="mt-0.5 text-xs text-slate-500 leading-relaxed">{task.detail}</p>
                      <p className="mt-1 text-[11px] font-medium text-blue-700">
                        {task.departureCode} • {task.dueLabel}
                      </p>
                    </div>
                  </label>
                </li>
              ))}
            </ul>
          </section>

          {/* Active incidents */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <div className="flex items-center justify-between gap-2 mb-3">
              <h3 className="text-base font-bold text-slate-900">Sự cố đang theo dõi</h3>
              <Link href="/guide/incidents" className="text-xs font-semibold text-red-700 hover:underline">
                Mở báo cáo →
              </Link>
            </div>

            {openIncidents.length === 0 ? (
              <GuideEmptyState
                title="Không có sự cố đang xử lý"
                description="Tất cả các đoàn được phân công đang vận hành an toàn."
              />
            ) : (
              <div className="space-y-2.5">
                {openIncidents.map((inc) => {
                  const sevMeta = INCIDENT_SEVERITY_META[inc.severity];
                  const statusMeta = INCIDENT_STATUS_META[inc.status];
                  return (
                    <div key={inc.id} className="rounded-xl border border-red-200 bg-red-50/50 p-3">
                      <div className="flex flex-wrap items-center justify-between gap-1.5">
                        <span className="text-xs font-bold text-red-800">#{inc.code}</span>
                        <div className="flex flex-wrap gap-1">
                          <GuideStatusBadge label={sevMeta.shortLabel} tone={sevMeta.tone} showDot={false} />
                          <GuideStatusBadge label={statusMeta.label} tone={statusMeta.tone} />
                        </div>
                      </div>
                      <p className="mt-1.5 text-xs font-semibold text-slate-900">{inc.departureCode}</p>
                      <p className="mt-1 text-xs text-slate-700 line-clamp-3 leading-relaxed">{inc.description}</p>
                      {inc.managerFeedback ? (
                        <p className="mt-2 rounded-lg bg-white/90 border border-red-100 p-2 text-[11px] text-slate-700">
                          <span className="font-bold text-blue-700">Điều hành:</span> {inc.managerFeedback}
                        </p>
                      ) : null}
                    </div>
                  );
                })}
              </div>
            )}
          </section>

          {/* Assignment & operations notifications */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs">
            <div className="flex items-center justify-between gap-2 mb-3">
              <h3 className="text-base font-bold text-slate-900">Thông báo phân công</h3>
              <button
                type="button"
                onClick={markAllNotificationsRead}
                className="text-xs font-semibold text-blue-700 hover:underline"
              >
                Đánh dấu đã đọc
              </button>
            </div>
            <ul className="space-y-2">
              {notifications.slice(0, 4).map((n) => (
                <li key={n.id}>
                  <Link
                    href={n.href}
                    onClick={() => markNotificationRead(n.id)}
                    className={`block rounded-xl border p-3 transition-colors ${
                      n.isRead
                        ? "border-slate-100 bg-slate-50/50 hover:bg-slate-100/70"
                        : "border-blue-100 bg-blue-50/40 hover:bg-blue-50"
                    }`}
                  >
                    <div className="flex items-center justify-between gap-2">
                      <p className="text-xs font-bold text-slate-900">{n.title}</p>
                      {!n.isRead ? <GuideStatusBadge label="Mới" tone={n.tone} showDot={false} /> : null}
                    </div>
                    <p className="mt-1 text-xs text-slate-600 leading-relaxed">{n.body}</p>
                    <p className="mt-1 text-[11px] text-slate-400">{n.timeLabel}</p>
                  </Link>
                </li>
              ))}
            </ul>
          </section>
        </div>
      </div>
    </div>
  );
}
