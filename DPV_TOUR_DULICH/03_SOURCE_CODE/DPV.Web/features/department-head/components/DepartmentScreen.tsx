"use client";

import Link from "next/link";
import { useState } from "react";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

export function DepartmentScreen() {
  const { department, permissions, staff, guides, tours, departures, pushToast } = useDepartmentHead();
  const [proposalSent, setProposalSent] = useState(false);

  const handleRequestEdit = () => {
    setProposalSent(true);
    pushToast(
      "Đã gửi đề xuất lên ADMIN",
      "Đề xuất chỉnh sửa thông tin phòng ban đang ở trạng thái Chờ phê duyệt (mô phỏng).",
      "INFO"
    );
  };

  return (
    <div className="space-y-5">
      {/* Header card */}
      <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
        <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-3">
          <div>
            <div className="flex items-center gap-2 flex-wrap">
              <span className="text-xs font-bold text-blue-700">{department.code}</span>
              <StatusBadge text={department.statusLabel} tone={department.statusTone} />
              {proposalSent && <StatusBadge text="Đề xuất chỉnh sửa: Chờ phê duyệt" tone="WARNING" />}
            </div>
            <h2 className="text-xl font-bold text-slate-900 mt-1">{department.name}</h2>
            <p className="text-sm text-slate-600 mt-1">{department.description}</p>
          </div>
          <button
            type="button"
            disabled={proposalSent}
            onClick={handleRequestEdit}
            className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 shrink-0"
          >
            {proposalSent ? "Đã gửi đề xuất chỉnh sửa" : "Đề xuất chỉnh sửa (gửi ADMIN)"}
          </button>
        </div>

        <dl className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 pt-3 border-t border-slate-100 text-sm">
          <div>
            <dt className="text-xs font-semibold uppercase text-slate-400">Trưởng ban</dt>
            <dd className="font-semibold text-slate-900 mt-0.5">{department.headName}</dd>
          </div>
          <div>
            <dt className="text-xs font-semibold uppercase text-slate-400">Ngày thành lập</dt>
            <dd className="font-semibold text-slate-900 mt-0.5">{department.establishedDate}</dd>
          </div>
          <div>
            <dt className="text-xs font-semibold uppercase text-slate-400">Phạm vi nghiệp vụ</dt>
            <dd className="font-semibold text-slate-900 mt-0.5">{department.scopeSummary}</dd>
          </div>
          <div>
            <dt className="text-xs font-semibold uppercase text-slate-400">Email liên hệ</dt>
            <dd className="font-semibold text-slate-900 mt-0.5">{department.email}</dd>
          </div>
          <div>
            <dt className="text-xs font-semibold uppercase text-slate-400">Điện thoại</dt>
            <dd className="font-semibold text-slate-900 mt-0.5">{department.phone}</dd>
          </div>
          <div>
            <dt className="text-xs font-semibold uppercase text-slate-400">Văn phòng</dt>
            <dd className="font-semibold text-slate-900 mt-0.5">{department.office}</dd>
          </div>
        </dl>
      </section>

      {/* Quick navigation counts */}
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3">
        {[
          { label: "Nhân sự ban", count: staff.length, href: "/department-head/staff" },
          { label: "Hướng dẫn viên", count: guides.length, href: "/department-head/guides" },
          { label: "Tour phụ trách", count: tours.length, href: "/department-head/tours" },
          { label: "Đợt khởi hành", count: departures.length, href: "/department-head/departures" },
        ].map((item) => (
          <Link
            key={item.href}
            href={item.href}
            className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs hover:border-blue-300 hover:bg-blue-50/40 transition-colors"
          >
            <p className="text-xs font-semibold text-slate-500 uppercase">{item.label}</p>
            <p className="text-2xl font-bold text-blue-700 mt-1">{item.count}</p>
            <p className="text-xs text-slate-500 mt-1">Xem chi tiết →</p>
          </Link>
        ))}
      </section>

      {/* Permissions matrix */}
      <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-3">
        <div>
          <h3 className="text-base font-bold text-slate-900">Phạm vi quyền hạn Trưởng ban</h3>
          <p className="text-xs text-slate-500">
            Các thao tác vượt quyền bị khóa hoặc chuyển trạng thái Chờ phê duyệt. Cần đối chiếu bản chốt ROLE_PERMISSION_MATRIX.
          </p>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
          {permissions.map((perm) => (
            <div
              key={perm.action}
              className="flex items-start justify-between gap-3 rounded-xl border border-slate-100 bg-slate-50 p-3.5"
            >
              <div className="min-w-0">
                <p className="text-sm font-semibold text-slate-900">{perm.action}</p>
                <p className="text-xs text-slate-500 mt-0.5">{perm.note}</p>
              </div>
              <StatusBadge
                text={perm.allowed ? "Được phép" : "Không có quyền"}
                tone={perm.allowed ? "SUCCESS" : "ERROR"}
              />
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}
