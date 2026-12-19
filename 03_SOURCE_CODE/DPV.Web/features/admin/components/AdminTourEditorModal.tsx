"use client";

import { useEffect, useState, type FormEvent, type ReactNode } from "react";
import { AuthApiError } from "@/lib/api/auth-client";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import {
  DEFAULT_TOUR_STRUCTURED_CONTENT,
  parseTourStructuredContent,
  serializeTourStructuredContent,
  type TourStructuredContent,
} from "@/lib/tour/tour-structured-content";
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
  code: "", name: "", shortDescription: "", description: "", days: 3, nights: 2,
  adultPrice: 0, childPrice: null, infantPrice: null, minGuests: 1, maxGuests: 30,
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
  const [meta, setMeta] = useState<TourStructuredContent>({
    ...DEFAULT_TOUR_STRUCTURED_CONTENT,
    highlights: [""],
    dailyItinerary: [{ day: 1, title: "", meals: "Ăn sáng, trưa, tối", detail: "" }],
  });
  const [images, setImages] = useState<ImageDraft[]>([]);
  const [coverFile, setCoverFile] = useState<File | null>(null);
  const [departments, setDepartments] = useState<AdminCatalogItem[]>([]);
  const [tourTypes, setTourTypes] = useState<AdminCatalogItem[]>([]);
  const [places, setPlaces] = useState<AdminCatalogItem[]>([]);
  const [countries, setCountries] = useState<AdminCatalogItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    Promise.all([
      fetchAdminCatalog(accessToken, "departments", { status: "HOAT_DONG", pageSize: 100 }),
      fetchAdminCatalog(accessToken, "tour-types", { status: "HOAT_DONG", pageSize: 100 }),
      fetchAdminCatalog(accessToken, "places", { status: "HOAT_DONG", pageSize: 100 }),
      fetchAdminCatalog(accessToken, "countries", { status: "HOAT_DONG", pageSize: 100 }),
      tourId ? fetchAdminTourDetail(accessToken, tourId) : Promise.resolve(null),
    ]).then(([departmentPage, typePage, placePage, countryPage, detail]) => {
      if (!active) return;
      setDepartments(departmentPage.items);
      setTourTypes(typePage.items);
      setPlaces(placePage.items);
      setCountries(countryPage.items);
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
        const parsed = parseTourStructuredContent(detail.description);
        setMeta({
          ...parsed,
          highlights: parsed.highlights.length > 0 ? parsed.highlights : [""],
          dailyItinerary:
            parsed.dailyItinerary.length > 0
              ? parsed.dailyItinerary
              : [{ day: 1, title: "", meals: "Ăn sáng, trưa, tối", detail: "" }],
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

  const setMetaField = <K extends keyof TourStructuredContent>(key: K, value: TourStructuredContent[K]) =>
    setMeta((current) => ({ ...current, [key]: value }));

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
      const serializedDescription = serializeTourStructuredContent(meta);
      const payload: AdminTourWritePayload = {
        ...form,
        code: tourId ? form.code : "",
        description: serializedDescription,
        coverImageUrl,
        images: uploadedImages,
      };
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
        <header className="flex items-center justify-between border-b border-slate-200 bg-gradient-to-r from-blue-50 via-sky-50 to-white px-5 py-4">
          <div>
            <p className="text-xs font-bold uppercase tracking-wide text-blue-700">ADM-06 · Biểu mẫu chuẩn du lịch</p>
            <h2 id="admin-tour-editor-title" className="mt-0.5 text-xl font-bold text-slate-900">
              {tourId ? `Chỉnh sửa tour (${form.code})` : "Thêm sản phẩm tour mới"}
            </h2>
          </div>
          <button type="button" onClick={onClose} className="dpv-btn rounded-lg border bg-white px-3 py-1.5 text-sm font-semibold hover:bg-slate-50 cursor-pointer">Đóng</button>
        </header>

        {loading ? (
          <div className="space-y-3 p-6"><div className="dpv-skeleton h-12 rounded-xl" /><div className="dpv-skeleton h-40 rounded-xl" /></div>
        ) : (
          <form onSubmit={submit} className="overflow-y-auto p-5 sm:p-7 space-y-6">
            {error ? <p role="alert" className="rounded-xl border border-red-200 bg-red-50 p-3 text-sm text-red-700">{error}</p> : null}

            {/* SECTION 1: Basic Info + Auto Code */}
            <section className="rounded-2xl border border-slate-200 p-4 space-y-4">
              <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 pb-2.5">
                <h3 className="text-sm font-bold text-slate-900">1. Thông tin chung &amp; Định giá gốc</h3>
                <span className="rounded-full bg-blue-50 border border-blue-200 px-3 py-1 text-xs font-semibold text-blue-700">
                  {tourId ? `Mã tour: ${form.code}` : "Mã tour: Tự động sinh từ Database (DPV-TOUR-XXXXX)"}
                </span>
              </div>
              <div className="grid gap-4 md:grid-cols-2">
                <Field label="Tên chương trình tour *" wide>
                  <input required minLength={3} maxLength={200} value={form.name} onChange={(e) => setField("name", e.target.value)} placeholder="VD: Trung Quốc: Trương Gia Giới – Phượng Hoàng Cổ Trấn – Thiên Môn Sơn" className={inputClass} />
                </Field>
                <Field label="Phòng ban phụ trách *">
                  <select required value={form.departmentId} onChange={(e) => setField("departmentId", e.target.value)} className={inputClass}>
                    <option value="">Chọn phòng ban</option>
                    {departments.map((item) => <option key={item.id} value={item.id}>{item.name} ({item.code})</option>)}
                  </select>
                </Field>
                <Field label="Loại tour *">
                  <select required value={form.tourTypeId} onChange={(e) => setField("tourTypeId", e.target.value)} className={inputClass}>
                    <option value="">Chọn loại tour</option>
                    {tourTypes.map((item) => <option key={item.id} value={item.id}>{item.name}</option>)}
                  </select>
                </Field>
                <Field label="Quốc gia / Khu vực điểm đến (từ danh mục Admin)">
                  <select value={meta.destinationCountry} onChange={(e) => setMetaField("destinationCountry", e.target.value)} className={inputClass}>
                    <option value="Việt Nam">Việt Nam</option>
                    {countries.filter((c) => c.name !== "Việt Nam").map((c) => (
                      <option key={c.id} value={c.name}>{c.name} ({c.code})</option>
                    ))}
                  </select>
                </Field>
                <Field label="Điểm khởi hành">
                  <input value={meta.departureFrom} onChange={(e) => setMetaField("departureFrom", e.target.value)} placeholder="VD: TP. Hồ Chí Minh / Hà Nội" className={inputClass} />
                </Field>
                <div className="grid grid-cols-2 gap-3">
                  <Field label="Số ngày *"><input required type="number" min={1} max={60} value={form.days} onChange={(e) => setField("days", Number(e.target.value))} className={inputClass} /></Field>
                  <Field label="Số đêm *"><input required type="number" min={0} max={59} value={form.nights} onChange={(e) => setField("nights", Number(e.target.value))} className={inputClass} /></Field>
                </div>
                <div className="grid grid-cols-2 gap-3">
                  <Field label="Số khách tối thiểu *"><input required type="number" min={1} max={500} value={form.minGuests} onChange={(e) => setField("minGuests", Number(e.target.value))} className={inputClass} /></Field>
                  <Field label="Số khách tối đa"><input type="number" min={form.minGuests} max={500} value={form.maxGuests ?? ""} onChange={(e) => setField("maxGuests", e.target.value === "" ? null : Number(e.target.value))} className={inputClass} /></Field>
                </div>
                <Field label="Giá người lớn tham khảo (VND) *"><input required type="number" min={0} value={form.adultPrice} onChange={(e) => setField("adultPrice", Number(e.target.value))} className={inputClass} /></Field>
                <div className="grid grid-cols-2 gap-3">
                  <Field label="Giá trẻ em (VND)"><input type="number" min={0} value={form.childPrice ?? ""} onChange={(e) => setField("childPrice", e.target.value === "" ? null : Number(e.target.value))} className={inputClass} /></Field>
                  <Field label="Giá em bé (VND)"><input type="number" min={0} value={form.infantPrice ?? ""} onChange={(e) => setField("infantPrice", e.target.value === "" ? null : Number(e.target.value))} className={inputClass} /></Field>
                </div>
                <Field label="Mô tả tóm tắt ngắn" wide>
                  <input maxLength={500} value={form.shortDescription} onChange={(e) => setField("shortDescription", e.target.value)} placeholder="1–2 câu giới thiệu ngắn gọn hấp dẫn về hành trình..." className={inputClass} />
                </Field>
                <Field label="Điểm tham quan (chọn từ danh mục Admin)" wide>
                  <select multiple size={4} value={form.placeIds} onChange={(e) => setField("placeIds", Array.from(e.target.selectedOptions, (option) => option.value))} className={inputClass}>
                    {places.map((item) => <option key={item.id} value={item.id}>{item.name}{item.address ? ` · ${item.address}` : ""}</option>)}
                  </select>
                </Field>
              </div>
            </section>

            {/* SECTION 2: Trip Metadata (5 Cards on Customer Detail) */}
            <section className="rounded-2xl border border-sky-200 bg-sky-50/40 p-4 space-y-4">
              <h3 className="text-sm font-bold text-slate-900">2. Thông tin thêm về chuyến đi &amp; Ưu đãi</h3>
              <div className="grid gap-3 md:grid-cols-3">
                <Field label="Dòng tour">
                  <select value={meta.tourLine} onChange={(e) => setMetaField("tourLine", e.target.value)} className={inputClass}>
                    <option value="Tiết kiệm">Tiết kiệm</option>
                    <option value="Tiêu chuẩn">Tiêu chuẩn</option>
                    <option value="Giá tốt">Giá tốt</option>
                    <option value="Cao cấp">Cao cấp</option>
                  </select>
                </Field>
                <Field label="Phương tiện di chuyển">
                  <input value={meta.transport} onChange={(e) => setMetaField("transport", e.target.value)} placeholder="Máy bay, Xe du lịch" className={inputClass} />
                </Field>
                <Field label="Thời gian lý tưởng">
                  <input value={meta.idealTime} onChange={(e) => setMetaField("idealTime", e.target.value)} placeholder="Quanh năm / Mùa thu" className={inputClass} />
                </Field>
                <Field label="Ẩm thực">
                  <input value={meta.cuisine} onChange={(e) => setMetaField("cuisine", e.target.value)} placeholder="Buffet sáng, Theo thực đơn" className={inputClass} />
                </Field>
                <Field label="Quà tặng / Ưu đãi đi kèm" wide>
                  <input value={meta.giftOrOffer} onChange={(e) => setMetaField("giftOrOffer", e.target.value)} placeholder="Tặng SIM Data, Nón du lịch, Bảo hiểm..." className={inputClass} />
                </Field>
                <Field label="Tiêu đề Khuyến mãi nổi bật (tùy chọn)">
                  <input value={meta.promoBannerTitle} onChange={(e) => setMetaField("promoBannerTitle", e.target.value)} placeholder="VD: KHỞI HÀNH MÙA VÀNG – ĐÓN NGÀN ĐIỀU MAY" className={inputClass} />
                </Field>
                <Field label="Nội dung khuyến mãi (tùy chọn)" wide>
                  <textarea rows={2} value={meta.promoBannerDetails} onChange={(e) => setMetaField("promoBannerDetails", e.target.value)} placeholder="VD: Nhóm từ 4 khách giảm 500.000đ/khách • Tặng 01 SIM Data/khách" className={inputClass} />
                </Field>
              </div>
            </section>

            {/* SECTION 3: Program Highlights */}
            <section className="rounded-2xl border border-slate-200 p-4 space-y-3">
              <div className="flex items-center justify-between">
                <div>
                  <h3 className="text-sm font-bold text-slate-900">3. Điểm nhấn chương trình</h3>
                  <p className="text-xs text-slate-500">Mỗi dòng là một điểm nổi bật hiển thị gọn gàng trên trang khách hàng.</p>
                </div>
                <button type="button" onClick={() => setMetaField("highlights", [...meta.highlights, ""])} className="dpv-btn rounded-lg border border-blue-200 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-100 cursor-pointer">+ Thêm điểm nhấn</button>
              </div>
              <div className="space-y-2">
                {meta.highlights.map((hl, idx) => (
                  <div key={`hl-${idx}`} className="flex gap-2">
                    <input
                      value={hl}
                      onChange={(e) => setMetaField("highlights", meta.highlights.map((v, i) => (i === idx ? e.target.value : v)))}
                      placeholder={`Điểm nhấn #${idx + 1}...`}
                      className={inputClass}
                    />
                    <button type="button" onClick={() => setMetaField("highlights", meta.highlights.filter((_, i) => i !== idx))} className="dpv-btn rounded-lg border border-rose-200 bg-rose-50 px-3 text-xs font-semibold text-rose-700 cursor-pointer">Xóa</button>
                  </div>
                ))}
              </div>
            </section>

            {/* SECTION 4: Day-by-Day Itinerary */}
            <section className="rounded-2xl border border-slate-200 p-4 space-y-3">
              <div className="flex items-center justify-between">
                <div>
                  <h3 className="text-sm font-bold text-slate-900">4. Lịch trình chi tiết từng ngày</h3>
                  <p className="text-xs text-slate-500">Khai báo rõ từng ngày (Tiêu đề tuyến, Bữa ăn Sáng/Trưa/Tối, Mô tả hoạt động).</p>
                </div>
                <button
                  type="button"
                  onClick={() => setMetaField("dailyItinerary", [...meta.dailyItinerary, { day: meta.dailyItinerary.length + 1, title: "", meals: "Ăn sáng, trưa, tối", detail: "" }])}
                  className="dpv-btn rounded-lg border border-blue-200 bg-blue-50 px-3 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-100 cursor-pointer"
                >
                  + Thêm Ngày {meta.dailyItinerary.length + 1}
                </button>
              </div>
              <div className="space-y-3">
                {meta.dailyItinerary.map((dayItem, idx) => (
                  <div key={`day-${idx}`} className="rounded-xl border border-slate-200 bg-slate-50/70 p-3 space-y-2">
                    <div className="flex items-center justify-between">
                      <span className="text-xs font-bold text-blue-700">Ngày {idx + 1}</span>
                      <button type="button" onClick={() => setMetaField("dailyItinerary", meta.dailyItinerary.filter((_, i) => i !== idx))} className="text-xs font-semibold text-rose-600 hover:underline cursor-pointer">Gỡ ngày này</button>
                    </div>
                    <div className="grid gap-2 md:grid-cols-3">
                      <input
                        value={dayItem.title}
                        onChange={(e) => setMetaField("dailyItinerary", meta.dailyItinerary.map((d, i) => (i === idx ? { ...d, title: e.target.value } : d)))}
                        placeholder="VD: TP. Hồ Chí Minh – Trương Gia Giới"
                        className={`${inputClass} md:col-span-2`}
                      />
                      <input
                        value={dayItem.meals}
                        onChange={(e) => setMetaField("dailyItinerary", meta.dailyItinerary.map((d, i) => (i === idx ? { ...d, meals: e.target.value } : d)))}
                        placeholder="Ăn sáng, trưa, tối"
                        className={inputClass}
                      />
                    </div>
                    <textarea
                      rows={2}
                      value={dayItem.detail}
                      onChange={(e) => setMetaField("dailyItinerary", meta.dailyItinerary.map((d, i) => (i === idx ? { ...d, detail: e.target.value } : d)))}
                      placeholder="Chi tiết lịch trình tham quan trong ngày..."
                      className={inputClass}
                    />
                  </div>
                ))}
              </div>
            </section>

            {/* SECTION 5: Cover & Multi-Slot Media Gallery */}
            <section className="rounded-2xl border border-slate-200 p-4 space-y-4">
              <div className="flex items-center justify-between">
                <div>
                  <h3 className="text-sm font-bold text-slate-900">5. Ảnh bìa &amp; Bộ ảnh minh họa tour</h3>
                  <p className="text-xs text-slate-500">Hỗ trợ tải ảnh trực tiếp từ máy hoặc dán URL, phân vị trí hiển thị.</p>
                </div>
                <button type="button" onClick={() => setImages((current) => [...current, { url: "", title: "", caption: "", placement: "GALLERY", file: null }])} className="dpv-btn rounded-lg border px-3 py-1.5 text-xs font-semibold hover:bg-slate-50 cursor-pointer">+ Thêm ảnh phụ</button>
              </div>
              <div className="grid gap-3 md:grid-cols-2">
                <Field label="Ảnh bìa (URL nếu đã có)"><input value={form.coverImageUrl || ""} onChange={(e) => setField("coverImageUrl", e.target.value || null)} className={inputClass} /></Field>
                <Field label="Tải ảnh bìa trực tiếp"><input type="file" accept="image/*" onChange={(e) => setCoverFile(e.target.files?.[0] || null)} className={inputClass} /></Field>
              </div>
              {form.coverImageUrl && !coverFile ? (
                <div className="flex items-center gap-3 rounded-xl border border-slate-200 bg-slate-50 p-2.5">
                  <div className="h-16 w-24 shrink-0 overflow-hidden rounded-lg"><TourMediaImage src={form.coverImageUrl} alt={form.name || "Ảnh bìa"} fallbackTitle={form.name || "Ảnh bìa"} /></div>
                  <p className="text-xs text-slate-600 break-all">Ảnh bìa hiện tại: <strong className="text-slate-800">{form.coverImageUrl}</strong></p>
                </div>
              ) : null}
              <div className="space-y-3">
                {images.map((image, index) => (
                  <div key={`image-${index}`} className="grid gap-2 rounded-lg bg-slate-50 p-3 md:grid-cols-[1fr_1fr_160px_auto]">
                    <input aria-label="URL ảnh" placeholder="URL ảnh đã có" value={image.url} onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, url: e.target.value } : item))} className={inputClass} />
                    <input aria-label="Tiêu đề ảnh" placeholder="Tiêu đề" value={image.title} onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, title: e.target.value } : item))} className={inputClass} />
                    <select aria-label="Vị trí ảnh" value={image.placement} onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, placement: e.target.value } : item))} className={inputClass}>
                      <option value="GALLERY">Thư viện</option>
                      <option value="GIOI_THIEU">Giới thiệu</option>
                      <option value="DIEM_DEN">Điểm đến</option>
                      <option value="LICH_TRINH">Lịch trình</option>
                    </select>
                    <button type="button" onClick={() => setImages((current) => current.filter((_, i) => i !== index))} className="dpv-btn text-xs font-semibold text-red-700 cursor-pointer">Gỡ</button>
                    <input type="file" accept="image/*" aria-label="Tải ảnh lên" onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, file: e.target.files?.[0] || null } : item))} className="text-xs md:col-span-4" />
                    {image.file ? <p className="text-xs text-emerald-700 md:col-span-4">Sẽ tải lên: {image.file.name}</p> : null}
                  </div>
                ))}
              </div>
            </section>

            <footer className="flex justify-end gap-2 border-t border-slate-200 pt-4">
              <button type="button" onClick={onClose} className="dpv-btn rounded-xl border px-4 py-2 text-sm font-semibold hover:bg-slate-50 cursor-pointer">Hủy</button>
              <button type="submit" disabled={saving} className="dpv-btn rounded-xl bg-blue-600 px-5 py-2 text-sm font-bold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer">
                {saving ? "Đang lưu tour..." : tourId ? "Lưu thay đổi tour" : "Tạo sản phẩm tour"}
              </button>
            </footer>
          </form>
        )}
      </section>
    </div>
  );
}

function Field({ label, wide, children }: { label: string; wide?: boolean; children: ReactNode }) {
  return <label className={`block space-y-1 text-xs font-semibold text-slate-700 ${wide ? "md:col-span-2" : ""}`}><span>{label}</span>{children}</label>;
}

const inputClass = "w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm font-normal text-slate-900 focus:border-blue-500 focus:outline-none";
