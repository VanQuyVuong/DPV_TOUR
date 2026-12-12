"use client";

import Link from "next/link";
import { useRouter, useSearchParams } from "next/navigation";
import { useMemo, useState, type FormEvent } from "react";
import { isValidEmail } from "@/features/auth/services/auth.mock";
import { formatVnd } from "../services/customer.mock";
import type { BookingPassenger } from "../types/customer.types";
import { useCustomerContext } from "./CustomerContext";
import {
  BookingFlowStepper,
  CustomerConfirmModal,
  CustomerStatusBadge,
} from "./CustomerUiPrimitives";

type DraftPassenger = Omit<BookingPassenger, "id"> & { tempId: string };

function buildInitialPassengers(
  adults: number,
  children: number,
  infants: number,
  defaultName: string
): DraftPassenger[] {
  const list: DraftPassenger[] = [];
  for (let i = 0; i < Math.max(1, adults); i++) {
    list.push({
      tempId: `A-${i}`,
      fullName: i === 0 ? defaultName : "",
      passengerType: "NGUOI_LON",
      gender: "Nam",
      dateOfBirth: i === 0 ? "1991-04-12" : "",
      idNumber: i === 0 ? "001091012384" : "",
      note: i === 0 ? "Người đại diện đoàn" : "",
    });
  }
  for (let i = 0; i < Math.max(0, children); i++) {
    list.push({
      tempId: `C-${i}`,
      fullName: "",
      passengerType: "TRE_EM",
      gender: "Nam",
      dateOfBirth: "",
      idNumber: "",
      note: "",
    });
  }
  for (let i = 0; i < Math.max(0, infants); i++) {
    list.push({
      tempId: `I-${i}`,
      fullName: "",
      passengerType: "EM_BE",
      gender: "Nam",
      dateOfBirth: "",
      idNumber: "",
      note: "",
    });
  }
  return list;
}

