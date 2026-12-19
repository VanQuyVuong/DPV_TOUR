"use client";

import { useEffect, useState } from "react";
import { AuthApiError } from "@/lib/api/auth-client";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { TourStructuredContentView } from "@/components/ui/TourStructuredContentView";
import { useToast } from "@/components/ui/DpvToast";
import { formatVnd, TourStatusBadge } from "@/features/department-head/components/TourStatusBadge";
import { approveAdminTour, discontinueAdminTour, fetchAdminTourDetail, publishAdminTour, rejectAdminTour } from "../services/admin-tours.service";
import type { AdminTourDetail } from "../types/admin-tours.types";

function formatDate(value: string | null | undefined) {
  if (!value) return "—";
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? "—" : new Intl.DateTimeFormat("vi-VN", { dateStyle: "medium" }).format(date);
}

export function AdminTourDetailModal({
  tourId,
  accessToken,
  onClose,
  onDecision,
}: {
  tourId: string;
  accessToken: string;
  onClose: () => void;
  onDecision: () => void;
}) {
  const { showToast } = useToast();
  const [detail, setDetail] = useState<AdminTourDetail | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [rejectReason, setRejectReason] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function submitDecision(action: "approve" | "reject" | "publish" | "discontinue") {
    if (!detail) return;
    setSubmitting(true);
    setError(null);
    try {
      if (action === "approve") await approveAdminTour(accessToken, detail.tourId);
      else if (action === "reject") await rejectAdminTour(accessToken, detail.tourId, rejectReason.trim());
      else if (action === "publish") await publishAdminTour(accessToken, detail.tourId);
      else await discontinueAdminTour(accessToken, detail.tourId);

      const title =
        action === "approve"
          ? "Đã duyệt tour"
          : action === "reject"
            ? "Đã từ chối tour"
            : action === "publish"
              ? "Đã công khai tour"
              : "Đã ngừng bán tour";
      showToast({ variant: "success", title, description: detail.name });
      onDecision();
    } catch (reason) {
      setError(reason instanceof AuthApiError ? reason.message : "Không thể cập nhật trạng thái tour.");
    } finally {
      setSubmitting(false);
    }
  }

  useEffect(() => {
    let active = true;
    fetchAdminTourDetail(accessToken, tourId)
      .then((value) => { if (active) setDetail(value); })
      .catch((reason: unknown) => {
        if (!active) return;
        setError(reason instanceof AuthApiError ? reason.message : "Không thể tải đầy đủ thông tin tour.");
      });
    return () => { active = false; };
  }, [accessToken, tourId]);

  return (
    <div className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-950/60 backdrop-blur-xs p-3 sm:p-6" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}>
      <section role="dialog" aria-modal="true" aria-labelledby="admin-tour-detail-title" className="dpv-scale-in flex max-h-[94vh] w-full max-w-6xl flex-col overflow-hidden rounded-2xl bg-white shadow-2xl">
        <header className="flex items-start justify-between gap-4 border-b border-slate-200 px-5 py-4 sm:px-7">
          <div><p className="text-xs font-bold uppercase tracking-wide text-blue-700">ADM-06 · Hồ sơ tour</p><h2 id="admin-tour-detail-title" className="mt-1 text-xl font-bold text-slate-900">{detail?.name ?? "Chi tiết tour"}</h2>{detail ? <p className="mt-1 text-sm text-slate-500">{detail.code}</p> : null}</div>
          <button type="button" onClick={onClose} className="dpv-btn rounded-lg border border-slate-300 px-3 py-1.5 text-sm font-semibold hover:bg-slate-50 cursor-pointer">Đóng</button>
        </header>
        <div className="overflow-y-auto p-5 sm:p-7">
          {!detail && !error ? <div className="space-y-3" aria-busy="true"><div className="dpv-skeleton h-40 rounded-xl"/><div className="dpv-skeleton h-56 rounded-xl"/></div> : null}
          {error ? <p role="alert" className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">{error}</p> : null}
          {detail ? <div className="space-y-7">
            {detail.status === "CHO_DUYET" ? <section className="flex flex-wrap items-end justify-between gap-4 rounded-xl border border-amber-200 bg-amber-50 p-4"><div><h3 className="text-sm font-bold text-amber-950">Tour đang chờ quyết định của Admin</h3><p className="mt-1 text-xs text-amber-800">Admin có thể duyệt hoặc từ chối trực tiếp. Quyết định được ghi vào nhật ký hệ thống.</p></div><div className="flex flex-wrap items-end gap-2"><button type="button" disabled={submitting} onClick={() => void submitDecision("approve")} className="dpv-btn rounded-lg bg-emerald-700 px-4 py-2 text-sm font-semibold text-white hover:bg-emerald-800 disabled:opacity-50 cursor-pointer">{submitting ? "Đang lưu…" : "Duyệt tour"}</button><div className="flex items-end gap-2"><label className="sr-only" htmlFor="admin-tour-reject-reason">Lý do từ chối</label><input id="admin-tour-reject-reason" value={rejectReason} onChange={(event) => setRejectReason(event.target.value)} minLength={10} maxLength={1000} placeholder="Lý do từ chối (ít nhất 10 ký tự)" className="w-64 rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm"/><button type="button" disabled={submitting || rejectReason.trim().length < 10} onClick={() => void submitDecision("reject")} className="dpv-btn rounded-lg border border-red-300 bg-white px-4 py-2 text-sm font-semibold text-red-700 hover:bg-red-50 disabled:opacity-50 cursor-pointer">Từ chối</button></div></div></section> : null}
            {detail.status === "DA_DUYET" ? <section className="flex flex-wrap items-center justify-between gap-4 rounded-xl border border-blue-200 bg-blue-50 p-4"><div><h3 className="text-sm font-bold text-blue-950">Tour đã được duyệt — Sẵn sàng công khai</h3><p className="mt-1 text-xs text-blue-800">Chuyển sang trạng thái Công khai (CONG_KHAI) để khách hàng thấy các đợt mở bán của tour này.</p></div><div className="flex flex-wrap items-center gap-2"><button type="button" disabled={submitting} onClick={() => void submitDecision("publish")} className="dpv-btn rounded-lg bg-blue-700 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-800 disabled:opacity-50 cursor-pointer">{submitting ? "Đang xử lý…" : "Công khai tour"}</button><button type="button" disabled={submitting} onClick={() => void submitDecision("discontinue")} className="dpv-btn rounded-lg border border-rose-300 bg-white px-4 py-2 text-sm font-semibold text-rose-700 hover:bg-rose-50 disabled:opacity-50 cursor-pointer">Ngừng bán</button></div></section> : null}
            {detail.status === "CONG_KHAI" ? <section className="flex flex-wrap items-center justify-between gap-4 rounded-xl border border-emerald-200 bg-emerald-50 p-4"><div><h3 className="text-sm font-bold text-emerald-950">Tour đang công khai bán trên hệ thống</h3><p className="mt-1 text-xs text-emerald-800">Bạn có thể ngừng bán (NGUNG_BAN) bất kỳ lúc nào mà vẫn giữ nguyên lịch sử đợt khởi hành và booking.</p></div><button type="button" disabled={submitting} onClick={() => void submitDecision("discontinue")} className="dpv-btn rounded-lg border border-rose-300 bg-white px-4 py-2 text-sm font-semibold text-rose-700 hover:bg-rose-50 disabled:opacity-50 cursor-pointer">{submitting ? "Đang xử lý…" : "Ngừng bán tour"}</button></section> : null}
            <section className="grid gap-5 lg:grid-cols-[minmax(0,1fr)_300px]">
              <div className="space-y-4">
                <div className="flex flex-wrap items-center gap-3"><TourStatusBadge status={detail.status}/><span className="text-sm text-slate-600">{detail.tourTypeName} · {detail.days} ngày {detail.nights} đêm</span></div>
                <p className="text-base font-semibold text-slate-800">{detail.shortDescription || "Chưa có mô tả ngắn."}</p>
                <div><h3 className="mb-2 text-sm font-bold text-slate-900">Mô tả chi tiết &amp; Lịch trình</h3><TourStructuredContentView description={detail.description} /></div>
                <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
                  <Info label="Giá người lớn" value={formatVnd(detail.adultPrice)}/><Info label="Giá trẻ em" value={detail.childPrice == null ? "—" : formatVnd(detail.childPrice)}/><Info label="Giá em bé" value={detail.infantPrice == null ? "—" : formatVnd(detail.infantPrice)}/><Info label="Số khách" value={`${detail.minGuests}–${detail.maxGuests ?? "không giới hạn"}`}/><Info label="Phòng ban phụ trách" value={detail.departmentName}/><Info label="Trưởng ban hiện tại" value={detail.departmentHeadName || "Chưa có phân công trưởng ban"}/>
                  <Info label="Người đề xuất / tạo tour" value={detail.createdByName || "Chưa có tên nhân sự"}/><Info label="Ngày tạo" value={formatDate(detail.createdAtUtc)}/><Info label="Người duyệt gần nhất" value={detail.lastReview.reviewerName || "Chưa duyệt"}/>
                </div>
              </div>
              <div className="overflow-hidden rounded-xl bg-slate-100"><TourMediaImage src={detail.coverImageUrl} alt={detail.name} fallbackTitle={detail.name}/></div>
            </section>

            <section><h3 className="mb-3 text-base font-bold text-slate-900">Điểm đến</h3>{detail.places.length ? <ol className="grid gap-2 sm:grid-cols-2">{detail.places.sort((a,b) => a.order-b.order).map((place) => <li key={place.placeId} className="rounded-xl border border-slate-200 p-3"><p className="text-sm font-semibold text-slate-800">{place.order}. {place.placeName}</p><p className="text-xs text-slate-500">{place.provinceName || ""}{place.note ? ` · ${place.note}` : ""}</p></li>)}</ol> : <p className="text-sm text-slate-500">Chưa có điểm đến.</p>}</section>

            <section><h3 className="mb-3 text-base font-bold text-slate-900">Các đợt khởi hành, HDV và lịch trình</h3><div className="overflow-x-auto rounded-xl border border-slate-200"><table className="min-w-full text-left text-sm"><thead className="bg-slate-50 text-xs text-slate-500"><tr><th className="px-3 py-2">Mã đợt</th><th className="px-3 py-2">Thời gian</th><th className="px-3 py-2">Chỗ</th><th className="px-3 py-2">Giá</th><th className="px-3 py-2">Trạng thái</th><th className="px-3 py-2">Hướng dẫn viên</th><th className="px-3 py-2">Lịch trình</th></tr></thead><tbody className="divide-y divide-slate-100">{detail.departuresSummary.map((departure) => <tr key={departure.departureId}><td className="px-3 py-3 font-semibold">{departure.code}</td><td className="px-3 py-3 whitespace-nowrap">{formatDate(departure.startDateUtc)} – {formatDate(departure.endDateUtc)}</td><td className="px-3 py-3">{departure.bookedSeats}/{departure.maxCapacity}</td><td className="px-3 py-3">{formatVnd(departure.adultPrice)}</td><td className="px-3 py-3">{departure.status}</td><td className="px-3 py-3">{departure.guideNames?.length ? departure.guideNames.join(", ") : "Chưa phân công"}</td><td className="px-3 py-3">{departure.itinerary?.length ? <details><summary className="cursor-pointer font-semibold text-blue-700">{departure.itinerary.length} mục</summary><ol className="mt-2 min-w-64 space-y-2">{departure.itinerary.map((item, index) => <li key={`${item.day}-${index}`} className="rounded-lg bg-slate-50 p-2"><p className="font-semibold">Ngày {item.day}: {item.title}</p><p className="text-xs text-slate-500">{[item.startTime, item.endTime].filter(Boolean).join("–")} {item.placeName ? `· ${item.placeName}` : ""}</p>{item.content ? <p className="mt-1 whitespace-pre-wrap text-xs text-slate-600">{item.content}</p> : null}</li>)}</ol></details> : "Chưa có lịch trình"}</td></tr>)}{!detail.departuresSummary.length ? <tr><td colSpan={7} className="px-3 py-5 text-center text-slate-500">Chưa có đợt khởi hành.</td></tr> : null}</tbody></table></div></section>

            {detail.images?.length ? <section><h3 className="mb-3 text-base font-bold text-slate-900">Thư viện hình ảnh</h3><div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">{detail.images.sort((a,b) => a.order-b.order).map((image) => <figure key={`${image.url}-${image.order}`} className="overflow-hidden rounded-xl border border-slate-200"><div className="h-40 bg-slate-100"><TourMediaImage src={image.url} alt={image.title || detail.name} fallbackTitle={image.title || detail.name}/></div><figcaption className="p-3"><p className="text-sm font-semibold">{image.title || image.placement}</p><p className="text-xs text-slate-500">{image.caption || ""}</p></figcaption></figure>)}</div></section> : null}

            <section><h3 className="mb-3 text-base font-bold text-slate-900">Lịch sử duyệt</h3>{detail.reviewHistory.length ? <ol className="space-y-2">{detail.reviewHistory.map((entry) => <li key={entry.auditLogId} className="rounded-xl border border-slate-200 p-3"><div className="flex flex-wrap justify-between gap-2 text-sm"><strong>{entry.actorName || "Hệ thống"} · {entry.action}</strong><time className="text-xs text-slate-500">{formatDate(entry.occurredAtUtc)}</time></div><p className="mt-1 text-xs text-slate-600">{entry.previousStatus || "—"} → {entry.newStatus || "—"}{entry.reason ? ` · ${entry.reason}` : ""}</p></li>)}</ol> : <p className="text-sm text-slate-500">Chưa có lịch sử duyệt.</p>}</section>
          </div> : null}
        </div>
      </section>
    </div>
  );
}

function Info({ label, value }: { label: string; value: string }) {
  return <div className="rounded-xl border border-slate-200 bg-slate-50 p-3"><p className="text-[11px] font-bold uppercase tracking-wide text-slate-500">{label}</p><p className="mt-1 break-words text-sm font-semibold text-slate-800">{value}</p></div>;
}
