"use client";

import Link from "next/link";
import { useMemo, useState, type FormEvent } from "react";
import { TourStructuredContentView } from "@/components/ui/TourStructuredContentView";
import { useGuideDepartureDetail } from "../hooks/useGuideDepartureDetail";
import type { GuideItineraryItem } from "../types/guide-api.types";
import { useGuideAuth } from "./GuideAuthContext";
import {
  formatPassengerTypeLabel,
  formatUtcDate,
  formatUtcDateTime,
  getAssignmentStatusBadge,
  getDepartureStatusBadge,
  getGuideRoleBadge,
} from "./guide-status-meta";

type DetailTab = "overview" | "passengers";

export function GuideDepartureDetailView({ departureId }: { departureId: string }) {
  const normalizedId = departureId ? decodeURIComponent(departureId) : "";
  const { accessToken, reportForbidden } = useGuideAuth();
  const vm = useGuideDepartureDetail(accessToken, normalizedId, reportForbidden);

  const [activeTab, setActiveTab] = useState<DetailTab>("overview");

  const itineraryByDay = useMemo(() => {
    if (!vm.detail) return [];
    const groups = new Map<number, GuideItineraryItem[]>();
    for (const item of vm.detail.itinerary) {
      const existing = groups.get(item.dayNumber);
      if (existing) {
        existing.push(item);
      } else {
        groups.set(item.dayNumber, [item]);
      }
    }
    return Array.from(groups.entries()).sort((a, b) => a[0] - b[0]);
  }, [vm.detail]);

  const handlePassengerSearchSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applyPaxSearch();
  };

  if (vm.detailLoading && !vm.detail && !vm.detailError) {
    return (
      <div className="dpv-fade-in space-y-4 max-w-6xl" aria-busy="true">
        <Link
          href="/role/hdv"
          className="inline-flex items-center gap-1.5 text-xs sm:text-sm font-semibold text-blue-700 hover:underline"
        >
          ← Quay về Lịch phân công của tôi
        </Link>
        <div className="dpv-skeleton h-36 rounded-2xl border border-slate-200" />
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
          <div className="dpv-skeleton lg:col-span-2 h-64 rounded-2xl border border-slate-200" />
          <div className="dpv-skeleton h-64 rounded-2xl border border-slate-200" />
        </div>
      </div>
    );
  }

  if (vm.detailError) {
    const isDenied = vm.detailError.kind === "ACCESS_DENIED";
    const isNotFound = vm.detailError.kind === "NOT_FOUND";
    return (
      <div className="space-y-4 max-w-3xl">
        <Link
          href="/role/hdv"
          className="inline-flex items-center gap-1.5 text-xs sm:text-sm font-semibold text-blue-700 hover:underline"
        >
          ← Quay về Lịch phân công của tôi
        </Link>
        <section
          className={`rounded-2xl border p-8 text-center space-y-3 ${
            isDenied
              ? "border-red-200 bg-red-50/70"
              : "border-slate-200 bg-white"
          }`}
        >
          <p className="text-xs font-bold uppercase tracking-widest text-red-600">
            {isDenied ? "HTTP 403 • TỪ CHỐI PHẠM VI PHÂN CÔNG" : isNotFound ? "HTTP 404" : vm.detailError.code}
          </p>
          <h2 className="text-xl font-bold text-slate-900">
            {isDenied
              ? "Không có quyền truy cập đợt khởi hành này"
              : isNotFound
                ? "Không tìm thấy đợt khởi hành"
                : "Không thể tải chi tiết đợt khởi hành"}
          </h2>
          <p className="text-sm text-slate-600 leading-relaxed">
            {vm.detailError.message}
          </p>
          <div className="flex flex-wrap justify-center gap-2.5 pt-2">
            <Link
              href="/role/hdv"
              className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700"
            >
              Về Lịch phân công của tôi
            </Link>
            {vm.detailError.kind === "SERVER" ? (
              <button
                type="button"
                onClick={vm.reloadDetail}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                Thử lại
              </button>
            ) : null}
          </div>
        </section>
      </div>
    );
  }

  if (!vm.detail) {
    return null;
  }

  const detail = vm.detail;
  const depBadge = getDepartureStatusBadge(detail.departureStatus);
  const assignBadge = getAssignmentStatusBadge(detail.myAssignment.assignmentStatus);
  const roleBadge = getGuideRoleBadge(detail.myAssignment.guideRole);

  return (
    <div className="dpv-fade-up space-y-6 max-w-6xl">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <Link
          href="/role/hdv"
          className="dpv-btn inline-flex items-center gap-1.5 rounded-xl border border-slate-200 bg-white px-3 py-1.5 text-xs sm:text-sm font-semibold text-blue-700 hover:bg-slate-50"
        >
          ← Lịch phân công của tôi
        </Link>
        <span className="text-xs text-slate-500">
          Mã Tour: <strong className="text-slate-700">{detail.tourCode}</strong>
        </span>
      </div>

      {/* Summary Header Card */}
      <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
        <div className="flex flex-wrap items-start justify-between gap-4">
          <div className="space-y-2 min-w-0">
            <div className="flex flex-wrap items-center gap-1.5">
              <span className="rounded-md bg-slate-100 px-2.5 py-0.5 text-xs font-bold text-slate-800">
                {detail.departureCode}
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

            <h2 className="text-xl sm:text-2xl font-bold text-slate-900 leading-snug">
              {detail.tourName}
            </h2>

            <p className="text-xs sm:text-sm text-slate-600">
              {formatUtcDate(detail.startDateUtc)} – {formatUtcDate(detail.endDateUtc)} ({detail.durationDays} ngày{" "}
              {detail.durationNights} đêm)
              {detail.tourTypeName ? ` • ${detail.tourTypeName}` : ""}
              {detail.departmentName ? ` • ${detail.departmentName}` : ""}
            </p>
          </div>

          <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-3 text-right shrink-0">
            <p className="text-[11px] font-semibold uppercase text-slate-500">Số chỗ đã đặt</p>
            <p className="text-lg font-extrabold text-slate-900">
              {detail.bookedCount} / {detail.maxCapacity}
            </p>
          </div>
        </div>

        {detail.myAssignment.note ? (
          <div className="rounded-xl border border-amber-200 bg-amber-50/70 px-4 py-2.5 text-xs sm:text-sm text-amber-950">
            <strong>Ghi chú phân công:</strong> {detail.myAssignment.note}
          </div>
        ) : null}
      </section>

      {/* Tabs */}
      <div className="flex flex-wrap gap-2" role="tablist" aria-label="Chi tiết đợt khởi hành">
        <button
          type="button"
          role="tab"
          aria-selected={activeTab === "overview"}
          onClick={() => setActiveTab("overview")}
          className={`dpv-btn rounded-xl border px-4 py-2 text-xs sm:text-sm font-semibold cursor-pointer ${
            activeTab === "overview"
              ? "border-blue-600 bg-blue-600 text-white shadow-xs"
              : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
          }`}
        >
          Thông tin &amp; Lịch trình (HDV-02)
        </button>

        <button
          type="button"
          role="tab"
          aria-selected={activeTab === "passengers"}
          onClick={() => setActiveTab("passengers")}
          className={`dpv-btn inline-flex items-center gap-2 rounded-xl border px-4 py-2 text-xs sm:text-sm font-semibold cursor-pointer ${
            activeTab === "passengers"
              ? "border-blue-600 bg-blue-600 text-white shadow-xs"
              : "border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
          }`}
        >
          <span>Hành khách tối thiểu (HDV-03)</span>
          {vm.passengersData ? (
            <span
              className={`rounded-full px-2 py-0.5 text-[11px] font-bold ${
                activeTab === "passengers"
                  ? "bg-white/20 text-white"
                  : "bg-slate-100 text-slate-700"
              }`}
            >
              {vm.passengersData.departure.totalPassengers}
            </span>
          ) : null}
        </button>
      </div>

      {/* Tab 1: HDV-02 Overview, Itinerary, Contacts, Read-Only Operational Notes */}
      {activeTab === "overview" ? (
        <div className="dpv-fade-up grid grid-cols-1 lg:grid-cols-3 gap-5">
          <div className="lg:col-span-2 space-y-5">
            {/* Tour Description */}
            <section className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-2.5">
              <h3 className="text-sm font-bold uppercase tracking-wide text-slate-900">
                Thông tin chương trình tour
              </h3>
              {detail.shortDescription ? (
                <p className="text-sm font-medium text-slate-700 leading-relaxed">
                  {detail.shortDescription}
                </p>
              ) : null}
              {detail.description ? (
                <TourStructuredContentView description={detail.description} />
              ) : !detail.shortDescription ? (
                <p className="text-sm text-slate-500">Chưa có mô tả chi tiết cho tour này.</p>
              ) : null}
            </section>

            {/* Itinerary by Day */}
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
              <h3 className="text-sm font-bold uppercase tracking-wide text-slate-900">
                Lịch trình chi tiết ({detail.itinerary.length} hoạt động)
              </h3>

              {itineraryByDay.length === 0 ? (
                <p className="text-sm text-slate-500">
                  Chưa có lịch trình chi tiết trong <code className="font-mono">LICH_TRINH</code> cho đợt khởi hành này.
                </p>
              ) : (
                <div className="space-y-4">
                  {itineraryByDay.map(([dayNumber, items]) => (
                    <div
                      key={dayNumber}
                      className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 space-y-3"
                    >
                      <span className="inline-block rounded-lg bg-blue-600 px-2.5 py-0.5 text-xs font-bold text-white">
                        Ngày {dayNumber}
                      </span>
                      <ol className="space-y-2.5">
                        {items.map((act) => (
                          <li
                            key={act.itineraryId}
                            className="dpv-row-hover rounded-xl border border-slate-200 bg-white p-3.5 space-y-1"
                          >
                            <div className="flex flex-wrap items-center justify-between gap-2">
                              <p className="text-sm font-bold text-slate-900">{act.title}</p>
                              {act.startTime || act.endTime ? (
                                <span className="text-xs font-semibold text-blue-700">
                                  {act.startTime ?? "--:--"}
                                  {act.endTime ? ` – ${act.endTime}` : ""}
                                </span>
                              ) : null}
                            </div>
                            {act.placeName ? (
                              <p className="text-xs font-medium text-slate-600">
                                Địa điểm: {act.placeName}
                                {act.provinceName ? ` (${act.provinceName})` : ""}
                                {act.placeAddress ? ` — ${act.placeAddress}` : ""}
                              </p>
                            ) : null}
                            {act.content ? (
                              <p className="text-xs sm:text-sm text-slate-600 leading-relaxed pt-1">
                                {act.content}
                              </p>
                            ) : null}
                          </li>
                        ))}
                      </ol>
                    </div>
                  ))}
                </div>
              )}
            </section>

            {/* Read-only Existing Progress Notes from TIEN_TRINH_TOUR */}
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
              <div className="flex items-center justify-between gap-2">
                <h3 className="text-sm font-bold uppercase tracking-wide text-slate-900">
                  Ghi chú tiến trình hiện có (Chỉ đọc)
                </h3>
                <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-[11px] font-semibold text-slate-600">
                  TIEN_TRINH_TOUR
                </span>
              </div>

              {detail.operationalNotes.length === 0 ? (
                <p className="text-sm text-slate-500">
                  Chưa có ghi chú tiến trình nào được ghi nhận cho đợt khởi hành này.
                </p>
              ) : (
                <ul className="space-y-2.5">
                  {detail.operationalNotes.map((note) => (
                    <li
                      key={note.noteId}
                      className="rounded-xl border border-slate-100 bg-slate-50 p-3.5 space-y-1"
                    >
                      <div className="flex items-center justify-between gap-2 text-xs text-slate-500">
                        <strong className="text-slate-800">{note.authorName}</strong>
                        <span>{formatUtcDateTime(note.updatedAtUtc)}</span>
                      </div>
                      <p className="text-sm text-slate-700 leading-relaxed">{note.content}</p>
                    </li>
                  ))}
                </ul>
              )}
            </section>
          </div>

          {/* Right Column: Contacts, Co-Guides, Tour Places */}
          <div className="space-y-5">
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
              <h3 className="text-sm font-bold uppercase tracking-wide text-slate-900">
                Đội ngũ HDV &amp; Đầu mối ban
              </h3>

              {detail.coGuides.length === 0 && detail.departmentContacts.length === 0 ? (
                <p className="text-xs sm:text-sm text-slate-500">
                  Không có HDV đồng hành hoặc đầu mối trưởng ban được gán thêm.
                </p>
              ) : (
                <div className="space-y-2.5">
                  {detail.coGuides.map((co) => {
                    const coRole = getGuideRoleBadge(co.guideRole);
                    return (
                      <div
                        key={co.staffCode}
                        className="rounded-xl border border-slate-100 bg-slate-50 p-3 space-y-1"
                      >
                        <div className="flex items-center justify-between gap-2">
                          <span className="text-xs font-bold text-slate-700">{co.staffCode}</span>
                          <span className={`rounded-full border px-2 py-0.5 text-[10px] font-semibold ${coRole.className}`}>
                            {coRole.label}
                          </span>
                        </div>
                        <p className="text-sm font-bold text-slate-900">{co.fullName}</p>
                        {co.phoneNumber ? (
                          <p className="text-xs font-medium text-blue-700">SĐT: {co.phoneNumber}</p>
                        ) : null}
                      </div>
                    );
                  })}

                  {detail.departmentContacts.map((dc, idx) => (
                    <div
                      key={`${dc.roleLabel}-${idx}`}
                      className="rounded-xl border border-blue-100 bg-blue-50/50 p-3 space-y-1"
                    >
                      <p className="text-[11px] font-bold uppercase text-blue-700">{dc.roleLabel}</p>
                      <p className="text-sm font-bold text-slate-900">{dc.fullName}</p>
                      {dc.phoneNumber ? (
                        <p className="text-xs font-medium text-blue-700">SĐT: {dc.phoneNumber}</p>
                      ) : null}
                    </div>
                  ))}
                </div>
              )}
            </section>

            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
              <h3 className="text-sm font-bold uppercase tracking-wide text-slate-900">
                Điểm tham quan của tour
              </h3>

              {detail.tourPlaces.length === 0 ? (
                <p className="text-xs sm:text-sm text-slate-500">
                  Chưa có danh sách điểm tham quan gắn với tour.
                </p>
              ) : (
                <ol className="space-y-2">
                  {detail.tourPlaces.map((tp) => (
                    <li
                      key={`${tp.order}-${tp.placeName}`}
                      className="rounded-xl border border-slate-100 bg-slate-50 p-3 text-xs space-y-0.5"
                    >
                      <p className="font-bold text-slate-900">
                        {tp.order}. {tp.placeName}
                      </p>
                      {tp.provinceName ? (
                        <p className="text-slate-500">{tp.provinceName}</p>
                      ) : null}
                      {tp.note ? <p className="text-slate-600 pt-0.5">{tp.note}</p> : null}
                    </li>
                  ))}
                </ol>
              )}
            </section>
          </div>
        </div>
      ) : null}

      {/* Tab 2: HDV-03 Minimal Passenger Manifest */}
      {activeTab === "passengers" ? (
        <section className="dpv-fade-up rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
          <div className="rounded-xl border border-blue-100 bg-blue-50/70 px-4 py-3 text-xs text-blue-900 leading-relaxed">
            <strong>Bảo vệ quyền riêng tư hành khách (Data Minimization):</strong> Chỉ hiển thị các trường tối thiểu cần thiết để dẫn đoàn (mã booking, họ tên, phân loại khách, giới tính, quốc tịch, số giấy tờ đã che, SĐT của người liên hệ). Không hiển thị thông tin giá bán, thanh toán hoặc dữ liệu cá nhân dư thừa.
          </div>

          <form onSubmit={handlePassengerSearchSubmit} className="grid grid-cols-1 md:grid-cols-12 gap-3">
            <div className="md:col-span-6">
              <label htmlFor="hdv03-pax-search" className="sr-only">
                Tìm kiếm hành khách
              </label>
              <input
                id="hdv03-pax-search"
                type="search"
                value={vm.paxSearchInput}
                onChange={(e) => vm.setPaxSearchInput(e.target.value)}
                placeholder="Tìm tên hành khách, mã booking hoặc ghi chú..."
                className="w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-blue-500 focus:bg-white focus:outline-none"
              />
            </div>

            <div className="md:col-span-3">
              <select
                aria-label="Lọc theo loại hành khách"
                value={vm.passengerType}
                onChange={(e) => vm.changePassengerType(e.target.value)}
                className="w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm text-slate-800 focus:border-blue-500 focus:outline-none"
              >
                <option value="">Tất cả loại khách</option>
                <option value="NGUOI_LON">Người lớn</option>
                <option value="TRE_EM">Trẻ em</option>
                <option value="EM_BE">Em bé</option>
              </select>
            </div>

            <div className="md:col-span-3 flex gap-2">
              <button
                type="submit"
                className="dpv-btn flex-1 rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
              >
                Tìm kiếm
              </button>
              {vm.appliedPaxSearch || vm.passengerType ? (
                <button
                  type="button"
                  onClick={vm.resetPaxFilters}
                  className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                >
                  Xóa
                </button>
              ) : null}
            </div>
          </form>

          {vm.paxError ? (
            <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-center space-y-2">
              <p className="text-sm font-semibold text-red-800">{vm.paxError}</p>
              <button
                type="button"
                onClick={vm.reloadPassengers}
                className="dpv-btn rounded-lg bg-red-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-red-700 cursor-pointer"
              >
                Thử lại
              </button>
            </div>
          ) : null}

          {vm.paxLoading && !vm.passengersData ? (
            <div className="space-y-2.5 py-2" aria-busy="true">
              {[1, 2, 3, 4].map((row) => (
                <div key={row} className="dpv-skeleton h-10 rounded-xl" />
              ))}
            </div>
          ) : null}

          {!vm.paxError && vm.passengersData ? (
            <>
              <div className="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-600">
                <span>
                  Tổng số booking hợp lệ:{" "}
                  <strong>{vm.passengersData.departure.totalConfirmedBookings}</strong> • Tổng hành khách:{" "}
                  <strong>{vm.passengersData.departure.totalPassengers}</strong>
                </span>
                <span>
                  Khớp bộ lọc: <strong>{vm.passengersData.totalCount}</strong>
                </span>
              </div>

              {vm.passengersData.items.length === 0 ? (
                <div className="rounded-xl border border-slate-200 bg-slate-50 p-8 text-center space-y-2">
                  <p className="text-sm font-bold text-slate-900">
                    {vm.appliedPaxSearch || vm.passengerType
                      ? "Không tìm thấy hành khách phù hợp"
                      : "Chưa có hành khách từ booking đã xác nhận"}
                  </p>
                  <p className="text-xs text-slate-600">
                    {vm.appliedPaxSearch || vm.passengerType
                      ? "Thử thay đổi từ khóa hoặc xóa bộ lọc."
                      : "Chỉ các booking ở trạng thái DA_XAC_NHAN, DA_THANH_TOAN hoặc HOAN_THANH mới hiển thị tại đây."}
                  </p>
                </div>
              ) : (
                <div className="overflow-x-auto rounded-xl border border-slate-200">
                  <table className="min-w-full divide-y divide-slate-200 text-sm">
                    <thead className="bg-slate-50 text-left text-xs font-bold uppercase tracking-wider text-slate-500">
                      <tr>
                        <th className="px-4 py-3">Mã Booking</th>
                        <th className="px-4 py-3">Họ tên</th>
                        <th className="px-4 py-3">Phân loại</th>
                        <th className="px-4 py-3">Giới tính / Quốc tịch</th>
                        <th className="px-4 py-3">Giấy tờ (Đã che)</th>
                        <th className="px-4 py-3">SĐT Người liên hệ</th>
                        <th className="px-4 py-3">Ghi chú</th>
                      </tr>
                    </thead>
                    <tbody className="divide-y divide-slate-100 bg-white">
                      {vm.passengersData.items.map((pax) => (
                        <tr key={pax.passengerId} className="dpv-row-hover">
                          <td className="px-4 py-3 font-mono text-xs font-semibold text-slate-700 whitespace-nowrap">
                            {pax.bookingCode}
                          </td>
                          <td className="px-4 py-3">
                            <div className="flex flex-wrap items-center gap-1.5">
                              <span className="font-semibold text-slate-900">{pax.fullName}</span>
                              {pax.isContactPerson ? (
                                <span className="rounded-full border border-blue-200 bg-blue-50 px-2 py-0.5 text-[10px] font-bold text-blue-700">
                                  Người liên hệ
                                </span>
                              ) : null}
                            </div>
                          </td>
                          <td className="px-4 py-3 text-xs font-medium text-slate-700 whitespace-nowrap">
                            {formatPassengerTypeLabel(pax.passengerType)}
                          </td>
                          <td className="px-4 py-3 text-xs text-slate-600">
                            {[pax.gender, pax.nationality].filter(Boolean).join(" • ") || "—"}
                          </td>
                          <td className="px-4 py-3 font-mono text-xs text-slate-700 whitespace-nowrap">
                            {pax.maskedDocumentNumber ?? "—"}
                          </td>
                          <td className="px-4 py-3 text-xs font-semibold text-blue-700 whitespace-nowrap">
                            {pax.isContactPerson ? pax.contactPhone || "—" : "—"}
                          </td>
                          <td className="px-4 py-3 text-xs text-slate-600">
                            {pax.specialNote || "—"}
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              {vm.passengersData.totalPages > 1 ? (
                <div className="flex items-center justify-between pt-2 text-xs">
                  <span className="text-slate-600">
                    Trang <strong>{vm.passengersData.page}</strong> /{" "}
                    <strong>{vm.passengersData.totalPages}</strong>
                  </span>
                  <div className="flex gap-2">
                    <button
                      type="button"
                      disabled={vm.paxPage <= 1 || vm.paxLoading}
                      onClick={() => vm.setPaxPage((p) => Math.max(1, p - 1))}
                      className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
                    >
                      Trang trước
                    </button>
                    <button
                      type="button"
                      disabled={vm.paxPage >= vm.passengersData.totalPages || vm.paxLoading}
                      onClick={() => vm.setPaxPage((p) => p + 1)}
                      className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
                    >
                      Trang sau
                    </button>
                  </div>
                </div>
              ) : null}
            </>
          ) : null}
        </section>
      ) : null}
    </div>
  );
}
