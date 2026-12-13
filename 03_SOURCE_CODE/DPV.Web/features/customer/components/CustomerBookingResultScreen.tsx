"use client";

import Link from "next/link";
import { useSearchParams } from "next/navigation";
import { useMemo, useState } from "react";
import {
  BOOKING_STATUS_META,
  formatVnd,
  PAYMENT_STATUS_META,
} from "../services/customer.mock";
import type { BookingStatus, PaymentStatus } from "../types/customer.types";
import { useCustomerContext } from "./CustomerContext";
import {
  BookingFlowStepper,
  CustomerEmptyState,
  CustomerStatusBadge,
} from "./CustomerUiPrimitives";

export function CustomerBookingResultScreen() {
  const searchParams = useSearchParams();
  const bookingParam = searchParams.get("booking") || "";

  const { myBookings, getOwnedBookingByCode } = useCustomerContext();

  const resolved = useMemo(() => {
    if (bookingParam) {
      return getOwnedBookingByCode(bookingParam);
    }
    return { booking: myBookings[0] ?? null, isForbiddenOtherAccount: false };
  }, [bookingParam, getOwnedBookingByCode, myBookings]);

  const booking = resolved.booking;
  const [previewOverride, setPreviewOverride] = useState<PaymentStatus | null>(null);

  if (resolved.isForbiddenOtherAccount) {
    return (
      <div className="max-w-4xl mx-auto px-4 py-12">
        <CustomerEmptyState
          title="Không có quyền xem kết quả đơn đặt này"
          description="Đơn đặt không thuộc tài khoản khách hàng hiện tại."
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
          title="Chưa tìm thấy thông tin kết quả đặt Tour"
          description="Vui lòng kiểm tra lại trong danh sách Đơn đặt của tôi hoặc bắt đầu đặt một hành trình mới."
          action={
            <Link
              href="/customer/tours"
              className="rounded-xl bg-blue-600 px-4 py-2 text-sm font-bold text-white hover:bg-blue-700"
            >
              Khám phá Tour
            </Link>
          }
        />
      </div>
    );
  }

  const effectivePaymentStatus: PaymentStatus = previewOverride ?? booking.paymentStatus;
  const effectiveBookingStatus: BookingStatus =
    previewOverride === "THANH_CONG"
      ? "DA_XAC_NHAN"
      : previewOverride === "DANG_XU_LY" || previewOverride === "THAT_BAI"
        ? "CHO_THANH_TOAN"
        : booking.bookingStatus;

  const bookingMeta = BOOKING_STATUS_META[effectiveBookingStatus];
  const paymentMeta = PAYMENT_STATUS_META[effectivePaymentStatus];

  const isSuccess = effectivePaymentStatus === "THANH_CONG";
  const isPending = effectivePaymentStatus === "DANG_XU_LY" || effectivePaymentStatus === "CHO_THANH_TOAN";
  const isFailed = effectivePaymentStatus === "THAT_BAI";

  return (
    <div className="max-w-5xl mx-auto px-4 sm:px-6 py-6 sm:py-8 space-y-6">
      <BookingFlowStepper currentStep={4} />

      {/* Result Hero Card */}
      <section
        className={`rounded-3xl border p-6 sm:p-8 text-center space-y-4 shadow-xs ${
          isSuccess
            ? "border-emerald-200 bg-gradient-to-b from-emerald-50/80 to-white"
            : isFailed
              ? "border-red-200 bg-gradient-to-b from-red-50/80 to-white"
              : "border-amber-200 bg-gradient-to-b from-amber-50/80 to-white"
        }`}
      >
        <div
          className={`mx-auto flex h-14 w-14 items-center justify-center rounded-full text-2xl font-bold text-white ${
            isSuccess ? "bg-emerald-600" : isFailed ? "bg-red-600" : "bg-amber-500"
          }`}
        >
          {isSuccess ? "✓" : isFailed ? "!" : "…"}
        </div>

        <div className="space-y-1.5">
          <p className="text-[11px] font-bold tracking-wider text-slate-500 uppercase">
            DPVWEBUserKetQuaDatTour • KẾT QUẢ MÔ PHỎNG
          </p>
          <h1 className="text-2xl sm:text-3xl font-bold text-slate-900">
            {isSuccess
              ? "Đặt Tour & Thanh Toán Thành Công (Mô phỏng)"
              : isFailed
                ? "Thanh Toán Chưa Thành Công (Mô phỏng)"
                : "Đơn Đã Tạo — Đang Chờ Xác Nhận Thanh Toán (Mô phỏng)"}
          </h1>
          <p className="text-xs sm:text-sm text-slate-600 max-w-2xl mx-auto leading-relaxed">
            {isSuccess
              ? `Cảm ơn ${booking.contactName}. Đơn đặt ${booking.bookingCode} đã được ghi nhận xác nhận chỗ trong phiên mô phỏng UI Template.`
              : isFailed
                ? `Giao dịch thanh toán cho đơn ${booking.bookingCode} gặp lỗi mô phỏng. Trạng thái đơn vẫn giữ ở CHO_THANH_TOAN để bạn thử thanh toán lại.`
                : `Đơn ${booking.bookingCode} đang chờ phản hồi từ cổng thanh toán. Trạng thái đơn và trạng thái giao dịch được theo dõi độc lập.`}
          </p>
        </div>

        {/* Independent Booking Status vs Payment Status Pills */}
        <div className="flex flex-wrap items-center justify-center gap-2 pt-1">
          <CustomerStatusBadge label={`Trạng thái đơn (Booking): ${bookingMeta.label}`} tone={bookingMeta.tone} />
          <CustomerStatusBadge label={`Trạng thái thanh toán (Payment): ${paymentMeta.label}`} tone={paymentMeta.tone} />
        </div>
      </section>

      {/* Detail Summary Grid */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-5">
        <section className="lg:col-span-7 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
          <div className="flex flex-wrap items-center justify-between gap-2 pb-3 border-b border-slate-100">
            <div>
              <p className="text-[11px] font-bold text-slate-500 uppercase">Mã đơn đặt Tour (Booking Code)</p>
              <p className="text-xl font-bold text-blue-700">{booking.bookingCode}</p>
            </div>
            <span className="text-xs text-slate-500">Tạo lúc: {booking.createdAt}</span>
          </div>

          <div className="space-y-2 text-xs sm:text-sm">
            <p className="font-bold text-slate-900 text-base">{booking.tourName}</p>
            <p className="text-slate-600">
              Đợt khởi hành: <strong className="text-slate-900">{booking.departureCode}</strong> ({booking.startDate} –{" "}
              {booking.endDate})
            </p>
            <p className="text-slate-600">
              Điểm tập trung: <strong className="text-slate-900">{booking.meetingTime}</strong> — {booking.meetingPoint}
            </p>
            <p className="text-slate-600">
              Khách hàng đại diện: <strong className="text-slate-900">{booking.contactName}</strong> •{" "}
              {booking.contactPhone} • {booking.contactEmail}
            </p>
          </div>

          <div className="pt-3 border-t border-slate-100 space-y-2">
            <p className="text-xs font-bold text-slate-700 uppercase">
              Danh sách hành khách ({booking.passengers.length} khách)
            </p>
            <div className="flex flex-wrap gap-2">
              {booking.passengers.map((p) => (
                <span
                  key={p.id}
                  className="rounded-xl border border-slate-200 bg-slate-50 px-3 py-1.5 text-xs font-semibold text-slate-800"
                >
                  {p.fullName} (
                  {p.passengerType === "NGUOI_LON"
                    ? "Người lớn"
                    : p.passengerType === "TRE_EM"
                      ? "Trẻ em"
                      : "Em bé"}
                  )
                </span>
              ))}
            </div>
          </div>
        </section>

        {/* Right: Payment Summary & Next Steps */}
        <aside className="lg:col-span-5 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4 h-fit">
          <h2 className="text-sm font-bold text-slate-900 uppercase">Thông Tin Giao Dịch &amp; Bước Tiếp Theo</h2>

          <dl className="space-y-2 text-xs">
            <div className="flex justify-between gap-2">
              <dt className="text-slate-500">Tổng tiền (Mock Data):</dt>
              <dd className="text-base font-bold text-blue-700">{formatVnd(booking.estimatedTotal)}</dd>
            </div>
            <div className="flex justify-between gap-2">
              <dt className="text-slate-500">Phương thức:</dt>
              <dd className="font-semibold text-slate-900">{booking.paymentMethod ?? "Chưa chọn"}</dd>
            </div>
            <div className="flex justify-between gap-2">
              <dt className="text-slate-500">Mã đối soát mô phỏng:</dt>
              <dd className="font-mono font-semibold text-slate-800">{booking.paymentRef ?? "—"}</dd>
            </div>
          </dl>

          <div className="rounded-xl bg-slate-50 border border-slate-100 p-3 text-xs text-slate-600 leading-relaxed">
            <p className="font-bold text-slate-800 mb-1">Hướng dẫn bước tiếp theo:</p>
            {isSuccess ? (
              <p>
                Bạn có thể mở Chi tiết đơn đặt để xem lại danh sách hành khách, lịch sử xử lý đơn và lưu ý tập trung
                trước ngày khởi hành.
              </p>
            ) : isFailed ? (
              <p>
                Kiểm tra lại phương thức thanh toán hoặc bấm <strong>Thử thanh toán lại</strong> để chọn kênh khác.
              </p>
            ) : (
              <p>
                Theo dõi cập nhật trạng thái giao dịch trong mục <strong>Đơn đặt của tôi</strong> hoặc liên hệ hotline
                1900 6868 nếu cần hỗ trợ.
              </p>
            )}
          </div>

          <div className="space-y-2 pt-1">
            {isFailed || isPending ? (
              <Link
                href={`/customer/payment?booking=${encodeURIComponent(booking.bookingCode)}`}
                className="block w-full text-center rounded-xl bg-blue-600 px-4 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
              >
                {isFailed ? "Thử thanh toán lại →" : "Quay lại trang Thanh toán →"}
              </Link>
            ) : null}

            <Link
              href={`/customer/my-bookings/${encodeURIComponent(booking.bookingCode)}`}
              className={`block w-full text-center rounded-xl px-4 py-2.5 text-sm font-bold transition-colors ${
                isSuccess
                  ? "bg-blue-600 text-white hover:bg-blue-700"
                  : "border border-slate-200 bg-white text-slate-800 hover:bg-slate-50"
              }`}
            >
              Xem chi tiết đơn đặt
            </Link>

            <Link
              href="/customer/my-bookings"
              className="block w-full text-center rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Về Đơn đặt của tôi
            </Link>

            <Link
              href="/customer/home"
              className="block text-center text-xs font-semibold text-slate-500 hover:text-blue-700 pt-1"
            >
              ← Về Trang chủ khám phá thêm
            </Link>
          </div>
        </aside>
      </div>

      {/* UI Preview Toggle Bar (Template Inspection Helper) */}
      <div className="rounded-2xl border border-slate-200 bg-white p-3.5 flex flex-col sm:flex-row sm:items-center justify-between gap-2 text-xs">
        <span className="font-semibold text-slate-600">
          Chế độ xem thử trạng thái giao diện (UI Template — không đổi dữ liệu đơn):
        </span>
        <div className="flex flex-wrap gap-1.5">
          {(
            [
              { key: null, label: "Trạng thái thực của đơn" },
              { key: "THANH_CONG", label: "Xem mẫu Thành công" },
              { key: "DANG_XU_LY", label: "Xem mẫu Đang xử lý" },
              { key: "THAT_BAI", label: "Xem mẫu Thất bại" },
            ] as const
          ).map((btn) => (
            <button
              key={btn.label}
              type="button"
              onClick={() => setPreviewOverride(btn.key)}
              className={`rounded-lg px-2.5 py-1.5 font-semibold transition-colors ${
                previewOverride === btn.key
                  ? "bg-blue-600 text-white"
                  : "border border-slate-200 bg-slate-50 text-slate-700 hover:bg-slate-100"
              }`}
            >
              {btn.label}
            </button>
          ))}
        </div>
      </div>
    </div>
  );
}
