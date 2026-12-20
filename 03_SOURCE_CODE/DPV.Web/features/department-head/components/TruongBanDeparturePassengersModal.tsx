"use client";

import { useEffect, useState } from "react";
import { fetchDepartmentDeparturePassengers } from "../services/truong-ban.service";
import type { DepartmentDeparturePassengersDetailResponse } from "../types/truong-ban.types";
import { DepartureStatusBadge, formatUtcDate, formatVnd } from "./TourStatusBadge";

interface Props {
  open: boolean;
  departureId: string | null;
  accessToken: string;
  onClose: () => void;
}

function passengerTypeLabel(type: string): { text: string; cls: string } {
  switch (type) {
    case "TRE_EM":
      return { text: "Trẻ em", cls: "bg-amber-50 text-amber-700 border-amber-200" };
    case "EM_BE":
      return { text: "Em bé", cls: "bg-pink-50 text-pink-700 border-pink-200" };
    default:
      return { text: "Người lớn", cls: "bg-blue-50 text-blue-700 border-blue-200" };
  }
}

export function TruongBanDeparturePassengersModal({
  open,
  departureId,
  accessToken,
  onClose,
}: Props) {
  const [state, setState] = useState<{
    loadedId: string | null;
    data: DepartmentDeparturePassengersDetailResponse | null;
    error: string | null;
  }>({ loadedId: null, data: null, error: null });

  useEffect(() => {
    if (!open || !departureId) return;
    let cancelled = false;
    fetchDepartmentDeparturePassengers(accessToken, departureId)
      .then((res) => {
        if (!cancelled) setState({ loadedId: departureId, data: res, error: null });
      })
      .catch((err: unknown) => {
        if (!cancelled) {
          setState({
            loadedId: departureId,
            data: null,
            error: err instanceof Error ? err.message : "Không thể tải danh sách hành khách của đợt khởi hành.",
          });
        }
      });
    return () => {
      cancelled = true;
    };
  }, [open, departureId, accessToken]);

  const loading = open && Boolean(departureId) && state.loadedId !== departureId;
  const data = state.loadedId === departureId ? state.data : null;
  const error = state.loadedId === departureId ? state.error : null;

  if (!open || !departureId) return null;

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-xs"
      role="dialog"
      aria-modal="true"
    >
      <div className="dpv-scale-in flex max-h-[90vh] w-full max-w-5xl flex-col overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-start justify-between gap-4 border-b border-slate-200 px-6 py-4">
          <div className="min-w-0">
            <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
              Chi tiết đợt khởi hành & danh sách hành khách
            </p>
            <h2 className="mt-0.5 text-lg font-bold text-slate-900 truncate">
              {data ? `${data.code} — ${data.tourName}` : "Đang tải thông tin đợt..."}
            </h2>
            {data ? (
              <div className="mt-1.5 flex flex-wrap items-center gap-2 text-xs text-slate-600">
                <DepartureStatusBadge status={data.status} />
                <span>
                  {formatUtcDate(data.startDateUtc)} → {formatUtcDate(data.endDateUtc)}
                </span>
                <span>•</span>
                <span>
                  Chỗ: <strong>{data.bookedSeats}/{data.capacity}</strong> (còn {data.availableSeats})
                </span>
                {data.guideNames.length > 0 ? (
                  <>
                    <span>•</span>
                    <span>HDV: <strong>{data.guideNames.join(", ")}</strong></span>
                  </>
                ) : null}
              </div>
            ) : null}
          </div>
          <button
            type="button"
            onClick={onClose}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
          >
            Đóng
          </button>
        </div>

        <div className="flex-1 overflow-y-auto px-6 py-5 space-y-5">
          {loading ? (
            <div className="space-y-3 py-6">
              <div className="dpv-skeleton h-16 rounded-xl" />
              <div className="dpv-skeleton h-32 rounded-xl" />
            </div>
          ) : error ? (
            <div className="rounded-xl border border-rose-200 bg-rose-50 p-4 text-sm text-rose-700">
              {error}
            </div>
          ) : data ? (
            <>
              {/* Pricing & Guest Breakdown */}
              <div className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-6">
                <div className="rounded-xl border border-slate-200 bg-slate-50/80 p-3">
                  <p className="text-[11px] font-semibold uppercase text-slate-500">Người lớn</p>
                  <p className="mt-1 text-lg font-bold text-blue-700">{data.totalAdults} khách</p>
                  <p className="text-[11px] text-slate-600">{formatVnd(data.adultPrice)}/vé</p>
                </div>
                <div className="rounded-xl border border-slate-200 bg-slate-50/80 p-3">
                  <p className="text-[11px] font-semibold uppercase text-slate-500">Trẻ em</p>
                  <p className="mt-1 text-lg font-bold text-amber-700">{data.totalChildren} khách</p>
                  <p className="text-[11px] text-slate-600">
                    {data.childPrice != null ? `${formatVnd(data.childPrice)}/vé` : "Chưa đặt giá"}
                  </p>
                </div>
                <div className="rounded-xl border border-slate-200 bg-slate-50/80 p-3">
                  <p className="text-[11px] font-semibold uppercase text-slate-500">Em bé</p>
                  <p className="mt-1 text-lg font-bold text-pink-700">{data.totalInfants} khách</p>
                  <p className="text-[11px] text-slate-600">
                    {data.infantPrice != null ? `${formatVnd(data.infantPrice)}/vé` : "Miễn phí / 0 ₫"}
                  </p>
                </div>
                <div className="rounded-xl border border-slate-200 bg-slate-50/80 p-3">
                  <p className="text-[11px] font-semibold uppercase text-slate-500">Tổng khách</p>
                  <p className="mt-1 text-lg font-bold text-slate-900">{data.totalGuests}</p>
                  <p className="text-[11px] text-slate-600">{data.totalBookings} booking</p>
                </div>
                <div className="col-span-2 rounded-xl border border-emerald-200 bg-emerald-50/70 p-3">
                  <p className="text-[11px] font-semibold uppercase text-emerald-700">Tổng doanh thu đợt</p>
                  <p className="mt-1 text-xl font-bold text-emerald-800">{formatVnd(data.totalRevenue)}</p>
                  <p className="text-[11px] text-emerald-700">Tính trên các booking hợp lệ (trừ hủy / hết hạn)</p>
                </div>
              </div>

              {/* Bookings & Passengers List */}
              {data.bookings.length === 0 ? (
                <div className="rounded-2xl border border-dashed border-slate-300 bg-slate-50 p-8 text-center">
                  <p className="text-sm font-semibold text-slate-700">Chưa có khách hàng đặt chỗ cho đợt khởi hành này.</p>
                  <p className="mt-1 text-xs text-slate-500">
                    Khi khách hàng đặt tour trên đợt {data.code}, thông tin từng hành khách và giá vé sẽ hiển thị đầy đủ tại đây.
                  </p>
                </div>
              ) : (
                <div className="space-y-4">
                  {data.bookings.map((booking) => (
                    <div
                      key={booking.bookingId}
                      className="overflow-hidden rounded-2xl border border-slate-200 bg-white"
                    >
                      <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 bg-slate-50/90 px-4 py-3">
                        <div className="flex flex-wrap items-center gap-2 text-xs">
                          <span className="font-mono font-bold text-slate-900">{booking.bookingCode}</span>
                          <span className="rounded-full border border-slate-200 bg-white px-2 py-0.5 font-semibold text-slate-700">
                            {booking.status}
                          </span>
                          <span className="rounded-full border border-emerald-200 bg-emerald-50 px-2 py-0.5 font-semibold text-emerald-700">
                            TT: {booking.paymentStatus}
                          </span>
                          <span className="text-slate-500">Đặt lúc {formatUtcDate(booking.bookedAtUtc)}</span>
                        </div>
                        <div className="flex flex-wrap items-center gap-3 text-xs">
                          <span className="text-slate-600">
                            {booking.adultCount} NL • {booking.childCount} TE • {booking.infantCount} EB
                          </span>
                          <span className="font-bold text-emerald-700">{formatVnd(booking.totalAmount)}</span>
                        </div>
                      </div>

                      {booking.passengers.length === 0 ? (
                        <p className="px-4 py-3 text-xs text-slate-500">Chưa có chi tiết danh sách hành khách.</p>
                      ) : (
                        <div className="overflow-x-auto">
                          <table className="w-full text-left text-xs">
                            <thead className="border-b border-slate-100 text-[11px] uppercase text-slate-500">
                              <tr>
                                <th className="px-4 py-2 font-semibold">Hành khách</th>
                                <th className="px-4 py-2 font-semibold">Phân loại</th>
                                <th className="px-4 py-2 font-semibold">Giới tính / Ngày sinh</th>
                                <th className="px-4 py-2 font-semibold">Giấy tờ / Liên hệ</th>
                                <th className="px-4 py-2 text-right font-semibold">Giá vé</th>
                              </tr>
                            </thead>
                            <tbody className="divide-y divide-slate-100">
                              {booking.passengers.map((p) => {
                                const badge = passengerTypeLabel(p.passengerType);
                                return (
                                  <tr key={p.passengerId} className="hover:bg-slate-50/80">
                                    <td className="px-4 py-2.5 font-semibold text-slate-900">
                                      {p.fullName}
                                      {p.isContact ? (
                                        <span className="ml-1.5 rounded bg-blue-100 px-1.5 py-0.5 text-[10px] font-bold text-blue-700">
                                          Liên hệ
                                        </span>
                                      ) : null}
                                    </td>
                                    <td className="px-4 py-2.5">
                                      <span className={`inline-flex rounded-full border px-2 py-0.5 text-[11px] font-semibold ${badge.cls}`}>
                                        {badge.text}
                                      </span>
                                    </td>
                                    <td className="px-4 py-2.5 text-slate-600">
                                      {[p.gender, p.birthDateUtc ? formatUtcDate(p.birthDateUtc) : null]
                                        .filter(Boolean)
                                        .join(" • ") || "—"}
                                    </td>
                                    <td className="px-4 py-2.5 text-slate-600">
                                      <div>{p.documentNumber || "—"}</div>
                                      <div className="text-[11px] text-slate-500">
                                        {[p.phone, p.email].filter(Boolean).join(" • ")}
                                      </div>
                                    </td>
                                    <td className="px-4 py-2.5 text-right font-semibold text-slate-900">
                                      {formatVnd(p.ticketPrice)}
                                    </td>
                                  </tr>
                                );
                              })}
                            </tbody>
                          </table>
                        </div>
                      )}
                    </div>
                  ))}
                </div>
              )}
            </>
          ) : null}
        </div>
      </div>
    </div>
  );
}
