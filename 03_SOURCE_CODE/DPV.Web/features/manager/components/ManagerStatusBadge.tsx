"use client";

const TOUR_STATUS_META: Record<string, { label: string; className: string }> = {
  NHAP: { label: "Nháp", className: "bg-slate-100 text-slate-700 border-slate-200" },
  CHO_DUYET: { label: "Chờ duyệt", className: "bg-amber-50 text-amber-800 border-amber-200" },
  DA_DUYET: { label: "Đã duyệt", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  TU_CHOI: { label: "Yêu cầu sửa", className: "bg-rose-50 text-rose-700 border-rose-200" },
  CONG_KHAI: { label: "Công khai", className: "bg-blue-50 text-blue-700 border-blue-200" },
  NGUNG_BAN: { label: "Ngừng bán", className: "bg-zinc-100 text-zinc-600 border-zinc-200" },
};

const DEPARTURE_STATUS_META: Record<string, { label: string; className: string }> = {
  MOI_TAO: { label: "Mới tạo", className: "bg-slate-100 text-slate-700 border-slate-200" },
  MO_DANG_KY: { label: "Mở đăng ký", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  DA_DAY: { label: "Đã đầy", className: "bg-amber-50 text-amber-800 border-amber-200" },
  DONG_DANG_KY: { label: "Đóng đăng ký", className: "bg-slate-100 text-slate-700 border-slate-200" },
  DA_KHOI_HANH: { label: "Đã khởi hành", className: "bg-blue-50 text-blue-700 border-blue-200" },
  DANG_DI: { label: "Đang đi", className: "bg-indigo-50 text-indigo-700 border-indigo-200" },
  DA_HOAN_THANH: { label: "Đã hoàn thành", className: "bg-teal-50 text-teal-700 border-teal-200" },
  DA_HUY: { label: "Đã hủy", className: "bg-rose-50 text-rose-700 border-rose-200" },
};

const DEPARTMENT_STATUS_META: Record<string, { label: string; className: string }> = {
  HOAT_DONG: { label: "Hoạt động", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  NGUNG_HOAT_DONG: { label: "Ngừng hoạt động", className: "bg-zinc-100 text-zinc-600 border-zinc-200" },
};

const ASSIGNMENT_STATUS_META: Record<string, { label: string; className: string }> = {
  DANG_THAM_GIA: { label: "Đang phụ trách", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  DA_KET_THUC: { label: "Đã kết thúc", className: "bg-slate-100 text-slate-600 border-slate-200" },
  DA_PHAN_CONG: { label: "Đã phân công", className: "bg-blue-50 text-blue-700 border-blue-200" },
  DA_XAC_NHAN: { label: "Đã xác nhận", className: "bg-emerald-50 text-emerald-700 border-emerald-200" },
  DA_HUY: { label: "Đã hủy", className: "bg-rose-50 text-rose-700 border-rose-200" },
  TU_CHOI: { label: "Từ chối", className: "bg-rose-50 text-rose-700 border-rose-200" },
};

export function ManagerStatusBadge({
  status,
  kind = "tour",
}: {
  status: string;
  kind?: "tour" | "departure" | "department" | "assignment";
}) {
  const map =
    kind === "departure"
      ? DEPARTURE_STATUS_META
      : kind === "department"
        ? DEPARTMENT_STATUS_META
        : kind === "assignment"
          ? ASSIGNMENT_STATUS_META
          : TOUR_STATUS_META;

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

export function getDepartureStatusLabel(status: string): string {
  return DEPARTURE_STATUS_META[status]?.label ?? status;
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

export function toDateInputValue(iso: string | null | undefined): string {
  if (!iso) return "";
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return "";
  return date.toISOString().slice(0, 10);
}

export function translateAuditAction(action: string): string {
  const labels: Record<string, string> = {
    CREATE_TOUR: "Tạo tour mới",
    UPDATE_TOUR: "Cập nhật thông tin tour",
    SUBMIT_TOUR_FOR_REVIEW: "Gửi duyệt sang Trưởng ban",
    APPROVE_TOUR: "Trưởng ban đã duyệt",
    REQUEST_TOUR_CHANGES: "Trưởng ban yêu cầu chỉnh sửa",
    PUBLISH_TOUR: "Công khai tour",
    DISCONTINUE_TOUR: "Ngừng bán tour",
    RETURN_TOUR_TO_DRAFT: "Đưa về bản nháp",
  };
  return labels[action] ?? action;
}