export function CustomerBookingScreen() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const { currentUser, tours, getDeparturesForTour, createDraftBooking } = useCustomerContext();

  const initialTourId = searchParams.get("tour");
  const initialDepId = searchParams.get("departure");
  const initAdults = Math.min(8, Math.max(1, Number(searchParams.get("adults") || "2") || 2));
  const initChildren = Math.min(6, Math.max(0, Number(searchParams.get("children") || "0") || 0));
  const initInfants = Math.min(4, Math.max(0, Number(searchParams.get("infants") || "0") || 0));

  const [selectedTourId, setSelectedTourId] = useState<string>(() => {
    if (initialTourId && tours.some((t) => t.id === initialTourId)) return initialTourId;
    return tours[0].id;
  });

  const tourDepartures = useMemo(
    () =>
      getDeparturesForTour(selectedTourId).filter(
        (d) => d.status === "MO_DANG_KY" && d.remainingSeats > 0
      ),
    [selectedTourId, getDeparturesForTour]
  );

  const [selectedDepartureId, setSelectedDepartureId] = useState<string>(() => {
    if (initialDepId && tourDepartures.some((d) => d.id === initialDepId)) return initialDepId;
    return tourDepartures[0]?.id ?? "";
  });

  const selectedTour = useMemo(
    () => tours.find((t) => t.id === selectedTourId) ?? tours[0],
    [tours, selectedTourId]
  );

  const selectedDeparture = useMemo(
    () => tourDepartures.find((d) => d.id === selectedDepartureId) ?? tourDepartures[0],
    [tourDepartures, selectedDepartureId]
  );

  const [contactName, setContactName] = useState(currentUser?.fullName ?? "");
  const [contactPhone, setContactPhone] = useState(currentUser?.phone ?? "");
  const [contactEmail, setContactEmail] = useState(currentUser?.email ?? "");
  const [specialRequest, setSpecialRequest] = useState("");
  const [passengers, setPassengers] = useState<DraftPassenger[]>(() =>
    buildInitialPassengers(initAdults, initChildren, initInfants, currentUser?.fullName ?? "")
  );
  const [agreedTerms, setAgreedTerms] = useState(false);
  const [validationError, setValidationError] = useState("");
  const [confirmOpen, setConfirmOpen] = useState(false);

  const adultCount = passengers.filter((p) => p.passengerType === "NGUOI_LON").length;
  const childCount = passengers.filter((p) => p.passengerType === "TRE_EM").length;
  const infantCount = passengers.filter((p) => p.passengerType === "EM_BE").length;
  const payingCount = adultCount + childCount;

  const estimatedTotal = selectedDeparture
    ? adultCount * selectedDeparture.adultPrice +
      childCount * selectedDeparture.childPrice +
      infantCount * selectedDeparture.infantPrice
    : 0;

  const handleTourChange = (nextTourId: string) => {
    setSelectedTourId(nextTourId);
    const nextDeps = getDeparturesForTour(nextTourId).filter(
      (d) => d.status === "MO_DANG_KY" && d.remainingSeats > 0
    );
    setSelectedDepartureId(nextDeps[0]?.id ?? "");
  };

  const addPassenger = (type: DraftPassenger["passengerType"]) => {
    setPassengers((prev) => [
      ...prev,
      {
        tempId: `${type}-${Date.now()}-${Math.random().toString(36).slice(2, 5)}`,
        fullName: "",
        passengerType: type,
        gender: "Nam",
        dateOfBirth: "",
        idNumber: "",
        note: "",
      },
    ]);
  };

  const removePassenger = (tempId: string) => {
    setPassengers((prev) => (prev.length <= 1 ? prev : prev.filter((p) => p.tempId !== tempId)));
  };

  const updatePassengerField = <K extends keyof DraftPassenger>(
    tempId: string,
    field: K,
    value: DraftPassenger[K]
  ) => {
    setPassengers((prev) =>
      prev.map((p) => (p.tempId === tempId ? { ...p, [field]: value } : p))
    );
  };

  const fillSamplePassengers = () => {
    setContactName(currentUser?.fullName ?? "Nguyễn Hoàng Nam");
    setContactPhone(currentUser?.phone ?? "0918 889 922");
    setContactEmail(currentUser?.email ?? "hoangnam.dev@gmail.com");
    setSpecialRequest("Ưu tiên sắp xếp ghế gần nhau, có 01 khách ăn chay buổi tối.");
    setPassengers([
      {
        tempId: "DEMO-1",
        fullName: "Nguyễn Hoàng Nam",
        passengerType: "NGUOI_LON",
        gender: "Nam",
        dateOfBirth: "1991-04-12",
        idNumber: "001091012384",
        note: "Trưởng đoàn",
      },
      {
        tempId: "DEMO-2",
        fullName: "Trần Mai Anh",
        passengerType: "NGUOI_LON",
        gender: "Nữ",
        dateOfBirth: "1994-09-28",
        idNumber: "001194089841",
        note: "Ăn chay thanh đạm",
      },
    ]);
    setAgreedTerms(true);
    setValidationError("");
  };

  const handleValidateBeforeConfirm = (e: FormEvent) => {
    e.preventDefault();
    setValidationError("");

    if (!selectedDeparture) {
      setValidationError("Vui lòng chọn một đợt khởi hành còn chỗ mở bán.");
      return;
    }

    if (adultCount < 1) {
      setValidationError("Đơn đặt Tour cần tối thiểu 01 hành khách Người lớn.");
      return;
    }

    if (payingCount > selectedDeparture.remainingSeats) {
      setValidationError(
        `Số lượng khách (${payingCount}) vượt quá số chỗ hiển thị mẫu của đợt ${selectedDeparture.code} (${selectedDeparture.remainingSeats} chỗ).`
      );
      return;
    }

    if (contactName.trim().length < 2) {
      setValidationError("Vui lòng nhập họ tên người liên hệ đặt Tour.");
      return;
    }

    if (!/^[0-9\s+.-]{9,15}$/.test(contactPhone.trim())) {
      setValidationError("Số điện thoại người liên hệ chưa hợp lệ.");
      return;
    }

    if (!isValidEmail(contactEmail)) {
      setValidationError("Email nhận thông tin xác nhận đơn chưa đúng định dạng.");
      return;
    }

    for (let i = 0; i < passengers.length; i++) {
      const p = passengers[i];
      if (p.fullName.trim().length < 2) {
        setValidationError(`Vui lòng nhập họ tên đầy đủ cho Hành khách #${i + 1}.`);
        return;
      }
      if (!p.dateOfBirth.trim()) {
        setValidationError(`Vui lòng nhập ngày sinh cho Hành khách #${i + 1} (${p.fullName}).`);
        return;
      }
      if (p.passengerType === "NGUOI_LON" && p.idNumber.trim().length < 6) {
        setValidationError(`Vui lòng nhập số CCCD / Hộ chiếu cho Hành khách #${i + 1} (${p.fullName}).`);
        return;
      }
    }

    if (!agreedTerms) {
      setValidationError("Vui lòng xác nhận thông tin hành khách đã kê khai chính xác trước khi tiếp tục.");
      return;
    }

    setConfirmOpen(true);
  };

  const handleConfirmCreateBooking = () => {
    if (!selectedDeparture) return;
    setConfirmOpen(false);

    const created = createDraftBooking({
      tourId: selectedTour.id,
      departureId: selectedDeparture.id,
      contactName,
      contactPhone,
      contactEmail,
      specialRequest,
      passengers: passengers.map((p) => ({
        fullName: p.fullName.trim(),
        passengerType: p.passengerType,
        gender: p.gender,
        dateOfBirth: p.dateOfBirth,
        idNumber: p.idNumber.trim() || "Theo giấy khai sinh",
        note: p.note?.trim() || undefined,
      })),
    });

    if (created) {
      router.push(`/customer/payment?booking=${encodeURIComponent(created.bookingCode)}`);
    }
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 py-6 sm:py-8 space-y-6">
      <BookingFlowStepper currentStep={2} />

      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
        <div>
          <p className="text-[11px] font-bold tracking-wider text-blue-700 uppercase">
            DPVWEBUserDatTour • KHỞI TẠO ĐƠN ĐẶT
          </p>
          <h1 className="text-2xl sm:text-3xl font-bold text-slate-900">Thông Tin Đặt Tour &amp; Hành Khách</h1>
        </div>
        <button
          type="button"
          onClick={fillSamplePassengers}
          className="self-start sm:self-auto rounded-xl border border-blue-200 bg-blue-50 px-3.5 py-2 text-xs font-bold text-blue-700 hover:bg-blue-100"
        >
          Điền mẫu nhanh (Demo)
        </button>
      </div>

      {!currentUser ? (
        <div className="rounded-2xl border border-amber-200 bg-amber-50 p-4 flex flex-col sm:flex-row sm:items-center justify-between gap-3 text-xs sm:text-sm text-amber-950">
          <p>
            <strong>Lưu ý tài khoản:</strong> Bạn đang duyệt ở chế độ chưa đăng nhập. Khi xác nhận đặt Tour, hệ thống
            mô phỏng sẽ gắn đơn vào tài khoản khách hàng mẫu, hoặc bạn có thể đăng nhập trước.
          </p>
          <Link
            href="/auth/login?next=/customer/booking"
            className="shrink-0 rounded-xl bg-amber-700 px-3.5 py-2 text-xs font-bold text-white hover:bg-amber-800"
          >
            Đăng nhập ngay
          </Link>
        </div>
      ) : null}

      {validationError ? (
        <div
          role="alert"
          className="rounded-2xl border border-red-200 bg-red-50 px-4 py-3 text-xs sm:text-sm font-semibold text-red-800"
        >
          {validationError}
        </div>
      ) : null}

      <form onSubmit={handleValidateBeforeConfirm} className="grid grid-cols-1 lg:grid-cols-12 gap-6">
        {/* Left 8 cols: Structured Form */}
        <div className="lg:col-span-8 space-y-5">
          {/* 1. Select Tour & Departure */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
            <h2 className="text-base font-bold text-slate-900">1. Xác Nhận Tour &amp; Đợt Khởi Hành</h2>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3.5">
              <div>
                <label htmlFor="booking-tour-select" className="block text-xs font-bold text-slate-700">
                  Chương trình Tour <span className="text-red-600">*</span>
                </label>
                <select
                  id="booking-tour-select"
                  value={selectedTour.id}
                  onChange={(e) => handleTourChange(e.target.value)}
                  className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2.5 text-sm font-semibold focus:border-blue-500 focus:bg-white focus:outline-none"
                >
                  {tours.map((t) => (
                    <option key={t.id} value={t.id}>
                      {t.code} — {t.name}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label htmlFor="booking-dep-select" className="block text-xs font-bold text-slate-700">
                  Đợt khởi hành (DOT_KHOI_HANH) <span className="text-red-600">*</span>
                </label>
                <select
                  id="booking-dep-select"
                  value={selectedDeparture?.id ?? ""}
                  onChange={(e) => setSelectedDepartureId(e.target.value)}
                  className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2.5 text-sm font-semibold focus:border-blue-500 focus:bg-white focus:outline-none"
                >
                  {tourDepartures.map((d) => (
                    <option key={d.id} value={d.id}>
                      {d.code} ({d.startDate} – {d.endDate}) • Còn {d.remainingSeats} chỗ
                    </option>
                  ))}
                </select>
              </div>
            </div>
          </section>

          {/* 2. Contact Information */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
            <div>
              <h2 className="text-base font-bold text-slate-900">2. Thông Tin Liên Hệ Người Đặt Tour</h2>
              <p className="text-xs text-slate-500 mt-0.5">
                Thông tin xác nhận đơn đặt và hướng dẫn tập trung sẽ được gửi tới đầu mối này.
              </p>
            </div>

            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3.5">
              <div>
                <label htmlFor="contact-name" className="block text-xs font-bold text-slate-700">
                  Họ và tên người đặt <span className="text-red-600">*</span>
                </label>
                <input
                  id="contact-name"
                  type="text"
                  value={contactName}
                  onChange={(e) => setContactName(e.target.value)}
                  placeholder="Nguyễn Hoàng Nam"
                  className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                />
              </div>
              <div>
                <label htmlFor="contact-phone" className="block text-xs font-bold text-slate-700">
                  Số điện thoại di động <span className="text-red-600">*</span>
                </label>
                <input
                  id="contact-phone"
                  type="tel"
                  value={contactPhone}
                  onChange={(e) => setContactPhone(e.target.value)}
                  placeholder="0918 889 922"
                  className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                />
              </div>
              <div>
                <label htmlFor="contact-email" className="block text-xs font-bold text-slate-700">
                  Email nhận thông tin đơn <span className="text-red-600">*</span>
                </label>
                <input
                  id="contact-email"
                  type="email"
                  value={contactEmail}
                  onChange={(e) => setContactEmail(e.target.value)}
                  placeholder="hoangnam.dev@gmail.com"
                  className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
                />
              </div>
            </div>

            <div>
              <label htmlFor="contact-note" className="block text-xs font-bold text-slate-700">
                Ghi chú đặc biệt cho đoàn (tùy chọn)
              </label>
              <textarea
                id="contact-note"
                rows={2}
                value={specialRequest}
                onChange={(e) => setSpecialRequest(e.target.value)}
                placeholder="VD: Yêu cầu chế độ ăn chay, dị ứng thực phẩm, ưu tiên phòng gần nhau..."
                className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm focus:border-blue-500 focus:bg-white focus:outline-none"
              />
            </div>
          </section>

          {/* 3. Passengers List */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
            <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
              <div>
                <h2 className="text-base font-bold text-slate-900">
                  3. Danh Sách Hành Khách Tham Gia ({passengers.length} khách)
                </h2>
                <p className="text-xs text-slate-500 mt-0.5">
                  Kê khai theo giấy tờ tùy thân để làm thủ tục bảo hiểm du lịch và lưu trú.
                </p>
              </div>
              <div className="flex flex-wrap gap-1.5">
                <button
                  type="button"
                  onClick={() => addPassenger("NGUOI_LON")}
                  className="rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1.5 text-xs font-bold text-blue-700 hover:bg-blue-100"
                >
                  + Người lớn
                </button>
                <button
                  type="button"
                  onClick={() => addPassenger("TRE_EM")}
                  className="rounded-lg border border-slate-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                >
                  + Trẻ em
                </button>
                <button
                  type="button"
                  onClick={() => addPassenger("EM_BE")}
                  className="rounded-lg border border-slate-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                >
                  + Em bé
                </button>
              </div>
            </div>

            <div className="space-y-3.5">
              {passengers.map((p, idx) => (
                <div key={p.tempId} className="rounded-2xl border border-slate-200 bg-slate-50/70 p-4 space-y-3">
                  <div className="flex items-center justify-between gap-2">
                    <div className="flex items-center gap-2">
                      <span className="flex h-6 w-6 items-center justify-center rounded-full bg-blue-600 text-xs font-bold text-white">
                        {idx + 1}
                      </span>
                      <span className="text-xs font-bold text-slate-900">
                        Hành khách #{idx + 1} —{" "}
                        {p.passengerType === "NGUOI_LON"
                          ? "Người lớn"
                          : p.passengerType === "TRE_EM"
                            ? "Trẻ em"
                            : "Em bé"}
                      </span>
                    </div>
                    {passengers.length > 1 ? (
                      <button
                        type="button"
                        onClick={() => removePassenger(p.tempId)}
                        className="text-xs font-semibold text-red-600 hover:underline"
                      >
                        Xóa khách này
                      </button>
                    ) : null}
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                    <div className="sm:col-span-2">
                      <label className="block text-[11px] font-bold text-slate-600 uppercase">
                        Họ và tên <span className="text-red-600">*</span>
                      </label>
                      <input
                        type="text"
                        value={p.fullName}
                        onChange={(e) => updatePassengerField(p.tempId, "fullName", e.target.value)}
                        placeholder="NGUYỄN VĂN A"
                        className="mt-1 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                      />
                    </div>

                    <div>
                      <label className="block text-[11px] font-bold text-slate-600 uppercase">Giới tính</label>
                      <select
                        value={p.gender}
                        onChange={(e) =>
                          updatePassengerField(
                            p.tempId,
                            "gender",
                            e.target.value as DraftPassenger["gender"]
                          )
                        }
                        className="mt-1 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                      >
                        <option value="Nam">Nam</option>
                        <option value="Nữ">Nữ</option>
                        <option value="Khác">Khác</option>
                      </select>
                    </div>

                    <div>
                      <label className="block text-[11px] font-bold text-slate-600 uppercase">
                        Ngày sinh <span className="text-red-600">*</span>
                      </label>
                      <input
                        type="date"
                        value={p.dateOfBirth}
                        onChange={(e) => updatePassengerField(p.tempId, "dateOfBirth", e.target.value)}
                        className="mt-1 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                      />
                    </div>

                    <div className="sm:col-span-2">
                      <label className="block text-[11px] font-bold text-slate-600 uppercase">
                        {p.passengerType === "NGUOI_LON" ? "Số CCCD / Hộ chiếu *" : "Mã khai sinh / Hộ chiếu (nếu có)"}
                      </label>
                      <input
                        type="text"
                        value={p.idNumber}
                        onChange={(e) => updatePassengerField(p.tempId, "idNumber", e.target.value)}
                        placeholder="001091012384"
                        className="mt-1 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                      />
                    </div>

                    <div className="sm:col-span-2">
                      <label className="block text-[11px] font-bold text-slate-600 uppercase">
                        Lưu ý riêng (tùy chọn)
                      </label>
                      <input
                        type="text"
                        value={p.note ?? ""}
                        onChange={(e) => updatePassengerField(p.tempId, "note", e.target.value)}
                        placeholder="Ăn chay, dị ứng hải sản..."
                        className="mt-1 w-full rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
                      />
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </section>
        </div>

        {/* Right 4 cols: Booking Summary */}
        <aside className="lg:col-span-4">
          <div className="sticky top-20 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm space-y-4">
            <div className={`rounded-xl bg-gradient-to-br ${selectedTour.visualGradient} p-4 text-white`}>
              <span className="text-[11px] font-bold uppercase opacity-90">{selectedTour.code}</span>
              <h3 className="mt-1 text-sm sm:text-base font-bold leading-snug">{selectedTour.name}</h3>
            </div>

            {selectedDeparture ? (
              <div className="space-y-2 text-xs">
                <div className="flex items-center justify-between gap-2">
                  <span className="text-slate-500">Đợt khởi hành:</span>
                  <span className="font-bold text-blue-700">{selectedDeparture.code}</span>
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-slate-500">Thời gian:</span>
                  <span className="font-semibold text-slate-900">
                    {selectedDeparture.startDate} – {selectedDeparture.endDate}
                  </span>
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-slate-500">Điểm đón:</span>
                  <span className="font-medium text-slate-700 text-right truncate max-w-44">
                    {selectedDeparture.meetingPoint}
                  </span>
                </div>
                <div className="flex items-center justify-between gap-2">
                  <span className="text-slate-500">Chỗ hiển thị mẫu:</span>
                  <CustomerStatusBadge
                    label={`Còn ${selectedDeparture.remainingSeats} chỗ`}
                    tone={payingCount > selectedDeparture.remainingSeats ? "ERROR" : "SUCCESS"}
                    showDot={false}
                  />
                </div>
              </div>
            ) : null}

            {/* Mock Data Cost Breakdown (NO VAT/TAX) */}
            {selectedDeparture ? (
              <div className="pt-3 border-t border-slate-100 space-y-2 text-xs">
                <p className="text-[11px] font-bold text-slate-500 uppercase">Chi tiết tạm tính (Mock Data)</p>
                {adultCount > 0 ? (
                  <div className="flex justify-between">
                    <span className="text-slate-600">
                      Người lớn ({adultCount} × {formatVnd(selectedDeparture.adultPrice)})
                    </span>
                    <span className="font-semibold text-slate-900">
                      {formatVnd(adultCount * selectedDeparture.adultPrice)}
                    </span>
                  </div>
                ) : null}
                {childCount > 0 ? (
                  <div className="flex justify-between">
                    <span className="text-slate-600">
                      Trẻ em ({childCount} × {formatVnd(selectedDeparture.childPrice)})
                    </span>
                    <span className="font-semibold text-slate-900">
                      {formatVnd(childCount * selectedDeparture.childPrice)}
                    </span>
                  </div>
                ) : null}
                {infantCount > 0 ? (
                  <div className="flex justify-between">
                    <span className="text-slate-600">
                      Em bé ({infantCount} × {formatVnd(selectedDeparture.infantPrice)})
                    </span>
                    <span className="font-semibold text-slate-900">
                      {formatVnd(infantCount * selectedDeparture.infantPrice)}
                    </span>
                  </div>
                ) : null}

                <div className="pt-2.5 border-t border-slate-100 flex items-end justify-between gap-2">
                  <span className="text-xs font-bold text-slate-800">Tổng tạm tính:</span>
                  <span className="text-xl font-bold text-blue-700">{formatVnd(estimatedTotal)}</span>
                </div>
                <p className="text-[11px] text-slate-400 leading-relaxed">
                  Giá cuối cùng và trạng thái khóa chỗ sẽ do Backend xác thực. Chưa áp dụng giao dịch tài chính thật.
                </p>
              </div>
            ) : null}

            <label className="flex items-start gap-2 text-xs text-slate-600 cursor-pointer pt-1">
              <input
                type="checkbox"
                checked={agreedTerms}
                onChange={(e) => setAgreedTerms(e.target.checked)}
                className="mt-0.5 h-4 w-4 rounded border-slate-300 text-blue-600"
              />
              <span>Tôi xác nhận thông tin hành khách đã kê khai chính xác và muốn tiếp tục sang bước Thanh toán.</span>
            </label>

            <button
              type="submit"
              className="w-full rounded-xl bg-blue-600 px-4 py-3 text-sm font-bold text-white shadow-xs hover:bg-blue-700 transition-colors"
            >
              Xác nhận đơn đặt &amp; Tiếp tục →
            </button>

            <Link
              href={`/customer/tours/${selectedTour.id}`}
              className="block text-center text-xs font-semibold text-slate-500 hover:text-blue-700"
            >
              ← Quay lại chi tiết Tour
            </Link>
          </div>
        </aside>
      </form>

      <CustomerConfirmModal
        open={confirmOpen}
        title="Xác nhận khởi tạo đơn đặt Tour (Mô phỏng)"
        description={`Đơn đặt cho ${passengers.length} hành khách trên đợt ${selectedDeparture?.code ?? ""} với tổng tạm tính ${formatVnd(estimatedTotal)}. Đơn sẽ được tạo ở trạng thái Booking = CHO_THANH_TOAN và Payment = CHO_THANH_TOAN.`}
        confirmLabel="Xác nhận & Sang Thanh toán"
        onConfirm={handleConfirmCreateBooking}
        onCancel={() => setConfirmOpen(false)}
      />
    </div>
  );
}
