"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useMemo, useState } from "react";
import {
  BOOKING_STATUS_META,
  formatVnd,
  PAYMENT_METHODS,
  PAYMENT_STATUS_META,
} from "../services/customer.mock";
import type { PaymentMethodCode, PaymentStatus } from "../types/customer.types";
import { useCustomerContext } from "./CustomerContext";
import {
  BookingFlowStepper,
  CustomerConfirmModal,
  CustomerEmptyState,
  CustomerStatusBadge,
} from "./CustomerUiPrimitives";

type SimulatedOutcome = Exclude<PaymentStatus, "CHO_THANH_TOAN">;

export function CustomerPaymentScreen() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const bookingParam = searchParams.get("booking") || "";

  const { myBookings, getOwnedBookingByCode, simulatePayment } = useCustomerContext();

  const resolved = useMemo(() => {
    if (bookingParam) {
      return getOwnedBookingByCode(bookingParam);
    }
    const fallback =
      myBookings.find((b) => b.bookingStatus === "CHO_THANH_TOAN") ?? myBookings[0] ?? null;
    return { booking: fallback, isForbiddenOtherAccount: false };
  }, [bookingParam, getOwnedBookingByCode, myBookings]);

  const booking = resolved.booking;

  const [selectedMethod, setSelectedMethod] = useState<PaymentMethodCode>("VNPAY_QR");
  const [simulatedOutcome, setSimulatedOutcome] = useState<SimulatedOutcome>("THANH_CONG");
  const [confirmOpen, setConfirmOpen] = useState(false);
  const [isProcessing, setIsProcessing] = useState(false);

  if (resolved.isForbiddenOtherAccount) {
    return (
      <div className="max-w-4xl mx-auto px-4 py-12">
        <CustomerEmptyState
          title="Không có quyền truy cập đơn đặt này"
          description="Khách hàng chỉ được xem và thanh toán các đơn đặt thuộc tài khoản của chính mình."
          action={
            <Link
              href="/customer/my-bookings"
              className="rounded-xl bg-blue-600 px-4 py-2 text-sm font-bold text-white hover:bg-blue-700"
            >
              Về Đơn đặt của tôi
            </Link>
          }
        />
      </div>
    );
  }

  if (!booking) {
    return (
      <div className="max-w-4xl mx-auto px-4 py-12">
        <CustomerEmptyState
          title="Chưa có đơn đặt cần thanh toán"
          description="Hãy chọn một chương trình Tour và tạo đơn đặt trước khi chuyển sang bước thanh toán."
          action={
            <Link
              href="/customer/tours"
              className="rounded-xl bg-blue-600 px-4 py-2 text-sm font-bold text-white hover:bg-blue-700"
            >
              Khám phá danh sách Tour
            </Link>
          }
        />
      </div>
    );
  }

  const bookingMeta = BOOKING_STATUS_META[booking.bookingStatus];
  const paymentMeta = PAYMENT_STATUS_META[booking.paymentStatus];
  const alreadyPaid = booking.paymentStatus === "THANH_CONG";

  const handleConfirmPayment = () => {
    setConfirmOpen(false);
    setIsProcessing(true);
    window.setTimeout(() => {
      const updated = simulatePayment(booking.bookingCode, selectedMethod, simulatedOutcome);
      setIsProcessing(false);
      if (updated) {
        router.push(`/customer/booking-result?booking=${encodeURIComponent(updated.bookingCode)}`);
      }
    }, 350);
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-6 sm:py-8 space-y-6">
      <BookingFlowStepper currentStep={3} />

      <div>
        <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">
          DPVWEBUserThanhToan • THANH TOÁN MÔ PHỎNG
        </p>
        <h1 className="text-2xl sm:text-3xl font-bold text-slate-900">Thanh Toán Đơn Đặt Tour</h1>
      </div>

      {/* Mandatory Simulation Disclaimer */}
      <div
        role="note"
        className="rounded-2xl border border-amber-200 bg-amber-50 px-4 py-3 text-xs sm:text-sm text-amber-950 leading-relaxed"
      >
        <strong>Chế độ mô phỏng thanh toán (UI Template):</strong> Không kết nối cổng thanh toán thật và không phát sinh
        giao dịch trừ tiền thật. Số tiền cuối cùng và xác nhận giao dịch sẽ do Backend xác thực qua callback provider ở
        giai đoạn tích hợp.
      </div>

      {alreadyPaid ? (
        <div className="rounded-2xl border border-emerald-200 bg-emerald-50 p-5 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
          <div>
            <p className="text-sm font-bold text-emerald-900">
              Đơn đặt {booking.bookingCode} đã ghi nhận trạng thái Thanh toán thành công (Mô phỏng).
            </p>
            <p className="text-xs text-emerald-800 mt-0.5">
              Mã đối soát: {booking.paymentRef ?? "—"} • Không tạo giao dịch thanh toán trùng lặp.
            </p>
          </div>
          <Link
            href={`/customer/my-bookings/${booking.bookingCode}`}
            className="shrink-0 rounded-xl bg-emerald-700 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-emerald-800"
          >
            Xem chi tiết đơn →
          </Link>
        </div>
      ) : null}

      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6">
        {/* Left 7 cols: Methods & Simulated Outcome Selector */}
        <div className="lg:col-span-7 space-y-5">
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3.5">
            <h2 className="text-base font-bold text-slate-900">1. Chọn Phương Thức Thanh Toán (Mô phỏng)</h2>
            <div className="space-y-2.5">
              {PAYMENT_METHODS.map((method) => {
                const active = selectedMethod === method.code;
                return (
                  <label
                    key={method.code}
                    className={`block rounded-2xl border p-4 cursor-pointer transition-colors ${
                      active
                        ? "border-blue-600 bg-blue-50/40 ring-1 ring-blue-600"
                        : "border-slate-200 bg-white hover:border-slate-300"
                    }`}
                  >
                    <div className="flex items-start gap-3">
                      <input
                        type="radio"
                        name="payment-method"
                        value={method.code}
                        checked={active}
                        onChange={() => setSelectedMethod(method.code)}
                        className="mt-1 h-4 w-4 text-blue-600"
                      />
                      <div className="min-w-0 flex-1">
                        <div className="flex flex-wrap items-center justify-between gap-2">
                          <span className="text-sm font-bold text-slate-900">{method.name}</span>
                          <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-[11px] font-bold text-slate-700">
                            {method.badge}
                          </span>
                        </div>
                        <p className="mt-1 text-xs text-slate-500 leading-relaxed">{method.description}</p>

                        {active && method.code === "VNPAY_QR" ? (
                          <div className="mt-3 rounded-xl border border-blue-200 bg-white p-3.5 flex flex-col sm:flex-row items-center gap-3.5">
                            <div className="flex h-24 w-24 shrink-0 items-center justify-center rounded-xl border-2 border-dashed border-blue-300 bg-blue-50 text-center text-[11px] font-bold text-blue-800 p-2">
                              QR MÔ PHỎNG
                              <br />
                              {booking.bookingCode}
                            </div>
                            <div className="text-xs text-slate-600 space-y-1">
                              <p className="font-bold text-slate-900">Minh họa quét mã VNPAY-QR</p>
                              <p>Số tiền hiển thị theo Mock Data: <strong>{formatVnd(booking.estimatedTotal)}</strong></p>
                              <p className="text-[11px] text-slate-400">
                                Đây là mã minh họa giao diện, không dùng để chuyển tiền thật.
                              </p>
                            </div>
                          </div>
                        ) : null}
                      </div>
                    </div>
                  </label>
                );
              })}
            </div>
          </section>

          {/* Simulated Outcome Switcher (for UI Template QA) */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
            <div>
              <h2 className="text-sm sm:text-base font-bold text-slate-900">
                2. Kịch Bản Trạng Thái Giao Dịch Mô Phỏng (Kiểm thử UI)
              </h2>
              <p className="text-xs text-slate-500 mt-0.5">
                Chọn kết quả phản hồi giả lập để kiểm tra các trạng thái hiển thị ở màn hình Kết quả đặt Tour.
              </p>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-2.5">
              {(
                [
                  {
                    key: "THANH_CONG",
                    title: "Thành công (THANH_CONG)",
                    desc: "Payment = THANH_CONG, Booking = DA_XAC_NHAN",
                  },
                  {
                    key: "DANG_XU_LY",
                    title: "Đang chờ xử lý (DANG_XU_LY)",
                    desc: "Payment = DANG_XU_LY, Booking = CHO_THANH_TOAN",
                  },
                  {
                    key: "THAT_BAI",
                    title: "Thất bại (THAT_BAI)",
                    desc: "Payment = THAT_BAI, Booking = CHO_THANH_TOAN",
                  },
                ] as const
              ).map((opt) => {
                const active = simulatedOutcome === opt.key;
                return (
                  <button
                    key={opt.key}
                    type="button"
                    onClick={() => setSimulatedOutcome(opt.key)}
                    className={`rounded-xl border p-3 text-left transition-colors ${
                      active
                        ? "border-blue-600 bg-blue-50 text-blue-950 ring-1 ring-blue-600"
                        : "border-slate-200 bg-slate-50/70 text-slate-700 hover:bg-white"
                    }`}
                  >
                    <p className="text-xs font-bold">{opt.title}</p>
                    <p className="mt-1 text-[11px] text-slate-500 leading-relaxed">{opt.desc}</p>
                  </button>
                );
              })}
            </div>
          </section>
        </div>

        {/* Right 5 cols: Order Summary */}
        <aside className="lg:col-span-5">
          <div className="sticky top-20 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm space-y-4">
            <div className="space-y-2 pb-3 border-b border-slate-100">
              <div className="flex flex-wrap items-center justify-between gap-2">
                <span className="text-xs font-bold text-blue-700">MÃ ĐƠN: {booking.bookingCode}</span>
                <span className="text-xs text-slate-400">{booking.createdAt}</span>
              </div>
              <h3 className="text-base font-bold text-slate-900 leading-snug">{booking.tourName}</h3>
              <div className="flex flex-wrap gap-1.5 pt-1">
                <CustomerStatusBadge label={`Booking: ${bookingMeta.label}`} tone={bookingMeta.tone} />
                <CustomerStatusBadge label={`Thanh toán: ${paymentMeta.label}`} tone={paymentMeta.tone} />
              </div>
            </div>

            <div className="space-y-1.5 text-xs text-slate-600">
              <p>
                Đợt khởi hành: <strong className="text-slate-900">{booking.departureCode}</strong> ({booking.startDate} –{" "}
                {booking.endDate})
              </p>
              <p>
                Người liên hệ: <strong className="text-slate-900">{booking.contactName}</strong> • {booking.contactPhone}
              </p>
              <p>
                Số hành khách: <strong className="text-slate-900">{booking.passengers.length} khách</strong> (
                {booking.adultCount} người lớn
                {booking.childCount > 0 ? `, ${booking.childCount} trẻ em` : ""}
                {booking.infantCount > 0 ? `, ${booking.infantCount} em bé` : ""})
              </p>
            </div>

            {/* Mock Breakdown (NO VAT) */}
            <div className="pt-3 border-t border-slate-100 space-y-2 text-xs">
              {booking.adultCount > 0 ? (
                <div className="flex justify-between">
                  <span className="text-slate-600">
                    Người lớn ({booking.adultCount} × {formatVnd(booking.adultUnitPrice)})
                  </span>
                  <span className="font-semibold text-slate-900">
                    {formatVnd(booking.adultCount * booking.adultUnitPrice)}
                  </span>
                </div>
              ) : null}
              {booking.childCount > 0 ? (
                <div className="flex justify-between">
                  <span className="text-slate-600">
                    Trẻ em ({booking.childCount} × {formatVnd(booking.childUnitPrice)})
                  </span>
                  <span className="font-semibold text-slate-900">
                    {formatVnd(booking.childCount * booking.childUnitPrice)}
                  </span>
                </div>
              ) : null}
              {booking.infantCount > 0 ? (
                <div className="flex justify-between">
                  <span className="text-slate-600">
                    Em bé ({booking.infantCount} × {formatVnd(booking.infantUnitPrice)})
                  </span>
                  <span className="font-semibold text-slate-900">
                    {formatVnd(booking.infantCount * booking.infantUnitPrice)}
                  </span>
                </div>
              ) : null}

              <div className="pt-2.5 border-t border-slate-100 flex items-end justify-between gap-2">
                <span className="text-xs font-bold text-slate-800">Số tiền thanh toán (Mock Data):</span>
                <span className="text-xl font-bold text-blue-700">{formatVnd(booking.estimatedTotal)}</span>
              </div>
            </div>

            <button
              type="button"
              disabled={alreadyPaid || isProcessing}
              onClick={() => setConfirmOpen(true)}
              className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
            >
              {isProcessing
                ? "Đang xử lý giao dịch mô phỏng..."
                : alreadyPaid
                  ? "Đơn đã thanh toán (Mô phỏng)"
                  : `Xác nhận thanh toán mô phỏng (${formatVnd(booking.estimatedTotal)})`}
            </button>

            <Link
              href={`/customer/my-bookings/${booking.bookingCode}`}
              className="block text-center text-xs font-semibold text-slate-500 hover:text-blue-700"
            >
              Xem chi tiết đơn đặt này →
            </Link>
          </div>
        </aside>
      </div>

      <CustomerConfirmModal
        open={confirmOpen}
        title="Xác nhận thực hiện Thanh toán mô phỏng"
        description={`Bạn sắp chạy kịch bản thanh toán mô phỏng (${simulatedOutcome}) qua phương thức ${selectedMethod} cho đơn ${booking.bookingCode} (${formatVnd(booking.estimatedTotal)}). Không có giao dịch tiền thật nào được thực hiện.`}
        confirmLabel="Thực hiện mô phỏng"
        tone={simulatedOutcome === "THAT_BAI" ? "WARNING" : "INFO"}
        onConfirm={handleConfirmPayment}
        onCancel={() => setConfirmOpen(false)}
      />
    </div>
  );
}
