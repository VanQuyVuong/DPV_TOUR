"use client";

import { useCallback, useEffect, useState, type FormEvent } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import { useRouter } from "next/navigation";
import { useAdminAuth } from "./AdminAuthContext";
import { deleteAdminTour, fetchAdminTours } from "../services/admin-tours.service";
import type { AdminToursPage } from "../types/admin-tours.types";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { TourStatusBadge, formatVnd } from "@/features/department-head/components/TourStatusBadge";
import { useToast } from "@/components/ui/DpvToast";
import { AdminTourDetailModal } from "./AdminTourDetailModal";
import { AdminTourEditorModal } from "./AdminTourEditorModal";

const STATUSES = ["", "NHAP", "CHO_DUYET", "DA_DUYET", "TU_CHOI", "CONG_KHAI", "NGUNG_BAN"];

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
  const reload = useCallback(() => {
    setLoading(true);
    setRefresh((value) => value + 1);
  }, []);

  useEffect(() => {
    if (!accessToken) return;
    let active = true;
    fetchAdminTours(accessToken, { search, status, page, pageSize: 20 })
      .then((result) => {
        if (!active) return;
        setData(result);
        setError(null);
        showToast({ variant: "success", title: "Đã tải danh sách tour", description: `${result.totalCount} tour` });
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
  }, [accessToken, search, status, page, refresh, reportForbidden, router, showToast]);

  function submit(e: FormEvent) {
    e.preventDefault();
    setLoading(true);
    setPage(1);
    setSearch(searchInput.trim());
  }

  async function handleDelete(tourId: string, tourName: string) {
    if (!window.confirm(`Xóa tour “${tourName}”? Nếu tour đã có đợt khởi hành hoặc lượt yêu thích, hệ thống sẽ chuyển tour sang Ngừng bán để giữ lịch sử.`)) return;
    try {
      const result = await deleteAdminTour(accessToken!, tourId);
      showToast({ variant: "success", title: result.retired ? "Đã ngừng bán tour" : "Đã xóa tour", description: result.message });
      reload();
    } catch (reason) {
      if (reason instanceof AuthApiError && reason.status === 403) reportForbidden(reason.message);
      else showToast({ variant: "error", title: "Không thể xóa tour", description: reason instanceof Error ? reason.message : "Vui lòng thử lại." });
    }
  }

  return (
    <section className="dpv-fade-up space-y-5">
      <header className="dpv-card flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs">
        <div>
          <p className="text-xs font-bold uppercase tracking-wider text-blue-600">ADM-06 · Vận hành nội bộ</p>
          <h1 className="mt-1 text-2xl font-bold text-slate-900">Quản lý tour</h1>
          <p className="mt-1 text-sm text-slate-600">Danh sách tour và trạng thái hiện tại từ Backend.</p>
        </div>
        <div className="flex gap-2"><button onClick={() => { setEditorTourId(null); setEditorOpen(true); }} className="dpv-btn rounded-xl bg-blue-700 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-800">+ Thêm tour</button><button onClick={reload} disabled={loading} className="dpv-btn rounded-xl border border-slate-300 px-4 py-2 text-sm font-semibold hover:bg-slate-50 disabled:opacity-50">{loading ? "Đang tải…" : "Làm mới"}</button></div>
      </header>

      <form onSubmit={submit} className="flex flex-wrap gap-3 rounded-2xl border border-slate-200 bg-white p-4">
        <input value={searchInput} onChange={(e) => setSearchInput(e.target.value)} placeholder="Tìm mã hoặc tên tour" className="min-w-56 flex-1 rounded-xl border border-slate-300 px-3 py-2 text-sm focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-100" />
        <select value={status} onChange={(e) => { setLoading(true); setStatus(e.target.value); setPage(1); }} className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm">
          {STATUSES.map((value) => <option key={value || "all"} value={value}>{value || "Tất cả trạng thái"}</option>)}
        </select>
        <button className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700">Tìm kiếm</button>
      </form>

      {error ? <div role="alert" className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700"><span>{error}</span><button type="button" onClick={reload} className="dpv-btn rounded-lg bg-red-700 px-3 py-1.5 font-semibold text-white">Thử lại</button></div> : null}
      {loading && !data ? <div className="dpv-skeleton h-36 rounded-2xl bg-slate-100" aria-label="Đang tải tour" /> : null}
      {data ? (
        <div className="overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xs">
          <div className="border-b border-slate-100 px-4 py-3 text-sm text-slate-600">{data.totalCount} tour</div>
          <div className="overflow-x-auto"><table className="min-w-full divide-y divide-slate-200 text-sm">
            <thead className="bg-slate-50 text-left text-xs uppercase text-slate-500"><tr><th className="px-4 py-3">Tour</th><th className="px-4 py-3">Thời lượng</th><th className="px-4 py-3">Giá từ</th><th className="px-4 py-3">Đợt mở</th><th className="px-4 py-3">Trạng thái</th><th className="px-4 py-3 text-right">Thao tác</th></tr></thead>
            <tbody className="divide-y divide-slate-100">
              {data.items.map((tour) => <tr key={tour.id} className="dpv-row-hover"><td className="px-4 py-3"><div className="flex items-center gap-3"><div className="h-14 w-20 shrink-0 overflow-hidden rounded-lg"><TourMediaImage src={tour.coverImageUrl} alt={tour.name} fallbackTitle={tour.name} /></div><div><strong className="text-slate-900">{tour.name}</strong><div className="text-xs text-slate-500">{tour.code}</div></div></div></td><td className="px-4 py-3">{tour.days}N{tour.nights}Đ</td><td className="px-4 py-3">{formatVnd(tour.adultPrice)}</td><td className="px-4 py-3">{tour.openDepartureCount}</td><td className="px-4 py-3"><TourStatusBadge status={tour.status} /></td><td className="px-4 py-3"><div className="flex justify-end gap-1.5"><button type="button" onClick={() => setSelectedTourId(tour.id)} className="dpv-btn rounded-lg border border-slate-300 px-2.5 py-1 text-xs font-semibold hover:bg-slate-50">Chi tiết</button><button type="button" onClick={() => { setEditorTourId(tour.id); setEditorOpen(true); }} className="dpv-btn rounded-lg border border-blue-200 px-2.5 py-1 text-xs font-semibold text-blue-700 hover:bg-blue-50">Sửa</button><button type="button" onClick={() => void handleDelete(tour.id, tour.name)} className="dpv-btn rounded-lg border border-red-200 px-2.5 py-1 text-xs font-semibold text-red-700 hover:bg-red-50">Xóa</button></div></td></tr>)}
              {!data.items.length ? <tr><td colSpan={6} className="px-4 py-10 text-center text-slate-500">Chưa có tour phù hợp.</td></tr> : null}
            </tbody>
          </table></div>
          {data.totalPages > 1 ? <div className="flex items-center justify-center gap-4 border-t border-slate-100 p-3"><button disabled={page <= 1} onClick={() => { setLoading(true); setPage((n) => n - 1); }} className="dpv-btn rounded-lg border px-3 py-1.5 disabled:opacity-40">Trước</button><span className="text-sm">Trang {page} / {data.totalPages}</span><button disabled={page >= data.totalPages} onClick={() => { setLoading(true); setPage((n) => n + 1); }} className="dpv-btn rounded-lg border px-3 py-1.5 disabled:opacity-40">Sau</button></div> : null}
        </div>
      ) : null}
      {selectedTourId && accessToken ? <AdminTourDetailModal tourId={selectedTourId} accessToken={accessToken} onClose={() => setSelectedTourId(null)} onDecision={() => { setSelectedTourId(null); reload(); }} /> : null}
      {editorOpen && accessToken ? <AdminTourEditorModal accessToken={accessToken} tourId={editorTourId} onClose={() => setEditorOpen(false)} onSaved={(message) => { setEditorOpen(false); showToast({ variant: "success", title: editorTourId ? "Đã cập nhật tour" : "Đã tạo và duyệt tour", description: message }); reload(); }} /> : null}
    </section>
  );
}
