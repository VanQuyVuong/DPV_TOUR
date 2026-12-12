"use client";

import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from "react";
import {
  DEFAULT_MOCK_CUSTOMER,
  readStoredMockUser,
  saveStoredMockUser,
} from "@/features/auth/services/auth.mock";
import type { MockAuthUser } from "@/features/auth/types/auth.types";
import {
  INITIAL_CUSTOMER_BOOKINGS,
  MOCK_DEPARTURES,
  MOCK_TOURS,
} from "../services/customer.mock";
import type {
  BookingPassenger,
  CreateCustomerBookingInput,
  CustomerBooking,
  CustomerToast,
  CustomerTone,
  PaymentMethodCode,
  PaymentStatus,
  TourDeparture,
  TourProduct,
} from "../types/customer.types";

export interface CustomerContextValue {
  currentUser: MockAuthUser | null;
  tours: TourProduct[];
  departures: TourDeparture[];
  myBookings: CustomerBooking[];
  favoriteTourIds: string[];
  toasts: CustomerToast[];
  pushToast: (title: string, message: string, tone?: CustomerTone) => void;
  dismissToast: (id: string) => void;
  toggleFavorite: (tourId: string) => void;
  signInDemoCustomer: () => void;
  signOutDemoCustomer: () => void;
  getDeparturesForTour: (tourId: string) => TourDeparture[];
  getOwnedBookingByCode: (bookingCode: string) => {
    booking: CustomerBooking | null;
    isForbiddenOtherAccount: boolean;
  };
  createDraftBooking: (input: CreateCustomerBookingInput) => CustomerBooking | null;
  simulatePayment: (
    bookingCode: string,
    method: PaymentMethodCode,
    outcome: Exclude<PaymentStatus, "CHO_THANH_TOAN">
  ) => CustomerBooking | null;
  updateBookingPassenger: (
    bookingCode: string,
    passengerId: string,
    patch: Pick<BookingPassenger, "fullName" | "gender" | "dateOfBirth" | "idNumber" | "note">
  ) => boolean;
}

const CustomerContext = createContext<CustomerContextValue | null>(null);

function formatNowVi(): string {
  const now = new Date();
  const dd = String(now.getDate()).padStart(2, "0");
  const mm = String(now.getMonth() + 1).padStart(2, "0");
  const yyyy = now.getFullYear();
  const hh = String(now.getHours()).padStart(2, "0");
  const min = String(now.getMinutes()).padStart(2, "0");
  return `${dd}/${mm}/${yyyy} ${hh}:${min}`;
}

