"use client";

import { useMemo, useState } from "react";
import type { AssignmentKey, DepartmentDeparture } from "../types/department-head.types";
import { useDepartmentHead } from "./DepartmentHeadContext";
import { StatusBadge } from "./StatusBadge";

const ASSIGNMENT_FILTERS: { key: "ALL" | AssignmentKey; label: string }[] = [
  { key: "ALL", label: "Tất cả" },
  { key: "THIEU_HDV", label: "Thiếu HDV" },
  { key: "CHO_PHE_DUYET", label: "Chờ phê duyệt" },
  { key: "DA_PHAN_CONG", label: "Đã phân công" },
];

export function DeparturesScreen() {
  const { departures, guides, proposeGuideAssignment, cancelGuideProposal } = useDepartmentHead();
  const [search, setSearch] = useState("");
  const [filter, setFilter] = useState<"ALL" | AssignmentKey>("ALL");
  const [assigning, setAssigning] = useState<DepartmentDeparture | null>(null);
  const [selectedGuideName, setSelectedGuideName] = useState("");

  const readyGuides = useMemo(
    () => guides.filter((g) => g.availabilityKey === "SAN_SANG"),
    [guides]
  );

  const visibleDepartures = useMemo(() => {
    const q = search.trim().toLowerCase();
    return departures.filter((d) => {
      const matchFilter = filter === "ALL" || d.assignmentKey === filter;
      const matchText =
        q.length === 0 ||
        d.code.toLowerCase().includes(q) ||
        d.tourName.toLowerCase().includes(q) ||
        d.guideName.toLowerCase().includes(q);
      return matchFilter && matchText;
    });
  }, [departures, search, filter]);

  const handleConfirmProposal = () => {
    if (!assigning || !selectedGuideName) return;
    proposeGuideAssignment(assigning.code, selectedGuideName);
    setAssigning(null);
    setSelectedGuideName("");
  };

  return (
    <div className="space-y-5">
      <section className="grid grid-cols-2 lg:grid-cols-4 gap-3">
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Tổng đợt KH</p>
          <p className="text-2xl font-bold text-slate-900 mt-1">{departures.length}</p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Thiếu HDV</p>
          <p className="text-2xl font-bold text-red-600 mt-1">
            {departures.filter((d) => d.assignmentKey === "THIEU_HDV").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Chờ phê duyệt</p>
          <p className="text-2xl font-bold text-amber-600 mt-1">
            {departures.filter((d) => d.assignmentKey === "CHO_PHE_DUYET").length}
          </p>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-semibold text-slate-500 uppercase">Đã phân công</p>
          <p className="text-2xl font-bold text-emerald-600 mt-1">
            {departures.filter((d) => d.assignmentKey === "DA_PHAN_CONG").length}
          </p>
        </div>
      </section>

      <section className="rounded-2xl border border-slate-200 bg-white p-4 space-y-3">
        <div className="flex flex-col sm:flex-row gap-3">
          <input
            type="search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="Tìm theo mã đợt, tên tour, tên HDV..."
            className="flex-1 rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm outline-none focus:border-blue-500 focus:bg-white"
          />
          {(search || filter !== "ALL") && (
            <button
              type="button"
              onClick={() => {
                setSearch("");
                setFilter("ALL");
              }}
              className="rounded-xl border border-slate-200 px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
            >
              Xóa bộ lọc
            </button>
          )}
        </div>
        <div className="flex flex-wrap gap-1.5">
          {ASSIGNMENT_FILTERS.map((opt) => (
            <button
              key={opt.key}
              type="button"
              onClick={() => setFilter(opt.key)}
              className={`rounded-full px-3 py-1 text-xs font-semibold transition-colors ${
                filter === opt.key
                  ? "bg-blue-600 text-white"
                  : "bg-slate-100 text-slate-700 hover:bg-slate-200"
              }`}
            >
              {opt.label}
            </button>
          ))}
        </div>
      </section>

      {visibleDepartures.length === 0 ? (
        <div className="rounded-2xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
          Không tìm thấy đợt khởi hành phù hợp.
        </div>
      ) : (
        <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {visibleDepartures.map((dep) => {
            const occupancyPct = dep.capacity === 0 ? 0 : Math.round((dep.booked * 100) / dep.capacity);
            return (
              <article
                key={dep.code}
                className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs flex flex-col justify-between gap-4"
              >
                <div className="space-y-3">
                  <div className="flex items-start justify-between gap-2">
                    <div className="min-w-0">
                      <p className="text-xs font-bold text-blue-700">
                        {dep.code} • {dep.tourCode}
                      </p>
                      <h3 className="text-sm font-bold text-slate-900 mt-0.5">{dep.tourName}</h3>
                      <p className="text-xs text-slate-500 mt-0.5">
                        {dep.startDate} → {dep.endDate}
                      </p>
                    </div>
                    <StatusBadge text={dep.statusLabel} tone={dep.statusTone} />
                  </div>

                  <div>
                    <div className="flex items-center justify-between text-xs mb-1">
                      <span className="text-slate-500">Số khách đăng ký</span>
                      <span className="font-semibold text-slate-900">
                        {dep.booked}/{dep.capacity} ({occupancyPct}%)
                      </span>
                    </div>
                    <div className="h-2 rounded-full bg-slate-100 overflow-hidden">
                      <div
                        className="h-full rounded-full bg-blue-600"
                        style={{ width: `${occupancyPct}%` }}
                      />
                    </div>
                  </div>

                  <div className="flex items-center justify-between rounded-xl bg-slate-50 px-3 py-2 text-xs">
                    <div>
                      <span className="text-slate-500">HDV: </span>
                      <strong className="text-slate-900">
                        {dep.guideName || "— Chưa phân công —"}
                      </strong>
                    </div>
                    <StatusBadge text={dep.assignmentLabel} tone={dep.assignmentTone} />
                  </div>
                </div>

                <div className="flex flex-wrap gap-2 pt-3 border-t border-slate-100">
                  <button
                    type="button"
                    onClick={() => {
                      setAssigning(dep);
                      setSelectedGuideName(readyGuides[0]?.fullName ?? "");
                    }}
                    className="rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-semibold text-white hover:bg-blue-700"
                  >
                    Đề xuất HDV
                  </button>
                  {dep.assignmentKey === "CHO_PHE_DUYET" && (
                    <button
                      type="button"
                      onClick={() => cancelGuideProposal(dep.code)}
                      className="rounded-xl border border-slate-200 px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                    >
                      Thu hồi đề xuất
                    </button>
                  )}
                </div>
              </article>
            );
          })}
        </section>
      )}

      {/* Proposal Modal */}
      {assigning && (
        <div className="fixed inset-0 z-50 flex items-end sm:items-center justify-center bg-slate-900/40 p-0 sm:p-4">
          <div className="w-full sm:max-w-md rounded-t-2xl sm:rounded-2xl bg-white p-5 shadow-xl space-y-4">
            <div>
              <p className="text-xs font-bold uppercase text-blue-700">
                Đề xuất phân công HDV (Chờ Quản lý tổng phê duyệt)
              </p>
              <h3 className="text-base font-bold text-slate-900 mt-1">
                {assigning.code} — {assigning.tourName}
              </h3>
              <p className="text-xs text-slate-500 mt-0.5">
                Khởi hành {assigning.startDate} → {assigning.endDate} • {assigning.booked}/{assigning.capacity} khách
              </p>
            </div>

            <div className="space-y-2">
              <label htmlFor="guide-select" className="block text-xs font-semibold text-slate-700">
                Chọn HDV sẵn sàng thuộc ban
              </label>
              <select
                id="guide-select"
                value={selectedGuideName}
                onChange={(e) => setSelectedGuideName(e.target.value)}
                className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-sm outline-none focus:border-blue-500"
              >
                {readyGuides.map((g) => (
                  <option key={g.code} value={g.fullName}>
                    {g.fullName} ({g.languages} • ★ {g.rating.toFixed(1)})
                  </option>
                ))}
              </select>
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <button
                type="button"
                onClick={() => setAssigning(null)}
                className="rounded-xl border border-slate-200 px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
              >
                Hủy
              </button>
              <button
                type="button"
                disabled={!selectedGuideName}
                onClick={handleConfirmProposal}
                className="rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-50"
              >
                Gửi phê duyệt
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
