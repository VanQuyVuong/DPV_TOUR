export interface StatusBadgeStyle {
  label: string;
  className: string;
}

export const DEPARTURE_STATUS_META: Record<string, StatusBadgeStyle> = {
  MO_DANG_KY: {
    label: "Mở đăng ký",
    className: "border-blue-200 bg-blue-50 text-blue-700",
  },
  DA_DAY: {
    label: "Đã đầy chỗ",
    className: "border-amber-200 bg-amber-50 text-amber-800",
  },
  DONG_DANG_KY: {
    label: "Đóng đăng ký",
    className: "border-slate-200 bg-slate-100 text-slate-700",
  },
  DA_KHOI_HANH: {
    label: "Đã khởi hành",
    className: "border-indigo-200 bg-indigo-50 text-indigo-700",
  },
  DANG_DI: {
    label: "Đang diễn ra",
    className: "border-teal-200 bg-teal-50 text-teal-700",
  },
  DA_HOAN_THANH: {
    label: "Đã hoàn thành",
    className: "border-emerald-200 bg-emerald-50 text-emerald-700",
  },
};

export const ASSIGNMENT_STATUS_META: Record<string, StatusBadgeStyle> = {
  DA_PHAN_CONG: {
    label: "Đã phân công",
    className: "border-blue-200 bg-blue-50 text-blue-700",
  },
  DA_XAC_NHAN: {
    label: "Đã xác nhận",
    className: "border-emerald-200 bg-emerald-50 text-emerald-700",
  },
  DANG_THAM_GIA: {
    label: "Đang dẫn đoàn",
    className: "border-teal-200 bg-teal-50 text-teal-700",
  },
};

export const GUIDE_ROLE_META: Record<string, StatusBadgeStyle> = {
  HDV_CHINH: {
    label: "HDV Chính",
    className: "border-cyan-200 bg-cyan-50 text-cyan-800",
  },
  HDV_PHU: {
    label: "HDV Phụ",
    className: "border-slate-200 bg-slate-100 text-slate-700",
  },
  HDV: {
    label: "Hướng dẫn viên",
    className: "border-blue-200 bg-blue-50 text-blue-700",
  },
};

export const PASSENGER_TYPE_LABELS: Record<string, string> = {
  NGUOI_LON: "Người lớn",
  TRE_EM: "Trẻ em",
  EM_BE: "Em bé",
};

export function getDepartureStatusBadge(code: string): StatusBadgeStyle {
  return (
    DEPARTURE_STATUS_META[code] ?? {
      label: code,
      className: "border-slate-200 bg-slate-100 text-slate-700",
    }
  );
}

export function getAssignmentStatusBadge(code: string): StatusBadgeStyle {
  return (
    ASSIGNMENT_STATUS_META[code] ?? {
      label: code,
      className: "border-slate-200 bg-slate-100 text-slate-700",
    }
  );
}

export function getGuideRoleBadge(code: string): StatusBadgeStyle {
  return (
    GUIDE_ROLE_META[code] ?? {
      label: code,
      className: "border-slate-200 bg-slate-100 text-slate-700",
    }
  );
}

export function formatPassengerTypeLabel(code: string): string {
  return PASSENGER_TYPE_LABELS[code.trim().toUpperCase()] ?? code;
}

export function formatUtcDate(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  }).format(d);
}

export function formatUtcDateTime(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "short",
  }).format(d);
}
