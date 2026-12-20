"use client";

import Link from "next/link";
import { useCallback, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useManagerQuery } from "../hooks/useManagerQuery";
import { useManagerAuth } from "./ManagerAuthContext";
import {
  assignDepartureGuide,
  cancelDepartureGuide,
  fetchManagerDepartureDetail,
  fetchManagerLookups,
  saveDepartureItinerary,
  updateManagerDeparture,
  updateManagerDepartureStatus,
} from "../services/manager.service";
import type {
  ManagerDepartureDetail,
  ManagerItineraryInputItem,
  ManagerPlaceLookup,
} from "../types/manager.types";
import {
  ManagerStatusBadge,
  formatUtcDate,
  formatVnd,
  getDepartureStatusLabel,
  toDateInputValue,
} from "./ManagerStatusBadge";
import { ManagerErrorState, ManagerLoadingSkeleton } from "./ManagerStateViews";

export function ManagerDepartureDetailView({ departureId }: { departureId: string }) {
  const { accessToken, reportForbidden } = useManagerAuth();
  const { showToast } = useToast();

  const [busy, setBusy] = useState(false);

  // Guide assignment
  const [guideStaffId, setGuideStaffId] = useState("");
  const [guideRole, setGuideRole] = useState<"HDV_CHINH" | "HDV_PHU" | "HDV">("HDV_CHINH");
  const [guideNote, setGuideNote] = useState("");

  const fetcher = useCallback(
    (token: string) => fetchManagerDepartureDetail(token, departureId),
    [departureId]
  );
  const { data: dep, loading, error, reload } = useManagerQuery(
    fetcher,
    "Không thể tải chi tiết đợt khởi hành."
  );

  const lookupsFetcher = useCallback((token: string) => fetchManagerLookups(token), []);
  const { data: lookups } = useManagerQuery(lookupsFetcher, "Không thể tải danh mục HDV.");

  const handleApiError = (err: unknown, fallback: string) => {
    if (err instanceof AuthApiError && err.status === 403) {
      reportForbidden(err.message);
      return;
    }
    showToast({
      variant: "error",
      title: err instanceof AuthApiError ? err.message : fallback,
    });
  };

  const handleStatusChange = async (targetStatus: string) => {
    setBusy(true);
    try {
      await updateManagerDepartureStatus(accessToken, departureId, targetStatus);
      showToast({
        variant: "success",
        title: `Đã chuyển trạng thái sang ${getDepartureStatusLabel(targetStatus)}.`,
      });
      reload();
    } catch (err) {
      handleApiError(err, "Không thể chuyển trạng thái đợt.");
    } finally {
      setBusy(false);
    }
  };

  const handleAssignGuide = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!guideStaffId) return;
    setBusy(true);
    try {
      await assignDepartureGuide(accessToken, departureId, {
        staffProfileId: guideStaffId,
        role: guideRole,
        note: guideNote || undefined,
      });
      showToast({ variant: "success", title: "Đã phân công hướng dẫn viên." });
      setGuideStaffId("");
      setGuideNote("");
      reload();
    } catch (err) {
      handleApiError(err, "Không thể phân công HDV.");
    } finally {
      setBusy(false);
    }
  };

  const handleCancelGuide = async (assignmentId: string) => {
    setBusy(true);
    try {
      await cancelDepartureGuide(accessToken, departureId, assignmentId);
      showToast({ variant: "info", title: "Đã hủy phân công HDV." });
      reload();
    } catch (err) {
      handleApiError(err, "Không thể hủy phân công HDV.");
    } finally {
      setBusy(false);
    }
  };

  if (loading) return <ManagerLoadingSkeleton />;
  if (error) return <ManagerErrorState message={error.message} onRetry={reload} />;
  if (!dep) return null;

  const scheduleKey = [
    dep.departureId,
    dep.startDateUtc,
    dep.endDateUtc,
    dep.maxCapacity,
    dep.adultPrice,
    dep.childPrice ?? "",
    dep.infantPrice ?? "",
    dep.status,
  ].join("|");

  const itineraryKey = [
    dep.departureId,
    ...dep.itinerary.map((i) => `${i.itineraryId}:${i.dayNumber}:${i.order}:${i.title}`),
  ].join("|");

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="space-y-1">
          <Link
            href="/role/quan-ly-tong/departures"
            className="text-xs font-semibold text-blue-600 hover:underline"
          >
            ← Quay lại danh sách đợt khởi hành
          </Link>
          <div className="flex flex-wrap items-center gap-2.5">
            <h2 className="text-xl font-bold text-slate-900">{dep.code}</h2>
            <ManagerStatusBadge status={dep.status} kind="departure" />
          </div>
          <p className="text-xs text-slate-500">
            Tour: <strong>{dep.tourCode} — {dep.tourName}</strong> · {dep.departmentName}
          </p>
        </div>

        <div className="flex flex-wrap gap-2">
          {dep.allowedTransitions.map((target) => (
            <button
              key={target}
              type="button"
              disabled={busy}
              onClick={() => void handleStatusChange(target)}
              className="dpv-btn rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-800 hover:border-blue-300 hover:bg-blue-50 hover:text-blue-700 disabled:opacity-60 cursor-pointer"
            >
              Chuyển → {getDepartureStatusLabel(target)}
            </button>
          ))}
        </div>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Sức chứa / Đã đặt / Còn trống</p>
          <p className="mt-2 text-2xl font-bold text-blue-700">
            {dep.bookedSeats} / {dep.maxCapacity}{" "}
            <span className="text-sm font-semibold text-slate-500">(còn {dep.availableSeats})</span>
          </p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Thời gian khởi hành</p>
          <p className="mt-2 text-lg font-bold text-slate-900">
            {formatUtcDate(dep.startDateUtc)} → {formatUtcDate(dep.endDateUtc)}
          </p>
        </div>
        <div className="dpv-card rounded-2xl border border-slate-200 bg-white p-5">
          <p className="text-xs font-medium text-slate-500">Giá người lớn</p>
          <p className="mt-2 text-2xl font-bold text-slate-900">{formatVnd(dep.adultPrice)}</p>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
        <DepartureScheduleForm
          key={scheduleKey}
          dep={dep}
          accessToken={accessToken}
          busy={busy}
          setBusy={setBusy}
          onSaved={reload}
          onApiError={handleApiError}
        />

        {/* Guide Assignments */}
        <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
          <h3 className="text-base font-bold text-slate-900">
            Phân công Hướng dẫn viên (PHAN_CONG_HDV)
          </h3>

          <form onSubmit={handleAssignGuide} className="space-y-3 rounded-xl bg-slate-50 border border-slate-200 p-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
              <select
                required
                value={guideStaffId}
                onChange={(e) => setGuideStaffId(e.target.value)}
                className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
              >
                <option value="">-- Chọn HDV --</option>
                {(lookups?.guideCandidates ?? []).map((g) => (
                  <option key={g.staffProfileId} value={g.staffProfileId}>
                    {g.fullName} ({g.staffCode})
                  </option>
                ))}
              </select>
              <select
                value={guideRole}
                onChange={(e) => setGuideRole(e.target.value as "HDV_CHINH" | "HDV_PHU" | "HDV")}
                className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
              >
                <option value="HDV_CHINH">HDV chính</option>
                <option value="HDV_PHU">HDV phụ</option>
                <option value="HDV">HDV</option>
              </select>
            </div>
            <div className="flex flex-wrap gap-2">
              <input
                value={guideNote}
                onChange={(e) => setGuideNote(e.target.value)}
                placeholder="Ghi chú (tùy chọn)"
                className="flex-1 min-w-[180px] rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
              />
              <button
                type="submit"
                disabled={busy || !guideStaffId}
                className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
              >
                Gán HDV
              </button>
            </div>
          </form>

          {dep.guideAssignments.length === 0 ? (
            <p className="text-sm text-slate-500">Chưa có HDV nào được phân công cho đợt này.</p>
          ) : (
            <div className="divide-y divide-slate-100 rounded-xl border border-slate-200">
              {dep.guideAssignments.map((a) => (
                <div key={a.assignmentId} className="p-3 flex items-center justify-between gap-3">
                  <div>
                    <p className="text-sm font-semibold text-slate-900">
                      {a.staffName}{" "}
                      <span className="text-xs font-normal text-slate-500">({a.staffCode})</span>
                    </p>
                    <p className="text-xs text-slate-500">
                      Vai trò: <strong>{a.role}</strong> · {formatUtcDate(a.assignedAtUtc)}
                    </p>
                  </div>
                  <div className="flex items-center gap-2">
                    <ManagerStatusBadge status={a.status} kind="assignment" />
                    {(a.status === "DA_PHAN_CONG" ||
                      a.status === "DA_XAC_NHAN" ||
                      a.status === "DANG_THAM_GIA") ? (
                      <button
                        type="button"
                        disabled={busy}
                        onClick={() => void handleCancelGuide(a.assignmentId)}
                        className="dpv-btn rounded-lg border border-rose-200 bg-rose-50 px-2.5 py-1 text-xs font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                      >
                        Hủy gán
                      </button>
                    ) : null}
                  </div>
                </div>
              ))}
            </div>
          )}
        </section>
      </div>

      <DepartureItineraryEditor
        key={itineraryKey}
        departureId={departureId}
        initialItems={dep.itinerary}
        places={lookups?.places ?? []}
        accessToken={accessToken}
        busy={busy}
        setBusy={setBusy}
        onSaved={reload}
        onApiError={handleApiError}
      />
    </div>
  );
}

