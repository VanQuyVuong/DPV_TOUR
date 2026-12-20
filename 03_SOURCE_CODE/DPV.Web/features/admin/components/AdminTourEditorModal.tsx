"use client";

import { useEffect, useMemo, useState, type FormEvent, type ReactNode } from "react";
import { AuthApiError } from "@/lib/api/auth-client";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import {
  DEFAULT_TOUR_STRUCTURED_CONTENT,
  parseTourStructuredContent,
  serializeTourStructuredContent,
  type TourStructuredContent,
} from "@/lib/tour/tour-structured-content";
import {
  fetchAdminCatalog,
  fetchPublicDestinations,
  type PublicDestinationsCatalog,
} from "../services/admin-dashboard.service";
import { createAdminTour, fetchAdminTourDetail, updateAdminTour, uploadAdminTourImage } from "../services/admin-tours.service";
import type { AdminCatalogItem } from "../types/admin-dashboard.types";
import type { AdminTourWritePayload } from "../types/admin-tours.types";

interface ImageDraft {
  url: string;
  title: string;
  caption: string;
  placement: string;
  file: File | null;
  previewUrl?: string;
}

interface SpotRow {
  mode: "catalog" | "custom";
  placeId: string;
  customName: string;
}

const TRANSPORT_OPTIONS = [
  { label: "Máy bay", icon: "✈️" },
  { label: "Xe du lịch", icon: "🚌" },
  { label: "Tàu hỏa", icon: "🚆" },
  { label: "Du thuyền", icon: "🚢" },
  { label: "Xe Limousine", icon: "🚐" },
  { label: "Cáp treo", icon: "🚠" },
] as const;

const IDEAL_TIME_OPTIONS = [
  { label: "Quanh năm", icon: "🌤️" },
  { label: "Mùa xuân (T2–T4)", icon: "🌸" },
  { label: "Mùa hè (T5–T8)", icon: "☀️" },
  { label: "Mùa thu (T9–T11)", icon: "🍁" },
  { label: "Mùa đông (T12–T1)", icon: "❄️" },
  { label: "Dịp Lễ, Tết", icon: "🏮" },
] as const;

const emptyForm: AdminTourWritePayload = {
  code: "", name: "", shortDescription: "", description: "", days: 3, nights: 2,
  adultPrice: 0, childPrice: null, infantPrice: null, minGuests: 1, maxGuests: 30,
  tourTypeId: "", departmentId: "", coverImageUrl: null, placeIds: [], images: [],
};

function parseCsvTags(raw: string): string[] {
  return raw.split(",").map((s) => s.trim()).filter(Boolean);
}

