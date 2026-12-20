"use client";

import { AdminHeroBanner } from "./AdminHeroBanner";

import { Fragment, useCallback, useEffect, useState, type FormEvent } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import { useRouter } from "next/navigation";
import { useAdminAuth } from "./AdminAuthContext";
import { createAdminQuickDeparture, deleteAdminDeparture } from "../services/admin-dashboard.service";
import { approveAdminTour, deleteAdminTour, fetchAdminTourDetail, fetchAdminTours } from "../services/admin-tours.service";
import type { AdminTourDetail, AdminToursPage } from "../types/admin-tours.types";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { TourStatusBadge, formatVnd } from "@/features/department-head/components/TourStatusBadge";
import { DpvConfirmDialog } from "@/components/ui/DpvConfirmDialog";
import { RowActionMenu } from "@/components/ui/RowActionMenu";
import { useToast } from "@/components/ui/DpvToast";
import { AdminTourDetailModal } from "./AdminTourDetailModal";
import { AdminTourEditorModal } from "./AdminTourEditorModal";

const STATUSES = ["", "NHAP", "CHO_DUYET", "DA_DUYET", "TU_CHOI", "CONG_KHAI", "NGUNG_BAN"];
const DEP_PAGE_SIZE = 6;

function formatDateVi(iso: string): string {
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "—";
  return d.toLocaleDateString("vi-VN", { day: "2-digit", month: "2-digit", year: "numeric" });
}

