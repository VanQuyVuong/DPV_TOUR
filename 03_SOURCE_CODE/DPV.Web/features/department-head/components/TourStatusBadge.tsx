"use client";

const TOUR_STATUS_MAP: Record<string, { label: string; className: string }> = {
  NHAP: { label: "Nháp", className: "bg-slate-100 text-slate-700 border-slate-200" },
  CHO_DUYET: { label: "Chờ duyệt", className: "bg-amber-50 text-amber-800 border-amber-200" },
  DA_DUYET: { label: "Đã duyệt", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  TU_CHOI: { label: "Yêu cầu chỉnh sửa", className: "bg-rose-50 text-rose-700 border-rose-200" },
  CONG_KHAI: { label: "Công khai", className: "bg-blue-50 text-blue-700 border-blue-200" },
  NGUNG_BAN: { label: "Ngừng bán", className: "bg-zinc-100 text-zinc-600 border-zinc-200" },
};

const DEPARTURE_STATUS_MAP: Record<string, { label: string; className: string }> = {
  MOI_TAO: { label: "Mới tạo", className: "bg-slate-100 text-slate-700 border-slate-200" },
  MO_DANG_KY: { label: "Mở đăng ký", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  DA_DAY: { label: "Đã đầy", className: "bg-amber-50 text-amber-800 border-amber-200" },
  DONG_DANG_KY: { label: "Đóng đăng ký", className: "bg-slate-100 text-slate-700 border-slate-200" },
  DA_KHOI_HANH: { label: "Đã khởi hành", className: "bg-blue-50 text-blue-700 border-blue-200" },
  DANG_DI: { label: "Đang đi", className: "bg-indigo-50 text-indigo-700 border-indigo-200" },
  DA_HOAN_THANH: { label: "Đã hoàn thành", className: "bg-teal-50 text-teal-700 border-teal-200" },
  DA_HUY: { label: "Đã hủy", className: "bg-rose-50 text-rose-700 border-rose-200" },
};

export function TourStatusBadge({ status, kind = "tour" }: { status: string; kind?: "tour" | "departure" }) {
  const map = kind === "departure" ? DEPARTURE_STATUS_MAP : TOUR_STATUS_MAP;
  const meta = map[status] ?? {
    label: status,
    className: "bg-slate-100 text-slate-700 border-slate-200",
  };

  return (
    <span
      className={`inline-flex items-center rounded-full border px-2.5 py-0.5 text-xs font-medium whitespace-nowrap ${meta.className}`}
    >
      {meta.label}
    </span>
  );
}

export function DepartureStatusBadge({ status }: { status: string }) {
  return <TourStatusBadge status={status} kind="departure" />;
}

export function formatVnd(amount: number | null | undefined): string {
  if (amount === null || amount === undefined) return "—";
  return new Intl.NumberFormat("vi-VN", {
    style: "currency",
    currency: "VND",
    maximumFractionDigits: 0,
  }).format(amount);
}

export function formatUtcDate(iso: string | null | undefined, withTime = false): string {
  if (!iso) return "—";
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return "—";
  return new Intl.DateTimeFormat("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
    ...(withTime ? { hour: "2-digit", minute: "2-digit" } : {}),
  }).format(date);
}
