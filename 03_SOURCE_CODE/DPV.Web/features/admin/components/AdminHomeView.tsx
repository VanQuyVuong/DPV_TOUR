"use client";

import Link from "next/link";
import { useAdminAuth } from "./AdminAuthContext";

export function AdminHomeView() {
  const { workspace } = useAdminAuth();

  return (
    <div className="space-y-6 max-w-4xl">
      <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-xs space-y-3">
        <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
          DPV TOUR • Cổng Quản trị hệ thống
        </p>
        <h2 className="text-2xl font-bold text-slate-900">
          Xin chào, {workspace.username}
        </h2>
        <p className="text-sm text-slate-600 leading-relaxed">
          Phiên làm việc của bạn đã được Backend xác thực với vai trò{" "}
          <strong className="text-slate-900">{workspace.roleCode}</strong>. Chọn chức năng quản trị đã triển khai bên dưới để thao tác trực tiếp trên dữ liệu MongoDB chính thức.
        </p>
      </section>

      <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <Link
          href="/role/admin/accounts"
          className="group rounded-2xl border border-slate-200 bg-white p-6 shadow-xs hover:border-blue-400 hover:shadow-md transition-all space-y-3"
        >
          <div className="flex items-center justify-between">
            <span className="rounded-md bg-blue-50 border border-blue-200 px-2.5 py-0.5 text-xs font-bold text-blue-700">
              ADM-01
            </span>
            <span className="text-xs font-semibold text-emerald-700 bg-emerald-50 border border-emerald-200 rounded-full px-2.5 py-0.5">
              Đã tích hợp API thật
            </span>
          </div>
          <h3 className="text-lg font-bold text-slate-900 group-hover:text-blue-700">
            Quản lý tài khoản
          </h3>
          <p className="text-sm text-slate-600 leading-relaxed">
            Xem danh sách phân trang, tìm kiếm, lọc theo vai trò/trạng thái, xem chi tiết hồ sơ liên kết và khóa/mở khóa tài khoản có ghi nhật ký kiểm toán.
          </p>
          <p className="text-xs font-semibold text-blue-600 pt-1">
            Mở Quản lý tài khoản →
          </p>
        </Link>
      </section>
    </div>
  );
}
