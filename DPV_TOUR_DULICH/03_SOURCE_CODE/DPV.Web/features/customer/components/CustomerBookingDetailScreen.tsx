"use client";

import Link from "next/link";
import { useMemo, useState } from "react";
import { useCustomerContext } from "./CustomerContext";
import { CustomerEmptyState, CustomerStatusBadge } from "./CustomerUiPrimitives";
import {
  BOOKING_STATUS_META,
  PAYMENT_METHODS,
  PAYMENT_STATUS_META,
  formatVnd,
} from "../services/customer.mock";
import type { BookingPassenger } from "../types/customer.types";

const PASSENGER_TYPE_LABEL: Record<BookingPassenger["passengerType"], string> = {
  NGUOI_LON: "Người lớn",
  TRE_EM: "Trẻ em",
  EM_BE: "Em bé",
};

interface PassengerEditDraft {
  id: string;
  fullName: string;
  gender: BookingPassenger["gender"];
  dateOfBirth: string;
  idNumber: string;
  note: string;
}

export function CustomerBookingDetailScreen({ bookingCode }: { bookingCode: string }) {
  const {
    currentUser,
    tours,
    getOwnedBookingByCode,
    signInDemoCustomer,
    updateBookingPassenger,
    pushToast,
  } = useCustomerContext();

  const { booking, isForbiddenOtherAccount } = getOwnedBookingByCode(bookingCode);

  const [editingPassenger, setEditingPassenger] = useState<PassengerEditDraft | null>(null);
  const [editError, setEditError] = useState("");

  const linkedTour = useMemo(
    () => (booking ? tours.find((t) => t.id === booking.tourId) ?? null : null),
    [booking, tours]
  );

  const paymentMethodLabel = useMemo(() => {
    if (!booking?.paymentMethod) return "Chưa chọn phương thức";
    return (
      PAYMENT_METHODS.find((m) => m.code === booking.paymentMethod)?.name ?? booking.paymentMethod
    );
  }, [booking]);

  // 1. Chưa đăng nhập
  if (!currentUser) {
    return (
      <div className="max-w-3xl mx-auto px-4 sm:px-6 py-10 sm:py-14">
        <div className="rounded-3xl border border-slate-200 bg-white p-6 sm:p-8 shadow-sm text-center space-y-5">
          <CustomerStatusBadge label="Yêu cầu đăng nhập • Ownership Guard" tone="INFO" />
          <h1 className="text-xl sm:text-2xl font-extrabold text-slate-900">
            Đăng nhập để xem chi tiết đơn {bookingCode}
          </h1>
          <p className="text-xs sm:text-sm text-slate-600 max-w-lg mx-auto leading-relaxed">
            Chi tiết đơn đặt Tour chứa thông tin hành khách và thanh toán cá nhân nên chỉ hiển thị cho chủ tài khoản sở hữu đơn.
          </p>
          <div className="flex flex-col sm:flex-row items-center justify-center gap-3 pt-1">
            <button
              type="button"
              onClick={signInDemoCustomer}
              className="w-full sm:w-auto rounded-xl bg-blue-600 px-5 py-2.5 text-sm font-bold text-white hover:bg-blue-700 cursor-pointer"
            >
              Đăng nhập Khách hàng mẫu
            </button>
            <Link
              href={`/auth/login?next=/customer/my-bookings/${encodeURIComponent(bookingCode)}`}
              className="w-full sm:w-auto rounded-xl border border-slate-200 bg-white px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Mở trang Đăng nhập →
            </Link>
          </div>
        </div>
      </div>
    );
  }

  // 2. Truy cập đơn thuộc tài khoản khách hàng khác (403 mô phỏng)
  if (isForbiddenOtherAccount) {
    return (
      <div className="max-w-3xl mx-auto px-4 sm:px-6 py-10 sm:py-14">
        <div className="rounded-3xl border border-red-200 bg-white p-6 sm:p-8 shadow-sm text-center space-y-4">
          <div className="mx-auto flex h-14 w-14 items-center justify-center rounded-2xl bg-red-50 text-red-600">
            <svg className="h-7 w-7" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2}>
              <path strokeLinecap="round" strokeLinejoin="round" d="M12 9v2m0 4h.01M5.07 19h13.86c1.54 0 2.5-1.67 1.73-3L13.73 4c-.77-1.33-2.69-1.33-3.46 0L3.34 16c-.77 1.33.19 3 1.73 3z" />
            </svg>
          </div>
          <CustomerStatusBadge label="403 • KHÔNG CÓ QUYỀN TRUY CẬP" tone="ERROR" />
          <h1 className="text-xl sm:text-2xl font-extrabold text-slate-900">
            Bạn không có quyền xem đơn đặt {bookingCode}
          </h1>
          <p className="text-xs sm:text-sm text-slate-600 max-w-lg mx-auto leading-relaxed">
            Đơn đặt này thuộc một tài khoản khách hàng khác, không thuộc tài khoản đang đăng nhập (
            <strong>{currentUser.id}</strong>). Theo quy tắc phân quyền dữ liệu DPV, khách hàng không được xem hoặc chỉnh sửa đơn đặt của người khác. Khi tích hợp Backend, kiểm tra quyền sở hữu sẽ được thực thi bắt buộc ở phía Server.
          </p>
          <div className="flex flex-col sm:flex-row items-center justify-center gap-3 pt-2">
            <Link
              href="/customer/my-bookings"
              className="w-full sm:w-auto rounded-xl bg-blue-600 px-5 py-2.5 text-sm font-bold text-white hover:bg-blue-700"
            >
              ← Quay lại Đơn đặt của tôi
            </Link>
            <Link
              href="/customer/tours"
              className="w-full sm:w-auto rounded-xl border border-slate-200 bg-white px-5 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Khám phá danh sách Tour
            </Link>
          </div>
        </div>
      </div>
    );
  }

  // 3. Không tìm thấy mã đơn
  if (!booking) {
    return (
      <div className="max-w-3xl mx-auto px-4 sm:px-6 py-10 sm:py-14">
        <CustomerEmptyState
          title={`Không tìm thấy đơn đặt ${bookingCode}`}
          description="Mã đơn đặt không tồn tại trong phiên dữ liệu mẫu hiện tại. Bạn có thể quay lại danh sách Đơn đặt của tôi để tra cứu."
          action={
            <Link
              href="/customer/my-bookings"
              className="rounded-xl bg-blue-600 px-4 py-2 text-xs sm:text-sm font-bold text-white hover:bg-blue-700"
            >
              ← Quay lại Đơn đặt của tôi
            </Link>
          }
        />
      </div>
    );
  }

  const bMeta = BOOKING_STATUS_META[booking.bookingStatus];
  const pMeta = PAYMENT_STATUS_META[booking.paymentStatus];
  const canEditPassengers =
    booking.bookingStatus !== "HOAN_THANH" &&
    booking.bookingStatus !== "DA_HUY" &&
    booking.bookingStatus !== "HET_HAN";

  const startEditPassenger = (p: BookingPassenger) => {
    setEditError("");
    setEditingPassenger({
      id: p.id,
      fullName: p.fullName,
      gender: p.gender,
      dateOfBirth: p.dateOfBirth,
      idNumber: p.idNumber,
      note: p.note ?? "",
    });
  };

  const handleSavePassenger = () => {
    if (!editingPassenger) return;
    if (!editingPassenger.fullName.trim()) {
      setEditError("Vui lòng nhập họ và tên hành khách.");
      return;
    }
    if (!editingPassenger.idNumber.trim()) {
      setEditError("Vui lòng nhập số CCCD / Hộ chiếu / Giấy khai sinh.");
      return;
    }
    const ok = updateBookingPassenger(booking.bookingCode, editingPassenger.id, {
      fullName: editingPassenger.fullName.trim(),
      gender: editingPassenger.gender,
      dateOfBirth: editingPassenger.dateOfBirth,
      idNumber: editingPassenger.idNumber.trim(),
      note: editingPassenger.note.trim() || undefined,
    });
    if (ok) {
      setEditingPassenger(null);
      setEditError("");
    }
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6 sm:py-8 space-y-6">
      {/* Breadcrumb */}
      <nav aria-label="Đường dẫn" className="flex flex-wrap items-center gap-2 text-xs text-slate-500">
        <Link href="/customer/home" className="hover:text-blue-600">
          Trang chủ
        </Link>
        <span>/</span>
        <Link href="/customer/my-bookings" className="hover:text-blue-600">
          Đơn đặt của tôi
        </Link>
        <span>/</span>
        <span className="font-mono font-semibold text-slate-900">{booking.bookingCode}</span>
      </nav>

      {/* Top Header Card */}
      <section className="rounded-3xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4">
        <div className="flex flex-col lg:flex-row lg:items-start lg:justify-between gap-4">
          <div className="space-y-2">
            <div className="flex flex-wrap items-center gap-2">
              <span className="font-mono text-sm font-extrabold text-blue-700 bg-blue-50 border border-blue-200 rounded-lg px-2.5 py-0.5">
                {booking.bookingCode}
              </span>
              <span className="text-xs font-mono text-slate-400">DPVWEBUserChiTietDonDat</span>
            </div>
            <h1 className="text-xl sm:text-2xl lg:text-3xl font-extrabold text-slate-900 leading-tight">
              Chi tiết đơn đặt Tour
            </h1>
            <p className="text-xs sm:text-sm text-slate-600">
              Ngày tạo đơn: <strong className="text-slate-800">{booking.createdAt}</strong> • Chủ tài khoản:{" "}
              <strong className="text-slate-800">{currentUser.fullName}</strong> ({currentUser.id})
            </p>
          </div>

          <div className="flex flex-wrap items-center gap-2">
            {booking.bookingStatus === "CHO_THANH_TOAN" ? (
              <Link
                href={`/customer/payment?booking=${booking.bookingCode}`}
                className="inline-flex items-center justify-center rounded-xl bg-amber-500 px-4 py-2.5 text-xs sm:text-sm font-bold text-white hover:bg-amber-600 transition-colors"
              >
                Thanh toán ngay →
              </Link>
            ) : null}
            <button
              type="button"
              onClick={() =>
                pushToast(
                  "Xem trước phiếu xác nhận (Mô phỏng)",
                  `Phiếu xác nhận đơn ${booking.bookingCode} đang ở chế độ mô phỏng giao diện.`,
                  "INFO"
                )
              }
              className="inline-flex items-center justify-center rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50 transition-colors cursor-pointer"
            >
              Phiếu xác nhận (Demo)
            </button>
            <Link
              href="/customer/my-bookings"
              className="inline-flex items-center justify-center rounded-xl border border-slate-200 bg-slate-50 px-4 py-2.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-100 transition-colors"
            >
              ← Đơn đặt của tôi
            </Link>
          </div>
        </div>

        {/* Independent Booking Status vs Payment Status Strip */}
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-3 border-t border-slate-100">
          <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-3.5 flex items-center justify-between gap-3">
            <div>
              <p className="text-[11px] font-semibold uppercase tracking-wider text-slate-500">
                Trạng thái đơn đặt (Booking Status)
              </p>
              <p className="text-xs text-slate-600 mt-0.5 font-mono">{booking.bookingStatus}</p>
            </div>
            <CustomerStatusBadge label={bMeta.label} tone={bMeta.tone} />
          </div>
          <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-3.5 flex items-center justify-between gap-3">
            <div>
              <p className="text-[11px] font-semibold uppercase tracking-wider text-slate-500">
                Trạng thái thanh toán (Payment Status)
              </p>
              <p className="text-xs text-slate-600 mt-0.5 font-mono">{booking.paymentStatus}</p>
            </div>
            <CustomerStatusBadge label={pMeta.label} tone={pMeta.tone} />
          </div>
        </div>
      </section>

      {/* Main 2-column content */}
      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        {/* Left Column */}
        <div className="lg:col-span-8 space-y-6">
          {/* Card 1: Tour & Departure Info (explicitly separated) */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <h2 className="text-base sm:text-lg font-bold text-slate-900">
                1. Thông tin Tour & Đợt khởi hành
              </h2>
              <Link
                href={`/customer/tours/${booking.tourId}`}
                className="text-xs font-semibold text-blue-600 hover:underline"
              >
                Xem trang chi tiết Tour →
              </Link>
            </div>

            <div className="flex flex-col sm:flex-row gap-4">
              <div
                className={`h-24 sm:h-28 sm:w-40 shrink-0 rounded-2xl bg-gradient-to-br ${booking.tourGradient} p-3.5 flex flex-col justify-between text-white`}
              >
                <span className="text-[10px] font-bold uppercase tracking-wider bg-black/25 px-2 py-0.5 rounded-full w-fit">
                  {booking.tourCode}
                </span>
                <span className="text-xs font-semibold">{booking.tourDuration}</span>
              </div>
              <div className="space-y-1.5 min-w-0">
                <p className="text-[11px] font-semibold uppercase tracking-wider text-slate-400">
                  Sản phẩm Tour (TOUR)
                </p>
                <h3 className="text-base sm:text-lg font-bold text-slate-900 leading-snug">
                  {booking.tourName}
                </h3>
                {linkedTour ? (
                  <p className="text-xs text-slate-600">
                    Điểm đến: {linkedTour.destinations.join(" • ")} • Phương tiện:{" "}
                    {linkedTour.transportLabel}
                  </p>
                ) : null}
              </div>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-slate-50/70 p-4 space-y-2.5">
              <p className="text-[11px] font-semibold uppercase tracking-wider text-slate-500">
                Thông tin Đợt khởi hành cụ thể (DOT_KHOI_HANH)
              </p>
              <dl className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs sm:text-sm">
                <div>
                  <dt className="text-slate-500">Mã đợt khởi hành</dt>
                  <dd className="font-mono font-bold text-slate-900 mt-0.5">
                    {booking.departureCode}
                  </dd>
                </div>
                <div>
                  <dt className="text-slate-500">Thời gian khởi hành – kết thúc</dt>
                  <dd className="font-semibold text-slate-900 mt-0.5">
                    {booking.startDate} – {booking.endDate}
                  </dd>
                </div>
                <div>
                  <dt className="text-slate-500">Giờ tập trung</dt>
                  <dd className="font-semibold text-slate-900 mt-0.5">{booking.meetingTime}</dd>
                </div>
                <div>
                  <dt className="text-slate-500">Điểm tập trung</dt>
                  <dd className="font-semibold text-slate-900 mt-0.5">{booking.meetingPoint}</dd>
                </div>
              </dl>
            </div>
          </section>

          {/* Card 2: Passenger List */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <div>
                <h2 className="text-base sm:text-lg font-bold text-slate-900">
                  2. Danh sách hành khách ({booking.passengers.length})
                </h2>
                <p className="text-xs text-slate-500 mt-0.5">
                  {booking.adultCount} người lớn
                  {booking.childCount > 0 ? ` • ${booking.childCount} trẻ em` : ""}
                  {booking.infantCount > 0 ? ` • ${booking.infantCount} em bé` : ""}
                </p>
              </div>
              {canEditPassengers ? (
                <CustomerStatusBadge label="Cho phép cập nhật thông tin (Demo)" tone="INFO" />
              ) : (
                <CustomerStatusBadge label="Chỉ xem (Đơn đã kết thúc / hủy)" tone="NEUTRAL" />
              )}
            </div>

            <div className="space-y-3">
              {booking.passengers.map((passenger, index) => {
                const isEditing = editingPassenger?.id === passenger.id;
                return (
                  <div
                    key={passenger.id}
                    className="rounded-2xl border border-slate-200 bg-slate-50/50 p-4 space-y-3"
                  >
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <div className="flex flex-wrap items-center gap-2">
                        <span className="flex h-6 w-6 items-center justify-center rounded-full bg-blue-600 text-xs font-bold text-white">
                          {index + 1}
                        </span>
                        <span className="text-sm font-bold text-slate-900">
                          {passenger.fullName}
                        </span>
                        <CustomerStatusBadge
                          label={PASSENGER_TYPE_LABEL[passenger.passengerType]}
                          tone="TEAL"
                          showDot={false}
                        />
                      </div>
                      {canEditPassengers && !isEditing ? (
                        <button
                          type="button"
                          onClick={() => startEditPassenger(passenger)}
                          className="rounded-lg border border-slate-200 bg-white px-3 py-1 text-xs font-semibold text-blue-600 hover:bg-blue-50 transition-colors cursor-pointer"
                        >
                          Chỉnh sửa (Demo)
                        </button>
                      ) : null}
                    </div>

                    {isEditing && editingPassenger ? (
                      <div className="rounded-xl border border-blue-200 bg-white p-3.5 space-y-3">
                        {editError ? (
                          <p className="text-xs font-medium text-red-700 bg-red-50 border border-red-200 rounded-lg px-3 py-2">
                            {editError}
                          </p>
                        ) : null}
                        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                          <div>
                            <label className="block text-xs font-semibold text-slate-700 mb-1">
                              Họ và tên *
                            </label>
                            <input
                              type="text"
                              value={editingPassenger.fullName}
                              onChange={(e) =>
                                setEditingPassenger({ ...editingPassenger, fullName: e.target.value })
                              }
                              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none"
                            />
                          </div>
                          <div>
                            <label className="block text-xs font-semibold text-slate-700 mb-1">
                              Giới tính
                            </label>
                            <select
                              value={editingPassenger.gender}
                              onChange={(e) =>
                                setEditingPassenger({
                                  ...editingPassenger,
                                  gender: e.target.value as BookingPassenger["gender"],
                                })
                              }
                              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none"
                            >
                              <option value="Nam">Nam</option>
                              <option value="Nữ">Nữ</option>
                              <option value="Khác">Khác</option>
                            </select>
                          </div>
                          <div>
                            <label className="block text-xs font-semibold text-slate-700 mb-1">
                              Ngày sinh
                            </label>
                            <input
                              type="date"
                              value={editingPassenger.dateOfBirth}
                              onChange={(e) =>
                                setEditingPassenger({
                                  ...editingPassenger,
                                  dateOfBirth: e.target.value,
                                })
                              }
                              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none"
                            />
                          </div>
                          <div>
                            <label className="block text-xs font-semibold text-slate-700 mb-1">
                              Số CCCD / Hộ chiếu / Giấy KS *
                            </label>
                            <input
                              type="text"
                              value={editingPassenger.idNumber}
                              onChange={(e) =>
                                setEditingPassenger({ ...editingPassenger, idNumber: e.target.value })
                              }
                              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none"
                            />
                          </div>
                          <div className="sm:col-span-2">
                            <label className="block text-xs font-semibold text-slate-700 mb-1">
                              Ghi chú hành khách
                            </label>
                            <input
                              type="text"
                              value={editingPassenger.note}
                              onChange={(e) =>
                                setEditingPassenger({ ...editingPassenger, note: e.target.value })
                              }
                              placeholder="Ví dụ: Ăn chay, dị ứng hải sản..."
                              className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none"
                            />
                          </div>
                        </div>
                        <div className="flex flex-wrap justify-end gap-2 pt-1">
                          <button
                            type="button"
                            onClick={() => {
                              setEditingPassenger(null);
                              setEditError("");
                            }}
                            className="rounded-lg border border-slate-200 bg-white px-3.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                          >
                            Hủy
                          </button>
                          <button
                            type="button"
                            onClick={handleSavePassenger}
                            className="rounded-lg bg-blue-600 px-3.5 py-1.5 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
                          >
                            Lưu thay đổi (Demo)
                          </button>
                        </div>
                      </div>
                    ) : (
                      <dl className="grid grid-cols-1 sm:grid-cols-3 gap-2 text-xs text-slate-600">
                        <div>
                          <dt className="text-slate-400">Giới tính / Ngày sinh</dt>
                          <dd className="font-medium text-slate-800 mt-0.5">
                            {passenger.gender} • {passenger.dateOfBirth || "Chưa cập nhật"}
                          </dd>
                        </div>
                        <div>
                          <dt className="text-slate-400">CCCD / Hộ chiếu</dt>
                          <dd className="font-mono font-medium text-slate-800 mt-0.5">
                            {passenger.idNumber}
                          </dd>
                        </div>
                        <div>
                          <dt className="text-slate-400">Ghi chú</dt>
                          <dd className="font-medium text-slate-800 mt-0.5">
                            {passenger.note || "Không có"}
                          </dd>
                        </div>
                      </dl>
                    )}
                  </div>
                );
              })}
            </div>
          </section>

          {/* Card 3: Booking Status & Audit History */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 sm:p-6 shadow-xs space-y-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <h2 className="text-base sm:text-lg font-bold text-slate-900">
                3. Lịch sử thay đổi đơn đặt
              </h2>
              <span className="text-xs text-slate-400">Bảo lưu lịch sử, không xóa vật lý</span>
            </div>

            {booking.history.length === 0 ? (
              <p className="text-xs text-slate-500">Chưa có bản ghi lịch sử nào.</p>
            ) : (
              <ol className="relative border-l-2 border-blue-100 ml-2.5 space-y-4">
                {booking.history.map((event) => (
                  <li key={event.id} className="pl-5 relative">
                    <span
                      className="absolute -left-[7px] top-1 h-3 w-3 rounded-full bg-blue-600 ring-4 ring-blue-50"
                      aria-hidden="true"
                    />
                    <p className="text-[11px] font-mono text-slate-500">{event.timestamp}</p>
                    <p className="text-sm font-bold text-slate-900 mt-0.5">{event.title}</p>
                    <p className="text-xs text-slate-600 mt-0.5 leading-relaxed">{event.detail}</p>
                  </li>
                ))}
              </ol>
            )}
          </section>
        </div>

        {/* Right Column */}
        <aside className="lg:col-span-4 space-y-6">
          {/* Card 1: Payment Summary (Mock Data — NO VAT) */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
            <h2 className="text-base font-bold text-slate-900">Chi tiết thanh toán</h2>

            <dl className="space-y-2 text-xs sm:text-sm">
              <div className="flex items-center justify-between gap-2">
                <dt className="text-slate-500">Trạng thái thanh toán</dt>
                <dd>
                  <CustomerStatusBadge label={pMeta.label} tone={pMeta.tone} />
                </dd>
              </div>
              <div className="flex items-start justify-between gap-2">
                <dt className="text-slate-500 shrink-0">Phương thức</dt>
                <dd className="text-right font-medium text-slate-900">{paymentMethodLabel}</dd>
              </div>
              <div className="flex items-center justify-between gap-2">
                <dt className="text-slate-500">Mã giao dịch (Mock)</dt>
                <dd className="font-mono font-semibold text-slate-800">
                  {booking.paymentRef || "Chưa phát sinh"}
                </dd>
              </div>
            </dl>

            {booking.paymentNote ? (
              <p className="rounded-xl border border-slate-200 bg-slate-50 p-3 text-xs text-slate-700 leading-relaxed">
                {booking.paymentNote}
              </p>
            ) : null}

            <div className="border-t border-slate-100 pt-3 space-y-2 text-xs sm:text-sm">
              <p className="text-[11px] font-semibold uppercase tracking-wider text-slate-400">
                Bảng kê tạm tính (Mock Data)
              </p>
              <div className="flex justify-between text-slate-700">
                <span>
                  Người lớn ({booking.adultCount} × {formatVnd(booking.adultUnitPrice)})
                </span>
                <span className="font-semibold">
                  {formatVnd(booking.adultCount * booking.adultUnitPrice)}
                </span>
              </div>
              {booking.childCount > 0 ? (
                <div className="flex justify-between text-slate-700">
                  <span>
                    Trẻ em ({booking.childCount} × {formatVnd(booking.childUnitPrice)})
                  </span>
                  <span className="font-semibold">
                    {formatVnd(booking.childCount * booking.childUnitPrice)}
                  </span>
                </div>
              ) : null}
              {booking.infantCount > 0 ? (
                <div className="flex justify-between text-slate-700">
                  <span>
                    Em bé ({booking.infantCount} × {formatVnd(booking.infantUnitPrice)})
                  </span>
                  <span className="font-semibold">
                    {formatVnd(booking.infantCount * booking.infantUnitPrice)}
                  </span>
                </div>
              ) : null}

              <div className="border-t border-slate-200 pt-3 mt-2 flex items-baseline justify-between">
                <span className="text-sm font-bold text-slate-900">Tổng tiền tạm tính</span>
                <span className="text-xl font-extrabold text-blue-700">
                  {formatVnd(booking.estimatedTotal)}
                </span>
              </div>
              <p className="text-[11px] text-slate-500 leading-relaxed">
                Số tiền hiển thị dựa trên Mock Data. Giá cuối cùng, xác nhận giao dịch thanh toán và các nghiệp vụ tài chính thực tế do Backend quyết định.
              </p>
            </div>

            {booking.bookingStatus === "CHO_THANH_TOAN" ? (
              <Link
                href={`/customer/payment?booking=${booking.bookingCode}`}
                className="block w-full text-center rounded-xl bg-amber-500 px-4 py-2.5 text-sm font-bold text-white hover:bg-amber-600 transition-colors"
              >
                Tiến hành thanh toán mô phỏng →
              </Link>
            ) : null}
          </section>

          {/* Card 2: Contact Info */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
            <h2 className="text-base font-bold text-slate-900">Thông tin liên hệ</h2>
            <dl className="space-y-2 text-xs sm:text-sm">
              <div>
                <dt className="text-slate-500">Họ và tên người đặt</dt>
                <dd className="font-semibold text-slate-900">{booking.contactName}</dd>
              </div>
              <div>
                <dt className="text-slate-500">Số điện thoại</dt>
                <dd className="font-semibold text-slate-900">{booking.contactPhone}</dd>
              </div>
              <div>
                <dt className="text-slate-500">Email nhận thông tin</dt>
                <dd className="font-semibold text-slate-900 break-all">{booking.contactEmail}</dd>
              </div>
              <div>
                <dt className="text-slate-500">Yêu cầu đặc biệt</dt>
                <dd className="text-slate-700">
                  {booking.specialRequest || "Không có yêu cầu đặc biệt"}
                </dd>
              </div>
            </dl>
          </section>

          {/* Card 3: Cancellation Policy Reference + Deferred Scope Note */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
            <h2 className="text-base font-bold text-slate-900">Chính sách hủy tham khảo</h2>
            {linkedTour && linkedTour.cancellationPolicies.length > 0 ? (
              <ul className="space-y-2 text-xs text-slate-600">
                {linkedTour.cancellationPolicies.map((row) => (
                  <li
                    key={row.windowLabel}
                    className="rounded-xl border border-slate-100 bg-slate-50 p-2.5 space-y-0.5"
                  >
                    <p className="font-bold text-slate-800">{row.windowLabel}</p>
                    <p>{row.feeNote}</p>
                    <p className="text-slate-500">{row.refundNote}</p>
                  </li>
                ))}
              </ul>
            ) : (
              <p className="text-xs text-slate-500">
                Áp dụng theo quy định chính sách hủy chuẩn của DPV TourDuLich.
              </p>
            )}
            <div className="rounded-xl border border-dashed border-slate-300 bg-slate-50 p-3 text-[11px] text-slate-600 leading-relaxed">
              <strong>Lưu ý phạm vi:</strong> Chức năng <em>Yêu cầu hủy Tour</em> thuộc nhóm mở rộng giai đoạn tiếp theo và chưa triển khai trong đợt này. Frontend không tự tính phí hủy hay số tiền hoàn.
            </div>
          </section>
        </aside>
      </div>
    </div>
  );
}