export function CustomerProvider({ children }: { children: ReactNode }) {
  const [currentUser, setCurrentUser] = useState<MockAuthUser | null>(
    () => readStoredMockUser() ?? DEFAULT_MOCK_CUSTOMER
  );
  const [allBookings, setAllBookings] = useState<CustomerBooking[]>(INITIAL_CUSTOMER_BOOKINGS);
  const [favoriteTourIds, setFavoriteTourIds] = useState<string[]>(["DPV-TOUR-01"]);
  const [toasts, setToasts] = useState<CustomerToast[]>([]);

  const dismissToast = useCallback((id: string) => {
    setToasts((prev) => prev.filter((t) => t.id !== id));
  }, []);

  const pushToast = useCallback((title: string, message: string, tone: CustomerTone = "INFO") => {
    const id = `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
    setToasts((prev) => [...prev.slice(-2), { id, title, message, tone }]);
    window.setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 4500);
  }, []);

  const toggleFavorite = useCallback(
    (tourId: string) => {
      setFavoriteTourIds((prev) => {
        const exists = prev.includes(tourId);
        pushToast(
          exists ? "Đã bỏ khỏi danh sách yêu thích" : "Đã lưu Tour yêu thích (Demo)",
          exists ? "Bạn có thể lưu lại bất cứ lúc nào." : "Tour đã được đánh dấu yêu thích trong phiên này.",
          exists ? "NEUTRAL" : "SUCCESS"
        );
        return exists ? prev.filter((id) => id !== tourId) : [...prev, tourId];
      });
    },
    [pushToast]
  );

  const signInDemoCustomer = useCallback(() => {
    saveStoredMockUser(DEFAULT_MOCK_CUSTOMER);
    setCurrentUser(DEFAULT_MOCK_CUSTOMER);
    pushToast("Đã đăng nhập Khách hàng mẫu", `Xin chào ${DEFAULT_MOCK_CUSTOMER.fullName}.`, "SUCCESS");
  }, [pushToast]);

  const signOutDemoCustomer = useCallback(() => {
    saveStoredMockUser(null);
    setCurrentUser(null);
    pushToast("Đã đăng xuất (Demo)", "Bạn đang duyệt ở chế độ khách chưa đăng nhập.", "INFO");
  }, [pushToast]);

  const getDeparturesForTour = useCallback(
    (tourId: string) => MOCK_DEPARTURES.filter((d) => d.tourId === tourId),
    []
  );

  const myBookings = useMemo(() => {
    if (!currentUser) return [];
    return allBookings.filter((b) => b.customerId === currentUser.id);
  }, [allBookings, currentUser]);

  const getOwnedBookingByCode = useCallback(
    (bookingCode: string) => {
      const normalized = bookingCode.trim().toLowerCase();
      const found = allBookings.find((b) => b.bookingCode.toLowerCase() === normalized);
      if (!found) return { booking: null, isForbiddenOtherAccount: false };
      if (!currentUser || found.customerId !== currentUser.id) {
        return { booking: null, isForbiddenOtherAccount: true };
      }
      return { booking: found, isForbiddenOtherAccount: false };
    },
    [allBookings, currentUser]
  );

  const createDraftBooking = useCallback(
    (input: CreateCustomerBookingInput): CustomerBooking | null => {
      const tour = MOCK_TOURS.find((t) => t.id === input.tourId);
      const departure = MOCK_DEPARTURES.find((d) => d.id === input.departureId);
      if (!tour || !departure) return null;

      const owner = currentUser ?? DEFAULT_MOCK_CUSTOMER;
      if (!currentUser) {
        saveStoredMockUser(owner);
        setCurrentUser(owner);
      }

      const adultCount = input.passengers.filter((p) => p.passengerType === "NGUOI_LON").length;
      const childCount = input.passengers.filter((p) => p.passengerType === "TRE_EM").length;
      const infantCount = input.passengers.filter((p) => p.passengerType === "EM_BE").length;

      // Tính tạm tính theo đơn giá Mock Data (giá cuối do Backend xác thực)
      const estimatedTotal =
        adultCount * departure.adultPrice +
        childCount * departure.childPrice +
        infantCount * departure.infantPrice;

      const codeNumber = String(100 + allBookings.length).padStart(5, "0");
      const bookingCode = `DPV-2026-${codeNumber}`;
      const stamp = formatNowVi();

      const created: CustomerBooking = {
        id: bookingCode,
        bookingCode,
        customerId: owner.id,
        tourId: tour.id,
        tourCode: tour.code,
        tourName: tour.name,
        tourDuration: tour.durationLabel,
        tourGradient: tour.visualGradient,
        departureId: departure.id,
        departureCode: departure.code,
        startDate: departure.startDate,
        endDate: departure.endDate,
        meetingTime: departure.meetingTime,
        meetingPoint: departure.meetingPoint,
        contactName: input.contactName.trim(),
        contactPhone: input.contactPhone.trim(),
        contactEmail: input.contactEmail.trim(),
        specialRequest: input.specialRequest.trim(),
        passengers: input.passengers.map((p, idx) => ({
          ...p,
          id: `BP-${Date.now()}-${idx}`,
        })),
        adultCount,
        childCount,
        infantCount,
        adultUnitPrice: departure.adultPrice,
        childUnitPrice: departure.childPrice,
        infantUnitPrice: departure.infantPrice,
        estimatedTotal,
        bookingStatus: "CHO_THANH_TOAN",
        paymentStatus: "CHO_THANH_TOAN",
        createdAt: stamp,
        holdDeadlineHint: "Thời hạn giữ chỗ mô phỏng: 15 phút (giá & chỗ cuối do Backend xác thực)",
        history: [
          {
            id: `H-${Date.now()}`,
            timestamp: stamp,
            title: "Khởi tạo đơn đặt Tour (Mô phỏng)",
            detail: `Booking: CHO_THANH_TOAN • Payment: CHO_THANH_TOAN • ${input.passengers.length} hành khách.`,
          },
        ],
      };

      setAllBookings((prev) => [created, ...prev]);
      pushToast(
        `Đã tạo đơn đặt ${bookingCode} (Mô phỏng)`,
        "Chuyển sang bước chọn phương thức thanh toán mô phỏng.",
        "SUCCESS"
      );
      return created;
    },
    [allBookings.length, currentUser, pushToast]
  );

  const simulatePayment = useCallback(
    (
      bookingCode: string,
      method: PaymentMethodCode,
      outcome: Exclude<PaymentStatus, "CHO_THANH_TOAN">
    ): CustomerBooking | null => {
      const target = allBookings.find(
        (b) => b.bookingCode.toLowerCase() === bookingCode.toLowerCase()
      );
      if (!target) return null;

      const stamp = formatNowVi();
      const refCode = `MOCK-${method.slice(0, 3)}-${Math.floor(100000 + Math.random() * 900000)}`;

      const nextBookingStatus =
        outcome === "THANH_CONG" ? "DA_XAC_NHAN" : "CHO_THANH_TOAN";
      const nextNote =
        outcome === "THANH_CONG"
          ? "Kết quả mô phỏng: Giao dịch thành công (không phát sinh trừ tiền thật)."
          : outcome === "DANG_XU_LY"
            ? "Kết quả mô phỏng: Giao dịch đang chờ cổng thanh toán phản hồi callback."
            : "Kết quả mô phỏng: Giao dịch thất bại — bạn có thể chọn phương thức khác và thử lại.";

      const updated: CustomerBooking = {
        ...target,
        bookingStatus: nextBookingStatus,
        paymentStatus: outcome,
        paymentMethod: method,
        paymentRef: refCode,
        paymentNote: nextNote,
        history: [
          ...target.history,
          {
            id: `H-${Date.now()}`,
            timestamp: stamp,
            title:
              outcome === "THANH_CONG"
                ? "Thanh toán thành công (Mô phỏng)"
                : outcome === "DANG_XU_LY"
                  ? "Giao dịch đang xử lý (Mô phỏng)"
                  : "Thanh toán thất bại (Mô phỏng)",
            detail: `Phương thức ${method} • Mã ${refCode} • Booking: ${nextBookingStatus} • Payment: ${outcome}`,
          },
        ],
      };

      setAllBookings((prev) =>
        prev.map((b) => (b.bookingCode === target.bookingCode ? updated : b))
      );

      pushToast(
        outcome === "THANH_CONG"
          ? "Thanh toán mô phỏng thành công"
          : outcome === "DANG_XU_LY"
            ? "Giao dịch đang chờ xử lý (Mô phỏng)"
            : "Thanh toán mô phỏng thất bại",
        `Đơn ${updated.bookingCode} • Trạng thái thanh toán: ${outcome}`,
        outcome === "THANH_CONG" ? "SUCCESS" : outcome === "DANG_XU_LY" ? "INFO" : "ERROR"
      );

      return updated;
    },
    [allBookings, pushToast]
  );

  const updateBookingPassenger = useCallback(
    (
      bookingCode: string,
      passengerId: string,
      patch: Pick<BookingPassenger, "fullName" | "gender" | "dateOfBirth" | "idNumber" | "note">
    ): boolean => {
      const target = allBookings.find(
        (b) =>
          b.bookingCode.toLowerCase() === bookingCode.toLowerCase() &&
          currentUser &&
          b.customerId === currentUser.id
      );
      if (!target || target.bookingStatus === "HOAN_THANH" || target.bookingStatus === "DA_HUY") {
        return false;
      }

      const stamp = formatNowVi();
      setAllBookings((prev) =>
        prev.map((b) => {
          if (b.bookingCode !== target.bookingCode) return b;
          return {
            ...b,
            passengers: b.passengers.map((p) =>
              p.id === passengerId ? { ...p, ...patch } : p
            ),
            history: [
              ...b.history,
              {
                id: `H-${Date.now()}`,
                timestamp: stamp,
                title: "Cập nhật thông tin hành khách (Mô phỏng)",
                detail: `Đã cập nhật hồ sơ hành khách ${patch.fullName}.`,
              },
            ],
          };
        })
      );

      pushToast("Đã cập nhật hành khách (Demo)", `Lưu thông tin ${patch.fullName} thành công.`, "SUCCESS");
      return true;
    },
    [allBookings, currentUser, pushToast]
  );

  const value = useMemo<CustomerContextValue>(
    () => ({
      currentUser,
      tours: MOCK_TOURS,
      departures: MOCK_DEPARTURES,
      myBookings,
      favoriteTourIds,
      toasts,
      pushToast,
      dismissToast,
      toggleFavorite,
      signInDemoCustomer,
      signOutDemoCustomer,
      getDeparturesForTour,
      getOwnedBookingByCode,
      createDraftBooking,
      simulatePayment,
      updateBookingPassenger,
    }),
    [
      currentUser,
      myBookings,
      favoriteTourIds,
      toasts,
      pushToast,
      dismissToast,
      toggleFavorite,
      signInDemoCustomer,
      signOutDemoCustomer,
      getDeparturesForTour,
      getOwnedBookingByCode,
      createDraftBooking,
      simulatePayment,
      updateBookingPassenger,
    ]
  );

  return <CustomerContext.Provider value={value}>{children}</CustomerContext.Provider>;
}

export function useCustomerContext(): CustomerContextValue {
  const ctx = useContext(CustomerContext);
  if (!ctx) {
    throw new Error("useCustomerContext must be used inside CustomerProvider");
  }
  return ctx;
}
