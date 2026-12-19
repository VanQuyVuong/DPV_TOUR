"use client";

import { OFFICIAL_ROLE_LABELS, isOfficialRoleCode } from "@/lib/api/auth-client";
import {
  ACCOUNT_STATUS_LABELS,
  type AdminAccountDetail,
} from "../types/admin-accounts.types";

interface AccountDetailModalProps {
  open: boolean;
  loading: boolean;
  error: string | null;
  refreshWarning: string | null;
  detail: AdminAccountDetail | null;
  currentAdminAccountId: string;
  onClose: () => void;
  onRetryDetail: () => void;
  onRequestToggleStatus: (detail: AdminAccountDetail) => void;
}

function formatDateTime(iso: string | null | undefined): string {
  if (!iso) return "—";
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "medium",
  }).format(date);
}

export function AccountDetailModal({
  open,
  loading,
  error,
  refreshWarning,
  detail,
  currentAdminAccountId,
  onClose,
  onRetryDetail,
  onRequestToggleStatus,
}: AccountDetailModalProps) {
  if (!open) return null;

  const isSelf = detail?.accountId === currentAdminAccountId;
  const isLocked = detail?.status === "DA_KHOA";

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 backdrop-blur-xs p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="adm01-detail-title"
    >
      <div className="dpv-scale-in w-full max-w-2xl max-h-[90vh] overflow-y-auto rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="sticky top-0 flex items-center justify-between border-b border-slate-200 bg-white px-6 py-4">
          <div>
            <p className="text-xs font-semibold uppercase tracking-wider text-blue-600">
              ADM-01 • Chi tiết tài khoản
            </p>
            <h2 id="adm01-detail-title" className="text-lg font-bold text-slate-900">
              {detail ? detail.username : "Thông tin tài khoản"}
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

        <div className="p-6 space-y-6">
          {loading ? (
            <div className="py-10 text-center space-y-2">
              <div className="mx-auto h-7 w-7 animate-spin rounded-full border-2 border-slate-200 border-t-blue-600" />
              <p className="text-sm text-slate-500">Đang tải chi tiết tài khoản...</p>
            </div>
          ) : null}

          {!loading && error ? (
            <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700 flex flex-wrap items-center justify-between gap-3">
              <span>{error}</span>
              <button
                type="button"
                onClick={onRetryDetail}
                className="rounded-lg border border-red-300 bg-white px-3 py-1.5 text-xs font-semibold text-red-700 hover:bg-red-50 cursor-pointer"
              >
                Tải lại chi tiết
              </button>
            </div>
          ) : null}

          {!loading && !error && refreshWarning ? (
            <div className="rounded-xl border border-amber-200 bg-amber-50 p-3.5 text-xs text-amber-800 flex flex-wrap items-center justify-between gap-3">
              <span>{refreshWarning}</span>
              <button
                type="button"
                onClick={onRetryDetail}
                className="rounded-lg border border-amber-300 bg-white px-3 py-1.5 font-semibold text-amber-800 hover:bg-amber-100 cursor-pointer"
              >
                Tải lại chi tiết
              </button>
            </div>
          ) : null}

          {!loading && !error && detail ? (
            <>
              {/* Account Overview */}
              <section className="space-y-3">
                <h3 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                  Thông tin tài khoản (TAI_KHOAN)
                </h3>
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4 text-sm">
                  <div>
                    <p className="text-xs text-slate-500">Mã tài khoản</p>
                    <p className="font-mono text-xs font-medium text-slate-800 break-all">
                      {detail.accountId}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Tên đăng nhập</p>
                    <p className="font-semibold text-slate-900">{detail.username}</p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Email</p>
                    <p className="font-medium text-slate-900 break-all">{detail.email}</p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Xác minh Email</p>
                    <p className="font-medium text-slate-900">
                      {detail.emailVerified ? "Đã xác minh" : "Chưa xác minh"}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Trạng thái hành chính</p>
                    <span
                      className={`mt-1 inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                        detail.status === "HOAT_DONG"
                          ? "bg-emerald-100 text-emerald-800"
                          : "bg-red-100 text-red-800"
                      }`}
                    >
                      {detail.status === "HOAT_DONG" || detail.status === "DA_KHOA"
                        ? ACCOUNT_STATUS_LABELS[detail.status]
                        : detail.status}{" "}
                      ({detail.status})
                    </span>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Khóa đăng nhập tạm thời (khoa_den)</p>
                    <p className="font-medium text-slate-900">
                      {detail.isTemporarilyLocked
                        ? `Đang tạm khóa đến ${formatDateTime(detail.lockedUntilUtc)}`
                        : `Không (${detail.failedLoginCount} lần nhập sai)`}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Số điện thoại</p>
                    <p className="font-medium text-slate-900">{detail.phoneNumber || "—"}</p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Đăng nhập gần nhất</p>
                    <p className="font-medium text-slate-900">
                      {formatDateTime(detail.lastLoginAtUtc)}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Ngày tạo</p>
                    <p className="font-medium text-slate-900">
                      {formatDateTime(detail.createdAtUtc)}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-slate-500">Cập nhật gần nhất</p>
                    <p className="font-medium text-slate-900">
                      {formatDateTime(detail.updatedAtUtc)}
                    </p>
                  </div>
                </div>
              </section>

              {/* Active Roles */}
              <section className="space-y-2.5">
                <h3 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                  Vai trò đang hiệu lực (TAI_KHOAN_VAI_TRO)
                </h3>
                {detail.activeRoles.length === 0 ? (
                  <p className="rounded-xl border border-slate-200 p-3 text-sm text-slate-500">
                    Tài khoản hiện chưa có vai trò hiệu lực nào.
                  </p>
                ) : (
                  <div className="space-y-2">
                    {detail.activeRoles.map((role) => (
                      <div
                        key={`${role.roleCode}-${role.assignedAtUtc}`}
                        className="flex flex-wrap items-center justify-between gap-2 rounded-xl border border-slate-200 px-4 py-2.5 text-sm"
                      >
                        <div className="flex items-center gap-2">
                          <span className="rounded-md bg-blue-50 border border-blue-200 px-2 py-0.5 text-xs font-bold text-blue-700">
                            {role.roleCode}
                          </span>
                          <span className="font-medium text-slate-800">
                            {role.roleName ||
                              (isOfficialRoleCode(role.roleCode)
                                ? OFFICIAL_ROLE_LABELS[role.roleCode]
                                : role.roleCode)}
                          </span>
                        </div>
                        <span className="text-xs text-slate-500">
                          Gán lúc: {formatDateTime(role.assignedAtUtc)}
                        </span>
                      </div>
                    ))}
                  </div>
                )}
              </section>

              {/* Linked Profiles */}
              <section className="space-y-2.5">
                <h3 className="text-xs font-bold uppercase tracking-wider text-slate-500">
                  Hồ sơ liên kết
                </h3>
                {!detail.staffProfile && !detail.customerProfile ? (
                  <p className="rounded-xl border border-dashed border-slate-300 p-3 text-sm text-slate-500">
                    Chưa có hồ sơ nhân sự (HO_SO_NHAN_SU) hoặc hồ sơ khách hàng (KHACH_HANG) liên kết.
                  </p>
                ) : null}

                {detail.staffProfile ? (
                  <div className="rounded-xl border border-slate-200 p-4 text-sm space-y-1">
                    <p className="text-xs font-bold text-indigo-700 uppercase">
                      Hồ sơ nhân sự (HO_SO_NHAN_SU)
                    </p>
                    <p className="font-semibold text-slate-900">
                      {detail.staffProfile.fullName} ({detail.staffProfile.staffCode})
                    </p>
                    <p className="text-xs text-slate-600">
                      Trạng thái: {detail.staffProfile.status} • SĐT:{" "}
                      {detail.staffProfile.phoneNumber || "—"} • Ngày vào làm:{" "}
                      {formatDateTime(detail.staffProfile.joinedAtUtc)}
                    </p>
                    <div className="pt-2">
                      <p className="text-xs font-semibold text-slate-700">Phòng ban hiện tại</p>
                      {detail.staffProfile.departmentAssignments?.length ? (
                        <ul className="mt-1 space-y-1">
                          {detail.staffProfile.departmentAssignments.map((assignment) => (
                            <li
                              key={`${assignment.departmentId}-${assignment.position}`}
                              className="text-xs text-slate-600"
                            >
                              {assignment.departmentName}
                              {assignment.departmentCode ? ` (${assignment.departmentCode})` : ""}
                              {" • "}
                              {assignment.position === "TRUONG_BAN"
                                ? "Trưởng ban"
                                : assignment.position === "HDV"
                                  ? "Hướng dẫn viên"
                                  : assignment.position}
                              {" • Bắt đầu: "}
                              {formatDateTime(assignment.assignedAtUtc)}
                            </li>
                          ))}
                        </ul>
                      ) : (
                        <p className="mt-1 text-xs text-amber-700">Chưa có phân công phòng ban hiệu lực.</p>
                      )}
                    </div>
                  </div>
                ) : null}

                {detail.customerProfile ? (
                  <div className="rounded-xl border border-slate-200 p-4 text-sm space-y-1">
                    <p className="text-xs font-bold text-teal-700 uppercase">
                      Hồ sơ khách hàng (KHACH_HANG)
                    </p>
                    <p className="font-semibold text-slate-900">
                      {detail.customerProfile.fullName} ({detail.customerProfile.customerCode})
                    </p>
                    <p className="text-xs text-slate-600">
                      SĐT: {detail.customerProfile.phoneNumber || "—"} • Quốc tịch:{" "}
                      {detail.customerProfile.nationality || "—"} • Tạo lúc:{" "}
                      {formatDateTime(detail.customerProfile.createdAtUtc)}
                    </p>
                  </div>
                ) : null}
              </section>
            </>
          ) : null}
        </div>

        {!loading && !error && detail ? (
          <div className="sticky bottom-0 flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-slate-50 px-6 py-4">
            {isSelf ? (
              <p className="text-xs text-amber-700 font-medium">
                Đây là tài khoản quản trị bạn đang đăng nhập (không thể tự khóa).
              </p>
            ) : (
              <p className="text-xs text-slate-500">
                Thay đổi trạng thái sẽ được ghi nhận vào nhật ký hệ thống (NHAT_KY_HE_THONG).
              </p>
            )}

            <div className="flex items-center gap-2">
              <button
                type="button"
                onClick={onClose}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-100 cursor-pointer"
              >
                Đóng
              </button>
              <button
                type="button"
                disabled={isSelf && !isLocked}
                onClick={() => onRequestToggleStatus(detail)}
                className={`dpv-btn rounded-xl px-4 py-2 text-xs font-semibold text-white ${
                  isSelf && !isLocked
                    ? "bg-slate-300 cursor-not-allowed"
                    : isLocked
                      ? "bg-emerald-600 hover:bg-emerald-700 cursor-pointer"
                      : "bg-red-600 hover:bg-red-700 cursor-pointer"
                }`}
              >
                {isLocked ? "Mở khóa tài khoản" : "Khóa tài khoản"}
              </button>
            </div>
          </div>
        ) : null}
      </div>
    </div>
  );
}