function DepartureScheduleForm({
  dep,
  accessToken,
  busy,
  setBusy,
  onSaved,
  onApiError,
}: {
  dep: ManagerDepartureDetail;
  accessToken: string;
  busy: boolean;
  setBusy: (value: boolean) => void;
  onSaved: () => void;
  onApiError: (err: unknown, fallback: string) => void;
}) {
  const { showToast } = useToast();
  const [startDate, setStartDate] = useState(() => toDateInputValue(dep.startDateUtc));
  const [endDate, setEndDate] = useState(() => toDateInputValue(dep.endDateUtc));
  const [maxCapacity, setMaxCapacity] = useState(() => dep.maxCapacity);
  const [adultPrice, setAdultPrice] = useState(() => String(dep.adultPrice));
  const [childPrice, setChildPrice] = useState(() =>
    dep.childPrice != null ? String(dep.childPrice) : ""
  );
  const [infantPrice, setInfantPrice] = useState(() =>
    dep.infantPrice != null ? String(dep.infantPrice) : ""
  );

  const handleSaveDetails = async (e: React.FormEvent) => {
    e.preventDefault();
    setBusy(true);
    try {
      await updateManagerDeparture(accessToken, dep.departureId, {
        startDateUtc: new Date(`${startDate}T00:00:00Z`).toISOString(),
        endDateUtc: new Date(`${endDate}T23:59:59Z`).toISOString(),
        maxCapacity: Number(maxCapacity),
        adultPrice: Number(adultPrice),
        childPrice: childPrice ? Number(childPrice) : null,
        infantPrice: infantPrice ? Number(infantPrice) : null,
      });
      showToast({ variant: "success", title: "Đã cập nhật lịch, giá và sức chứa đợt." });
      onSaved();
    } catch (err) {
      onApiError(err, "Không thể cập nhật đợt khởi hành.");
    } finally {
      setBusy(false);
    }
  };

  return (
    <form
      onSubmit={handleSaveDetails}
      className="rounded-2xl border border-slate-200 bg-white p-5 space-y-4"
    >
      <div className="flex items-center justify-between">
        <h3 className="text-base font-bold text-slate-900">Lịch, giá & sức chứa</h3>
        {!dep.canEdit ? (
          <span className="text-xs font-medium text-amber-700">Khóa sửa ở trạng thái này</span>
        ) : null}
      </div>
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày khởi hành</label>
          <input
            type="date"
            required
            disabled={!dep.canEdit}
            value={startDate}
            onChange={(e) => setStartDate(e.target.value)}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-50"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày kết thúc</label>
          <input
            type="date"
            required
            disabled={!dep.canEdit}
            value={endDate}
            onChange={(e) => setEndDate(e.target.value)}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-50"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Sức chứa tối đa (≥ {dep.bookedSeats})
          </label>
          <input
            type="number"
            required
            min={Math.max(1, dep.bookedSeats)}
            max={500}
            disabled={!dep.canEdit}
            value={maxCapacity}
            onChange={(e) => setMaxCapacity(Number(e.target.value))}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-50"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Giá người lớn (VND)</label>
          <input
            type="number"
            required
            min={1}
            disabled={!dep.canEdit}
            value={adultPrice}
            onChange={(e) => setAdultPrice(e.target.value)}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-50"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Giá trẻ em (VND)</label>
          <input
            type="number"
            min={0}
            disabled={!dep.canEdit}
            value={childPrice}
            onChange={(e) => setChildPrice(e.target.value)}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-50"
          />
        </div>
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">Giá em bé (VND)</label>
          <input
            type="number"
            min={0}
            disabled={!dep.canEdit}
            value={infantPrice}
            onChange={(e) => setInfantPrice(e.target.value)}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm disabled:bg-slate-50"
          />
        </div>
      </div>
      {dep.canEdit ? (
        <button
          type="submit"
          disabled={busy}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
        >
          Lưu thay đổi
        </button>
      ) : null}
    </form>
  );
}

