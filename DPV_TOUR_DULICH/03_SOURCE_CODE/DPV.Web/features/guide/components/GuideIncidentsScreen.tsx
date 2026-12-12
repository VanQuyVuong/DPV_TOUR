"use client";

import { useSearchParams } from "next/navigation";
import { useMemo, useState, type ChangeEvent, type FormEvent } from "react";
import { useGuideWorkspace } from "../hooks/useGuideWorkspace";
import {
  INCIDENT_CATEGORY_META,
  INCIDENT_SEVERITY_META,
  INCIDENT_STATUS_META,
  OPS_HOTLINE_LABEL,
} from "../services/guide.mock";
import type {
  GuideIncidentPhoto,
  IncidentCategoryCode,
  IncidentSeverityCode,
} from "../types/guide.types";
import {
  GuideEmptyState,
  GuideIcon,
  GuideSectionHeader,
  GuideStatusBadge,
} from "./GuideUiPrimitives";

const CATEGORY_KEYS: IncidentCategoryCode[] = [
  "THOI_TIET",
  "SUC_KHOE_KHACH",
  "PHUONG_TIEN",
  "LUU_TRU_AN_UONG",
  "AN_NINH_KHAC",
];

const SEVERITY_KEYS: IncidentSeverityCode[] = ["NGHIEM_TRONG", "TRUNG_BINH", "NHE"];

type IncidentFilterMode = "ALL" | "OPEN" | "RESOLVED";

function formatNowInput(): string {
  const now = new Date();
  const dd = String(now.getDate()).padStart(2, "0");
  const mm = String(now.getMonth() + 1).padStart(2, "0");
  const yyyy = now.getFullYear();
  const hh = String(now.getHours()).padStart(2, "0");
  const min = String(now.getMinutes()).padStart(2, "0");
  return `${dd}/${mm}/${yyyy} ${hh}:${min}`;
}

