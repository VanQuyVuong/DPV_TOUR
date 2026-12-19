"use client";

export function TruongBanLoadingSkeleton({ label = "Đang tải dữ liệu..." }: { label?: string }) {
  return (
    <div className="dpv-fade-in space-y-4" aria-busy="true" aria-label={label}>
      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {[1, 2, 3, 4].map((item) => (
          <div
            key={item}
            className="h-24 rounded-2xl border border-slate-200 bg-white p-5 space-y-3"
          >
            <div className="dpv-skeleton h-3 w-24 rounded-md" />
            <div className="dpv-skeleton h-6 w-16 rounded-md" />
          </div>
        ))}
      </div>
      <div className="dpv-skeleton h-64 rounded-2xl border border-slate-200 p-6" />
    </div>
  );
}

export function TruongBanEmptyState({
  title,
  description,
}: {
  title: string;
  description: string;
}) {
  return (
    <div className="dpv-fade-up rounded-2xl border border-dashed border-slate-300 bg-white px-6 py-12 text-center">
      <p className="text-base font-semibold text-slate-900">{title}</p>
      <p className="mt-1.5 text-sm text-slate-500">{description}</p>
    </div>
  );
}

export function TruongBanErrorState({
  code,
  message,
  onRetry,
}: {
  code?: string | null;
  message: string;
  onRetry?: () => void;
}) {
  const isUnassigned = code === "DEPARTMENT_SCOPE_NOT_ASSIGNED";

  return (
    <div
      className={`dpv-fade-up rounded-2xl border p-6 ${
        isUnassigned
          ? "border-amber-200 bg-amber-50 text-amber-950"
          : "border-rose-200 bg-rose-50 text-rose-950"
      }`}
    >
      <p className="text-xs font-bold uppercase tracking-wider">
        {isUnassigned ? "Chưa được phân công phòng ban" : "Không thể tải dữ liệu"}
      </p>
      <p className="mt-1.5 text-sm leading-relaxed">{message}</p>
      {isUnassigned ? (
        <p className="mt-2 text-xs opacity-80">
          Vui lòng liên hệ Quản trị viên hoặc Quản lý tổng để gán hồ sơ nhân sự vào phòng ban phụ trách.
        </p>
      ) : null}
      {onRetry ? (
        <button
          type="button"
          onClick={onRetry}
          className="dpv-btn mt-4 rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-800 hover:bg-slate-50 cursor-pointer"
        >
          Thử lại
        </button>
      ) : null}
    </div>
  );
}