function toggleTag(currentCsv: string, tag: string): string {
  const tags = parseCsvTags(currentCsv);
  const exists = tags.some((t) => t.toLowerCase() === tag.toLowerCase());
  const next = exists
    ? tags.filter((t) => t.toLowerCase() !== tag.toLowerCase())
    : [...tags, tag];
  return next.join(", ");
}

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
  const [spotRows, setSpotRows] = useState<SpotRow[]>([{ mode: "catalog", placeId: "", customName: "" }]);
  const [images, setImages] = useState<ImageDraft[]>([]);
  const [coverFile, setCoverFile] = useState<File | null>(null);
  const [departments, setDepartments] = useState<AdminCatalogItem[]>([]);
  const [tourTypes, setTourTypes] = useState<AdminCatalogItem[]>([]);
  const [destinations, setDestinations] = useState<PublicDestinationsCatalog>({
    countries: [],
    provinces: [],
    places: [],
  });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    Promise.all([
      fetchAdminCatalog(accessToken, "departments", { status: "HOAT_DONG", pageSize: 100 }),
      fetchAdminCatalog(accessToken, "tour-types", { status: "HOAT_DONG", pageSize: 100 }),
      fetchPublicDestinations(),
      tourId ? fetchAdminTourDetail(accessToken, tourId) : Promise.resolve(null),
    ]).then(([departmentPage, typePage, destCatalog, detail]) => {
      if (!active) return;
      setDepartments(departmentPage.items);
      setTourTypes(typePage.items);
      setDestinations(destCatalog);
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
        const initialSpots: SpotRow[] = [
          ...detail.places.map((p) => ({ mode: "catalog" as const, placeId: p.placeId, customName: "" })),
          ...parsed.customPlaces.map((name) => ({ mode: "custom" as const, placeId: "", customName: name })),
        ];
        setSpotRows(initialSpots.length > 0 ? initialSpots : [{ mode: "catalog", placeId: "", customName: "" }]);
        setImages((detail.images || []).map((image) => ({ url: image.url, title: image.title || "", caption: image.caption || "", placement: image.placement, file: null })));
      }
    }).catch((reason: unknown) => {
      if (active) setError(reason instanceof AuthApiError ? reason.message : "Không tải được dữ liệu tạo/sửa tour.");
    }).finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [accessToken, tourId]);

  const selectedCountryObj = useMemo(
    () => destinations.countries.find((c) => c.name.toLowerCase() === meta.destinationCountry.toLowerCase()) ?? null,
    [destinations.countries, meta.destinationCountry]
  );

  const filteredProvinces = useMemo(() => {
    if (!selectedCountryObj) return destinations.provinces;
    const byCountry = destinations.provinces.filter((p) => p.countryId === selectedCountryObj.id);
    return byCountry.length > 0 ? byCountry : destinations.provinces;
  }, [destinations.provinces, selectedCountryObj]);

  const selectedProvinceObj = useMemo(
    () => filteredProvinces.find((p) => p.name.toLowerCase() === (meta.destinationProvince || "").toLowerCase()) ?? null,
    [filteredProvinces, meta.destinationProvince]
  );

  const filteredPlaces = useMemo(() => {
    if (selectedProvinceObj) {
      const byProv = destinations.places.filter((p) => p.provinceId === selectedProvinceObj.id);
      if (byProv.length > 0) return byProv;
    }
    if (selectedCountryObj) {
      const byCountry = destinations.places.filter((p) => p.countryId === selectedCountryObj.id);
      if (byCountry.length > 0) return byCountry;
    }
    return destinations.places;
  }, [destinations.places, selectedCountryObj, selectedProvinceObj]);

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

      const catalogPlaceIds = Array.from(
        new Set(spotRows.filter((r) => r.mode === "catalog" && r.placeId).map((r) => r.placeId))
      );
      const customPlaceNames = spotRows
        .filter((r) => r.mode === "custom" && r.customName.trim())
        .map((r) => r.customName.trim());

      const serializedDescription = serializeTourStructuredContent({
        ...meta,
        customPlaces: customPlaceNames,
      });

      const payload: AdminTourWritePayload = {
        ...form,
        code: tourId ? form.code : "",
        description: serializedDescription,
        coverImageUrl,
        placeIds: catalogPlaceIds,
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

  const selectedTransports = parseCsvTags(meta.transport);
  const selectedIdealTimes = parseCsvTags(meta.idealTime);

  return (
    <div className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-950/60 backdrop-blur-xs p-3 sm:p-6" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}>
      <section role="dialog" aria-modal="true" aria-labelledby="admin-tour-editor-title" className="dpv-scale-in flex max-h-[94vh] w-full max-w-5xl flex-col overflow-hidden rounded-2xl bg-white shadow-2xl">
        <header className="flex items-center justify-between border-b border-slate-200 bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 px-5 py-4 text-white">
          <div>
            <p className="text-xs font-bold uppercase tracking-wide text-sky-100">ADM-06 · Biểu mẫu chuẩn du lịch 3 cấp</p>
            <h2 id="admin-tour-editor-title" className="mt-0.5 text-xl font-bold text-white">
              {tourId ? `Chỉnh sửa tour (${form.code})` : "Thêm sản phẩm tour mới"}
            </h2>
          </div>
          <button type="button" onClick={onClose} className="dpv-btn rounded-lg border border-white/30 bg-white/15 px-3 py-1.5 text-sm font-semibold text-white hover:bg-white/25 cursor-pointer">Đóng</button>
        </header>

        {loading ? (
          <div className="space-y-3 p-6"><div className="dpv-skeleton h-12 rounded-xl" /><div className="dpv-skeleton h-40 rounded-xl" /></div>
        ) : (
          <form onSubmit={submit} className="overflow-y-auto p-5 sm:p-7 space-y-6">
            {error ? <p role="alert" className="rounded-xl border border-red-200 bg-red-50 p-3 text-sm text-red-700">{error}</p> : null}

            {/* SECTION 1: Basic Info + 3-Level Destination Hierarchy */}
            <section className="rounded-2xl border border-slate-200 p-4 space-y-4">
              <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-100 pb-2.5">
                <h3 className="text-sm font-bold text-slate-900">1. Thông tin chung &amp; Tuyến điểm đến (Quốc gia → Tỉnh/Thành → Địa điểm)</h3>
                <span className="rounded-full bg-blue-50 border border-blue-200 px-3 py-1 text-xs font-semibold text-blue-700">
                  {tourId ? `Mã tour: ${form.code}` : "Mã tour: Tự động sinh từ MongoDB (DPV-TOUR-XXXXX)"}
                </span>
              </div>

              <div className="grid gap-4 md:grid-cols-2">
                <Field label="Tên chương trình tour *" wide>
                  <input required minLength={3} maxLength={200} value={form.name} onChange={(e) => setField("name", e.target.value)} placeholder="VD: Trung Quốc: Hàng Châu – Tây Hồ – Ô Trấn 4N3Đ" className={inputClass} />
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

                {/* 3-Level Destination Cascade */}
                <Field label="Quốc gia đến (QUOC_GIA)">
                  <select
                    value={meta.destinationCountry}
                    onChange={(e) => {
                      setMetaField("destinationCountry", e.target.value);
                      setMetaField("destinationProvince", "");
                    }}
                    className={inputClass}
                  >
                    <option value="Việt Nam">Việt Nam</option>
                    {destinations.countries.filter((c) => c.name !== "Việt Nam").map((c) => (
                      <option key={c.id} value={c.name}>{c.name} ({c.code})</option>
                    ))}
                  </select>
                </Field>
                <Field label="Tỉnh / Thành phố đến (TINH_THANH)">
                  <div className="flex gap-2">
                    <select
                      value={filteredProvinces.some((p) => p.name === meta.destinationProvince) ? meta.destinationProvince : ""}
                      onChange={(e) => setMetaField("destinationProvince", e.target.value)}
                      className={inputClass}
                    >
                      <option value="">-- Chọn tỉnh/thành theo quốc gia --</option>
                      {filteredProvinces.map((p) => (
                        <option key={p.id} value={p.name}>
                          {p.name}{p.countryName ? ` (${p.countryName})` : ""}
                        </option>
                      ))}
                    </select>
                    <input
                      value={meta.destinationProvince}
                      onChange={(e) => setMetaField("destinationProvince", e.target.value)}
                      placeholder="Hoặc nhập tên TP..."
                      className={`${inputClass} max-w-[180px]`}
                    />
                  </div>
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
              </div>

              {/* Dynamic Table of Sightseeing Spots (+ Thêm điểm tham quan) */}
              <div className="rounded-xl border border-sky-200 bg-sky-50/40 p-3.5 space-y-3">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div>
                    <p className="text-xs font-bold text-slate-900">📍 Danh sách điểm tham quan trong tour ({spotRows.length} điểm)</p>
                    <p className="text-[11px] text-slate-500">Chọn từng điểm từ danh mục Địa điểm (DIA_DIEM) hoặc gõ trực tiếp tên điểm, bấm + để thêm nhiều điểm.</p>
                  </div>
                  <div className="flex gap-1.5">
                    <button
                      type="button"
                      onClick={() => setSpotRows((rows) => [...rows, { mode: "catalog", placeId: "", customName: "" }])}
                      className="dpv-btn rounded-lg border border-blue-200 bg-blue-600 px-3 py-1.5 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
                    >
                      + Thêm từ danh mục
                    </button>
                    <button
                      type="button"
                      onClick={() => setSpotRows((rows) => [...rows, { mode: "custom", placeId: "", customName: "" }])}
                      className="dpv-btn rounded-lg border border-sky-300 bg-white px-3 py-1.5 text-xs font-bold text-sky-700 hover:bg-sky-50 cursor-pointer"
                    >
                      + Thêm điểm tự nhập
                    </button>
                  </div>
                </div>

                <div className="space-y-2">
                  {spotRows.map((row, idx) => (
                    <div key={`spot-${idx}`} className="flex flex-wrap sm:flex-nowrap items-center gap-2 rounded-xl border border-slate-200 bg-white p-2">
                      <span className="flex h-6 w-6 shrink-0 items-center justify-center rounded-full bg-sky-100 text-[11px] font-bold text-sky-800">
                        {idx + 1}
                      </span>
                      {row.mode === "catalog" ? (
                        <select
                          value={row.placeId}
                          onChange={(e) =>
                            setSpotRows((rows) =>
                              rows.map((r, i) => (i === idx ? { ...r, placeId: e.target.value } : r))
                            )
                          }
                          className={inputClass}
                        >
                          <option value="">-- Chọn địa điểm trong danh mục ({filteredPlaces.length}) --</option>
                          {filteredPlaces.map((p) => (
                            <option key={p.id} value={p.id}>
                              {p.name}
                              {p.provinceName ? ` — ${p.provinceName}` : ""}
                              {p.countryName ? ` (${p.countryName})` : ""}
                            </option>
                          ))}
                        </select>
                      ) : (
                        <input
                          value={row.customName}
                          onChange={(e) =>
                            setSpotRows((rows) =>
                              rows.map((r, i) => (i === idx ? { ...r, customName: e.target.value } : r))
                            )
                          }
                          placeholder={`Nhập tên điểm tham quan #${idx + 1} (VD: Tháp đôi Petronas, Tây Hồ...)`}
                          className={inputClass}
                        />
                      )}
                      <button
                        type="button"
                        onClick={() =>
                          setSpotRows((rows) =>
                            rows.length > 1 ? rows.filter((_, i) => i !== idx) : [{ mode: "catalog", placeId: "", customName: "" }]
                          )
                        }
                        className="dpv-btn shrink-0 rounded-lg border border-rose-200 bg-rose-50 px-2.5 py-2 text-xs font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                      >
                        Xóa
                      </button>
                    </div>
                  ))}
                </div>
              </div>
            </section>

            {/* SECTION 2: Trip Metadata with Interactive Chips */}
            <section className="rounded-2xl border border-sky-200 bg-sky-50/40 p-4 space-y-4">
              <h3 className="text-sm font-bold text-slate-900">2. Thông tin thêm về chuyến đi &amp; Ưu đãi</h3>

              {/* Transport Quick-Select Chips */}
              <div className="space-y-2">
                <p className="text-xs font-semibold text-slate-700">Phương tiện di chuyển (bấm chọn nhanh nhiều phương tiện):</p>
                <div className="flex flex-wrap gap-2">
                  {TRANSPORT_OPTIONS.map((opt) => {
                    const active = selectedTransports.some((t) => t.toLowerCase() === opt.label.toLowerCase());
                    return (
                      <button
                        key={opt.label}
                        type="button"
                        onClick={() => setMetaField("transport", toggleTag(meta.transport, opt.label))}
                        className={`rounded-xl px-3 py-1.5 text-xs font-bold transition-all cursor-pointer ${
                          active
                            ? "bg-blue-600 text-white shadow-xs scale-[1.02]"
                            : "border border-slate-200 bg-white text-slate-700 hover:bg-sky-50 hover:border-sky-300"
                        }`}
                      >
                        {opt.icon} {opt.label}
                      </button>
                    );
                  })}
                </div>
                <input
                  value={meta.transport}
                  onChange={(e) => setMetaField("transport", e.target.value)}
                  placeholder="Hoặc chỉnh sửa trực tiếp..."
                  className={inputClass}
                />
              </div>

              {/* Ideal Time Quick-Select Chips */}
              <div className="space-y-2">
                <p className="text-xs font-semibold text-slate-700">Thời gian lý tưởng (bấm chọn theo mùa / thời điểm):</p>
                <div className="flex flex-wrap gap-2">
                  {IDEAL_TIME_OPTIONS.map((opt) => {
                    const active = selectedIdealTimes.some((t) => t.toLowerCase() === opt.label.toLowerCase());
                    return (
                      <button
                        key={opt.label}
                        type="button"
                        onClick={() => setMetaField("idealTime", toggleTag(meta.idealTime, opt.label))}
                        className={`rounded-xl px-3 py-1.5 text-xs font-bold transition-all cursor-pointer ${
                          active
                            ? "bg-emerald-600 text-white shadow-xs scale-[1.02]"
                            : "border border-slate-200 bg-white text-slate-700 hover:bg-emerald-50 hover:border-emerald-300"
                        }`}
                      >
                        {opt.icon} {opt.label}
                      </button>
                    );
                  })}
                </div>
                <input
                  value={meta.idealTime}
                  onChange={(e) => setMetaField("idealTime", e.target.value)}
                  placeholder="Hoặc nhập thêm mô tả mùa đẹp..."
                  className={inputClass}
                />
              </div>

              <div className="grid gap-3 md:grid-cols-3">
                <Field label="Dòng tour">
                  <select value={meta.tourLine} onChange={(e) => setMetaField("tourLine", e.target.value)} className={inputClass}>
                    <option value="Tiết kiệm">Tiết kiệm</option>
                    <option value="Tiêu chuẩn">Tiêu chuẩn</option>
                    <option value="Giá tốt">Giá tốt</option>
                    <option value="Cao cấp">Cao cấp</option>
                  </select>
                </Field>
                <Field label="Ẩm thực" wide>
                  <input value={meta.cuisine} onChange={(e) => setMetaField("cuisine", e.target.value)} placeholder="Buffet sáng, Theo thực đơn địa phương" className={inputClass} />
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
                        placeholder="VD: TP. Hồ Chí Minh – Hàng Châu – Tây Hồ"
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
              <div className="flex flex-wrap items-center justify-between gap-2">
                <div>
                  <h3 className="text-sm font-bold text-slate-900">5. Ảnh bìa &amp; Bộ ảnh minh họa tour</h3>
                  <p className="text-xs text-slate-500">Chọn nhiều ảnh từ máy cùng lúc hoặc dán URL; tên tệp và ảnh xem trước hiển thị ngay.</p>
                </div>
                <div className="flex flex-wrap items-center gap-2">
                  <label className="dpv-btn inline-flex items-center gap-1.5 rounded-xl bg-blue-600 px-3.5 py-2 text-xs font-bold text-white shadow-xs hover:bg-blue-700 cursor-pointer">
                    <span>📁 Chọn nhiều ảnh từ máy</span>
                    <input
                      type="file"
                      accept="image/*"
                      multiple
                      onChange={(e) => {
                        const files = Array.from(e.target.files ?? []);
                        if (files.length === 0) return;
                        const drafts: ImageDraft[] = files.map((file) => ({
                          url: file.name,
                          title: file.name.replace(/\.[^/.]+$/, ""),
                          caption: "",
                          placement: "GALLERY",
                          file,
                          previewUrl: URL.createObjectURL(file),
                        }));
                        setImages((current) => [...current, ...drafts]);
                        e.target.value = "";
                      }}
                      className="hidden"
                    />
                  </label>
                  <button
                    type="button"
                    onClick={() => setImages((current) => [...current, { url: "", title: "", caption: "", placement: "GALLERY", file: null }])}
                    className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                  >
                    + Thêm ảnh bằng URL
                  </button>
                </div>
              </div>

              {/* Cover Image */}
              <div className="rounded-xl border border-sky-100 bg-sky-50/40 p-3 space-y-2.5">
                <p className="text-xs font-bold text-slate-800">Ảnh bìa chính của tour</p>
                <div className="flex flex-wrap items-center gap-2">
                  <input
                    value={coverFile ? coverFile.name : form.coverImageUrl || ""}
                    onChange={(e) => {
                      setCoverFile(null);
                      setField("coverImageUrl", e.target.value || null);
                    }}
                    placeholder="Dán URL ảnh bìa hoặc bấm nút chọn tệp bên cạnh..."
                    className={`${inputClass} flex-1 min-w-[220px]`}
                  />
                  <label className="dpv-btn inline-flex items-center gap-1.5 rounded-xl border border-sky-300 bg-white px-3.5 py-2 text-xs font-bold text-sky-700 hover:bg-sky-50 cursor-pointer shrink-0">
                    <span>📁 Tải ảnh bìa từ máy</span>
                    <input
                      type="file"
                      accept="image/*"
                      onChange={(e) => {
                        const f = e.target.files?.[0] ?? null;
                        if (f) setCoverFile(f);
                        e.target.value = "";
                      }}
                      className="hidden"
                    />
                  </label>
                </div>
                {coverFile ? (
                  <p className="text-xs font-semibold text-emerald-700">✓ Đã chọn tệp ảnh bìa: {coverFile.name}</p>
                ) : form.coverImageUrl ? (
                  <div className="flex items-center gap-3 rounded-xl border border-slate-200 bg-white p-2">
                    <div className="h-14 w-22 shrink-0 overflow-hidden rounded-lg">
                      <TourMediaImage src={form.coverImageUrl} alt={form.name || "Ảnh bìa"} fallbackTitle={form.name || "Ảnh bìa"} />
                    </div>
                    <p className="text-xs text-slate-600 break-all">{form.coverImageUrl}</p>
                  </div>
                ) : null}
              </div>

              {/* Multi-image list */}
              {images.length > 0 ? (
                <div className="space-y-2.5">
                  {images.map((image, index) => (
                    <div key={`image-${index}`} className="flex flex-wrap md:flex-nowrap items-center gap-2.5 rounded-xl border border-slate-200 bg-slate-50/80 p-2.5">
                      <div className="h-14 w-20 shrink-0 overflow-hidden rounded-lg border border-slate-200 bg-white">
                        {image.previewUrl ? (
                          // eslint-disable-next-line @next/next/no-img-element
                          <img src={image.previewUrl} alt={image.title || "Preview"} className="h-full w-full object-cover" />
                        ) : image.url ? (
                          <TourMediaImage src={image.url} alt={image.title || "Ảnh"} fallbackTitle={image.title || "Ảnh"} />
                        ) : (
                          <div className="flex h-full w-full items-center justify-center text-[10px] text-slate-400">Chưa có</div>
                        )}
                      </div>
                      <div className="grid flex-1 gap-2 sm:grid-cols-3 min-w-0">
                        <input
                          aria-label="Tên tệp hoặc URL ảnh"
                          placeholder="URL ảnh hoặc tên tệp"
                          value={image.file ? image.file.name : image.url}
                          readOnly={Boolean(image.file)}
                          onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, url: e.target.value } : item))}
                          className={`${inputClass} ${image.file ? "bg-emerald-50/60 text-emerald-900 font-medium" : ""}`}
                        />
                        <input
                          aria-label="Tiêu đề ảnh"
                          placeholder="Tiêu đề hiển thị"
                          value={image.title}
                          onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, title: e.target.value } : item))}
                          className={inputClass}
                        />
                        <select
                          aria-label="Vị trí ảnh"
                          value={image.placement}
                          onChange={(e) => setImages((current) => current.map((item, i) => i === index ? { ...item, placement: e.target.value } : item))}
                          className={inputClass}
                        >
                          <option value="GALLERY">Thư viện</option>
                          <option value="GIOI_THIEU">Giới thiệu</option>
                          <option value="DIEM_DEN">Điểm đến</option>
                          <option value="LICH_TRINH">Lịch trình</option>
                        </select>
                      </div>
                      <label className="dpv-btn shrink-0 rounded-lg border border-sky-200 bg-sky-50 px-2.5 py-2 text-xs font-semibold text-sky-700 hover:bg-sky-100 cursor-pointer">
                        <span>Đổi tệp</span>
                        <input
                          type="file"
                          accept="image/*"
                          onChange={(e) => {
                            const f = e.target.files?.[0] ?? null;
                            if (!f) return;
                            setImages((current) =>
                              current.map((item, i) =>
                                i === index ? { ...item, file: f, url: f.name, previewUrl: URL.createObjectURL(f) } : item
                              )
                            );
                            e.target.value = "";
                          }}
                          className="hidden"
                        />
                      </label>
                      <button
                        type="button"
                        onClick={() => setImages((current) => current.filter((_, i) => i !== index))}
                        className="dpv-btn shrink-0 rounded-lg border border-rose-200 bg-rose-50 px-2.5 py-2 text-xs font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                      >
                        Gỡ
                      </button>
                    </div>
                  ))}
                </div>
              ) : null}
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
