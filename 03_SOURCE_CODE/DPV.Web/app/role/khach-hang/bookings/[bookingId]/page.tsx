"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useCallback, useEffect, useMemo, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import {
  cancelMyBookingApi,
  fetchBookingCancellationPreviewApi,
  fetchBookingInvoiceApi,
  fetchMyBookingDetailApi,
  formatVnd,
  simulateBookingPaymentApi,
  type BookingCancellationPreviewDto,
} from "@/features/customer/services/customer-api.service";
import type { BookingDto, BookingInvoiceDto } from "@/features/customer/types/customer-api.types";

function QrVerificationMatrix({ payload }: { payload: string }) {
  const cells = useMemo(() => {
    const size = 21;
    const matrix: boolean[] = Array(size * size).fill(false);

    const drawFinder = (r0: number, c0: number) => {
      for (let r = 0; r < 7; r++) {
        for (let c = 0; c < 7; c++) {
          const isOuter = r === 0 || r === 6 || c === 0 || c === 6;
          const isInner = r >= 2 && r <= 4 && c >= 2 && c <= 4;
          matrix[(r0 + r) * size + (c0 + c)] = isOuter || isInner;
        }
      }
    };

    drawFinder(0, 0);
    drawFinder(0, size - 7);
    drawFinder(size - 7, 0);

    let hash = 2166136261;
    for (let i = 0; i < payload.length; i++) {
      hash ^= payload.charCodeAt(i);
      hash = Math.imul(hash, 16777619);
    }

    for (let r = 0; r < size; r++) {
      for (let c = 0; c < size; c++) {
        const inTopLeft = r < 8 && c < 8;
        const inTopRight = r < 8 && c >= size - 8;
        const inBottomLeft = r >= size - 8 && c < 8;
        if (inTopLeft || inTopRight || inBottomLeft) continue;
        hash ^= (r * 31 + c * 17) & 0xff;
        hash = Math.imul(hash, 16777619);
        matrix[r * size + c] = (hash >>> 24) % 2 === 0;
      }
    }
    return matrix;
  }, [payload]);

  return (
    <svg
      viewBox="0 0 21 21"
      className="h-28 w-28 shrink-0 rounded-xl border border-slate-200 bg-white p-2 shadow-2xs"
      role="img"
      aria-label={`Mã QR hóa đơn ${payload}`}
    >
      {cells.map((filled, idx) =>
        filled ? (
          <rect
            key={idx}
            x={idx % 21}
            y={Math.floor(idx / 21)}
            width={1}
            height={1}
            fill="#0f172a"
          />
        ) : null
      )}
    </svg>
  );
}

