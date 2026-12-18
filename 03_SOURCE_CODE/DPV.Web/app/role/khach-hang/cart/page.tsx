"use client";

import Link from "next/link";
import { useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { formatVnd } from "@/features/customer/services/customer-api.service";
import {
  readCustomerCart,
  removeCartItem,
  writeCustomerCart,
} from "@/features/customer/services/customer-cart.storage";
import type { CartItem } from "@/features/customer/types/customer-api.types";

export default function KhachHangCartPage() {
  const { showToast } = useToast();
  const [items, setItems] = useState<CartItem[]>(() => readCustomerCart());

  function updateCount(
    departureId: string,
    field: "adultCount" | "childCount" | "infantCount",
    delta: number
  ) {
    const next = items.map((item) => {
      if (item.departureId !== departureId) return item;
      const min = field === "adultCount" ? 1 : 0;
      return { ...item, [field]: Math.max(min, item[field] + delta) };
    });
    setItems(next);
    writeCustomerCart(next);
  }

  function handleRemove(item: CartItem) {
    setItems(removeCartItem(item.departureId));
    showToast({
      variant: "info",
      title: "Đã xóa khỏi giỏ hàng",
      description: `${item.tourName} (${item.departureCode})`,
    });
  }

  return (
    <div className="space-y-5 dpv-fade-up">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Giỏ hàng của bạn</h1>
        <p className="text-sm text-slate-600">
          Điều chỉnh số lượng khách trước khi chuyển sang bước nhập danh sách hành khách &amp; giữ chỗ.
        </p>
      </div>

      {items.length === 0 ? (
        <div className="p-10 text-center bg-white rounded-2xl border border-slate-200 text-slate-500 space-y-3">
          <p className="font-medium text-slate-700">Giỏ hàng của bạn đang trống.</p>
          <Link
            href="/role/khach-hang"
            className="dpv-btn inline-block px-5 py-2.5 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700"
          >
            Chọn chuyến đi ngay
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
              <div
                key={item.departureId}
                className="dpv-card bg-white rounded-2xl border border-slate-200 p-5 space-y-4"
              >
                <div className="flex flex-wrap items-start justify-between gap-4">
                  <div className="flex items-center gap-4 min-w-0">
                    <div className="h-20 w-28 shrink-0 overflow-hidden rounded-xl bg-slate-100">
                      <TourMediaImage
                        src={item.coverImageUrl}
                        alt={item.tourName}
                        fallbackTitle={item.tourCode}
                        className="h-full w-full object-cover"
                      />
                    </div>
                    <div className="min-w-0">
                      <div className="text-xs font-semibold text-emerald-700">
                        {item.tourCode} • {item.departureCode}
                      </div>
                      <div className="font-bold text-slate-900 truncate">{item.tourName}</div>
                      <div className="text-xs text-slate-500 mt-0.5">
                        Khởi hành: {new Date(item.startDateUtc).toLocaleDateString("vi-VN")}
                        {item.endDateUtc
                          ? ` → ${new Date(item.endDateUtc).toLocaleDateString("vi-VN")}`
                          : ""}
                      </div>
                    </div>
                  </div>
                  <button
                    type="button"
                    onClick={() => handleRemove(item)}
                    className="dpv-btn rounded-lg px-2.5 py-1 text-xs font-semibold text-red-600 hover:bg-red-50"
                  >
                    Xóa khỏi giỏ
                  </button>
                </div>

                <div className="flex flex-wrap items-center justify-between gap-4 pt-3 border-t border-slate-100">
                  <div className="flex flex-wrap gap-4 text-sm">
                    <div className="flex items-center gap-2">
                      <span className="text-slate-600">Người lớn:</span>
                      <button
                        type="button"
                        onClick={() => updateCount(item.departureId, "adultCount", -1)}
                        className="dpv-btn h-7 w-7 border border-slate-300 rounded-lg font-bold"
                      >
                        -
                      </button>
                      <strong className="w-5 text-center">{item.adultCount}</strong>
                      <button
                        type="button"
                        onClick={() => updateCount(item.departureId, "adultCount", 1)}
                        className="dpv-btn h-7 w-7 border border-slate-300 rounded-lg font-bold"
                      >
                        +
                      </button>
                    </div>
                    <div className="flex items-center gap-2">
                      <span className="text-slate-600">Trẻ em:</span>
                      <button
                        type="button"
                        onClick={() => updateCount(item.departureId, "childCount", -1)}
                        className="dpv-btn h-7 w-7 border border-slate-300 rounded-lg font-bold"
                      >
                        -
                      </button>
                      <strong className="w-5 text-center">{item.childCount}</strong>
                      <button
                        type="button"
                        onClick={() => updateCount(item.departureId, "childCount", 1)}
                        className="dpv-btn h-7 w-7 border border-slate-300 rounded-lg font-bold"
                      >
                        +
                      </button>
                    </div>
                    <div className="flex items-center gap-2">
                      <span className="text-slate-600">Em bé:</span>
                      <button
                        type="button"
                        onClick={() => updateCount(item.departureId, "infantCount", -1)}
                        className="dpv-btn h-7 w-7 border border-slate-300 rounded-lg font-bold"
                      >
                        -
                      </button>
                      <strong className="w-5 text-center">{item.infantCount}</strong>
                      <button
                        type="button"
                        onClick={() => updateCount(item.departureId, "infantCount", 1)}
                        className="dpv-btn h-7 w-7 border border-slate-300 rounded-lg font-bold"
                      >
                        +
                      </button>
                    </div>
                  </div>

                  <div className="flex items-center gap-4">
                    <div className="text-right">
                      <div className="text-xs text-slate-500">Tạm tính</div>
                      <div className="font-bold text-emerald-700">{formatVnd(subtotal)}</div>
                    </div>
                    <Link
                      href={`/role/khach-hang/checkout?departureId=${encodeURIComponent(item.departureId)}`}
                      className="dpv-btn px-4 py-2 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700 shadow-xs"
                    >
                      Tiến hành đặt tour →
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