function DepartureItineraryEditor({
  departureId,
  initialItems,
  places,
  accessToken,
  busy,
  setBusy,
  onSaved,
  onApiError,
}: {
  departureId: string;
  initialItems: ManagerDepartureDetail["itinerary"];
  places: ManagerPlaceLookup[];
  accessToken: string;
  busy: boolean;
  setBusy: (value: boolean) => void;
  onSaved: () => void;
  onApiError: (err: unknown, fallback: string) => void;
}) {
  const { showToast } = useToast();
  const [itineraryDraft, setItineraryDraft] = useState<ManagerItineraryInputItem[]>(() =>
    initialItems.map((i) => ({
      dayNumber: i.dayNumber,
      title: i.title,
      content: i.content ?? "",
      placeId: i.placeId ?? "",
      startTime: i.startTime ?? "",
      endTime: i.endTime ?? "",
      order: i.order,
    }))
  );

  const addItineraryRow = () => {
    const nextDay =
      itineraryDraft.length > 0 ? itineraryDraft[itineraryDraft.length - 1].dayNumber : 1;
    const sameDayCount = itineraryDraft.filter((i) => i.dayNumber === nextDay).length;
    setItineraryDraft((prev) => [
      ...prev,
      {
        dayNumber: nextDay,
        title: "",
        content: "",
        placeId: "",
        startTime: "08:00",
        endTime: "10:00",
        order: sameDayCount + 1,
      },
    ]);
  };

  const updateItineraryRow = (idx: number, patch: Partial<ManagerItineraryInputItem>) => {
    setItineraryDraft((prev) => prev.map((row, i) => (i === idx ? { ...row, ...patch } : row)));
  };

  const removeItineraryRow = (idx: number) => {
    setItineraryDraft((prev) => prev.filter((_, i) => i !== idx));
  };

  const handleSaveItinerary = async () => {
    setBusy(true);
    try {
      await saveDepartureItinerary(
        accessToken,
        departureId,
        itineraryDraft.map((r) => ({
          ...r,
          dayNumber: Number(r.dayNumber),
          order: Number(r.order),
          placeId: r.placeId || null,
          content: r.content || null,
          startTime: r.startTime || null,
          endTime: r.endTime || null,
        }))
      );
      showToast({ variant: "success", title: "Đã lưu lịch trình (LICH_TRINH)." });
      onSaved();
    } catch (err) {
      onApiError(err, "Không thể lưu lịch trình.");
    } finally {
      setBusy(false);
    }
  };

  return (
    <section className="rounded-2xl border border-slate-200 bg-white p-5 space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h3 className="text-base font-bold text-slate-900">Lịch trình chi tiết (LICH_TRINH)</h3>
          <p className="text-xs text-slate-500">Đồng bộ hiển thị sang trang Khách hàng & HDV.</p>
        </div>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={addItineraryRow}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
          >
            + Thêm mục
          </button>
          <button
            type="button"
            disabled={busy}
            onClick={() => void handleSaveItinerary()}
            className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
          >
            Lưu lịch trình
          </button>
        </div>
      </div>

      {itineraryDraft.length === 0 ? (
        <p className="text-sm text-slate-500">Chưa có mục lịch trình nào. Nhấn “+ Thêm mục”.</p>
      ) : (
        <div className="space-y-3">
          {itineraryDraft.map((row, idx) => (
            <div
              key={idx}
              className="rounded-xl border border-slate-200 bg-slate-50 p-4 grid grid-cols-1 sm:grid-cols-12 gap-3"
            >
              <div className="sm:col-span-1">
                <label className="block text-[11px] font-semibold text-slate-600 mb-1">Ngày</label>
                <input
                  type="number"
                  min={1}
                  value={row.dayNumber}
                  onChange={(e) => updateItineraryRow(idx, { dayNumber: Number(e.target.value) })}
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                />
              </div>
              <div className="sm:col-span-1">
                <label className="block text-[11px] font-semibold text-slate-600 mb-1">STT</label>
                <input
                  type="number"
                  min={1}
                  value={row.order}
                  onChange={(e) => updateItineraryRow(idx, { order: Number(e.target.value) })}
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                />
              </div>
              <div className="sm:col-span-4">
                <label className="block text-[11px] font-semibold text-slate-600 mb-1">Tiêu đề *</label>
                <input
                  value={row.title}
                  onChange={(e) => updateItineraryRow(idx, { title: e.target.value })}
                  placeholder="VD: Đón khách tại sân bay"
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                />
              </div>
              <div className="sm:col-span-2">
                <label className="block text-[11px] font-semibold text-slate-600 mb-1">Bắt đầu</label>
                <input
                  value={row.startTime ?? ""}
                  onChange={(e) => updateItineraryRow(idx, { startTime: e.target.value })}
                  placeholder="08:00"
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                />
              </div>
              <div className="sm:col-span-2">
                <label className="block text-[11px] font-semibold text-slate-600 mb-1">Kết thúc</label>
                <input
                  value={row.endTime ?? ""}
                  onChange={(e) => updateItineraryRow(idx, { endTime: e.target.value })}
                  placeholder="10:30"
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                />
              </div>
              <div className="sm:col-span-2 flex items-end justify-end">
                <button
                  type="button"
                  onClick={() => removeItineraryRow(idx)}
                  className="dpv-btn rounded-lg border border-rose-200 bg-rose-50 px-3 py-1.5 text-xs font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                >
                  Xóa
                </button>
              </div>
              <div className="sm:col-span-8">
                <input
                  value={row.content ?? ""}
                  onChange={(e) => updateItineraryRow(idx, { content: e.target.value })}
                  placeholder="Nội dung chi tiết hoạt động..."
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                />
              </div>
              <div className="sm:col-span-4">
                <select
                  value={row.placeId ?? ""}
                  onChange={(e) => updateItineraryRow(idx, { placeId: e.target.value })}
                  className="w-full rounded-lg border border-slate-300 bg-white px-2.5 py-1.5 text-sm"
                >
                  <option value="">-- Không gắn địa điểm --</option>
                  {places.map((p) => (
                    <option key={p.placeId} value={p.placeId}>
                      {p.placeName}
                    </option>
                  ))}
                </select>
              </div>
            </div>
          ))}
        </div>
      )}
    </section>
  );
}
