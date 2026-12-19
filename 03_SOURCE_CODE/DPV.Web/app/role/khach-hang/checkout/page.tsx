"use client";

import { Suspense, useState } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { useToast } from "@/components/ui/DpvToast";
import { createBookingApi, formatVnd } from "@/features/customer/services/customer-api.service";
import { readCustomerCart, removeCartItem } from "@/features/customer/services/customer-cart.storage";
import type { CartItem } from "@/features/customer/types/customer-api.types";

interface PassengerFormRow {
  fullName: string;
  passengerType: "NGUOI_LON" | "TRE_EM" | "EM_BE";
  gender: string;
  nationality: string;
  documentNumber: string;
  phone: string;
  email: string;
  isContactPerson: boolean;
  note: string;
}

function buildInitialRows(matched: CartItem | null): PassengerFormRow[] {
  if (!matched) {
    return [
      {
        fullName: "",
        passengerType: "NGUOI_LON",
        gender: "NAM",
        nationality: "Việt Nam",
        documentNumber: "",
        phone: "",
        email: "",
        isContactPerson: true,
        note: "",
      },
    ];
  }
  const rows: PassengerFormRow[] = [];
  for (let i = 0; i < matched.adultCount; i++) {
    rows.push({
      fullName: "",
      passengerType: "NGUOI_LON",
      gender: "NAM",
      nationality: "Việt Nam",
      documentNumber: "",
      phone: "",
      email: "",
      isContactPerson: i === 0,
      note: "",
    });
  }
  for (let i = 0; i < matched.childCount; i++) {
    rows.push({
      fullName: "",
      passengerType: "TRE_EM",
      gender: "NAM",
      nationality: "Việt Nam",
      documentNumber: "",
      phone: "",
      email: "",
      isContactPerson: false,
      note: "",
    });
  }
  for (let i = 0; i < matched.infantCount; i++) {
    rows.push({
      fullName: "",
      passengerType: "EM_BE",
      gender: "NAM",
      nationality: "Việt Nam",
      documentNumber: "",
      phone: "",
      email: "",
      isContactPerson: false,
      note: "",
    });
  }
  return rows.length > 0 ? rows : buildInitialRows(null);
}

