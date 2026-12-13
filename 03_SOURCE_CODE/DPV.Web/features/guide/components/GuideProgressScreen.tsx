"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useMemo, useState } from "react";
import { calculateDepartureProgress, useGuideWorkspace } from "../hooks/useGuideWorkspace";
import { DEPARTURE_EXECUTION_META, MILESTONE_STATUS_META } from "../services/guide.mock";
import type { ProgressMilestoneStatus } from "../types/guide.types";
import {
  GuideIcon,
  GuideProgressBar,
  GuideSectionHeader,
  GuideStatusBadge,
} from "./GuideUiPrimitives";

const QUICK_PHOTO_PRESETS = [
  "Ảnh điểm danh đoàn đầy đủ tại điểm hẹn",
  "Ảnh kiểm tra áo phao / an toàn trước khi lên tàu",
  "Ảnh check-in đoàn tại điểm tham quan",
];

const STATUS_OPTIONS: ProgressMilestoneStatus[] = [
  "CHUA_BAT_DAU",
  "DANG_THUC_HIEN",
  "HOAN_THANH",
];

export function GuideProgressScreen() {
  const searchParams = useSearchParams();
  const initialParam = searchParams.get("departure");

  const {
    departures,
    activeDeparture,
    updateMilestoneProgress,
    togglePassengerCheckIn,
    checkInAllPassengers,
  } = useGuideWorkspace();

  const [selectedDepartureId, setSelectedDepartureId] = useState<string>(() => {
    if (initialParam && departures.some((d) => d.id === initialParam)) {
      return initialParam;
    }
    return activeDeparture.id;
  });

  const selectedDeparture = useMemo(
    () => departures.find((d) => d.id === selectedDepartureId) ?? activeDeparture,
    [departures, selectedDepartureId, activeDeparture]
  );

  const defaultMilestone = useMemo(
    () =>
      selectedDeparture.milestones.find((m) => m.status === "DANG_THUC_HIEN") ??
      selectedDeparture.milestones.find((m) => m.status === "CHUA_BAT_DAU") ??
      selectedDeparture.milestones[0],
    [selectedDeparture]
  );

  const [selectedMilestoneId, setSelectedMilestoneId] = useState<string>(defaultMilestone?.id ?? "");

  const selectedMilestone = useMemo(
    () =>
      selectedDeparture.milestones.find((m) => m.id === selectedMilestoneId) ?? defaultMilestone,
    [selectedDeparture, selectedMilestoneId, defaultMilestone]
  );

  const [draftStatus, setDraftStatus] = useState<ProgressMilestoneStatus>(
    selectedMilestone?.status ?? "DANG_THUC_HIEN"
  );
  const [draftNote, setDraftNote] = useState<string>(selectedMilestone?.guideNote ?? "");
  const [draftExtraIssue, setDraftExtraIssue] = useState<string>(
    selectedMilestone?.extraIssueNote ?? ""
  );
  const [draftPhotoCaption, setDraftPhotoCaption] = useState<string>("");

  const selectDeparture = (nextDepartureId: string) => {
    setSelectedDepartureId(nextDepartureId);
    const dep = departures.find((d) => d.id === nextDepartureId);
    if (!dep) return;
    const nextMilestone =
      dep.milestones.find((m) => m.status === "DANG_THUC_HIEN") ??
      dep.milestones.find((m) => m.status === "CHUA_BAT_DAU") ??
      dep.milestones[0];
    if (nextMilestone) {
      setSelectedMilestoneId(nextMilestone.id);
      setDraftStatus(nextMilestone.status);
      setDraftNote(nextMilestone.guideNote);
      setDraftExtraIssue(nextMilestone.extraIssueNote ?? "");
      setDraftPhotoCaption("");
    }
  };

  const selectMilestone = (milestoneId: string) => {
    const target = selectedDeparture.milestones.find((m) => m.id === milestoneId);
    if (!target) return;
    setSelectedMilestoneId(target.id);
    setDraftStatus(target.status);
    setDraftNote(target.guideNote);
    setDraftExtraIssue(target.extraIssueNote ?? "");
    setDraftPhotoCaption("");
  };

  const handleSaveMilestone = (overrideStatus?: ProgressMilestoneStatus) => {
    if (!selectedMilestone) return;
    const finalStatus = overrideStatus ?? draftStatus;
    setDraftStatus(finalStatus);
    updateMilestoneProgress({
      departureId: selectedDeparture.id,
      milestoneId: selectedMilestone.id,
      status: finalStatus,
      guideNote: draftNote,
      extraIssueNote: draftExtraIssue,
      newPhotoCaption: draftPhotoCaption,
    });
    setDraftPhotoCaption("");
  };

  const progress = calculateDepartureProgress(selectedDeparture);
  const execMeta = DEPARTURE_EXECUTION_META[selectedDeparture.executionStatus];
  const checkedInCount = selectedDeparture.passengers.filter((p) => p.isCheckedIn).length;

  return (
    <div className="space-y-5">
      <GuideSectionHeader
        eyebrow="CẬP NHẬT HIỆN TRƯỜNG • TIEN_TRINH_TOUR"
        title="Cập Nhật Tiến Độ Hành Trình"
        subtitle="Chọn mốc hiện tại để cập nhật trạng thái, thêm ghi chú thực tế và đính kèm ảnh minh họa (mô phỏng)."
        actions={
          <div className="flex flex-wrap gap-2">
            <Link
              href={`/guide/assigned-tours/${selectedDeparture.id}`}
              className="rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-xs sm:text-sm font-semibold text-slate-800 hover:bg-slate-50"
            >
              Chi tiết đoàn
            </Link>
            <Link
              href={`/guide/incidents?departure=${selectedDeparture.id}`}
              className="inline-flex items-center gap-1.5 rounded-xl bg-red-600 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white hover:bg-red-700"
            >
              <GuideIcon name="incident" className="h-4 w-4" />
              Báo sự cố
            </Link>
          </div>
        }
      />

      {/* Departure Picker & Progress Summary */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-3.5">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-3">
          <div className="flex-1 min-w-0">
            <label htmlFor="progress-departure-select" className="block text-[11px] font-bold text-slate-500 uppercase">
              Đợt khởi hành được phân công
            </label>
            <select
              id="progress-departure-select"
              value={selectedDeparture.id}
              onChange={(e) => selectDeparture(e.target.value)}
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm font-semibold text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
            >
              {departures.map((dep) => (
                <option key={dep.id} value={dep.id}>
                  {dep.departureCode} — {dep.tourName} ({dep.startDate})
                </option>
              ))}
            </select>
          </div>

          <div className="flex flex-wrap items-center gap-2 shrink-0 md:pt-5">
            <GuideStatusBadge label={execMeta.label} tone={execMeta.tone} />
            <GuideStatusBadge
              label={`${progress.completed}/${progress.total} mốc (${progress.percent}%)`}
              tone="INFO"
              showDot={false}
            />
          </div>
        </div>

        <GuideProgressBar percent={progress.percent} />
      </section>

      {/* Main Responsive Layout: Mobile prioritizes Current Step editor first */}
      <div className="grid grid-cols-1 xl:grid-cols-3 gap-5">
        {/* Left 2 columns: Quick Field Updater + Chronological Timeline */}
        <div className="xl:col-span-2 space-y-5">
          {/* Active / Selected Milestone Quick Update Panel */}
          {selectedMilestone ? (
            <section className="rounded-2xl border-2 border-blue-200 bg-white p-4 sm:p-5 shadow-xs space-y-4">
              <div className="flex flex-wrap items-start justify-between gap-2 pb-3 border-b border-slate-100">
                <div className="min-w-0">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="rounded-lg bg-blue-600 px-2 py-0.5 text-xs font-bold text-white">
                      Mốc {selectedMilestone.order}
                    </span>
                    <span className="text-xs font-semibold text-slate-500">
                      {selectedMilestone.dayLabel} • {selectedMilestone.scheduledTime}
                    </span>
                  </div>
                  <h3 className="mt-1.5 text-base sm:text-lg font-bold text-slate-900">
                    {selectedMilestone.title}
                  </h3>
                  <p className="mt-0.5 text-xs text-slate-500">Vị trí: {selectedMilestone.location}</p>
                </div>
                <GuideStatusBadge
                  label={MILESTONE_STATUS_META[selectedMilestone.status].label}
                  tone={MILESTONE_STATUS_META[selectedMilestone.status].tone}
                />
              </div>

              {/* Quick 1-Tap Field Buttons (Mobile optimized) */}
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-2.5">
                <button
                  type="button"
                  onClick={() => handleSaveMilestone("HOAN_THANH")}
                  className="inline-flex items-center justify-center gap-2 rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
                >
                  <GuideIcon name="check" className="h-4 w-4" />
                  Đánh dấu Hoàn thành mốc này
                </button>
                <button
                  type="button"
                  onClick={() => handleSaveMilestone("DANG_THUC_HIEN")}
                  className="inline-flex items-center justify-center gap-2 rounded-xl border border-cyan-300 bg-cyan-50 px-4 py-3 text-sm font-bold text-cyan-900 hover:bg-cyan-100 transition-colors"
                >
                  Đang thực hiện mốc này
                </button>
              </div>

              {/* Detailed Status Radio Group (Strictly official statuses) */}
              <div>
                <p className="text-xs font-bold text-slate-700 mb-2">Trạng thái mốc hành trình</p>
                <div className="grid grid-cols-1 sm:grid-cols-3 gap-2">
                  {STATUS_OPTIONS.map((statusKey) => {
                    const meta = MILESTONE_STATUS_META[statusKey];
                    const selected = draftStatus === statusKey;
                    return (
                      <button
                        key={statusKey}
                        type="button"
                        onClick={() => setDraftStatus(statusKey)}
                        className={`rounded-xl border px-3 py-2 text-xs font-semibold text-left transition-colors ${
                          selected
                            ? "border-blue-600 bg-blue-50 text-blue-900"
                            : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
                        }`}
                      >
                        {meta.label}
                      </button>
                    );
                  })}
                </div>
              </div>

              {/* Field Notes */}
              <div className="space-y-3">
                <div>
                  <label htmlFor="milestone-guide-note" className="block text-xs font-bold text-slate-700">
                    Ghi chú tình hình thực tế tại hiện trường
                  </label>
                  <textarea
                    id="milestone-guide-note"
                    rows={3}
                    value={draftNote}
                    onChange={(e) => setDraftNote(e.target.value)}
                    placeholder="VD: Đủ 24/24 khách lên xe/tàu an toàn, thời tiết nắng nhẹ..."
                    className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
                  />
                </div>

                <div>
                  <label htmlFor="milestone-extra-note" className="block text-xs font-bold text-slate-700">
                    Thông tin phát sinh (nếu có)
                  </label>
                  <input
                    id="milestone-extra-note"
                    type="text"
                    value={draftExtraIssue}
                    onChange={(e) => setDraftExtraIssue(e.target.value)}
                    placeholder="VD: Trễ 15 phút do kẹt xe bến cảng — đã báo tài xế và nhà hàng..."
                    className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
                  />
                </div>
              </div>

              {/* Simulated Field Photos */}
              <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5 space-y-3">
                <div className="flex items-center justify-between gap-2">
                  <p className="text-xs font-bold text-slate-800 flex items-center gap-1.5">
                    <GuideIcon name="camera" className="h-4 w-4 text-blue-700" />
                    Ảnh minh họa hiện trường ({selectedMilestone.photos.length} ảnh đã lưu)
                  </p>
                  <span className="text-[11px] text-slate-500">Dữ liệu mô phỏng</span>
                </div>

                {selectedMilestone.photos.length > 0 ? (
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
                    {selectedMilestone.photos.map((photo) => (
                      <div
                        key={photo.id}
                        className="rounded-xl border border-slate-200 bg-white p-2.5 flex items-center gap-2.5"
                      >
                        <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-lg bg-cyan-50 text-cyan-700 border border-cyan-100">
                          <GuideIcon name="camera" className="h-4 w-4" />
                        </div>
                        <div className="min-w-0">
                          <p className="text-xs font-semibold text-slate-900 truncate">{photo.caption}</p>
                          <p className="text-[11px] text-slate-500">
                            {photo.capturedAt} • {photo.tag}
                          </p>
                        </div>
                      </div>
                    ))}
                  </div>
                ) : null}

                <div>
                  <input
                    type="text"
                    value={draftPhotoCaption}
                    onChange={(e) => setDraftPhotoCaption(e.target.value)}
                    placeholder="Nhập mô tả ảnh minh họa mới để đính kèm khi lưu (Demo)..."
                    className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-xs sm:text-sm text-slate-900 focus:border-blue-500 focus:outline-none"
                  />
                  <div className="mt-2 flex flex-wrap gap-1.5">
                    {QUICK_PHOTO_PRESETS.map((preset) => (
                      <button
                        key={preset}
                        type="button"
                        onClick={() => setDraftPhotoCaption(preset)}
                        className="rounded-full border border-slate-200 bg-white px-2.5 py-1 text-[11px] font-medium text-slate-700 hover:border-blue-300 hover:text-blue-700"
                      >
                        + {preset}
                      </button>
                    ))}
                  </div>
                </div>
              </div>

              <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2 pt-2 border-t border-slate-100">
                <p className="text-[11px] text-slate-500">
                  Lưu ý: Cập nhật tiến trình không tự động thay đổi trạng thái thanh toán/đơn đặt của khách.
                </p>
                <button
                  type="button"
                  onClick={() => handleSaveMilestone()}
                  className="inline-flex shrink-0 items-center justify-center rounded-xl bg-slate-900 px-4 py-2.5 text-xs sm:text-sm font-bold text-white hover:bg-slate-800"
                >
                  Lưu cập nhật mốc tiến độ
                </button>
              </div>
            </section>
          ) : null}

          {/* Full Milestone Timeline */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-3">
            <div className="flex items-center justify-between gap-2">
              <h3 className="text-sm font-bold text-slate-900 uppercase">Lộ trình các mốc của đoàn</h3>
              <span className="text-xs text-slate-500">Chạm vào mốc bất kỳ để chỉnh sửa</span>
            </div>

            <ol className="space-y-2.5">
              {selectedDeparture.milestones.map((m) => {
                const isSelected = m.id === selectedMilestone?.id;
                const meta = MILESTONE_STATUS_META[m.status];
                return (
                  <li key={m.id}>
                    <button
                      type="button"
                      onClick={() => selectMilestone(m.id)}
                      className={`w-full text-left rounded-xl border p-3.5 transition-colors ${
                        isSelected
                          ? "border-blue-600 bg-blue-50/50 ring-1 ring-blue-600"
                          : "border-slate-200 bg-slate-50/60 hover:bg-white hover:border-slate-300"
                      }`}
                    >
                      <div className="flex flex-wrap items-center justify-between gap-2">
                        <span className="text-xs font-bold text-blue-700">
                          Mốc {m.order} • {m.dayLabel} ({m.scheduledTime})
                        </span>
                        <GuideStatusBadge label={meta.label} tone={meta.tone} />
                      </div>
                      <p className="mt-1 text-sm font-bold text-slate-900">{m.title}</p>
                      <p className="text-xs text-slate-500 mt-0.5">{m.location}</p>
                      {m.guideNote ? (
                        <p className="mt-1.5 text-xs text-slate-700 line-clamp-2">{m.guideNote}</p>
                      ) : null}
                      {m.extraIssueNote ? (
                        <p className="mt-1 text-xs font-medium text-amber-800">Phát sinh: {m.extraIssueNote}</p>
                      ) : null}
                      <div className="mt-1.5 flex flex-wrap items-center gap-3 text-[11px] text-slate-500">
                        {m.completedAt ? <span>Hoàn thành lúc {m.completedAt}</span> : null}
                        {m.photos.length > 0 ? <span>{m.photos.length} ảnh minh họa</span> : null}
                      </div>
                    </button>
                  </li>
                );
              })}
            </ol>
          </section>
        </div>

        {/* Right Sidebar: Quick Passenger Attendance & SOP Incident CTA */}
        <aside className="space-y-4">
          <div className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-3">
            <div className="flex items-center justify-between gap-2">
              <div>
                <h3 className="text-sm font-bold text-slate-900">Điểm danh nhanh tại mốc</h3>
                <p className="text-xs text-slate-500">
                  Có mặt: {checkedInCount}/{selectedDeparture.passengers.length} hành khách mẫu
                </p>
              </div>
              <button
                type="button"
                onClick={() => checkInAllPassengers(selectedDeparture.id)}
                className="text-xs font-semibold text-blue-700 hover:underline"
              >
                Chọn đủ
              </button>
            </div>

            <ul className="space-y-2">
              {selectedDeparture.passengers.map((p) => (
                <li
                  key={p.id}
                  className="rounded-xl border border-slate-100 bg-slate-50 px-3 py-2 flex items-center justify-between gap-2"
                >
                  <label className="flex items-center gap-2.5 cursor-pointer min-w-0">
                    <input
                      type="checkbox"
                      checked={p.isCheckedIn}
                      onChange={() => togglePassengerCheckIn(selectedDeparture.id, p.id)}
                      className="h-4 w-4 rounded border-slate-300 text-emerald-600"
                    />
                    <div className="min-w-0">
                      <p className="text-xs font-bold text-slate-900 truncate">{p.fullName}</p>
                      <p className="text-[11px] text-slate-500 truncate">
                        {p.cabinOrSeat} • {p.specialNote}
                      </p>
                    </div>
                  </label>
                  <GuideStatusBadge
                    label={p.isCheckedIn ? "Đủ" : "Chưa"}
                    tone={p.isCheckedIn ? "SUCCESS" : "WARNING"}
                    showDot={false}
                  />
                </li>
              ))}
            </ul>
          </div>

          <div className="rounded-2xl border border-red-200 bg-red-50/70 p-4 sm:p-5 space-y-2.5">
            <p className="text-xs font-bold text-red-800 uppercase">Phát sinh sự cố bất khả kháng?</p>
            <p className="text-xs text-red-900 leading-relaxed">
              Nếu gặp thời tiết xấu, vấn đề sức khỏe khách hoặc hỏng phương tiện làm gián đoạn lịch trình, hãy gửi báo
              cáo sự cố để Quản lý tổng thẩm định và phê duyệt phương án.
            </p>
            <Link
              href={`/guide/incidents?departure=${selectedDeparture.id}`}
              className="inline-flex w-full items-center justify-center gap-1.5 rounded-xl bg-red-600 px-3.5 py-2.5 text-xs font-bold text-white hover:bg-red-700"
            >
              <GuideIcon name="incident" className="h-4 w-4" />
              Mở Báo cáo sự cố ngay
            </Link>
          </div>
        </aside>
      </div>
    </div>
  );
}