export function AdminToursView() {
  const { accessToken, reportForbidden } = useAdminAuth();
  const { showToast } = useToast();
  const router = useRouter();
  const [data, setData] = useState<AdminToursPage | null>(null);
  const [searchInput, setSearchInput] = useState("");
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState("");
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [refresh, setRefresh] = useState(0);
  const [selectedTourId, setSelectedTourId] = useState<string | null>(null);
  const [editorTourId, setEditorTourId] = useState<string | null>(null);
  const [editorOpen, setEditorOpen] = useState(false);

  // Expandable departure dropdown per tour (with pagination: 6 per page)
  const [expandedTourIds, setExpandedTourIds] = useState<Record<string, boolean>>({});
  const [tourDetailsCache, setTourDetailsCache] = useState<Record<string, AdminTourDetail>>({});
  const [loadingDetailIds, setLoadingDetailIds] = useState<Record<string, boolean>>({});
  const [depPages, setDepPages] = useState<Record<string, number>>({});

  // Quick Open Departure Modal
  const [depTarget, setDepTarget] = useState<{
    id: string;
    name: string;
    code: string;
    adultPrice: number;
    childPrice: number | null;
    infantPrice: number | null;
  } | null>(null);
  const [depStartDate, setDepStartDate] = useState(() => {
    const d = new Date();
    d.setDate(d.getDate() + 14);
    return d.toISOString().slice(0, 10);
  });
  const [depMaxSeats, setDepMaxSeats] = useState(30);
  const [depAdultPrice, setDepAdultPrice] = useState<number>(0);
  const [depChildPrice, setDepChildPrice] = useState<string>("");
  const [depInfantPrice, setDepInfantPrice] = useState<string>("");
  const [depSaving, setDepSaving] = useState(false);

  const [confirmState, setConfirmState] = useState<{
    title: string;
    description: string;
    confirmLabel: string;
    onConfirm: () => Promise<void>;
  } | null>(null);
  const [confirmBusy, setConfirmBusy] = useState(false);

  const reload = useCallback(() => {
    setLoading(true);
    setTourDetailsCache({});
    setRefresh((value) => value + 1);
  }, []);

  const refreshSingleTourDetail = useCallback(
    async (tourId: string) => {
      if (!accessToken) return;
      setLoadingDetailIds((prev) => ({ ...prev, [tourId]: true }));
      try {
        const detail = await fetchAdminTourDetail(accessToken, tourId);
        setTourDetailsCache((prev) => ({ ...prev, [tourId]: detail }));
      } catch {
        // ignore
      } finally {
        setLoadingDetailIds((prev) => ({ ...prev, [tourId]: false }));
      }
    },
    [accessToken]
  );

  const toggleExpandTour = (tourId: string) => {
    const nextOpen = !expandedTourIds[tourId];
    setExpandedTourIds((prev) => ({ ...prev, [tourId]: nextOpen }));
    if (nextOpen && !tourDetailsCache[tourId]) {
      void refreshSingleTourDetail(tourId);
    }
  };

  useEffect(() => {
    if (!accessToken) return;
    let active = true;
    fetchAdminTours(accessToken, { search, status, page, pageSize: 20 })
      .then((result) => {
        if (!active) return;
        setData(result);
        setError(null);
      })
      .catch((err: unknown) => {
        if (!active) return;
        if (err instanceof AuthApiError && err.status === 401) {
          clearAuthSession();
          router.replace("/auth/login");
          return;
        }
        if (err instanceof AuthApiError && err.status === 403) {
          reportForbidden(err.message);
          return;
        }
        setError(err instanceof Error ? err.message : "Không thể tải danh sách tour.");
      })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [accessToken, search, status, page, refresh, reportForbidden, router]);

  function submit(e: FormEvent) {
    e.preventDefault();
    setLoading(true);
    setPage(1);
    setSearch(searchInput.trim());
  }

  async function handleQuickApprove(tourId: string, tourName: string) {
    if (!accessToken) return;
    try {
      await approveAdminTour(accessToken, tourId);
      showToast({
        variant: "success",
        title: "Đã duyệt tour!",
        description: `Tour "${tourName}" đã được duyệt. Bạn có thể bấm "+ Mở bán đợt" ngay bây giờ.`,
      });
      reload();
    } catch (reason) {
      showToast({
        variant: "error",
        title: "Không thể duyệt tour",
        description: reason instanceof Error ? reason.message : "Vui lòng thử lại.",
      });
    }
  }

  async function handleCreateQuickDeparture(e: FormEvent) {
    e.preventDefault();
    if (!accessToken || !depTarget) return;
    setDepSaving(true);
    try {
      const res = await createAdminQuickDeparture(accessToken, depTarget.id, {
        startDateUtc: `${depStartDate}T08:00:00Z`,
        maxSeats: depMaxSeats,
        adultPrice: depAdultPrice > 0 ? depAdultPrice : depTarget.adultPrice,
        childPrice: depChildPrice.trim() !== "" ? Number(depChildPrice) : null,
        infantPrice: depInfantPrice.trim() !== "" ? Number(depInfantPrice) : null,
      });
      showToast({
        variant: "success",
        title: "Đã mở bán đợt khởi hành!",
        description: `Đợt ${res.code} đã mở bán (${res.maxSeats} chỗ) và hiển thị ngay trên trang Khách hàng.`,
      });
      const targetId = depTarget.id;
      setDepTarget(null);
      setExpandedTourIds((prev) => ({ ...prev, [targetId]: true }));
      reload();
      void refreshSingleTourDetail(targetId);
    } catch (reason) {
      showToast({
        variant: "error",
        title: "Không thể mở đợt khởi hành",
        description: reason instanceof Error ? reason.message : "Vui lòng thử lại.",
      });
    } finally {
      setDepSaving(false);
    }
  }

  function handleDeleteDeparture(tourId: string, depId: string, depCode: string) {
    if (!accessToken) return;
    setConfirmState({
      title: `Xóa đợt khởi hành ${depCode}?`,
      description: "Đợt khởi hành sẽ bị xóa vĩnh viễn khỏi MongoDB (chỉ xóa được khi chưa có khách đặt tour).",
      confirmLabel: "Xóa đợt khởi hành",
      onConfirm: async () => {
        try {
          await deleteAdminDeparture(accessToken, depId);
          showToast({ variant: "success", title: "Đã xóa đợt khởi hành", description: depCode });
          reload();
          void refreshSingleTourDetail(tourId);
        } catch (reason) {
          showToast({
            variant: "error",
            title: "Không thể xóa đợt khởi hành",
            description: reason instanceof Error ? reason.message : "Vui lòng thử lại.",
          });
        }
      },
    });
  }

  function handleDelete(tourId: string, tourName: string) {
    setConfirmState({
      title: `Xóa tour "${tourName}"?`,
      description:
        "Nếu tour đã có đợt khởi hành hoặc lượt yêu thích, hệ thống sẽ tự chuyển sang trạng thái Ngừng bán để bảo toàn lịch sử.",
      confirmLabel: "Xác nhận xóa",
      onConfirm: async () => {
        try {
          const result = await deleteAdminTour(accessToken!, tourId);
          showToast({ variant: "success", title: result.retired ? "Đã ngừng bán tour" : "Đã xóa tour", description: result.message });
          reload();
        } catch (reason) {
          if (reason instanceof AuthApiError && reason.status === 403) reportForbidden(reason.message);
          else showToast({ variant: "error", title: "Không thể xóa tour", description: reason instanceof Error ? reason.message : "Vui lòng thử lại." });
        }
      },
    });
  }

  return (
    <section className="dpv-fade-up space-y-5">
      <AdminHeroBanner>
        <header className="relative overflow-hidden rounded-2xl border border-sky-200/80 bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 p-5 sm:p-6 text-white shadow-md shadow-sky-600/20">
          <div className="relative flex flex-wrap items-center justify-between gap-4">
            <div className="max-w-2xl">
              <p className="text-[11px] font-bold uppercase tracking-wider text-sky-100">
                ADM-06 · Vận hành nội bộ
              </p>
              <h1 className="mt-1 text-2xl font-extrabold text-white">
                Quản lý tour &amp; Đợt khởi hành
              </h1>
              <p className="mt-1 text-sm text-sky-100/95">
                Bấm vào <strong className="text-white">bất kỳ vị trí nào trên dòng tour</strong> để thả xuống danh sách đợt khởi hành (6 đợt/trang). Bấm nút <strong className="text-white">⋮</strong> để xem chi tiết, sửa hoặc xóa tour.
              </p>
            </div>
            <div className="flex flex-wrap items-center gap-2">
              <button
                onClick={() => { setEditorTourId(null); setEditorOpen(true); }}
                className="dpv-btn rounded-xl bg-white px-4 py-2 text-xs font-bold text-blue-700 shadow-sm hover:bg-sky-50 cursor-pointer"
              >
                + Thêm tour
              </button>
              <button
                onClick={reload}
                disabled={loading}
                className="dpv-btn rounded-xl border border-white/30 bg-white/15 px-4 py-2 text-xs font-bold text-white backdrop-blur-xs hover:bg-white/25 disabled:opacity-50 cursor-pointer"
              >
                {loading ? "Đang tải…" : "↻ Làm mới"}
              </button>
            </div>
          </div>
        </header>
      </AdminHeroBanner>

      <form onSubmit={submit} className="sticky top-[84px] z-10 flex flex-wrap gap-3 rounded-2xl border border-slate-200 bg-white/95 backdrop-blur p-4 shadow-sm">
        <input value={searchInput} onChange={(e) => setSearchInput(e.target.value)} placeholder="Tìm mã hoặc tên tour" className="min-w-56 flex-1 rounded-xl border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100" />
        <select value={status} onChange={(e) => { setLoading(true); setStatus(e.target.value); setPage(1); }} className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm">
          {STATUSES.map((value) => <option key={value || "all"} value={value}>{value || "Tất cả trạng thái"}</option>)}
        </select>
        <button className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 cursor-pointer">Tìm kiếm</button>
      </form>

      {error ? <div role="alert" className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700"><span>{error}</span><button type="button" onClick={reload} className="dpv-btn rounded-lg bg-red-700 px-3 py-1.5 font-semibold text-white">Thử lại</button></div> : null}
      {loading && !data ? <div className="dpv-skeleton h-36 rounded-2xl bg-slate-100" aria-label="Đang tải tour" /> : null}
      {data ? (
        <div className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xs">
          <div className="border-b border-slate-100 px-4 py-3 text-sm text-slate-600">{data.totalCount} tour</div>
          <div className="overflow-x-auto"><table className="min-w-full divide-y divide-slate-200 text-sm">
            <thead className="bg-slate-50 text-left text-xs uppercase text-slate-500"><tr><th className="px-4 py-3">Tour</th><th className="px-2.5 py-3 whitespace-nowrap">Thời lượng</th><th className="px-2.5 py-3 whitespace-nowrap">Giá từ</th><th className="px-2.5 py-3 whitespace-nowrap">Đợt mở</th><th className="px-2.5 py-3 whitespace-nowrap">Trạng thái</th><th className="px-3 py-3 text-right whitespace-nowrap">Thao tác</th></tr></thead>
            <tbody className="divide-y divide-slate-100">
              {data.items.map((tour) => {
                const isExpanded = Boolean(expandedTourIds[tour.id]);
                const detail = tourDetailsCache[tour.id];
                const detailLoading = Boolean(loadingDetailIds[tour.id]);
                const allDeps = detail?.departuresSummary ?? [];
                const depPage = depPages[tour.id] ?? 1;
                const depTotalPages = Math.max(1, Math.ceil(allDeps.length / DEP_PAGE_SIZE));
                const safeDepPage = Math.min(depPage, depTotalPages);
                const visibleDeps = allDeps.slice(
                  (safeDepPage - 1) * DEP_PAGE_SIZE,
                  safeDepPage * DEP_PAGE_SIZE
                );
                return (
                  <Fragment key={tour.id}>
                    <tr
                      onClick={() => toggleExpandTour(tour.id)}
                      className={`dpv-row-hover cursor-pointer transition-colors ${
                        isExpanded ? "bg-sky-50/80" : "hover:bg-sky-50/60"
                      }`}
                    >
                      <td className="px-4 py-3">
                        <div className="flex items-center gap-3">
                          <div className="h-13 w-18 shrink-0 overflow-hidden rounded-lg">
                            <TourMediaImage src={tour.coverImageUrl} alt={tour.name} fallbackTitle={tour.name} />
                          </div>
                          <div className="min-w-0">
                            <strong className="text-slate-900">{tour.name}</strong>
                            <div className="text-xs font-mono text-blue-700">{tour.code}</div>
                          </div>
                        </div>
                      </td>
                      <td className="px-2.5 py-3 whitespace-nowrap text-xs font-medium text-slate-700">{tour.days}N{tour.nights}Đ</td>
                      <td className="px-2.5 py-3 whitespace-nowrap text-xs font-bold text-slate-900">{formatVnd(tour.adultPrice)}</td>
                      <td className="px-2.5 py-3 whitespace-nowrap">
                        <span
                          className={`inline-flex items-center gap-1 rounded-full px-2.5 py-1 text-xs font-bold ${
                            tour.openDepartureCount > 0
                              ? "bg-emerald-50 text-emerald-700 border border-emerald-200"
                              : "bg-amber-50 text-amber-700 border border-amber-200"
                          }`}
                        >
                          <span>{tour.openDepartureCount} đợt</span>
                          <span>{isExpanded ? "▲" : "▾"}</span>
                        </span>
                      </td>
                      <td className="px-2.5 py-3 whitespace-nowrap"><TourStatusBadge status={tour.status} /></td>
                      <td className="px-3 py-3 whitespace-nowrap" onClick={(e) => e.stopPropagation()}>
                        <div className="flex items-center justify-end gap-1.5">
                          {tour.status === "CHO_DUYET" ? (
                            <button
                              type="button"
                              onClick={() => void handleQuickApprove(tour.id, tour.name)}
                              className="dpv-btn rounded-lg bg-amber-500 px-2.5 py-1 text-xs font-bold text-white hover:bg-amber-600 cursor-pointer"
                            >
                              ✓ Duyệt
                            </button>
                          ) : null}
                          {tour.status === "DA_DUYET" || tour.status === "CONG_KHAI" ? (
                            <button
                              type="button"
                              onClick={() => {
                                setDepTarget({
                                  id: tour.id,
                                  name: tour.name,
                                  code: tour.code,
                                  adultPrice: tour.adultPrice,
                                  childPrice: tour.childPrice ?? null,
                                  infantPrice: tour.infantPrice ?? null,
                                });
                                setDepAdultPrice(tour.adultPrice);
                                setDepChildPrice(tour.childPrice != null ? String(tour.childPrice) : "");
                                setDepInfantPrice(tour.infantPrice != null ? String(tour.infantPrice) : "");
                              }}
                              className="dpv-btn rounded-lg bg-emerald-600 px-2.5 py-1 text-xs font-bold text-white hover:bg-emerald-700 cursor-pointer"
                            >
                              + Mở bán đợt
                            </button>
                          ) : null}
                          <RowActionMenu
                            ariaLabel={`Thao tác tour ${tour.code}`}
                            items={[
                              {
                                label: "Xem chi tiết",
                                icon: "👁️",
                                onClick: () => setSelectedTourId(tour.id),
                              },
                              {
                                label: "Sửa tour",
                                icon: "✏️",
                                tone: "primary",
                                onClick: () => {
                                  setEditorTourId(tour.id);
                                  setEditorOpen(true);
                                },
                              },
                              {
                                label: "Xóa tour",
                                icon: "🗑️",
                                tone: "danger",
                                onClick: () => handleDelete(tour.id, tour.name),
                              },
                            ]}
                          />
                        </div>
                      </td>
                    </tr>

                    {/* Expandable Departure List Panel */}
                    {isExpanded ? (
                      <tr className="bg-sky-50/40">
                        <td colSpan={6} className="px-6 py-4">
                          <div className="rounded-xl border border-sky-200 bg-white p-4 space-y-3">
                            <div className="flex flex-wrap items-center justify-between gap-2">
                              <p className="text-xs font-extrabold uppercase tracking-wider text-sky-800">
                                📅 Danh sách các đợt khởi hành của {tour.code} ({detail?.departuresSummary.length ?? 0} đợt)
                              </p>
                              <button
                                type="button"
                                onClick={() => void refreshSingleTourDetail(tour.id)}
                                className="text-xs font-semibold text-blue-600 hover:underline cursor-pointer"
                              >
                                ↻ Tải lại đợt
                              </button>
                            </div>

                            {detailLoading ? (
                              <div className="dpv-skeleton h-12 rounded-lg" />
                            ) : !detail || detail.departuresSummary.length === 0 ? (
                              <p className="text-xs text-slate-500">
                                Chưa có đợt khởi hành nào được tạo cho tour này.
                              </p>
                            ) : (
                              <div className="overflow-x-auto">
                                <table className="w-full text-left text-xs border-collapse">
                                  <thead>
                                    <tr className="border-b border-slate-200 text-slate-500 uppercase">
                                      <th className="py-2 pr-3">Mã đợt</th>
                                      <th className="py-2 pr-3">Ngày khởi hành – Kết thúc</th>
                                      <th className="py-2 pr-3">Chỗ (đã đặt / tối đa)</th>
                                      <th className="py-2 pr-3">Giá người lớn</th>
                                      <th className="py-2 pr-3">Trạng thái</th>
                                      <th className="py-2 pr-3">HDV</th>
                                      <th className="py-2 text-right">Thao tác</th>
                                    </tr>
                                  </thead>
                                  <tbody className="divide-y divide-slate-100">
                                    {visibleDeps.map((dep) => {
                                      const isPast = new Date(dep.startDateUtc).getTime() < Date.now();
                                      return (
                                        <tr key={dep.departureId} className={isPast ? "opacity-60" : ""}>
                                          <td className="py-2.5 pr-3 font-mono font-bold text-slate-800">{dep.code}</td>
                                          <td className="py-2.5 pr-3 whitespace-nowrap">
                                            {formatDateVi(dep.startDateUtc)} – {formatDateVi(dep.endDateUtc)}
                                            {isPast ? (
                                              <span className="ml-1.5 rounded bg-slate-200 px-1.5 py-0.5 text-[10px] font-semibold text-slate-600">
                                                Đã qua ngày
                                              </span>
                                            ) : null}
                                          </td>
                                          <td className="py-2.5 pr-3 font-semibold">
                                            {dep.bookedSeats} / {dep.maxCapacity}
                                          </td>
                                          <td className="py-2.5 pr-3 font-semibold text-rose-600">
                                            {formatVnd(dep.adultPrice)}
                                          </td>
                                          <td className="py-2.5 pr-3">
                                            <span className="rounded-full bg-slate-100 px-2 py-0.5 font-semibold text-slate-700">
                                              {dep.status}
                                            </span>
                                          </td>
                                          <td className="py-2.5 pr-3 text-slate-600">
                                            {dep.guideNames?.length ? dep.guideNames.join(", ") : "Chưa phân công"}
                                          </td>
                                          <td className="py-2.5 text-right whitespace-nowrap">
                                            <div className="inline-flex items-center gap-1.5">
                                              <button
                                                type="button"
                                                onClick={() => setSelectedTourId(tour.id)}
                                                className="rounded-lg border border-slate-200 bg-slate-50 px-2 py-1 text-[11px] font-semibold text-slate-700 hover:bg-slate-100 cursor-pointer"
                                              >
                                                Chi tiết
                                              </button>
                                              <button
                                                type="button"
                                                onClick={() => handleDeleteDeparture(tour.id, dep.departureId, dep.code)}
                                                className="rounded-lg border border-rose-200 bg-rose-50 px-2 py-1 text-[11px] font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                                              >
                                                Xóa đợt
                                              </button>
                                            </div>
                                          </td>
                                        </tr>
                                      );
                                    })}
                                  </tbody>
                                </table>
                              </div>
                            )}
                            {depTotalPages > 1 ? (
                              <div className="flex items-center justify-between border-t border-slate-100 pt-2.5 text-xs text-slate-600">
                                <span>
                                  Đợt trang <strong>{safeDepPage}</strong> / <strong>{depTotalPages}</strong> (tối đa {DEP_PAGE_SIZE} đợt/trang)
                                </span>
                                <div className="flex items-center gap-1.5">
                                  <button
                                    type="button"
                                    disabled={safeDepPage <= 1}
                                    onClick={() => setDepPages((p) => ({ ...p, [tour.id]: Math.max(1, safeDepPage - 1) }))}
                                    className="rounded-lg border border-slate-300 bg-white px-2.5 py-1 font-semibold hover:bg-slate-50 disabled:opacity-40 cursor-pointer"
                                  >
                                    ← Trước
                                  </button>
                                  <button
                                    type="button"
                                    disabled={safeDepPage >= depTotalPages}
                                    onClick={() => setDepPages((p) => ({ ...p, [tour.id]: Math.min(depTotalPages, safeDepPage + 1) }))}
                                    className="rounded-lg border border-slate-300 bg-white px-2.5 py-1 font-semibold hover:bg-slate-50 disabled:opacity-40 cursor-pointer"
                                  >
                                    Sau →
                                  </button>
                                </div>
                              </div>
                            ) : null}
                          </div>
                        </td>
                      </tr>
                    ) : null}
                  </Fragment>
                );
              })}
              {!data.items.length ? <tr><td colSpan={6} className="px-4 py-10 text-center text-slate-500">Chưa có tour phù hợp.</td></tr> : null}
            </tbody>
          </table></div>
          {data.totalPages > 1 ? <div className="flex items-center justify-center gap-4 border-t border-slate-100 p-3"><button disabled={page <= 1} onClick={() => { setLoading(true); setPage((n) => n - 1); }} className="dpv-btn rounded-lg border px-3 py-1.5 disabled:opacity-40 cursor-pointer">Trước</button><span className="text-sm">Trang {page} / {data.totalPages}</span><button disabled={page >= data.totalPages} onClick={() => { setLoading(true); setPage((n) => n + 1); }} className="dpv-btn rounded-lg border px-3 py-1.5 disabled:opacity-40 cursor-pointer">Sau</button></div> : null}
        </div>
      ) : null}

      {/* Quick Open Departure Modal */}
      {depTarget ? (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-xs" onClick={() => !depSaving && setDepTarget(null)}>
          <div className="w-full max-w-md rounded-2xl border border-slate-200 bg-white p-6 shadow-2xl space-y-4" onClick={(e) => e.stopPropagation()}>
            <div>
              <p className="text-xs font-bold uppercase tracking-wider text-sky-600">Mở bán đợt khởi hành</p>
              <h3 className="text-lg font-bold text-slate-900">{depTarget.name}</h3>
              <p className="text-xs font-mono text-slate-500">{depTarget.code} • Tự động chuyển tour sang CONG_KHAI</p>
            </div>
            <form onSubmit={(e) => void handleCreateQuickDeparture(e)} className="space-y-3">
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Ngày khởi hành *</label>
                <input type="date" required value={depStartDate} onChange={(e) => setDepStartDate(e.target.value)} className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm" />
              </div>
              <div className="grid grid-cols-2 gap-3">
                <div>
                  <label className="block text-xs font-semibold text-slate-700 mb-1">Số chỗ tối đa *</label>
                  <input type="number" required min={1} max={500} value={depMaxSeats} onChange={(e) => setDepMaxSeats(Number(e.target.value))} className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm" />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-slate-700 mb-1">Giá người lớn (VND) *</label>
                  <input type="number" required min={0} value={depAdultPrice} onChange={(e) => setDepAdultPrice(Number(e.target.value))} className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm" />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-slate-700 mb-1">Giá trẻ em (VND)</label>
                  <input type="number" min={0} value={depChildPrice} onChange={(e) => setDepChildPrice(e.target.value)} placeholder="Để trống nếu dùng giá gốc" className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm" />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-slate-700 mb-1">Giá em bé (VND)</label>
                  <input type="number" min={0} value={depInfantPrice} onChange={(e) => setDepInfantPrice(e.target.value)} placeholder="Để trống nếu miễn phí" className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm" />
                </div>
              </div>
              <div className="flex justify-end gap-2 pt-2 border-t border-slate-100">
                <button type="button" disabled={depSaving} onClick={() => setDepTarget(null)} className="rounded-xl border border-slate-300 px-4 py-2 text-xs font-semibold text-slate-700 cursor-pointer">Hủy</button>
                <button type="submit" disabled={depSaving} className="dpv-btn rounded-xl bg-blue-600 px-5 py-2 text-xs font-bold text-white hover:bg-blue-700 disabled:opacity-50 cursor-pointer">
                  {depSaving ? "Đang mở bán..." : "Mở bán ngay"}
                </button>
              </div>
            </form>
          </div>
        </div>
      ) : null}

      {selectedTourId && accessToken ? <AdminTourDetailModal tourId={selectedTourId} accessToken={accessToken} onClose={() => setSelectedTourId(null)} onDecision={() => { setSelectedTourId(null); reload(); }} /> : null}
      {editorOpen && accessToken ? <AdminTourEditorModal accessToken={accessToken} tourId={editorTourId} onClose={() => setEditorOpen(false)} onSaved={(message) => { setEditorOpen(false); showToast({ variant: "success", title: editorTourId ? "Đã cập nhật tour" : "Đã tạo và duyệt tour", description: message }); reload(); }} /> : null}
      <DpvConfirmDialog
        open={Boolean(confirmState)}
        title={confirmState?.title ?? ""}
        description={confirmState?.description ?? ""}
        confirmLabel={confirmState?.confirmLabel ?? "Xác nhận"}
        variant="danger"
        busy={confirmBusy}
        onCancel={() => setConfirmState(null)}
        onConfirm={async () => {
          if (!confirmState) return;
          setConfirmBusy(true);
          try {
            await confirmState.onConfirm();
          } finally {
            setConfirmBusy(false);
            setConfirmState(null);
          }
        }}
      />
    </section>
  );
}