function CheckoutInner() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const { showToast } = useToast();
  const departureIdParam = searchParams.get("departureId") ?? "";

  const [cartItem] = useState<CartItem | null>(() => {
    const items = readCustomerCart();
    return (departureIdParam ? items.find((i) => i.departureId === departureIdParam) : items[0]) ?? null;
  });
  const [departureId] = useState(() => cartItem?.departureId ?? departureIdParam);
  const [note, setNote] = useState("");
  const [passengers, setPassengers] = useState<PassengerFormRow[]>(() => buildInitialRows(cartItem));
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  function updateRow(idx: number, patch: Partial<PassengerFormRow>) {
    setPassengers((prev) =>
      prev.map((row, i) => {
        if (patch.isContactPerson) {
          return { ...row, isContactPerson: i === idx };
        }
        return i === idx ? { ...row, ...patch } : row;
      })
    );
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    if (!departureId.trim()) {
      setError("Vui lòng chọn đợt khởi hành trước khi đặt tour.");
      return;
    }
    setSubmitting(true);
    try {
      const booking = await createBookingApi({
        departureId: departureId.trim(),
        note: note.trim() || undefined,
        passengers: passengers.map((p) => ({
          fullName: p.fullName.trim(),
          passengerType: p.passengerType,
          gender: p.gender || null,
          nationality: p.nationality || null,
          documentNumber: p.documentNumber.trim() || null,
          isContactPerson: p.isContactPerson,
          phone: p.phone.trim() || null,
          email: p.email.trim() || null,
          note: p.note.trim() || null,
        })),
      });
      removeCartItem(departureId.trim());
      showToast({
        variant: "success",
        title: `Đã tạo đơn đặt tour ${booking.code}`,
        description: "Chuyển sang bước thanh toán và xuất hóa đơn.",
      });
      router.push(`/role/khach-hang/bookings/${booking.id}`);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : "Đặt tour không thành công.");
    } finally {
      setSubmitting(false);
    }
  }

  const estimatedTotal = cartItem
    ? passengers.reduce((sum, p) => {
        if (p.passengerType === "NGUOI_LON") return sum + cartItem.adultPrice;
        if (p.passengerType === "TRE_EM") return sum + cartItem.childPrice;
        return sum + cartItem.infantPrice;
      }, 0)
    : 0;

  return (
    <form onSubmit={handleSubmit} className="space-y-6 dpv-fade-up">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Đặt tour &amp; Nhập danh sách hành khách</h1>
        {cartItem ? (
          <p className="text-sm text-slate-600 mt-1">
            {cartItem.tourName} • Đợt {cartItem.departureCode} • Tạm tính:{" "}
            <strong className="text-emerald-700">{formatVnd(estimatedTotal)}</strong>
          </p>
        ) : null}
      </div>

      {error ? <div className="p-4 rounded-xl bg-red-50 border border-red-200 text-red-700 text-sm">{error}</div> : null}

      <div className="bg-white rounded-xl border border-slate-200 p-5 space-y-4">
        <div className="flex items-center justify-between">
          <h2 className="font-semibold text-slate-900">Danh sách hành khách ({passengers.length})</h2>
          <button
            type="button"
            onClick={() =>
              setPassengers((prev) => [
                ...prev,
                {
                  fullName: "",
                  passengerType: "NGUOI_LON",
                  gender: "NAM",
                  nationality: "Việt Nam",
                  documentNumber: "",
                  phone: "",
                  email: "",
                  isContactPerson: false,
                  note: "",
                },
              ])
            }
            className="px-3 py-1.5 rounded-lg border border-slate-300 text-xs font-medium hover:bg-slate-50"
          >
            + Thêm hành khách
          </button>
        </div>

        <div className="space-y-4">
          {passengers.map((p, idx) => (
            <div key={idx} className="p-4 rounded-lg border border-slate-200 space-y-3">
              <div className="flex items-center justify-between text-xs">
                <label className="flex items-center gap-2 font-medium text-emerald-700">
                  <input
                    type="radio"
                    name="contactPerson"
                    checked={p.isContactPerson}
                    onChange={() => updateRow(idx, { isContactPerson: true })}
                  />
                  Người liên hệ chính
                </label>
                {passengers.length > 1 ? (
                  <button
                    type="button"
                    onClick={() => setPassengers((prev) => prev.filter((_, i) => i !== idx))}
                    className="text-red-600 hover:underline"
                  >
                    Xóa
                  </button>
                ) : null}
              </div>

              <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
                <input
                  required
                  value={p.fullName}
                  onChange={(e) => updateRow(idx, { fullName: e.target.value })}
                  placeholder="Họ và tên *"
                  className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
                />
                <select
                  value={p.passengerType}
                  onChange={(e) =>
                    updateRow(idx, { passengerType: e.target.value as PassengerFormRow["passengerType"] })
                  }
                  className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
                >
                  <option value="NGUOI_LON">Người lớn (NGUOI_LON)</option>
                  <option value="TRE_EM">Trẻ em (TRE_EM)</option>
                  <option value="EM_BE">Em bé (EM_BE)</option>
                </select>
                <input
                  value={p.phone}
                  onChange={(e) => updateRow(idx, { phone: e.target.value })}
                  placeholder={p.isContactPerson ? "Số điện thoại liên hệ *" : "Số điện thoại"}
                  required={p.isContactPerson}
                  className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
                />
                <input
                  value={p.documentNumber}
                  onChange={(e) => updateRow(idx, { documentNumber: e.target.value })}
                  placeholder="CCCD / Hộ chiếu"
                  className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
                />
                <input
                  value={p.nationality}
                  onChange={(e) => updateRow(idx, { nationality: e.target.value })}
                  placeholder="Quốc tịch"
                  className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
                />
                <input
                  value={p.note}
                  onChange={(e) => updateRow(idx, { note: e.target.value })}
                  placeholder="Ghi chú (ăn chay, dị ứng...)"
                  className="px-3 py-2 rounded-lg border border-slate-300 text-sm"
                />
              </div>
            </div>
          ))}
        </div>

        <textarea
          value={note}
          onChange={(e) => setNote(e.target.value)}
          rows={2}
          placeholder="Ghi chú chung cho đơn đặt tour..."
          className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
        />

        <div className="flex justify-end">
          <button
            type="submit"
            disabled={submitting}
            className="dpv-btn px-6 py-2.5 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700 disabled:opacity-50"
          >
            {submitting ? "Đang tạo Booking..." : "Xác nhận đặt tour"}
          </button>
        </div>
      </div>
    </form>
  );
}

export default function KhachHangCheckoutPage() {
  return (
    <Suspense fallback={<div className="py-12 text-center text-slate-500">Đang tải trang đặt tour...</div>}>
      <CheckoutInner />
    </Suspense>
  );
}
