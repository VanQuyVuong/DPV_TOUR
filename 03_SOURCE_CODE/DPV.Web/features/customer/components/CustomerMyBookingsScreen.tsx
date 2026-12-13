"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import { useCustomerContext } from "./CustomerContext";
import { CustomerEmptyState, CustomerStatusBadge } from "./CustomerUiPrimitives";
import {
  BOOKING_STATUS_META,
  PAYMENT_STATUS_META,
  formatVnd,
} from "../services/customer.mock";
import type { BookingStatus, PaymentStatus } from "../types/customer.types";

type TimeFilter = "ALL" | "DEC_2026" | "BEFORE_DEC_2026";

const BOOKING_FILTER_OPTIONS: { value: BookingStatus | "ALL"; label: string }[] = [
  { value: "ALL", label: "Tất cả" },
  { value: "CHO_THANH_TOAN", label: "Chờ thanh toán" },
  { value: "DA_XAC_NHAN", label: "Đã xác nhận" },
  { value: "HOAN_THANH", label: "Hoàn thành" },
  { value: "DA_HUY", label: "Đã hủy" },
  { value: "HET_HAN", label: "Hết hạn" },
];

const PAYMENT_FILTER_OPTIONS: { value: PaymentStatus | "ALL"; label: string }[] = [
  { value: "ALL", label: "Tất cả trạng thái thanh toán" },
  { value: "CHO_THANH_TOAN", label: "Chờ thanh toán (CHO_THANH_TOAN)" },
  { value: "DANG_XU_LY", label: "Đang xử lý (DANG_XU_LY)" },
  { value: "THANH_CONG", label: "Thành công (THANH_CONG)" },
  { value: "THAT_BAI", label: "Thất bại (THAT_BAI)" },
];

function matchesTimeFilter(createdAt: string, filter: TimeFilter): boolean {
  if (filter === "ALL") return true;
  const isDec2026 = createdAt.includes("/12/2026");
  return filter === "DEC_2026" ? isDec2026 : !isDec2026;
}

