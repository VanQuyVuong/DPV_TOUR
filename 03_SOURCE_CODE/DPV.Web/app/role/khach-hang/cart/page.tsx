"use client";

import Link from "next/link";
import { useState } from "react";
import { formatVnd } from "@/features/customer/services/customer-api.service";
import {
  readCustomerCart,
  removeCartItem,
  writeCustomerCart,
} from "@/features/customer/services/customer-cart.storage";
import type { CartItem } from "@/features/customer/types/customer-api.types";

export default function KhachHangCartPage() {
  const [items, setItems] = useState<CartItem[]>(() => readCustomerCart());

  function updateCount(departureId: string, field: "adultCount" | "childCount" | "infantCount", delta: number) {
    const next = items.map((item) => {
      if (item.departureId !== departureId) return item;
      const min = field === "adultCount" ? 1 : 0;
      return { ...item, [field]: Math.max(min, item[field] + delta) };
    });
    setItems(next);
    writeCustomerCart(next);
  }

  return (
    <div className="space-y-5">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Giỏ hàng tạm (Phương án 1A)</h1>
        <p className="text-sm text-slate-600">Lưu tạm trên trình duyệt; khi đặt tour sẽ gửi lên Backend tính giá & giữ chỗ thật.</p>
      </div>

      {items.length === 0 ? (
        <div className="p-8 text-center bg-white rounded-xl border border-slate-200 text-slate-500 space-y-3">
          <p>Giỏ hàng của bạn đang trống.</p>
          <Link href="/role/khach-hang" className="inline-block px-4 py-2 rounded-lg bg-emerald-600 text-white text-sm">
            Chọn tour ngay
          </Link>
        </div>
      ) : (
        <div className="space-y-4">
          {items.map((item) => {
            const subtotal =
              item.adultCount * item.adultPrice +
              item.childCount * item.childPrice +
              item.infantCount * item.infantPrice;
            return (
              <div key={item.departureId} className="bg-white rounded-xl border border-slate-200 p-5 space-y-4">
                <div className="flex flex-wrap items-start justify-between gap-3">
                  <div>
                    <div className="text-xs font-semibold text-emerald-700">{item.tourCode} • {item.departureCode}</div>
                    <div className="font-semibold text-slate-900">{item.tourName}</div>
                    <div className="text-xs text-slate-500">
                      Khởi hành: {new Date(item.startDateUtc).toLocaleDateString("vi-VN")}
                    </div>
                  </div>
                  <button
                    type="button"
                    onClick={() => setItems(removeCartItem(item.departureId))}
                    className="text-xs text-red-600 hover:underline"
                  >
                    Xóa khỏi giỏ
                  </button>
                </div>

                <div className="flex flex-wrap items-center justify-between gap-4 pt-3 border-t border-slate-100">
                  <div className="flex flex-wrap gap-4 text-sm">
                    <div className="flex items-center gap-2">
                      <span>Người lớn:</span>
                      <button type="button" onClick={() => updateCount(item.departureId, "adultCount", -1)} className="px-2 py-0.5 border rounded">-</button>
                      <strong>{item.adultCount}</strong>
                      <button type="button" onClick={() => updateCount(item.departureId, "adultCount", 1)} className="px-2 py-0.5 border rounded">+</button>
                    </div>
                    <div className="flex items-center gap-2">
                      <span>Trẻ em:</span>
                      <button type="button" onClick={() => updateCount(item.departureId, "childCount", -1)} className="px-2 py-0.5 border rounded">-</button>
                      <strong>{item.childCount}</strong>
                      <button type="button" onClick={() => updateCount(item.departureId, "childCount", 1)} className="px-2 py-0.5 border rounded">+</button>
                    </div>
                    <div className="flex items-center gap-2">
                      <span>Em bé:</span>
                      <button type="button" onClick={() => updateCount(item.departureId, "infantCount", -1)} className="px-2 py-0.5 border rounded">-</button>
                      <strong>{item.infantCount}</strong>
                      <button type="button" onClick={() => updateCount(item.departureId, "infantCount", 1)} className="px-2 py-0.5 border rounded">+</button>
                    </div>
                  </div>

                  <div className="flex items-center gap-4">
                    <div className="text-right">
                      <div className="text-xs text-slate-500">Tạm tính</div>
                      <div className="font-bold text-emerald-700">{formatVnd(subtotal)}</div>
                    </div>
                    <Link
                      href={`/role/khach-hang/checkout?departureId=${encodeURIComponent(item.departureId)}`}
                      className="px-4 py-2 rounded-lg bg-emerald-600 text-white text-sm font-medium hover:bg-emerald-700"
                    >
                      Tiến hành đặt tour
                    </Link>
                  </div>
                </div>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
