"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import {
  fetchBookingInvoiceApi,
  fetchMyBookingDetailApi,
  formatVnd,
  simulateBookingPaymentApi,
} from "@/features/customer/services/customer-api.service";
import type { BookingDto, BookingInvoiceDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangBookingDetailPage() {
  const params = useParams<{ bookingId: string }>();
  const bookingId = params?.bookingId ?? "";

  const [booking, setBooking] = useState<BookingDto | null>(null);
  const [invoice, setInvoice] = useState<BookingInvoiceDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [paying, setPaying] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);

  const load = useCallback(async () => {
    if (!bookingId) return;
    setLoading(true);
    setError(null);
    try {
      const detail = await fetchMyBookingDetailApi(bookingId);
      setBooking(detail);
      if (detail.status === "DA_THANH_TOAN" || detail.status === "DA_XAC_NHAN" || detail.status === "HOAN_THANH") {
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
        if (detail.status === "DA_THANH_TOAN" || detail.status === "DA_XAC_NHAN" || detail.status === "HOAN_THANH") {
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
      setNotice(
        outcome === "THANH_CONG"
          ? `Thanh toán mô phỏng thành công! Mã giao dịch: ${tx.transactionCode}`
          : `Giao dịch mô phỏng thất bại (${tx.transactionCode}). Bạn có thể thử lại.`
      );
      await load();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Thanh toán mô phỏng thất bại.");
    } finally {
      setPaying(false);
    }
  }

  if (loading) return <div className="py-12 text-center text-slate-500">Đang tải chi tiết booking...</div>;
  if (error && !booking) {
    return (
      <div className="p-6 rounded-xl bg-white border border-red-200 text-red-700 space-y-3">
        <p>{error}</p>
        <Link href="/role/khach-hang/bookings" className="text-sm underline text-slate-700">
          ← Quay lại danh sách booking
        </Link>
      </div>
    );
  }
  if (!booking) return null;

  return (
    <div className="space-y-6">
      <Link href="/role/khach-hang/bookings" className="text-sm text-emerald-700 hover:underline print:hidden">
        ← Quay lại Booking của tôi
      </Link>

      {error ? <div className="p-4 rounded-xl bg-red-50 text-red-700 text-sm">{error}</div> : null}
      {notice ? <div className="p-4 rounded-xl bg-emerald-50 text-emerald-800 text-sm">{notice}</div> : null}

      <div className="bg-white rounded-xl border border-slate-200 p-6 space-y-4">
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

        <div className="flex flex-wrap gap-2 text-xs">
          <span className="px-2.5 py-1 rounded bg-slate-100 font-medium">Trạng thái: {booking.status}</span>
          <span className="px-2.5 py-1 rounded bg-emerald-50 text-emerald-700 font-medium">
            Thanh toán: {booking.paymentStatus}
          </span>
        </div>

        <div className="space-y-2">
          <h2 className="font-semibold text-slate-900">Danh sách hành khách ({booking.passengers.length})</h2>
          <div className="divide-y divide-slate-100 border rounded-lg">
            {booking.passengers.map((p) => (
              <div key={p.id} className="p-3 flex flex-wrap items-center justify-between gap-2 text-sm">
                <div>
                  <strong>{p.fullName}</strong> ({p.passengerType})
                  {p.isContactPerson ? (
                    <span className="ml-2 text-xs px-2 py-0.5 rounded bg-emerald-50 text-emerald-700">
                      Người liên hệ
                    </span>
                  ) : null}
                </div>
                <div className="text-xs text-slate-500">
                  {p.phone ? `SĐT: ${p.phone}` : ""} {p.documentNumber ? `• Giấy tờ: ${p.documentNumber}` : ""}
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {booking.status === "CHO_THANH_TOAN" ? (
        <div className="bg-white rounded-xl border border-amber-200 p-6 space-y-4 print:hidden">
          <h2 className="text-lg font-semibold text-slate-900">Thanh toán mô phỏng (Phương án 3A)</h2>
          <p className="text-sm text-slate-600">
            Môi trường demo không trừ tiền thật và không lưu thông tin ngân hàng thật. Giao dịch sẽ được ghi thật vào
            collection <code>THANH_TOAN</code> và cập nhật <code>BOOKING</code> trong MongoDB Transaction.
          </p>
          <div className="p-4 rounded-lg bg-slate-50 border border-dashed border-slate-300 text-xs font-mono text-slate-700">
            QR MÔ PHỎNG • DPV-PAY-SIM | BOOKING: {booking.code} | AMOUNT: {booking.totalAmount} VND
          </div>
          <div className="flex flex-wrap gap-3">
            <button
              type="button"
              disabled={paying}
              onClick={() => void handleSimulatePayment("THANH_CONG")}
              className="px-5 py-2.5 rounded-lg bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700 disabled:opacity-50"
            >
              {paying ? "Đang xử lý..." : "Mô phỏng Thanh toán THÀNH CÔNG"}
            </button>
            <button
              type="button"
              disabled={paying}
              onClick={() => void handleSimulatePayment("THAT_BAI")}
              className="px-5 py-2.5 rounded-lg border border-red-300 text-red-700 text-sm font-semibold hover:bg-red-50 disabled:opacity-50"
            >
              Mô phỏng Thanh toán THẤT BẠI
            </button>
          </div>
        </div>
      ) : null}

      {invoice ? (
        <div className="bg-white rounded-xl border border-emerald-200 p-6 space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h2 className="text-lg font-bold text-emerald-800">Hóa đơn / Phiếu xác nhận + Mã QR (Phương án 2A)</h2>
              <p className="text-xs text-slate-500">
                Tổng hợp trực tiếp từ BOOKING + HANH_KHACH + THANH_TOAN
              </p>
            </div>
            <button
              type="button"
              onClick={() => window.print()}
              className="px-4 py-2 rounded-lg bg-slate-900 text-white text-xs font-medium print:hidden"
            >
              In hóa đơn
            </button>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-sm">
            <div>Mã Booking: <strong>{invoice.bookingCode}</strong></div>
            <div>Mã giao dịch: <strong>{invoice.transactionCode ?? "—"}</strong></div>
            <div>Khách hàng: <strong>{invoice.customerName} ({invoice.customerCode})</strong></div>
            <div>Tour: <strong>{invoice.tourName} ({invoice.tourCode})</strong></div>
            <div>Đợt khởi hành: <strong>{invoice.departureCode}</strong></div>
            <div>Tổng tiền: <strong className="text-emerald-700">{formatVnd(invoice.totalAmount)}</strong></div>
          </div>

          <div className="p-4 rounded-lg bg-slate-50 border border-slate-200 space-y-1">
            <div className="text-xs font-semibold text-slate-600">Dữ liệu Mã QR xác nhận:</div>
            <div className="font-mono text-xs break-all text-slate-800">{invoice.qrPayload}</div>
          </div>
        </div>
      ) : null}
    </div>
  );
}
