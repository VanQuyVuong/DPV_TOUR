"use client";

import type { AdminAuditLogDetail } from "../types/admin-audit-logs.types";

interface AuditLogDetailModalProps {
  open: boolean;
  loading: boolean;
  error: string | null;
  detail: AdminAuditLogDetail | null;
  onClose: () => void;
}

function formatDateTime(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "medium",
  }).format(d);
}

function renderKeyValueMap(data: Record<string, string | null> | null, emptyText: string) {
  if (!data || Object.keys(data).length === 0) {
    return <p className="text-xs italic text-slate-400">{emptyText}</p>;
  }

  return (
    <dl className="space-y-1.5 text-xs">
      {Object.entries(data).map(([k, v]) => (
        <div
          key={k}
          className="flex flex-wrap items-baseline justify-between gap-2 rounded-lg bg-white border border-slate-200 px-3 py-1.5"
        >
          <dt className="font-mono font-semibold text-slate-600">{k}</dt>
          <dd className="text-slate-900 break-all">{v ?? "null"}</dd>
        </div>
      ))}
    </dl>
  );
}

export function AuditLogDetailModal({
  open,
  loading,
  error,
  detail,
  onClose,
}: AuditLogDetailModalProps) {
  if (!open) return null;

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 backdrop-blur-xs p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="adm03-detail-title"
    >
      <div className="dpv-scale-in w-full max-w-2xl max-h-[90vh] overflow-y-auto rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="sticky top-0 flex items-center justify-between border-b border-slate-200 bg-white px-6 py-4">
          <div>
            <p className="text-xs font-semibold uppercase tracking-wider text-blue-600">
              ADM-03 • Chi tiết nhật ký hệ thống (Chỉ đọc)
            </p>
            <h2 id="adm03-detail-title" className="text-lg font-bold text-slate-900">
              {detail ? detail.action : "Bản ghi kiểm toán"}
            </h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="dpv-btn rounded-lg border border-slate-200 px-3 py-1.5 text-xs font-semibold text-slate-600 hover:bg-slate-100 cursor-pointer"
          >
            Đóng
          </button>
        </div>

        <div className="p-6 space-y-5">
          {loading ? (
            <div className="py-10 text-center text-sm text-slate-500">
              Đang tải chi tiết nhật ký...
            </div>
          ) : error ? (
            <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
              {error}
            </div>
          ) : detail ? (
            <>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4 text-xs">
                <div>
                  <p className="text-slate-500">Mã nhật ký (_id)</p>
                  <p className="font-mono font-semibold text-slate-900 break-all">
                    {detail.auditLogId}
                  </p>
                </div>
                <div>
                  <p className="text-slate-500">Thời điểm ghi nhận</p>
                  <p className="font-semibold text-slate-900">
                    {formatDateTime(detail.createdAtUtc)}
                  </p>
                </div>
                <div>
                  <p className="text-slate-500">Người thao tác</p>
                  <p className="font-semibold text-slate-900">
                    {detail.actorUsername || "Hệ thống"}
                    {detail.actorEmail ? ` (${detail.actorEmail})` : ""}
                  </p>
                </div>
                <div>
                  <p className="text-slate-500">Kết quả</p>
                  <p className="font-semibold text-emerald-700">
                    {detail.result || "—"}
                  </p>
                </div>
                <div>
                  <p className="text-slate-500">Bảng / Tài nguyên</p>
                  <p className="font-mono text-slate-800">
                    {detail.tableName || "—"} / {detail.resourceType || "—"}
                  </p>
                </div>
                <div>
                  <p className="text-slate-500">ID bản ghi / Tài nguyên</p>
                  <p className="font-mono text-slate-800 break-all">
                    {detail.recordId || detail.resourceId || "—"}
                  </p>
                </div>
                <div>
                  <p className="text-slate-500">Địa chỉ IP</p>
                  <p className="font-mono text-slate-800">{detail.ipAddress || "—"}</p>
                </div>
                <div>
                  <p className="text-slate-500">Correlation ID</p>
                  <p className="font-mono text-slate-800 break-all">
                    {detail.correlationId || "—"}
                  </p>
                </div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 space-y-2">
                  <h3 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                    Dữ liệu cũ (du_lieu_cu)
                  </h3>
                  {renderKeyValueMap(detail.oldData, "Không có dữ liệu cũ.")}
                </div>
                <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4 space-y-2">
                  <h3 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                    Dữ liệu mới (du_lieu_moi)
                  </h3>
                  {renderKeyValueMap(detail.newData, "Không có dữ liệu mới.")}
                </div>
              </div>
            </>
          ) : null}
        </div>
      </div>
    </div>
  );
}
