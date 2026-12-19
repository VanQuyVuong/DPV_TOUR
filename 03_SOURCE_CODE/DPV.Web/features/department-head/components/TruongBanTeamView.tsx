"use client";

import { useCallback, useState } from "react";
import { useTruongBanAuth } from "./TruongBanAuthContext";
import { useTruongBanQuery } from "../hooks/useTruongBanQuery";
import { fetchDepartmentTeam } from "../services/truong-ban.service";
import { DepartureStatusBadge, formatUtcDate } from "./TourStatusBadge";
import {
  TruongBanEmptyState,
  TruongBanErrorState,
  TruongBanLoadingSkeleton,
} from "./TruongBanStateViews";
import { TruongBanDeparturePassengersModal } from "./TruongBanDeparturePassengersModal";

function availabilityBadge(status: string): { text: string; cls: string } {
  switch (status) {
    case "DANG_DAN_TOUR":
      return { text: "Đang dẫn tour", cls: "bg-indigo-50 text-indigo-700 border-indigo-200" };
    case "CO_LICH_SAP_TOI":
      return { text: "Có lịch sắp tới", cls: "bg-amber-50 text-amber-700 border-amber-200" };
    default:
      return { text: "Sẵn sàng nhận tour", cls: "bg-emerald-50 text-emerald-700 border-emerald-200" };
  }
}

export function TruongBanTeamView() {
  const { accessToken } = useTruongBanAuth();
  const [selectedDepartureId, setSelectedDepartureId] = useState<string | null>(null);

  const fetcher = useCallback((token: string) => fetchDepartmentTeam(token), []);
  const { data, loading, error, reload } = useTruongBanQuery(
    fetcher,
    "Không thể tải danh sách thành viên phòng ban."
  );

  if (loading) return <TruongBanLoadingSkeleton />;
  if (error) return <TruongBanErrorState message={error.message} onRetry={reload} />;
  if (!data) return null;

  const activeGuidesCount = data.filter((m) => m.availabilityStatus === "DANG_DAN_TOUR").length;
  const readyCount = data.filter((m) => m.availabilityStatus === "SAN_SANG").length;

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Tổng thành viên trong ban</p>
          <p className="mt-2 text-2xl font-bold text-slate-900">{data.length}</p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Đang đi dẫn tour</p>
          <p className="mt-2 text-2xl font-bold text-indigo-700">{activeGuidesCount}</p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Sẵn sàng điều phối</p>
          <p className="mt-2 text-2xl font-bold text-emerald-700">{readyCount}</p>
        </div>
      </div>

      {data.length === 0 ? (
        <TruongBanEmptyState
          title="Chưa có thành viên nào trong phòng ban"
          description="Khi Quản lý tổng phân công nhân sự/HDV vào ban của bạn, trạng thái hoạt động và lịch dẫn tour sẽ hiển thị đầy đủ tại đây."
        />
      ) : (
        <div className="space-y-4">
          {data.map((member) => {
            const avail = availabilityBadge(member.availabilityStatus);
            return (
              <section
                key={`${member.departmentId}-${member.staffProfileId}`}
                className="dpv-card rounded-2xl border border-slate-200 bg-white p-5 space-y-4"
              >
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div className="space-y-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <h3 className="text-base font-bold text-slate-900">{member.fullName}</h3>
                      <span className="rounded bg-slate-100 px-2 py-0.5 font-mono text-xs font-semibold text-slate-700">
                        {member.staffCode}
                      </span>
                      <span className="rounded-full border border-blue-200 bg-blue-50 px-2.5 py-0.5 text-[11px] font-semibold text-blue-700">
                        {member.positionInDepartment === "TRUONG_BAN" ? "Trưởng ban" : "Hướng dẫn viên"}
                      </span>
                    </div>
                    <p className="text-xs text-slate-500">
                      {member.departmentName}
                      {member.phone ? ` • SĐT: ${member.phone}` : ""}
                      {member.email ? ` • ${member.email}` : ""}
                    </p>
                  </div>
                  <span className={`inline-flex rounded-full border px-3 py-1 text-xs font-semibold ${avail.cls}`}>
                    {avail.text}
                  </span>
                </div>

                {/* Member's scheduled departures timeline */}
                <div className="border-t border-slate-100 pt-3">
                  <p className="mb-2.5 text-xs font-bold uppercase tracking-wider text-slate-500">
                    Thời gian & các đợt tour đã sắp xếp ({member.scheduledDepartures.length})
                  </p>
                  {member.scheduledDepartures.length === 0 ? (
                    <p className="text-xs text-slate-400">Chưa có đợt khởi hành nào được phân công.</p>
                  ) : (
                    <div className="grid grid-cols-1 gap-2.5 md:grid-cols-2">
                      {member.scheduledDepartures.map((dep) => (
                        <div
                          key={dep.departureId}
                          className="dpv-row-hover flex items-center justify-between gap-3 rounded-xl border border-slate-200 bg-slate-50/70 px-3.5 py-2.5"
                        >
                          <div className="min-w-0">
                            <p className="text-xs font-bold text-slate-900 truncate">
                              {dep.tourName}
                            </p>
                            <p className="mt-0.5 text-[11px] text-slate-600">
                              <span className="font-mono font-semibold">{dep.departureCode}</span> •{" "}
                              {formatUtcDate(dep.startDateUtc)} → {formatUtcDate(dep.endDateUtc)}
                            </p>
                            <p className="mt-0.5 text-[11px] text-slate-500">
                              Vai trò: <strong>{dep.guideRole}</strong> • Chỗ: {dep.bookedSeats}/{dep.capacity}
                            </p>
                          </div>
                          <div className="flex flex-col items-end gap-1.5 shrink-0">
                            <DepartureStatusBadge status={dep.departureStatus} />
                            <button
                              type="button"
                              onClick={() => setSelectedDepartureId(dep.departureId)}
                              className="text-[11px] font-semibold text-blue-600 hover:underline cursor-pointer"
                            >
                              Xem khách →
                            </button>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              </section>
            );
          })}
        </div>
      )}

      <TruongBanDeparturePassengersModal
        open={Boolean(selectedDepartureId)}
        departureId={selectedDepartureId}
        accessToken={accessToken}
        onClose={() => setSelectedDepartureId(null)}
      />
    </div>
  );
}