export function CustomerMyBookingsScreen() {
  const { currentUser, myBookings, signInDemoCustomer } = useCustomerContext();

  const [query, setQuery] = useState("");
  const [bookingStatusFilter, setBookingStatusFilter] = useState<BookingStatus | "ALL">("ALL");
  const [paymentStatusFilter, setPaymentStatusFilter] = useState<PaymentStatus | "ALL">("ALL");
  const [timeFilter, setTimeFilter] = useState<TimeFilter>("ALL");

  const stats = useMemo(() => {
    const total = myBookings.length;
    const pendingPayment = myBookings.filter((b) => b.bookingStatus === "CHO_THANH_TOAN").length;
    const confirmed = myBookings.filter(
      (b) => b.bookingStatus === "DA_XAC_NHAN" || b.bookingStatus === "DA_THANH_TOAN"
    ).length;
    const completed = myBookings.filter((b) => b.bookingStatus === "HOAN_THANH").length;
    return { total, pendingPayment, confirmed, completed };
  }, [myBookings]);

  const filteredBookings = useMemo(() => {
    const q = query.trim().toLowerCase();
    return myBookings.filter((b) => {
      if (bookingStatusFilter !== "ALL" && b.bookingStatus !== bookingStatusFilter) return false;
      if (paymentStatusFilter !== "ALL" && b.paymentStatus !== paymentStatusFilter) return false;
      if (!matchesTimeFilter(b.createdAt, timeFilter)) return false;
      if (!q) return true;
      return (
        b.bookingCode.toLowerCase().includes(q) ||
        b.tourName.toLowerCase().includes(q) ||
        b.tourCode.toLowerCase().includes(q) ||
        b.departureCode.toLowerCase().includes(q)
      );
    });
  }, [myBookings, query, bookingStatusFilter, paymentStatusFilter, timeFilter]);

  const hasActiveFilter =
    query.trim().length > 0 ||
    bookingStatusFilter !== "ALL" ||
    paymentStatusFilter !== "ALL" ||
    timeFilter !== "ALL";

  const handleResetFilters = () => {
    setQuery("");
    setBookingStatusFilter("ALL");
    setPaymentStatusFilter("ALL");
    setTimeFilter("ALL");
  };

  if (!currentUser) {
    return (
      <div className="max-w-3xl mx-auto px-4 sm:px-6 py-10 sm:py-14">
        <div className="rounded-3xl border border-slate-200 bg-white p-6 sm:p-8 shadow-sm text-center space-y-5">
          <div className="mx-auto flex h-14 w-14 items-center justify-center rounded-2xl bg-blue-50 text-blue-600">
            <svg className="h-7 w-7" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
            </svg>
          </div>
          <div className="space-y-2">
            <CustomerStatusBadge label="Phân quyền sở hữu dữ liệu • KHACH_HANG" tone="INFO" />
            <h1 className="text-xl sm:text-2xl font-extrabold text-slate-900">
              Vui lòng đăng nhập để xem Đơn đặt của tôi
            </h1>
            <p className="text-xs sm:text-sm text-slate-600 max-w-lg mx-auto leading-relaxed">
              Khách hàng chỉ được phép tra cứu và thao tác trên các đơn đặt thuộc tài khoản của mình.
              Trong giai đoạn tích hợp Backend sau này, quyền sở hữu dữ liệu sẽ được kiểm tra bắt buộc ở phía Server.
            </p>
          </div>
          <div className="flex flex-col sm:flex-row items-center justify-center gap-3 pt-2">
            <button
              type="button"
              onClick={signInDemoCustomer}
              className="w-full sm:w-auto rounded-xl bg-blue-600 px-5 py-2.5 text-sm font-bold text-white hover:bg-blue-700 transition-colors cursor-pointer"
            >
              Đăng nhập Khách hàng mẫu (Nguyễn Hoàng Nam)
            </button>
            <Link
              href="/auth/login?next=/customer/my-bookings"
              className="w-full sm:w-auto rounded-xl border border-slate-200 bg-white px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors"
            >
              Mở trang Đăng nhập →
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6 sm:py-8 space-y-6">
      {/* Header */}
      <section className="rounded-3xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4">
        <div className="space-y-1.5">
          <div className="flex flex-wrap items-center gap-2">
            <CustomerStatusBadge label="ĐƠN ĐẶT CỦA TÔI" tone="INFO" />
            <span className="text-xs font-mono text-slate-400">DPVWEBUserDonDatCuaToi</span>
          </div>
          <h1 className="text-2xl sm:text-3xl font-extrabold text-slate-900 tracking-tight">
            Đơn đặt Tour của tôi
          </h1>
          <p className="text-xs sm:text-sm text-slate-600">
            Tài khoản đang đăng nhập:{" "}
            <strong className="text-slate-900">{currentUser.fullName}</strong>{" "}
            <span className="text-slate-400">({currentUser.email} • {currentUser.id})</span>. Chỉ hiển thị các đơn đặt thuộc tài khoản của bạn.
          </p>
        </div>
        <div className="flex flex-wrap items-center gap-2.5">
          <Link
            href="/customer/tours"
            className="inline-flex items-center justify-center rounded-xl bg-blue-600 px-4 py-2.5 text-xs sm:text-sm font-bold text-white hover:bg-blue-700 transition-colors"
          >
            + Khám phá & Đặt Tour mới
          </Link>
        </div>
      </section>

      {/* KPI Summary Cards */}
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3 sm:gap-4" aria-label="Thống kê đơn đặt">
        <div className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs">
          <p className="text-xs font-medium text-slate-500">Tổng đơn đặt</p>
          <p className="mt-1 text-2xl font-extrabold text-slate-900">{stats.total}</p>
          <p className="mt-1 text-[11px] text-slate-500">Thuộc tài khoản {currentUser.id}</p>
        </div>
        <div className="rounded-2xl border border-amber-200 bg-amber-50/50 p-4 shadow-xs">
          <p className="text-xs font-medium text-amber-800">Chờ thanh toán</p>
          <p className="mt-1 text-2xl font-extrabold text-amber-900">{stats.pendingPayment}</p>
          <p className="mt-1 text-[11px] text-amber-700">Cần hoàn tất trước khi hết hạn</p>
        </div>
        <div className="rounded-2xl border border-emerald-200 bg-emerald-50/50 p-4 shadow-xs">
          <p className="text-xs font-medium text-emerald-800">Đã xác nhận / Sắp đi</p>
          <p className="mt-1 text-2xl font-extrabold text-emerald-900">{stats.confirmed}</p>
          <p className="mt-1 text-[11px] text-emerald-700">Đã giữ chỗ trên đợt khởi hành</p>
        </div>
        <div className="rounded-2xl border border-cyan-200 bg-cyan-50/50 p-4 shadow-xs">
          <p className="text-xs font-medium text-cyan-800">Đã hoàn thành</p>
          <p className="mt-1 text-2xl font-extrabold text-cyan-900">{stats.completed}</p>
          <p className="mt-1 text-[11px] text-cyan-700">Lịch sử chuyến đi được bảo lưu</p>
        </div>
      </section>

      {/* Independent Status Notice */}
      <div className="rounded-2xl border border-blue-200 bg-blue-50/70 px-4 py-3 text-xs text-blue-900 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
        <p className="leading-relaxed">
          <strong>Nguyên tắc hiển thị độc lập:</strong> Mỗi đơn hiển thị riêng biệt{" "}
          <strong>Trạng thái đơn đặt (Booking Status)</strong> và{" "}
          <strong>Trạng thái thanh toán (Payment Status)</strong>. Dữ liệu số tiền là bản tạm tính từ Mock Data (giá cuối và xác thực giao dịch do Backend quyết định).
        </p>
      </div>

      {/* Filter & Search Bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-12 gap-3">
          <div className="md:col-span-5">
            <label htmlFor="my-bookings-search" className="sr-only">
              Tìm kiếm đơn đặt
            </label>
            <input
              id="my-bookings-search"
              type="text"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              placeholder="Tìm theo mã đơn (DPV-2026-...), tên Tour hoặc mã đợt..."
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100"
            />
          </div>
          <div className="md:col-span-4">
            <label htmlFor="my-bookings-payment-filter" className="sr-only">
              Lọc theo trạng thái thanh toán
            </label>
            <select
              id="my-bookings-payment-filter"
              value={paymentStatusFilter}
              onChange={(e) => setPaymentStatusFilter(e.target.value as PaymentStatus | "ALL")}
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-800 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100"
            >
              {PAYMENT_FILTER_OPTIONS.map((opt) => (
                <option key={opt.value} value={opt.value}>
                  {opt.label}
                </option>
              ))}
            </select>
          </div>
          <div className="md:col-span-3">
            <label htmlFor="my-bookings-time-filter" className="sr-only">
              Lọc theo thời gian tạo đơn
            </label>
            <select
              id="my-bookings-time-filter"
              value={timeFilter}
              onChange={(e) => setTimeFilter(e.target.value as TimeFilter)}
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-800 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100"
            >
              <option value="ALL">Tất cả thời gian tạo</option>
              <option value="DEC_2026">Tháng 12/2026 (Gần nhất)</option>
              <option value="BEFORE_DEC_2026">Trước tháng 12/2026</option>
            </select>
          </div>
        </div>

        {/* Booking status filter pills */}
        <div className="flex flex-wrap items-center justify-between gap-2 pt-1 border-t border-slate-100">
          <div className="flex flex-wrap items-center gap-1.5" role="group" aria-label="Lọc theo trạng thái đơn đặt">
            {BOOKING_FILTER_OPTIONS.map((opt) => {
              const active = bookingStatusFilter === opt.value;
              const count =
                opt.value === "ALL"
                  ? myBookings.length
                  : myBookings.filter((b) => b.bookingStatus === opt.value).length;
              return (
                <button
                  key={opt.value}
                  type="button"
                  onClick={() => setBookingStatusFilter(opt.value)}
                  className={`rounded-full px-3 py-1.5 text-xs font-semibold transition-colors cursor-pointer ${
                    active
                      ? "bg-blue-600 text-white shadow-xs"
                      : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                  }`}
                >
                  {opt.label} ({count})
                </button>
              );
            })}
          </div>
          {hasActiveFilter ? (
            <button
              type="button"
              onClick={handleResetFilters}
              className="text-xs font-semibold text-blue-600 hover:text-blue-700 hover:underline cursor-pointer"
            >
              Đặt lại bộ lọc
            </button>
          ) : null}
        </div>
      </section>

      {/* Results Header */}
      <div className="flex items-center justify-between text-xs sm:text-sm text-slate-600 px-1">
        <span>
          Hiển thị <strong className="text-slate-900">{filteredBookings.length}</strong> /{" "}
          {myBookings.length} đơn đặt của bạn
        </span>
        <span className="hidden sm:inline text-xs text-slate-400">
          Dữ liệu lịch sử giao dịch được bảo lưu, không xóa vật lý
        </span>
      </div>

      {/* Booking Cards */}
      {filteredBookings.length === 0 ? (
        <CustomerEmptyState
          title="Không tìm thấy đơn đặt phù hợp"
          description={
            hasActiveFilter
              ? "Không có đơn đặt nào khớp với từ khóa hoặc bộ lọc trạng thái hiện tại. Hãy thử xóa bộ lọc."
              : "Tài khoản của bạn chưa có đơn đặt Tour nào. Khám phá ngay các hành trình đang mở bán!"
          }
          action={
            hasActiveFilter ? (
              <button
                type="button"
                onClick={handleResetFilters}
                className="rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700 cursor-pointer"
              >
                Xóa bộ lọc tìm kiếm
              </button>
            ) : (
              <Link
                href="/customer/tours"
                className="rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700"
              >
                Xem danh sách Tour
              </Link>
            )
          }
        />
      ) : (
        <div className="space-y-4">
          {filteredBookings.map((booking) => {
            const bMeta = BOOKING_STATUS_META[booking.bookingStatus];
            const pMeta = PAYMENT_STATUS_META[booking.paymentStatus];
            const guestBreakdownParts = [
              booking.adultCount > 0 ? `${booking.adultCount} người lớn` : null,
              booking.childCount > 0 ? `${booking.childCount} trẻ em` : null,
              booking.infantCount > 0 ? `${booking.infantCount} em bé` : null,
            ].filter(Boolean);

            return (
              <article
                key={booking.bookingCode}
                className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden hover:border-blue-300 transition-colors"
              >
                {/* Card Top Bar */}
                <div className="border-b border-slate-100 bg-slate-50/70 px-4 sm:px-5 py-3 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
                  <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-xs">
                    <span className="font-mono font-extrabold text-slate-900 text-sm">
                      {booking.bookingCode}
                    </span>
                    <span className="text-slate-400">•</span>
                    <span className="text-slate-600">Tạo lúc: {booking.createdAt}</span>
                  </div>
                  <div className="flex flex-wrap items-center gap-2">
                    <CustomerStatusBadge label={`Đơn: ${bMeta.label}`} tone={bMeta.tone} />
                    <CustomerStatusBadge label={`Thanh toán: ${pMeta.label}`} tone={pMeta.tone} />
                  </div>
                </div>

                {/* Card Body */}
                <div className="p-4 sm:p-5 grid grid-cols-1 lg:grid-cols-12 gap-4 items-center">
                  {/* Tour Thumbnail + Info */}
                  <div className="lg:col-span-8 flex flex-col sm:flex-row gap-4">
                    <div
                      className={`h-24 sm:h-28 sm:w-36 shrink-0 rounded-xl bg-gradient-to-br ${booking.tourGradient} p-3 flex flex-col justify-between text-white`}
                    >
                      <span className="text-[10px] font-bold uppercase tracking-wider bg-black/25 backdrop-blur-[1px] px-2 py-0.5 rounded-full w-fit">
                        {booking.tourCode}
                      </span>
                      <span className="text-xs font-semibold leading-tight">{booking.tourDuration}</span>
                    </div>

                    <div className="min-w-0 flex-1 space-y-2">
                      <Link
                        href={`/customer/my-bookings/${booking.bookingCode}`}
                        className="block text-base sm:text-lg font-bold text-slate-900 hover:text-blue-600 transition-colors leading-snug"
                      >
                        {booking.tourName}
                      </Link>

                      <dl className="grid grid-cols-1 sm:grid-cols-2 gap-x-4 gap-y-1.5 text-xs text-slate-600">
                        <div>
                          <dt className="inline text-slate-400">Đợt khởi hành: </dt>
                          <dd className="inline font-mono font-semibold text-slate-800">
                            {booking.departureCode}
                          </dd>
                        </div>
                        <div>
                          <dt className="inline text-slate-400">Lịch trình: </dt>
                          <dd className="inline font-semibold text-slate-800">
                            {booking.startDate} – {booking.endDate}
                          </dd>
                        </div>
                        <div>
                          <dt className="inline text-slate-400">Hành khách: </dt>
                          <dd className="inline font-semibold text-slate-800">
                            {booking.passengers.length} khách ({guestBreakdownParts.join(", ")})
                          </dd>
                        </div>
                        <div>
                          <dt className="inline text-slate-400">Người liên hệ: </dt>
                          <dd className="inline font-medium text-slate-800">{booking.contactName}</dd>
                        </div>
                      </dl>

                      {booking.holdDeadlineHint && booking.bookingStatus === "CHO_THANH_TOAN" ? (
                        <p className="text-xs text-amber-800 bg-amber-50 border border-amber-200 rounded-lg px-2.5 py-1.5">
                          {booking.holdDeadlineHint}
                        </p>
                      ) : null}

                      {booking.paymentNote && booking.paymentStatus === "THAT_BAI" ? (
                        <p className="text-xs text-red-700 bg-red-50 border border-red-200 rounded-lg px-2.5 py-1.5">
                          {booking.paymentNote}
                        </p>
                      ) : null}
                    </div>
                  </div>

                  {/* Price & Actions */}
                  <div className="lg:col-span-4 border-t lg:border-t-0 lg:border-l border-slate-100 pt-3 lg:pt-0 lg:pl-5 flex flex-col justify-between gap-3">
                    <div>
                      <p className="text-[11px] font-medium text-slate-500">
                        Tổng tiền tạm tính (Mock Data)
                      </p>
                      <p className="text-xl font-extrabold text-blue-700 mt-0.5">
                        {formatVnd(booking.estimatedTotal)}
                      </p>
                      {booking.paymentRef ? (
                        <p className="text-[11px] font-mono text-slate-500 mt-0.5">
                          Mã GD: {booking.paymentRef}
                        </p>
                      ) : null}
                    </div>

                    <div className="flex flex-col sm:flex-row lg:flex-col gap-2">
                      {booking.bookingStatus === "CHO_THANH_TOAN" ? (
                        <>
                          <Link
                            href={`/customer/payment?booking=${booking.bookingCode}`}
                            className="inline-flex items-center justify-center rounded-xl bg-amber-500 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-amber-600 transition-colors"
                          >
                            Thanh toán ngay →
                          </Link>
                          <Link
                            href={`/customer/my-bookings/${booking.bookingCode}`}
                            className="inline-flex items-center justify-center rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors"
                          >
                            Xem chi tiết đơn
                          </Link>
                        </>
                      ) : (
                        <>
                          <Link
                            href={`/customer/my-bookings/${booking.bookingCode}`}
                            className="inline-flex items-center justify-center rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700 transition-colors"
                          >
                            Xem chi tiết đơn →
                          </Link>
                          <Link
                            href={`/customer/tours/${booking.tourId}`}
                            className="inline-flex items-center justify-center rounded-xl border border-slate-200 bg-white px-4 py-2 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors"
                          >
                            Xem thông tin Tour
                          </Link>
                        </>
                      )}
                    </div>
                  </div>
                </div>
              </article>
            );
          })}
        </div>
      )}

      {/* Scope Boundary Footer Note */}
      <div className="rounded-2xl border border-slate-200 bg-slate-50 px-4 py-3 text-xs text-slate-600 leading-relaxed">
        <strong>Lưu ý phạm vi Template hiện tại:</strong> Các chức năng mở rộng như{" "}
        <em>Yêu cầu hủy Tour</em>, <em>Yêu cầu Tour riêng</em>, <em>Thông tin cá nhân</em> và{" "}
        <em>Đổi mật khẩu</em> được ghi nhận để triển khai ở giai đoạn tiếp theo.
      </div>
    </div>
  );
}
