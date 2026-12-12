"use client";

import { useMemo, useState } from "react";
import type { DepartmentStaff, StaffStatusKey } from "../types/department-head.types";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

const STATUS_FILTERS: { key: "ALL" | StaffStatusKey; label: string }[] = [
  { key: "ALL", label: "Tất cả" },
  { key: "HOAT_DONG", label: "Đang làm việc" },
  { key: "NGHI_PHEP", label: "Nghỉ phép" },
  { key: "DA_KHOA", label: "Tạm khóa" },
];

export function StaffScreen() {
  const { staff, pushToast } = useDepartmentHead();
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<"ALL" | StaffStatusKey>("ALL");
  const [selected, setSelected] = useState<DepartmentStaff | null>(null);

  const visibleStaff = useMemo(() => {
    const q = search.trim().toLowerCase();
    return staff.filter((s) => {
      const matchStatus = statusFilter === "ALL" || s.statusKey === statusFilter;
      const matchText =
        q.length === 0 ||
        s.fullName.toLowerCase().includes(q) ||
        s.code.toLowerCase().includes(q) ||
        s.position.toLowerCase().includes(q);
      return matchStatus && matchText;
    });
  }, [staff, search, statusFilter]);

  const handleAssignTask = (member: DepartmentStaff) => {
    if (member.statusKey !== "HOAT_DONG") {
      pushToast("Không thể giao việc", `${member.fullName} đang ở trạng thái ${member.statusLabel}.`, "WARNING");
      return;
    }
    pushToast("Đã giao việc (mô phỏng)", `Công việc mới đã gửi tới ${member.fullName}.`, "SUCCESS");
  };

  const handleSuggestChange = (member: DepartmentStaff) => {
    pushToast(
      "Đã gửi đề xuất lên ADMIN",
      `Đề xuất thay đổi nhân sự ${member.fullName} (${member.code}) đang Chờ phê duyệt (mô phỏng).`,
      "INFO"
    );
  };

  return (
    <div className="space-y-5">
      {/* KPI summary */}
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3">
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tổng nhân sự</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{staff.length}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Đang làm việc</p>
          <p className="text-2xl font-bold text-emerald-600 mt-1">
            {staff.filter((s) => s.statusKey === "HOAT_DONG").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Nghỉ phép</p>
          <p className="text-2xl font-bold text-amber-600 mt-1">
            {staff.filter((s) => s.statusKey === "NGHI_PHEP").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tạm khóa (ADMIN)</p>
          <p className="text-2xl font-bold text-red-600 mt-1">
            {staff.filter((s) => s.statusKey === "DA_KHOA").length}
          </p>
        </div>
      </section>

      {/* Search & filter bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 space-y-3">
        <div className="flex flex-col sm:flex-row gap-3">
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Tìm theo tên, mã nhân sự, chức vụ..."
            className="flex-1 rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm outline-none focus:border-blue-500 focus:bg-white"
          />
          {(search || statusFilter !== "ALL") && (
            <button
              type="button"
              onClick={() => {
                setSearch("");
                setStatusFilter("ALL");
              }}
              className="rounded-xl border border-slate-200 px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
            >
              Xóa bộ lọc
            </button>
          )}
        </div>
        <div className="flex flex-wrap gap-1.5">
          {STATUS_FILTERS.map((f) => (
            <button
              key={f.key}
              type="button"
              onClick={() => setStatusFilter(f.key)}
              className={`rounded-full px-3 py-1 text-xs font-semibold transition-colors ${
                statusFilter === f.key
                  ? "bg-blue-600 text-white"
                  : "bg-slate-100 text-slate-700 hover:bg-slate-200"
              }`}
            >
              {f.label}
            </button>
          ))}
        </div>
      </section>

      {/* Responsive card grid */}
      {visibleStaff.length === 0 ? (
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Không tìm thấy nhân sự phù hợp.
        </div>
      ) : (
        <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {visibleStaff.map((member) => (
            <article
              key={member.code}
              className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs flex flex-col justify-between gap-4"
            >
              <div className="space-y-3">
                <div className="flex items-start justify-between gap-3">
                  <div className="flex items-center gap-3 min-w-0">
                    <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-blue-100 text-xs font-bold text-blue-700">
                      {member.initials}
                    </div>
                    <div className="min-w-0">
                      <p className="text-sm font-bold text-slate-900 truncate">{member.fullName}</p>
                      <p className="text-xs text-slate-500 truncate">
                        {member.code} • {member.position}
                      </p>
                    </div>
                  </div>
                  <StatusBadge text={member.statusLabel} tone={member.statusTone} />
                </div>

                <div>
                  <div className="flex items-center justify-between text-xs mb-1">
                    <span className="text-slate-500">Khối lượng công việc</span>
                    <span className="font-semibold text-slate-900">{member.workloadPercent}%</span>
                  </div>
                  <div className="h-2 rounded-full bg-slate-100 overflow-hidden">
                    <div
                      className="h-full rounded-full bg-blue-600"
                      style={{ width: `${member.workloadPercent}%` }}
                    />
                  </div>
                </div>

                <p className="text-xs text-slate-600">{member.currentFocus}</p>
              </div>

              <div className="flex flex-wrap gap-2 pt-3 border-t border-slate-100">
                <button
                  type="button"
                  onClick={() => setSelected(member)}
                  className="rounded-xl border border-slate-200 px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                >
                  Hồ sơ
                </button>
                <button
                  type="button"
                  onClick={() => handleAssignTask(member)}
                  className="rounded-xl bg-blue-600 px-3 py-1.5 text-xs font-semibold text-white hover:bg-blue-700"
                >
                  Giao việc
                </button>
                <button
                  type="button"
                  onClick={() => handleSuggestChange(member)}
                  className="rounded-xl border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-semibold text-amber-800 hover:bg-amber-100"
                >
                  Đề xuất (ADMIN)
                </button>
              </div>
            </article>
          ))}
        </section>
      )}

      {/* Detail Modal */}
      {selected && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/40 p-4">
          <div className="w-full max-w-md rounded-2xl bg-white p-5 shadow-xl space-y-4">
            <div className="flex items-start justify-between gap-2">
              <div>
                <p className="text-xs font-bold text-blue-700">{selected.code}</p>
                <h3 className="text-lg font-bold text-slate-900">{selected.fullName}</h3>
                <p className="text-xs text-slate-500">{selected.position}</p>
              </div>
              <StatusBadge text={selected.statusLabel} tone={selected.statusTone} />
            </div>
            <dl className="space-y-2 text-sm border-t border-b border-slate-100 py-3">
              <div className="flex justify-between gap-2">
                <dt className="text-slate-500">Email</dt>
                <dd className="font-medium text-slate-900">{selected.email}</dd>
              </div>
              <div className="flex justify-between gap-2">
                <dt className="text-slate-500">Điện thoại</dt>
                <dd className="font-medium text-slate-900">{selected.phone}</dd>
              </div>
              <div className="flex justify-between gap-2">
                <dt className="text-slate-500">Ngày vào làm</dt>
                <dd className="font-medium text-slate-900">{selected.joinDate}</dd>
              </div>
              <div className="flex justify-between gap-2">
                <dt className="text-slate-500">Đang phụ trách</dt>
                <dd className="font-medium text-slate-900 text-right">{selected.currentFocus}</dd>
              </div>
            </dl>
            <div className="flex justify-end">
              <button
                type="button"
                onClick={() => setSelected(null)}
                className="rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white hover:bg-slate-800"
              >
                Đóng
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