export default function KhachHangBookingDetailPage() {
  const params = useParams<{ bookingId: string }>();
  const { showToast } = useToast();
  const bookingId = params?.bookingId ?? "";

  const [booking, setBooking] = useState<BookingDto | null>(null);
  const [invoice, setInvoice] = useState<BookingInvoiceDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [paying, setPaying] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const [cancelModalOpen, setCancelModalOpen] = useState(false);
  const [cancelPreview, setCancelPreview] = useState<BookingCancellationPreviewDto | null>(null);
  const [loadingPreview, setLoadingPreview] = useState(false);
  const [cancelReason, setCancelReason] = useState("");
  const [cancelling, setCancelling] = useState(false);
  const [cancelError, setCancelError] = useState<string | null>(null);

  const load = useCallback(async () => {
    if (!bookingId) return;
    setLoading(true);
    setError(null);
    try {
      const detail = await fetchMyBookingDetailApi(bookingId);
      setBooking(detail);
      if (
        detail.status === "DA_THANH_TOAN" ||
        detail.status === "DA_XAC_NHAN" ||
        detail.status === "HOAN_THANH"
      ) {
        const inv = await fetchBookingInvoiceApi(bookingId);
        setInvoice(inv);
      } else {
        setInvoice(null);
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Không thể tải chi tiết đơn đặt tour.");
    } finally {
      setLoading(false);
    }
  }, [bookingId]);

  useEffect(() => {
    if (!bookingId) return;
    let active = true;
    fetchMyBookingDetailApi(bookingId)
      .then(async (detail) => {
        if (!active) return;
        setBooking(detail);
        if (
          detail.status === "DA_THANH_TOAN" ||
          detail.status === "DA_XAC_NHAN" ||
          detail.status === "HOAN_THANH"
        ) {
          const inv = await fetchBookingInvoiceApi(bookingId);
          if (active) setInvoice(inv);
        } else {
          setInvoice(null);
        }
      })
      .catch((err: unknown) => {
        if (active) setError(err instanceof Error ? err.message : "Không thể tải chi tiết đơn đặt tour.");
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [bookingId]);

  async function handleSimulatePayment(outcome: "THANH_CONG" | "THAT_BAI") {
    if (!booking) return;
    setPaying(true);
    setError(null);
    setNotice(null);
    try {
      const idempotencyKey = `SIM-${booking.id}-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
      const tx = await simulateBookingPaymentApi(booking.id, {
        paymentMethod: "CHUYEN_KHOAN_QR_MO_PHONG",
        outcome,
        idempotencyKey,
      });
      const msg =
        outcome === "THANH_CONG"
          ? `Thanh toán thành công! Mã giao dịch: ${tx.transactionCode}`
          : `Giao dịch không thành công (${tx.transactionCode}). Bạn có thể thử lại.`;
      setNotice(msg);
      showToast({
        variant: outcome === "THANH_CONG" ? "success" : "error",
        title: outcome === "THANH_CONG" ? "Thanh toán thành công" : "Thanh toán thất bại",
        description: msg,
      });
      await load();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : "Thanh toán thất bại.";
      setError(errMsg);
      showToast({ variant: "error", title: "Lỗi thanh toán", description: errMsg });
    } finally {
      setPaying(false);
    }
  }

  async function handleOpenCancelModal() {
    if (!booking) return;
    setCancelModalOpen(true);
    setLoadingPreview(true);
    setCancelError(null);
    setCancelReason("");
    try {
      const preview = await fetchBookingCancellationPreviewApi(booking.id);
      setCancelPreview(preview);
    } catch (err: unknown) {
      setCancelError(err instanceof Error ? err.message : "Không thể kiểm tra điều kiện hủy tour.");
    } finally {
      setLoadingPreview(false);
    }
  }

  async function handleConfirmCancel() {
    if (!booking || !cancelPreview?.canCancel) return;
    const trimmed = cancelReason.trim();
    if (trimmed.length < 3) {
      setCancelError("Vui lòng nhập lý do hủy tour (tối thiểu 3 ký tự).");
      return;
    }
    setCancelling(true);
    setCancelError(null);
    try {
      const res = await cancelMyBookingApi(booking.id, trimmed);
      setCancelModalOpen(false);
      const summary =
        res.refundAmount > 0
          ? `Đã hủy đơn ${res.bookingCode}. Tiền hoàn dự kiến: ${formatVnd(res.refundAmount)} (${res.refundPercent}%).`
          : `Đã hủy đơn ${res.bookingCode} thành công.`;
      setNotice(summary);
      showToast({ variant: "success", title: "Đã hủy tour thành công", description: summary });
      await load();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : "Không thể hủy đơn đặt tour.";
      setCancelError(msg);
      showToast({ variant: "error", title: "Hủy tour thất bại", description: msg });
    } finally {
      setCancelling(false);
    }
  }

  if (loading) {
    return (
      <div className="space-y-4">
        <div className="dpv-skeleton h-40 rounded-2xl border border-slate-200" />
        <div className="dpv-skeleton h-52 rounded-2xl border border-slate-200" />
      </div>
    );
  }

  if (error && !booking) {
    return (
      <div className="p-6 rounded-2xl bg-white border border-red-200 text-red-700 space-y-3">
        <p>{error}</p>
        <Link href="/role/khach-hang/bookings" className="text-sm underline text-slate-700">
          ← Quay lại danh sách booking
        </Link>
      </div>
    );
  }
  if (!booking) return null;

  return (
    <div className="space-y-6 dpv-fade-up">
      <Link
        href="/role/khach-hang/bookings"
        className="text-sm font-semibold text-emerald-700 hover:underline print:hidden"
      >
        ← Quay lại Booking của tôi
      </Link>

      {error ? <div className="dpv-fade-up p-4 rounded-xl bg-red-50 text-red-700 text-sm">{error}</div> : null}
      {notice ? <div className="dpv-fade-up p-4 rounded-xl bg-emerald-50 text-emerald-800 text-sm font-medium">{notice}</div> : null}

      <div className="bg-white rounded-2xl border border-slate-200 p-6 space-y-4 shadow-2xs">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <h1 className="text-2xl font-bold text-slate-900">Đơn đặt tour {booking.code}</h1>
            <p className="text-xs text-slate-500">
              Đặt lúc: {new Date(booking.bookedAtUtc).toLocaleString("vi-VN")} • {booking.totalGuests} hành khách
            </p>
          </div>
          <div className="text-right">
            <div className="text-xs text-slate-500">Tổng thanh toán</div>
            <div className="text-xl font-bold text-emerald-700">{formatVnd(booking.totalAmount)}</div>
          </div>
        </div>

        <div className="flex flex-wrap items-center justify-between gap-2 text-xs">
          <div className="flex flex-wrap gap-2">
            <span className="px-2.5 py-1 rounded-full bg-slate-100 font-semibold">
              Trạng thái: {booking.status}
            </span>
            <span className="px-2.5 py-1 rounded-full bg-emerald-50 text-emerald-700 font-semibold border border-emerald-200">
              Thanh toán: {booking.paymentStatus}
            </span>
          </div>

          {booking.status === "CHO_THANH_TOAN" ||
          booking.status === "DA_THANH_TOAN" ||
          booking.status === "DA_XAC_NHAN" ? (
            <button
              type="button"
              onClick={() => void handleOpenCancelModal()}
              className="dpv-btn rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-1.5 text-xs font-bold text-rose-700 hover:bg-rose-100 cursor-pointer print:hidden"
            >
              Hủy tour (trước 36 giờ)
            </button>
          ) : null}
        </div>

        <div className="space-y-2">
          <h2 className="font-semibold text-slate-900">Danh sách hành khách ({booking.passengers.length})</h2>
          <div className="divide-y divide-slate-100 border border-slate-200 rounded-xl overflow-hidden">
            {booking.passengers.map((p) => (
              <div key={p.id} className="dpv-row-hover p-3 flex flex-wrap items-center justify-between gap-2 text-sm">
                <div>
                  <strong>{p.fullName}</strong> ({p.passengerType})
                  {p.isContactPerson ? (
                    <span className="ml-2 text-xs px-2 py-0.5 rounded-full bg-emerald-50 text-emerald-700 font-semibold">
                      Người liên hệ
                    </span>
                  ) : null}
                </div>
                <div className="text-xs text-slate-500">
                  {p.phone ? `SĐT: ${p.phone}` : ""}{" "}
                  {p.documentNumber ? `• Giấy tờ: ${p.documentNumber}` : ""}
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {booking.status === "CHO_THANH_TOAN" ? (
        <div className="bg-white rounded-2xl border border-amber-200 p-6 space-y-4 shadow-2xs print:hidden">
          <h2 className="text-lg font-bold text-slate-900">Thanh toán trực tuyến mô phỏng</h2>
          <p className="text-sm text-slate-600">
            Môi trường demo không trừ tiền thật và không lưu thẻ ngân hàng. Khi xác nhận, giao dịch
            sẽ được ghi nhận đồng bộ vào hệ thống và cấp phiếu xác nhận có mã QR.
          </p>
          <div className="flex flex-col sm:flex-row items-center gap-4 rounded-xl bg-slate-50 border border-dashed border-slate-300 p-4">
            <QrVerificationMatrix payload={`DPV-PAY-SIM|${booking.code}|${booking.totalAmount}`} />
            <div className="space-y-1 text-xs font-mono text-slate-700 break-all">
              <p className="font-sans font-bold text-sm text-slate-900">Quét QR chuyển khoản mô phỏng</p>
              <p>BOOKING: {booking.code}</p>
              <p>SỐ TIỀN: {formatVnd(booking.totalAmount)}</p>
            </div>
          </div>
          <div className="flex flex-wrap gap-3">
            <button
              type="button"
              disabled={paying}
              onClick={() => void handleSimulatePayment("THANH_CONG")}
              className="dpv-btn px-5 py-2.5 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700 disabled:opacity-50"
            >
              {paying ? "Đang xử lý..." : "✓ Mô phỏng Thanh toán THÀNH CÔNG"}
            </button>
            <button
              type="button"
              disabled={paying}
              onClick={() => void handleSimulatePayment("THAT_BAI")}
              className="dpv-btn px-5 py-2.5 rounded-xl border border-red-300 text-red-700 text-sm font-semibold hover:bg-red-50 disabled:opacity-50"
            >
              ✕ Mô phỏng Thanh toán THẤT BẠI
            </button>
          </div>
        </div>
      ) : null}

      {invoice ? (
        <div className="dpv-fade-up bg-white rounded-2xl border border-emerald-200 p-6 space-y-5 shadow-xs">
          <div className="flex items-center justify-between gap-4">
            <div>
              <h2 className="text-lg font-bold text-emerald-800">
                Hóa đơn &amp; Phiếu xác nhận điện tử
              </h2>
              <p className="text-xs text-slate-500">
                Đã thanh toán và ghi nhận chính thức trên hệ thống DPV TourDuLich
              </p>
            </div>
            <button
              type="button"
              onClick={() => window.print()}
              className="dpv-btn px-4 py-2 rounded-xl bg-slate-900 text-white text-xs font-semibold hover:bg-slate-800 print:hidden"
            >
              🖨 In hóa đơn
            </button>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-sm bg-slate-50/70 rounded-xl p-4 border border-slate-100">
            <div>
              Mã Booking: <strong>{invoice.bookingCode}</strong>
            </div>
            <div>
              Mã giao dịch: <strong>{invoice.transactionCode ?? "—"}</strong>
            </div>
            <div>
              Khách hàng: <strong>{invoice.customerName} ({invoice.customerCode})</strong>
            </div>
            <div>
              Tour: <strong>{invoice.tourName} ({invoice.tourCode})</strong>
            </div>
            <div>
              Đợt khởi hành: <strong>{invoice.departureCode}</strong>
            </div>
            <div>
              Tổng tiền: <strong className="text-emerald-700">{formatVnd(invoice.totalAmount)}</strong>
            </div>
          </div>

          <div className="flex flex-col sm:flex-row items-center gap-4 p-4 rounded-xl bg-slate-50 border border-slate-200">
            <QrVerificationMatrix payload={invoice.qrPayload} />
            <div className="space-y-1 min-w-0 flex-1">
              <div className="text-xs font-bold text-slate-700">Mã QR xác nhận điện tử</div>
              <div className="font-mono text-xs break-all text-slate-600">{invoice.qrPayload}</div>
            </div>
          </div>
        </div>
      ) : null}

      {/* 36-Hour Tiered Cancellation Preview & Confirm Modal */}
      {cancelModalOpen ? (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-xs print:hidden"
          onClick={() => !cancelling && setCancelModalOpen(false)}
        >
          <div
            className="w-full max-w-lg rounded-2xl border border-slate-200 bg-white p-6 shadow-2xl space-y-4"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="text-xs font-bold uppercase tracking-wider text-rose-600">
                  Chính sách hủy tour (Trước 36 giờ)
                </p>
                <h3 className="text-lg font-extrabold text-slate-900">
                  Hủy đơn đặt tour {booking.code}
                </h3>
              </div>
              <button
                type="button"
                disabled={cancelling}
                onClick={() => setCancelModalOpen(false)}
                className="rounded-lg border border-slate-200 px-2.5 py-1 text-xs font-semibold text-slate-600 hover:bg-slate-50 cursor-pointer"
              >
                Đóng
              </button>
            </div>

            {loadingPreview ? (
              <div className="space-y-3 py-4">
                <div className="dpv-skeleton h-16 rounded-xl" />
                <div className="dpv-skeleton h-24 rounded-xl" />
              </div>
            ) : cancelError && !cancelPreview ? (
              <div className="rounded-xl border border-rose-200 bg-rose-50 p-4 text-sm text-rose-700">
                {cancelError}
              </div>
            ) : cancelPreview ? (
              <div className="space-y-4">
                <div className="rounded-xl border border-slate-200 bg-slate-50 p-4 space-y-2 text-xs sm:text-sm">
                  <div className="flex items-center justify-between">
                    <span className="text-slate-600">Giờ khởi hành:</span>
                    <strong className="text-slate-900">
                      {new Date(cancelPreview.departureStartUtc).toLocaleString("vi-VN")}
                    </strong>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-slate-600">Thời gian còn lại:</span>
                    <strong className={cancelPreview.canCancel ? "text-emerald-700" : "text-rose-700"}>
                      {Math.max(0, cancelPreview.hoursBeforeDeparture).toFixed(1)} giờ
                    </strong>
                  </div>
                  <div className="border-t border-slate-200 pt-2">
                    <p className="font-bold text-blue-800">{cancelPreview.tierLabel}</p>
                  </div>
                  <div className="grid grid-cols-2 gap-2 pt-1">
                    <div className="rounded-lg bg-white border border-slate-200 p-2.5">
                      <p className="text-[11px] text-slate-500">Phí hủy ({cancelPreview.feePercent}%)</p>
                      <p className="text-sm font-extrabold text-rose-600">
                        {formatVnd(cancelPreview.feeAmount)}
                      </p>
                    </div>
                    <div className="rounded-lg bg-white border border-slate-200 p-2.5">
                      <p className="text-[11px] text-slate-500">Hoàn lại ({cancelPreview.refundPercent}%)</p>
                      <p className="text-sm font-extrabold text-emerald-700">
                        {formatVnd(cancelPreview.refundAmount)}
                      </p>
                    </div>
                  </div>
                </div>

                {!cancelPreview.canCancel ? (
                  <div className="rounded-xl border border-rose-200 bg-rose-50 p-4 text-xs sm:text-sm font-semibold text-rose-700">
                    ⚠️ {cancelPreview.reasonIfBlocked || "Không thể hủy tour trong vòng 36 giờ trước khởi hành."}
                  </div>
                ) : (
                  <div className="space-y-2">
                    <label className="block text-xs font-bold text-slate-700">
                      Lý do hủy tour *
                    </label>
                    <textarea
                      rows={3}
                      value={cancelReason}
                      onChange={(e) => setCancelReason(e.target.value)}
                      placeholder="Nhập lý do hủy tour (ví dụ: thay đổi lịch trình cá nhân...)"
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm focus:border-rose-500 focus:outline-none"
                    />
                  </div>
                )}

                {cancelError ? (
                  <p className="text-xs font-semibold text-rose-600">{cancelError}</p>
                ) : null}

                <div className="flex items-center justify-end gap-2 pt-2 border-t border-slate-100">
                  <button
                    type="button"
                    disabled={cancelling}
                    onClick={() => setCancelModalOpen(false)}
                    className="rounded-xl border border-slate-300 px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                  >
                    Đóng
                  </button>
                  {cancelPreview.canCancel ? (
                    <button
                      type="button"
                      disabled={cancelling}
                      onClick={() => void handleConfirmCancel()}
                      className="dpv-btn rounded-xl bg-rose-600 px-5 py-2 text-xs font-bold text-white hover:bg-rose-700 disabled:opacity-50 cursor-pointer"
                    >
                      {cancelling ? "Đang xử lý hủy..." : "Xác nhận hủy tour"}
                    </button>
                  ) : null}
                </div>
              </div>
            ) : null}
          </div>
        </div>
      ) : null}
    </div>
  );
}
