"use client";

import { useEffect, useState, type FormEvent, type ReactNode } from "react";
import { AuthApiError } from "@/lib/api/auth-client";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { fetchAdminCatalog } from "../services/admin-dashboard.service";
import { createAdminTour, fetchAdminTourDetail, updateAdminTour, uploadAdminTourImage } from "../services/admin-tours.service";
import type { AdminCatalogItem } from "../types/admin-dashboard.types";
import type { AdminTourWritePayload } from "../types/admin-tours.types";

interface ImageDraft {
  url: string;
  title: string;
  caption: string;
  placement: string;
  file: File | null;
}

const emptyForm: AdminTourWritePayload = {
  code: "", name: "", shortDescription: "", description: "", days: 1, nights: 0,
  adultPrice: 0, childPrice: null, infantPrice: null, minGuests: 1, maxGuests: null,
  tourTypeId: "", departmentId: "", coverImageUrl: null, placeIds: [], images: [],
};

export function AdminTourEditorModal({
  accessToken,
  tourId,
  onClose,
  onSaved,
}: {
  accessToken: string;
  tourId: string | null;
  onClose: () => void;
  onSaved: (message: string) => void;
}) {
  const [form, setForm] = useState<AdminTourWritePayload>(emptyForm);
  const [images, setImages] = useState<ImageDraft[]>([]);
  const [coverFile, setCoverFile] = useState<File | null>(null);
  const [departments, setDepartments] = useState<AdminCatalogItem[]>([]);
  const [tourTypes, setTourTypes] = useState<AdminCatalogItem[]>([]);
  const [places, setPlaces] = useState<AdminCatalogItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    Promise.all([
      fetchAdminCatalog(accessToken, "departments", { status: "HOAT_DONG", pageSize: 100 }),
      fetchAdminCatalog(accessToken, "tour-types", { status: "HOAT_DONG", pageSize: 100 }),
      fetchAdminCatalog(accessToken, "places", { status: "HOAT_DONG", pageSize: 100 }),
      tourId ? fetchAdminTourDetail(accessToken, tourId) : Promise.resolve(null),
    ]).then(([departmentPage, typePage, placePage, detail]) => {
      if (!active) return;
      setDepartments(departmentPage.items);
      setTourTypes(typePage.items);
      setPlaces(placePage.items);
      if (detail) {
        setForm({
          code: detail.code,
          name: detail.name,
          shortDescription: detail.shortDescription || "",
          description: detail.description || "",
          days: detail.days,
          nights: detail.nights,
          adultPrice: detail.adultPrice,
          childPrice: detail.childPrice,
          infantPrice: detail.infantPrice,
          minGuests: detail.minGuests,
          maxGuests: detail.maxGuests,
          tourTypeId: detail.tourTypeId,
          departmentId: detail.departmentId,
          coverImageUrl: detail.coverImageUrl,
          placeIds: detail.places.map((place) => place.placeId),
          images: [],
        });
        setImages((detail.images || []).map((image) => ({ url: image.url, title: image.title || "", caption: image.caption || "", placement: image.placement, file: null })));
      }
    }).catch((reason: unknown) => {
      if (active) setError(reason instanceof AuthApiError ? reason.message : "Không tải được dữ liệu tạo/sửa tour.");
    }).finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [accessToken, tourId]);

  const setField = <K extends keyof AdminTourWritePayload>(key: K, value: AdminTourWritePayload[K]) =>
    setForm((current) => ({ ...current, [key]: value }));

  const submit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaving(true);
    setError(null);
    try {
      const coverImageUrl = coverFile ? await uploadAdminTourImage(accessToken, coverFile) : form.coverImageUrl;
      const uploadTasks = images.map(async (image, order) => ({
        url: image.file ? await uploadAdminTourImage(accessToken, image.file) : image.url.trim(),
        title: image.title.trim() || null,
        caption: image.caption.trim() || null,
        placement: image.placement,
        order: order + 1,
      }));
      const uploadedImages = (await Promise.all(uploadTasks)).filter((image) => image.url);
      const payload = { ...form, coverImageUrl, images: uploadedImages };
      const result = tourId
        ? await updateAdminTour(accessToken, tourId, payload)
        : await createAdminTour(accessToken, payload);
      onSaved(result.message);
    } catch (reason) {
      setError(reason instanceof AuthApiError ? reason.message : "Không thể lưu thông tin tour.");
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-950/60 backdrop-blur-xs p-3 sm:p-6" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}>
      <section role="dialog" aria-modal="true" aria-labelledby="admin-tour-editor-title" className="dpv-scale-in flex max-h-[94vh] w-full max-w-5xl flex-col overflow-hidden rounded-2xl bg-white shadow-2xl">
        <header className="flex items-center justify-between border-b border-slate-200 px-5 py-4"><div><p className="text-xs font-bold uppercase tracking-wide text-blue-700">ADM-06 · Quản lý tour</p><h2 id="admin-tour-editor-title" className="mt-1 text-xl font-bold">{tourId ? "Chỉnh sửa tour" : "Thêm tour mới"}</h2></div><button type="button" onClick={onClose} className="dpv-btn rounded-lg border px-3 py-1.5 text-sm font-semibold hover:bg-slate-50 cursor-pointer">Đóng</button></header>
        {loading ? <div className="space-y-3 p-6"><div className="dpv-skeleton h-12 rounded-xl"/><div className="dpv-skeleton h-40 rounded-xl"/></div> : <form onSubmit={submit} className="overflow-y-auto p-5 sm:p-7">
          {error ? <p role="alert" className="mb-4 rounded-xl border border-red-200 bg-red-50 p-3 text-sm text-red-700">{error}</p> : null}
          <div className="grid gap-4 md:grid-cols-2">
            <Field label="Mã tour"><input required minLength={3} maxLength={50} value={form.code} onChange={(event) => setField("code", event.target.value)} className={inputClass}/></Field>
            <Field label="Tên tour"><input required minLength={3} maxLength={200} value={form.name} onChange={(event) => setField("name", event.target.value)} className={inputClass}/></Field>
            <Field label="Phòng ban phụ trách"><select required value={form.departmentId} onChange={(event) => setField("departmentId", event.target.value)} className={inputClass}><option value="">Chọn phòng ban</option>{departments.map((item) => <option key={item.id} value={item.id}>{item.name} ({item.code})</option>)}</select></Field>
            <Field label="Loại tour"><select required value={form.tourTypeId} onChange={(event) => setField("tourTypeId", event.target.value)} className={inputClass}><option value="">Chọn loại tour</option>{tourTypes.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}</select></Field>
            <Field label="Số ngày"><input required type="number" min={1} max={60} value={form.days} onChange={(event) => setField("days", Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Số đêm"><input required type="number" min={0} max={59} value={form.nights} onChange={(event) => setField("nights", Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Giá người lớn"><input required type="number" min={0} value={form.adultPrice} onChange={(event) => setField("adultPrice", Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Giá trẻ em"><input type="number" min={0} value={form.childPrice ?? ""} onChange={(event) => setField("childPrice", event.target.value === "" ? null : Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Giá em bé"><input type="number" min={0} value={form.infantPrice ?? ""} onChange={(event) => setField("infantPrice", event.target.value === "" ? null : Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Số khách tối thiểu"><input required type="number" min={1} max={500} value={form.minGuests} onChange={(event) => setField("minGuests", Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Số khách tối đa"><input type="number" min={form.minGuests} max={500} value={form.maxGuests ?? ""} onChange={(event) => setField("maxGuests", event.target.value === "" ? null : Number(event.target.value))} className={inputClass}/></Field>
            <Field label="Mô tả ngắn"><input maxLength={500} value={form.shortDescription} onChange={(event) => setField("shortDescription", event.target.value)} className={inputClass}/></Field>
            <Field label="Mô tả chi tiết" wide><textarea rows={5} maxLength={10000} value={form.description} onChange={(event) => setField("description", event.target.value)} className={inputClass}/></Field>
            <Field label="Điểm đến (có thể chọn nhiều)" wide><select multiple size={5} value={form.placeIds} onChange={(event) => setField("placeIds", Array.from(event.target.selectedOptions, (option) => option.value))} className={inputClass}>{places.map((item) => <option key={item.id} value={item.id}>{item.name}{item.address ? ` · ${item.address}` : ""}</option>)}</select></Field>
            <Field label="Ảnh bìa (URL nếu đã có)"><input value={form.coverImageUrl || ""} onChange={(event) => setField("coverImageUrl", event.target.value || null)} className={inputClass}/></Field>
            <Field label="Tải ảnh bìa"><input type="file" accept="image/*" onChange={(event) => setCoverFile(event.target.files?.[0] || null)} className={inputClass}/></Field>
            {form.coverImageUrl && !coverFile ? <div className="md:col-span-2 flex items-center gap-3 rounded-xl border border-slate-200 bg-slate-50 p-2.5"><div className="h-16 w-24 shrink-0 overflow-hidden rounded-lg"><TourMediaImage src={form.coverImageUrl} alt={form.name || "Ảnh bìa"} fallbackTitle={form.name || "Ảnh bìa"} /></div><p className="text-xs text-slate-600 break-all">Ảnh bìa hiện tại: <strong className="text-slate-800">{form.coverImageUrl}</strong></p></div> : null}
          </div>
          <section className="mt-6 rounded-xl border border-slate-200 p-4"><div className="mb-3 flex items-center justify-between"><div><h3 className="font-bold text-slate-900">Ảnh tour</h3><p className="text-xs text-slate-500">Ảnh được tải qua Backend; có thể đặt vị trí hiển thị.</p></div><button type="button" onClick={() => setImages((current) => [...current, { url: "", title: "", caption: "", placement: "GALLERY", file: null }])} className="dpv-btn rounded-lg border px-3 py-1.5 text-xs font-semibold hover:bg-slate-50 cursor-pointer">Thêm ảnh</button></div>
            <div className="space-y-3">{images.map((image, index) => <div key={`image-${index}`} className="grid gap-2 rounded-lg bg-slate-50 p-3 md:grid-cols-[1fr_1fr_160px_auto]"><input aria-label="URL ảnh" placeholder="URL ảnh đã có" value={image.url} onChange={(event) => setImages((current) => current.map((item, i) => i === index ? { ...item, url: event.target.value } : item))} className={inputClass}/><input aria-label="Tiêu đề ảnh" placeholder="Tiêu đề" value={image.title} onChange={(event) => setImages((current) => current.map((item, i) => i === index ? { ...item, title: event.target.value } : item))} className={inputClass}/><select aria-label="Vị trí ảnh" value={image.placement} onChange={(event) => setImages((current) => current.map((item, i) => i === index ? { ...item, placement: event.target.value } : item))} className={inputClass}><option value="GALLERY">Thư viện</option><option value="GIOI_THIEU">Giới thiệu</option><option value="DIEM_DEN">Điểm đến</option><option value="LICH_TRINH">Lịch trình</option></select><button type="button" onClick={() => setImages((current) => current.filter((_, i) => i !== index))} className="dpv-btn text-xs font-semibold text-red-700 cursor-pointer">Gỡ</button><input type="file" accept="image/*" aria-label="Tải ảnh lên" onChange={(event) => setImages((current) => current.map((item, i) => i === index ? { ...item, file: event.target.files?.[0] || null } : item))} className="text-xs md:col-span-4"/>{image.file ? <p className="text-xs text-emerald-700 md:col-span-4">Sẽ tải lên: {image.file.name}</p> : null}</div>)}</div>
          </section>
          <footer className="mt-6 flex flex-wrap justify-end gap-2 border-t border-slate-200 pt-4"><button type="button" onClick={onClose} className="dpv-btn rounded-lg border px-4 py-2 text-sm font-semibold hover:bg-slate-50 cursor-pointer">Hủy</button><button disabled={saving} className="dpv-btn rounded-lg bg-blue-700 px-5 py-2 text-sm font-bold text-white hover:bg-blue-800 disabled:opacity-50 cursor-pointer">{saving ? "Đang lưu…" : tourId ? "Lưu thay đổi" : "Tạo tour và duyệt"}</button></footer>
        </form>}
      </section>
    </div>
  );
}

const inputClass = "w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-100";
function Field({ label, wide = false, children }: { label: string; wide?: boolean; children: ReactNode }) {
  return <label className={`block space-y-1.5 text-xs font-semibold text-slate-700 ${wide ? "md:col-span-2" : ""}`}><span>{label}</span>{children}</label>;
}
