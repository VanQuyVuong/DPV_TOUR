"use client";

import { useEffect, useState, type FormEvent } from "react";
import { useToast } from "@/components/ui/DpvToast";
import {
  createDepartmentProposal,
  fetchDepartmentHeadLookups,
} from "../services/truong-ban.service";
import type {
  DepartmentHeadLookupsResponse,
  TourReviewSummary,
} from "../types/truong-ban.types";

interface Props {
  open: boolean;
  accessToken: string;
  existingTours: TourReviewSummary[];
  initialTourId?: string | null;
  onClose: () => void;
  onSuccess: () => void;
}

export function TruongBanProposalModal({
  open,
  accessToken,
  existingTours,
  initialTourId = null,
  onClose,
  onSuccess,
}: Props) {
  const { showToast } = useToast();
  const [lookups, setLookups] = useState<DepartmentHeadLookupsResponse | null>(null);
  const [mode, setMode] = useState<"DEPARTURE" | "NEW_TOUR">(initialTourId ? "DEPARTURE" : "DEPARTURE");
  const [existingTourId, setExistingTourId] = useState(initialTourId ?? "");
  const [departmentId, setDepartmentId] = useState("");
  const [tourCode, setTourCode] = useState("");
  const [tourName, setTourName] = useState("");
  const [shortDescription, setShortDescription] = useState("");
  const [tourTypeId, setTourTypeId] = useState("");
  const [days, setDays] = useState("3");
  const [nights, setNights] = useState("2");
  const [departureCode, setDepartureCode] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [maxCapacity, setMaxCapacity] = useState("25");
  const [adultPrice, setAdultPrice] = useState("3500000");
  const [childPrice, setChildPrice] = useState("2500000");
  const [infantPrice, setInfantPrice] = useState("500000");
  const [proposedGuideStaffId, setProposedGuideStaffId] = useState("");
  const [note, setNote] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) return;
    let cancelled = false;
    fetchDepartmentHeadLookups(accessToken)
      .then((res) => {
        if (cancelled) return;
        setLookups(res);
        setError(null);
        if (initialTourId) {
          setMode("DEPARTURE");
          setExistingTourId(initialTourId);
          const found = existingTours.find((t) => t.tourId === initialTourId);
          if (found) {
            setDepartmentId(found.departmentId);
            setAdultPrice(String(found.adultPrice || 3500000));
          }
        } else if (existingTours.length > 0 && !existingTourId) {
          setExistingTourId(existingTours[0].tourId);
          setDepartmentId(existingTours[0].departmentId);
        } else if (!departmentId && res.departments.length > 0) {
          setDepartmentId(res.departments[0].departmentId);
        }
        if (!tourTypeId && res.tourTypes.length > 0) {
          setTourTypeId(res.tourTypes[0].id);
        }
      })
      .catch(() => {
        /* ignore lookup failure, form still usable */
      });
    return () => {
      cancelled = true;
    };
  }, [open, initialTourId, accessToken]); // eslint-disable-line react-hooks/exhaustive-deps

  if (!open) return null;

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);

    if (!startDate || !endDate) {
      setError("Vui lòng chọn đầy đủ ngày khởi hành và ngày kết thúc.");
      return;
    }

    const selectedTour = existingTours.find((t) => t.tourId === existingTourId);
    const resolvedDeptId =
      mode === "DEPARTURE"
        ? selectedTour?.departmentId || departmentId || lookups?.departments[0]?.departmentId || ""
        : departmentId || lookups?.departments[0]?.departmentId || "";

    if (!resolvedDeptId) {
      setError("Không xác định được phòng ban phụ trách.");
      return;
    }

    setSubmitting(true);
    try {
      const res = await createDepartmentProposal(accessToken, {
        existingTourId: mode === "DEPARTURE" ? existingTourId : null,
        departmentId: resolvedDeptId,
        tourCode: mode === "NEW_TOUR" ? tourCode.trim() || null : null,
        tourName: mode === "NEW_TOUR" ? tourName.trim() : null,
        shortDescription: mode === "NEW_TOUR" ? shortDescription.trim() || null : null,
        days: Number(days) || 1,
        nights: Number(nights) || 0,
        tourTypeId: mode === "NEW_TOUR" ? tourTypeId || null : null,
        departureCode: departureCode.trim() || null,
        startDateUtc: new Date(`${startDate}T00:00:00Z`).toISOString(),
        endDateUtc: new Date(`${endDate}T00:00:00Z`).toISOString(),
        maxCapacity: Number(maxCapacity) || 20,
        adultPrice: Number(adultPrice) || 0,
        childPrice: childPrice.trim() ? Number(childPrice) : null,
        infantPrice: infantPrice.trim() ? Number(infantPrice) : null,
        proposedGuideStaffId: proposedGuideStaffId || null,
        note: note.trim() || null,
      });

      showToast({
        variant: "success",
        title: "Đã gửi đề xuất lên Quản lý tổng / Admin",
        description: res.message,
      });
      onSuccess();
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Không thể gửi đề xuất. Vui lòng kiểm tra lại dữ liệu.");
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-xs"
      role="dialog"
      aria-modal="true"
    >
      <div className="dpv-scale-in flex max-h-[90vh] w-full max-w-2xl flex-col overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
          <div>
            <p className="text-xs font-bold uppercase tracking-wider text-blue-600">Đề xuất vận hành ban</p>
            <h2 className="text-lg font-bold text-slate-900">Xin mở thêm đợt khởi hành / tour mới</h2>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
          >
            Đóng
          </button>
        </div>

        <form onSubmit={handleSubmit} className="flex-1 overflow-y-auto px-6 py-5 space-y-4">
          {/* Mode selector */}
          <div className="grid grid-cols-2 gap-2 rounded-xl bg-slate-100 p-1">
            <button
              type="button"
              onClick={() => setMode("DEPARTURE")}
              className={`rounded-lg px-3 py-2 text-xs font-semibold transition cursor-pointer ${
                mode === "DEPARTURE"
                  ? "bg-white text-blue-700 shadow-xs"
                  : "text-slate-600 hover:text-slate-900"
              }`}
            >
              Mở thêm đợt cho Tour có sẵn
            </button>
            <button
              type="button"
              onClick={() => setMode("NEW_TOUR")}
              className={`rounded-lg px-3 py-2 text-xs font-semibold transition cursor-pointer ${
                mode === "NEW_TOUR"
                  ? "bg-white text-blue-700 shadow-xs"
                  : "text-slate-600 hover:text-slate-900"
              }`}
            >
              Đề xuất mở Tour mới + Đợt đầu tiên
            </button>
          </div>

          {error ? (
            <div className="rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-xs font-medium text-rose-700">
              {error}
            </div>
          ) : null}

          {mode === "DEPARTURE" ? (
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Chọn Tour trong ban để mở thêm suất / đợt
              </label>
              <select
                value={existingTourId}
                onChange={(e) => {
                  setExistingTourId(e.target.value);
                  const t = existingTours.find((x) => x.tourId === e.target.value);
                  if (t) {
                    setDepartmentId(t.departmentId);
                    setAdultPrice(String(t.adultPrice || 3500000));
                  }
                }}
                required
                className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2.5 text-sm text-slate-900"
              >
                {existingTours.length === 0 ? (
                  <option value="">Chưa có tour trong ban — hãy chuyển sang tab Đề xuất Tour mới</option>
                ) : (
                  existingTours.map((t) => (
                    <option key={t.tourId} value={t.tourId}>
                      [{t.code}] {t.name} ({t.days}N{t.nights}Đ)
                    </option>
                  ))
                )}
              </select>
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              {lookups && lookups.departments.length > 1 ? (
                <div className="sm:col-span-2">
                  <label className="block text-xs font-semibold text-slate-700 mb-1">Phòng ban phụ trách</label>
                  <select
                    value={departmentId}
                    onChange={(e) => setDepartmentId(e.target.value)}
                    className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                  >
                    {lookups.departments.map((d) => (
                      <option key={d.departmentId} value={d.departmentId}>
                        {d.name} ({d.code})
                      </option>
                    ))}
                  </select>
                </div>
              ) : null}
              <div className="sm:col-span-2">
                <label className="block text-xs font-semibold text-slate-700 mb-1">Tên tour đề xuất *</label>
                <input
                  type="text"
                  required
                  value={tourName}
                  onChange={(e) => setTourName(e.target.value)}
                  placeholder="VD: Vạn Lý Trường Thành Mùa Thu Cao Điểm 5N4Đ"
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Mã tour (để trống sẽ tự sinh)</label>
                <input
                  type="text"
                  value={tourCode}
                  onChange={(e) => setTourCode(e.target.value)}
                  placeholder="VD: TOUR-VLTT-2026"
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Loại tour *</label>
                <select
                  value={tourTypeId}
                  onChange={(e) => setTourTypeId(e.target.value)}
                  required
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  {(lookups?.tourTypes ?? []).map((tt) => (
                    <option key={tt.id} value={tt.id}>
                      {tt.name}
                    </option>
                  ))}
                </select>
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Số ngày *</label>
                <input
                  type="number"
                  min={1}
                  max={60}
                  required
                  value={days}
                  onChange={(e) => setDays(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Số đêm *</label>
                <input
                  type="number"
                  min={0}
                  max={60}
                  required
                  value={nights}
                  onChange={(e) => setNights(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
              <div className="sm:col-span-2">
                <label className="block text-xs font-semibold text-slate-700 mb-1">Mô tả ngắn</label>
                <input
                  type="text"
                  value={shortDescription}
                  onChange={(e) => setShortDescription(e.target.value)}
                  placeholder="Lý do mở tuyến, điểm nổi bật mùa cao điểm..."
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>
            </div>
          )}

          {/* Departure schedule & custom pricing */}
          <div className="rounded-xl border border-blue-100 bg-blue-50/40 p-4 space-y-3">
            <p className="text-xs font-bold uppercase tracking-wider text-blue-700">
              Thông tin đợt khởi hành đề xuất (giá riêng theo ngày lễ / mùa cao điểm)
            </p>
            <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày khởi hành *</label>
                <input
                  type="date"
                  required
                  value={startDate}
                  onChange={(e) => setStartDate(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày kết thúc *</label>
                <input
                  type="date"
                  required
                  value={endDate}
                  onChange={(e) => setEndDate(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Số chỗ tối đa *</label>
                <input
                  type="number"
                  min={1}
                  max={500}
                  required
                  value={maxCapacity}
                  onChange={(e) => setMaxCapacity(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Giá người lớn (VND) *</label>
                <input
                  type="number"
                  min={1000}
                  step={1000}
                  required
                  value={adultPrice}
                  onChange={(e) => setAdultPrice(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Giá trẻ em (VND)</label>
                <input
                  type="number"
                  min={0}
                  step={1000}
                  value={childPrice}
                  onChange={(e) => setChildPrice(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Giá em bé (VND)</label>
                <input
                  type="number"
                  min={0}
                  step={1000}
                  value={infantPrice}
                  onChange={(e) => setInfantPrice(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
            </div>

            <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Mã đợt (để trống sẽ tự sinh)</label>
                <input
                  type="text"
                  value={departureCode}
                  onChange={(e) => setDepartureCode(e.target.value)}
                  placeholder="VD: DOT-202612-CAODIEM"
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                />
              </div>
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">HDV phụ trách đề xuất</label>
                <select
                  value={proposedGuideStaffId}
                  onChange={(e) => setProposedGuideStaffId(e.target.value)}
                  className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                >
                  <option value="">— Chưa chỉ định HDV —</option>
                  {(lookups?.guides ?? []).map((g) => (
                    <option key={g.staffProfileId} value={g.staffProfileId}>
                      {g.fullName} ({g.staffCode})
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Ghi chú gửi Quản lý tổng / Admin</label>
              <textarea
                rows={2}
                value={note}
                onChange={(e) => setNote(e.target.value)}
                placeholder="VD: Mùa cao điểm đẹp, nhu cầu khách tăng mạnh, đề xuất mở thêm suất bổ sung."
                className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={onClose}
              className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={submitting || (mode === "DEPARTURE" && !existingTourId)}
              className="dpv-btn rounded-xl bg-blue-600 px-5 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
            >
              {submitting ? "Đang gửi đề xuất..." : "Gửi yêu cầu duyệt"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