export function GuideIncidentsScreen() {
  const searchParams = useSearchParams();
  const initialParam = searchParams.get("departure");

  const { departures, activeDeparture, incidents, createIncidentReport, pushToast } =
    useGuideWorkspace();

  const [departureId, setDepartureId] = useState<string>(() => {
    if (initialParam && departures.some((d) => d.id === initialParam)) {
      return initialParam;
    }
    return activeDeparture.id;
  });
  const [category, setCategory] = useState<IncidentCategoryCode>("THOI_TIET");
  const [severity, setSeverity] = useState<IncidentSeverityCode>("TRUNG_BINH");
  const [occurredAt, setOccurredAt] = useState<string>(() => formatNowInput());
  const [location, setLocation] = useState<string>("");
  const [description, setDescription] = useState<string>("");
  const [immediateAction, setImmediateAction] = useState<string>("");
  const [photos, setPhotos] = useState<GuideIncidentPhoto[]>([]);
  const [formError, setFormError] = useState<string>("");
  const [listFilter, setListFilter] = useState<IncidentFilterMode>("ALL");

  const selectedDeparture = useMemo(
    () => departures.find((d) => d.id === departureId) ?? activeDeparture,
    [departures, departureId, activeDeparture]
  );

  const filteredIncidents = useMemo(() => {
    return incidents.filter((inc) => {
      if (listFilter === "OPEN") return inc.status !== "DA_GIAI_QUYET";
      if (listFilter === "RESOLVED") return inc.status === "DA_GIAI_QUYET";
      return true;
    });
  }, [incidents, listFilter]);

  const addDemoAttachment = (label: string) => {
    const next: GuideIncidentPhoto = {
      id: `PH-${Date.now()}-${Math.random().toString(36).slice(2, 6)}`,
      fileName: label,
      capturedAt: formatNowInput().slice(11),
      sizeLabel: "1.1 MB (Demo)",
    };
    setPhotos((prev) => [...prev.slice(0, 4), next]);
  };

  const handleFilePick = (e: ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (!files || files.length === 0) return;
    const added: GuideIncidentPhoto[] = Array.from(files).map((f) => ({
      id: `FILE-${Date.now()}-${f.name}`,
      fileName: f.name,
      capturedAt: formatNowInput().slice(11),
      sizeLabel: `${Math.max(1, Math.round(f.size / 1024))} KB`,
    }));
    setPhotos((prev) => [...prev, ...added].slice(0, 5));
    e.target.value = "";
  };

  const removeAttachment = (id: string) => {
    setPhotos((prev) => prev.filter((p) => p.id !== id));
  };

  const fillDepartureLocation = () => {
    const activeMilestone =
      selectedDeparture.milestones.find((m) => m.status === "DANG_THUC_HIEN") ??
      selectedDeparture.milestones[0];
    setLocation(activeMilestone ? activeMilestone.location : selectedDeparture.meetingPoint);
    setOccurredAt(formatNowInput());
    pushToast("Đã lấy vị trí theo mốc đoàn (Demo)", "Tự động điền vị trí & thời điểm hiện tại.", "INFO");
  };

  const resetForm = () => {
    setLocation("");
    setDescription("");
    setImmediateAction("");
    setPhotos([]);
    setFormError("");
    setOccurredAt(formatNowInput());
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    setFormError("");

    if (!location.trim()) {
      setFormError("Vui lòng nhập vị trí xảy ra sự cố (hoặc bấm nút lấy vị trí theo mốc đoàn).");
      return;
    }

    if (description.trim().length < 10) {
      setFormError("Vui lòng mô tả chi tiết tình huống sự cố (tối thiểu 10 ký tự) để Điều hành đánh giá chính xác.");
      return;
    }

    const created = createIncidentReport({
      departureId: selectedDeparture.id,
      category,
      severity,
      occurredAt,
      location,
      description,
      immediateAction:
        immediateAction.trim() ||
        "Đảm bảo an toàn hành khách tại chỗ và chờ chỉ đạo từ Quản lý tổng.",
      photos,
    });

    if (created) {
      resetForm();
      setListFilter("ALL");
    }
  };

  return (
    <div className="space-y-5">
      <GuideSectionHeader
        eyebrow="AN TOÀN & PHẢN ỨNG NHANH • SU_CO_TOUR"
        title="Báo Cáo Sự Cố Hiện Trường"
        subtitle="Gửi báo cáo khẩn cấp tới Quản lý tổng & Ban Điều hành cho các đợt khởi hành bạn phụ trách."
        actions={
          <button
            type="button"
            onClick={() =>
              pushToast("Gọi trực ban khẩn cấp (Demo)", `Đang kết nối ${OPS_HOTLINE_LABEL}.`, "ERROR")
            }
            className="inline-flex items-center gap-1.5 rounded-xl bg-red-600 px-3.5 py-2 text-xs sm:text-sm font-bold text-white shadow-xs hover:bg-red-700"
          >
            <GuideIcon name="phone" className="h-4 w-4" />
            Gọi khẩn cấp 1900 6868
          </button>
        }
      />

      {/* Business rule notice */}
      <div className="rounded-2xl border border-red-200 bg-red-50/70 px-4 py-3 text-xs sm:text-sm text-red-950 flex items-start gap-2.5">
        <GuideIcon name="incident" className="h-5 w-5 shrink-0 text-red-600 mt-0.5" />
        <p className="leading-relaxed">
          <strong>Nguyên tắc nghiệp vụ HDV:</strong> Ưu tiên tuyệt đối an toàn hành khách và báo cáo đầy đủ chứng từ.
          HDV <strong>không tự ý đổi cam kết hoặc hủy lịch trình</strong> với khách khi chưa có phê duyệt của Quản lý
          tổng.
        </p>
      </div>

      {/* Main 2-column responsive layout */}
      <div className="grid grid-cols-1 xl:grid-cols-12 gap-5">
        {/* Left 7 cols: Incident Creation Form */}
        <form
          onSubmit={handleSubmit}
          className="xl:col-span-7 rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-4 h-fit"
        >
          <div className="pb-3 border-b border-slate-100">
            <h3 className="text-base font-bold text-slate-900">1. Tạo Báo Cáo Sự Cố Mới</h3>
            <p className="text-xs text-slate-500 mt-0.5">
              Biểu mẫu rút gọn giúp HDV gửi nhanh khi đang tác nghiệp ngoài thực địa
            </p>
          </div>

          {formError ? (
            <div
              role="alert"
              className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-semibold text-red-800"
            >
              {formError}
            </div>
          ) : null}

          {/* Departure select */}
          <div>
            <label htmlFor="incident-departure" className="block text-xs font-bold text-slate-700">
              Đợt khởi hành liên quan <span className="text-red-600">*</span>
            </label>
            <select
              id="incident-departure"
              value={departureId}
              onChange={(e) => setDepartureId(e.target.value)}
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm font-semibold text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
            >
              {departures.map((dep) => (
                <option key={dep.id} value={dep.id}>
                  {dep.departureCode} — {dep.tourName}
                </option>
              ))}
            </select>
          </div>

          {/* Severity Selector Cards */}
          <div>
            <p className="text-xs font-bold text-slate-700 mb-2">
              Mức độ ưu tiên / nghiêm trọng <span className="text-red-600">*</span>
            </p>
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-2.5">
              {SEVERITY_KEYS.map((key) => {
                const meta = INCIDENT_SEVERITY_META[key];
                const active = severity === key;
                const activeStyle =
                  key === "NGHIEM_TRONG"
                    ? "border-red-600 bg-red-600 text-white"
                    : key === "TRUNG_BINH"
                      ? "border-amber-500 bg-amber-50 text-amber-950 ring-1 ring-amber-500"
                      : "border-blue-600 bg-blue-50 text-blue-950 ring-1 ring-blue-600";
                return (
                  <button
                    key={key}
                    type="button"
                    onClick={() => setSeverity(key)}
                    className={`rounded-xl border p-3 text-left transition-colors ${
                      active ? activeStyle : "border-slate-200 bg-white text-slate-800 hover:bg-slate-50"
                    }`}
                  >
                    <p className="text-xs font-bold">{meta.label}</p>
                    <p
                      className={`mt-1 text-[11px] leading-relaxed ${
                        active && key === "NGHIEM_TRONG" ? "text-red-100" : "text-slate-500"
                      }`}
                    >
                      {meta.description}
                    </p>
                  </button>
                );
              })}
            </div>
          </div>

          {/* Category Chips */}
          <div>
            <p className="text-xs font-bold text-slate-700 mb-2">
              Loại sự cố theo danh mục <span className="text-red-600">*</span>
            </p>
            <div className="flex flex-wrap gap-2">
              {CATEGORY_KEYS.map((key) => {
                const active = category === key;
                return (
                  <button
                    key={key}
                    type="button"
                    onClick={() => setCategory(key)}
                    className={`rounded-full border px-3 py-1.5 text-xs font-semibold transition-colors ${
                      active
                        ? "border-blue-600 bg-blue-600 text-white"
                        : "border-slate-200 bg-slate-50 text-slate-700 hover:bg-slate-100"
                    }`}
                  >
                    {INCIDENT_CATEGORY_META[key].label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* Time & Location */}
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div>
              <label htmlFor="incident-time" className="block text-xs font-bold text-slate-700">
                Thời điểm xảy ra
              </label>
              <input
                id="incident-time"
                type="text"
                value={occurredAt}
                onChange={(e) => setOccurredAt(e.target.value)}
                className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
              />
            </div>

            <div>
              <div className="flex items-center justify-between gap-2">
                <label htmlFor="incident-location" className="block text-xs font-bold text-slate-700">
                  Vị trí hiện trường <span className="text-red-600">*</span>
                </label>
                <button
                  type="button"
                  onClick={fillDepartureLocation}
                  className="text-[11px] font-semibold text-blue-700 hover:underline"
                >
                  Lấy vị trí đoàn
                </button>
              </div>
              <input
                id="incident-location"
                type="text"
                value={location}
                onChange={(e) => setLocation(e.target.value)}
                placeholder="VD: Cảng Tuần Châu / Đèo Ô Quy Hồ..."
                className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3 py-2 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
              />
            </div>
          </div>

          {/* Description */}
          <div>
            <label htmlFor="incident-description" className="block text-xs font-bold text-slate-700">
              Mô tả chi tiết tình huống &amp; tình trạng an toàn của hành khách <span className="text-red-600">*</span>
            </label>
            <textarea
              id="incident-description"
              rows={3}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Ghi rõ sự việc, số lượng hành khách bị ảnh hưởng và mức độ an toàn hiện tại..."
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2.5 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          {/* Immediate Action */}
          <div>
            <label htmlFor="incident-action" className="block text-xs font-bold text-slate-700">
              Biện pháp xử lý tạm thời / Đề xuất từ HDV
            </label>
            <textarea
              id="incident-action"
              rows={2}
              value={immediateAction}
              onChange={(e) => setImmediateAction(e.target.value)}
              placeholder="VD: Đã đưa đoàn vào khu vực có mái che, đề xuất dời lịch tham quan sang buổi chiều..."
              className="mt-1.5 w-full rounded-xl border border-slate-200 bg-slate-50 px-3.5 py-2 text-sm text-slate-900 focus:border-blue-500 focus:bg-white focus:outline-none"
            />
          </div>

          {/* Evidence / Photo Attachments (Simulated) */}
          <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5 space-y-2.5">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <p className="text-xs font-bold text-slate-800 flex items-center gap-1.5">
                <GuideIcon name="camera" className="h-4 w-4 text-blue-700" />
                Ảnh &amp; chứng từ hiện trường ({photos.length}/5 — Mô phỏng)
              </p>
              <label className="cursor-pointer rounded-lg border border-blue-200 bg-white px-2.5 py-1 text-xs font-semibold text-blue-700 hover:bg-blue-50">
                Chọn tệp minh họa
                <input type="file" accept="image/*,.pdf" multiple onChange={handleFilePick} className="sr-only" />
              </label>
            </div>

            <div className="flex flex-wrap gap-1.5">
              <button
                type="button"
                onClick={() => addDemoAttachment("anh-hien-truong-doan.jpg")}
                className="rounded-full border border-slate-200 bg-white px-2.5 py-1 text-[11px] font-medium text-slate-700 hover:border-blue-300"
              >
                + Ảnh hiện trường (Demo)
              </button>
              <button
                type="button"
                onClick={() => addDemoAttachment("bien-ban-thong-bao-cang-vu.pdf")}
                className="rounded-full border border-slate-200 bg-white px-2.5 py-1 text-[11px] font-medium text-slate-700 hover:border-blue-300"
              >
                + Chứng từ/Văn bản (Demo)
              </button>
            </div>

            {photos.length > 0 ? (
              <ul className="space-y-1.5">
                {photos.map((photo) => (
                  <li
                    key={photo.id}
                    className="flex items-center justify-between gap-2 rounded-lg border border-slate-200 bg-white px-3 py-1.5 text-xs"
                  >
                    <span className="font-medium text-slate-800 truncate">
                      {photo.fileName} <span className="text-slate-400">({photo.sizeLabel})</span>
                    </span>
                    <button
                      type="button"
                      onClick={() => removeAttachment(photo.id)}
                      className="text-slate-400 hover:text-red-600 font-bold"
                      aria-label={`Gỡ ${photo.fileName}`}
                    >
                      ✕
                    </button>
                  </li>
                ))}
              </ul>
            ) : null}
          </div>

          {/* Submit Actions */}
          <div className="flex flex-col-reverse sm:flex-row sm:items-center sm:justify-end gap-2 pt-2 border-t border-slate-100">
            <button
              type="button"
              onClick={resetForm}
              className="rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-xs sm:text-sm font-semibold text-slate-700 hover:bg-slate-50"
            >
              Làm mới biểu mẫu
            </button>
            <button
              type="submit"
              className="inline-flex items-center justify-center gap-2 rounded-xl bg-red-600 px-5 py-2.5 text-sm font-bold text-white shadow-xs hover:bg-red-700 transition-colors"
            >
              <GuideIcon name="incident" className="h-4 w-4" />
              Gửi báo cáo sự cố về Điều hành
            </button>
          </div>
        </form>

        {/* Right 5 cols: Submitted Incidents & Handling Status + SOP */}
        <div className="xl:col-span-5 space-y-4">
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-3.5">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <div>
                <h3 className="text-base font-bold text-slate-900">2. Sự Cố Bạn Đã Báo Cáo</h3>
                <p className="text-xs text-slate-500">Theo dõi trạng thái xử lý từ Ban Điều hành</p>
              </div>
              <GuideStatusBadge label={`${incidents.length} báo cáo`} tone="NEUTRAL" showDot={false} />
            </div>

            {/* Filter tabs */}
            <div className="flex gap-1.5">
              {(
                [
                  { key: "ALL", label: "Tất cả" },
                  { key: "OPEN", label: "Đang xử lý" },
                  { key: "RESOLVED", label: "Đã giải quyết" },
                ] as const
              ).map((tab) => (
                <button
                  key={tab.key}
                  type="button"
                  onClick={() => setListFilter(tab.key)}
                  className={`rounded-full px-3 py-1 text-xs font-semibold transition-colors ${
                    listFilter === tab.key
                      ? "bg-slate-900 text-white"
                      : "bg-slate-100 text-slate-700 hover:bg-slate-200"
                  }`}
                >
                  {tab.label}
                </button>
              ))}
            </div>

            {filteredIncidents.length === 0 ? (
              <GuideEmptyState
                title="Chưa có báo cáo sự cố ở mục này"
                description="Mọi báo cáo bạn gửi sẽ hiển thị ngay lập tức tại đây để theo dõi tiến độ xử lý."
              />
            ) : (
              <div className="space-y-3">
                {filteredIncidents.map((inc) => {
                  const catMeta = INCIDENT_CATEGORY_META[inc.category];
                  const sevMeta = INCIDENT_SEVERITY_META[inc.severity];
                  const statusMeta = INCIDENT_STATUS_META[inc.status];

                  return (
                    <article
                      key={inc.id}
                      className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5 space-y-2"
                    >
                      <div className="flex flex-wrap items-center justify-between gap-1.5">
                        <span className="text-xs font-bold text-red-700">#{inc.code}</span>
                        <div className="flex flex-wrap gap-1">
                          <GuideStatusBadge label={sevMeta.shortLabel} tone={sevMeta.tone} showDot={false} />
                          <GuideStatusBadge label={statusMeta.label} tone={statusMeta.tone} />
                        </div>
                      </div>

                      <div>
                        <p className="text-xs font-bold text-slate-900">
                          {inc.departureCode} • {catMeta.label}
                        </p>
                        <p className="text-[11px] text-slate-500 mt-0.5">
                          Xảy ra: {inc.occurredAt} • Vị trí: {inc.location}
                        </p>
                      </div>

                      <p className="text-xs text-slate-800 leading-relaxed">{inc.description}</p>

                      {inc.immediateAction ? (
                        <p className="text-xs text-slate-600">
                          <span className="font-semibold text-slate-800">Xử lý tại chỗ:</span> {inc.immediateAction}
                        </p>
                      ) : null}

                      {inc.photos.length > 0 ? (
                        <div className="flex flex-wrap gap-1.5 pt-0.5">
                          {inc.photos.map((p) => (
                            <span
                              key={p.id}
                              className="rounded-md bg-white border border-slate-200 px-2 py-0.5 text-[11px] text-slate-600"
                            >
                              📎 {p.fileName}
                            </span>
                          ))}
                        </div>
                      ) : null}

                      {inc.managerFeedback ? (
                        <div className="rounded-lg bg-blue-50 border border-blue-100 p-2.5 text-xs text-blue-950">
                          <span className="font-bold text-blue-800">Phản hồi Điều hành:</span> {inc.managerFeedback}
                        </div>
                      ) : null}
                    </article>
                  );
                })}
              </div>
            )}
          </section>

          {/* SOP 3-step summary */}
          <section className="rounded-2xl border border-slate-200 bg-white p-4 sm:p-5 shadow-xs space-y-2.5">
            <h3 className="text-xs font-bold text-slate-900 uppercase tracking-wide">
              Quy chuẩn xử lý sự cố hiện trường (SOP)
            </h3>
            <ol className="space-y-2 text-xs text-slate-700 leading-relaxed list-decimal pl-4">
              <li>
                <strong>An toàn khách là số 1:</strong> Đưa đoàn về khu vực an toàn trước khi tiến hành báo cáo.
              </li>
              <li>
                <strong>Báo cáo trung thực kèm chứng từ:</strong> Ghi rõ thời điểm, vị trí, ảnh chụp văn bản/hiện
                trường.
              </li>
              <li>
                <strong>Chờ lệnh điều phối trung tâm:</strong> Chỉ Quản lý tổng có thẩm quyền duyệt đổi lịch chính thức
                hoặc phương án hoàn/bồi thường.
              </li>
            </ol>
          </section>
        </div>
      </div>
    </div>
  );
}
