"use client";

import { useRef, useState } from "react";
import { TourMediaImage } from "@/components/ui/TourMediaImage";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useManagerAuth } from "./ManagerAuthContext";
import { uploadManagerTourImage } from "../services/manager.service";

const MAX_IMAGE_BYTES = 5 * 1024 * 1024;
const ALLOWED_EXTENSIONS = [".jpg", ".jpeg", ".png", ".webp"];
const ALLOWED_MIME_TYPES = new Set(["image/jpeg", "image/jpg", "image/png", "image/webp"]);
export const TOUR_IMAGE_ACCEPT = "image/jpeg,image/png,image/webp,.jpg,.jpeg,.png,.webp";

export function validateTourImageFile(file: File): string | null {
  if (file.size <= 0) {
    return "File ảnh tải lên đang rỗng.";
  }
  if (file.size > MAX_IMAGE_BYTES) {
    return "Dung lượng ảnh vượt quá giới hạn tối đa 5MB.";
  }
  const lowerName = file.name.toLowerCase();
  if (!ALLOWED_EXTENSIONS.some((ext) => lowerName.endsWith(ext))) {
    return "Chỉ hỗ trợ định dạng ảnh .jpg, .jpeg, .png hoặc .webp.";
  }
  if (file.type && !ALLOWED_MIME_TYPES.has(file.type.toLowerCase())) {
    return "Loại MIME không hợp lệ. Chỉ chấp nhận image/jpeg, image/png hoặc image/webp.";
  }
  return null;
}

interface ManagerCoverImageFieldProps {
  value: string;
  onChange: (url: string) => void;
  previewAlt: string;
  label?: string;
  onUploadingChange?: (uploading: boolean) => void;
}

export function ManagerCoverImageField({
  value,
  onChange,
  previewAlt,
  label = "Ảnh bìa tour (dán URL hoặc tải lên trực tiếp, ≤ 5MB)",
  onUploadingChange,
}: ManagerCoverImageFieldProps) {
  const { accessToken, reportForbidden } = useManagerAuth();
  const { showToast } = useToast();
  const inputRef = useRef<HTMLInputElement | null>(null);
  const [uploading, setUploading] = useState(false);
  const [errorText, setErrorText] = useState<string | null>(null);

  const setBusy = (next: boolean) => {
    setUploading(next);
    onUploadingChange?.(next);
  };

  const handleFileChange = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    e.target.value = "";
    if (!file) return;

    const validationError = validateTourImageFile(file);
    if (validationError) {
      setErrorText(validationError);
      showToast({ variant: "error", title: validationError });
      return;
    }

    setErrorText(null);
    setBusy(true);
    try {
      const uploadedUrl = await uploadManagerTourImage(accessToken, file);
      onChange(uploadedUrl);
      showToast({
        variant: "success",
        title: "Đã tải ảnh bìa lên thành công.",
        description: uploadedUrl,
      });
    } catch (err) {
      if (err instanceof AuthApiError && err.status === 403) {
        reportForbidden(err.message);
        return;
      }
      const message =
        err instanceof AuthApiError
          ? err.message
          : "Không thể tải ảnh tour lên POST /api/v1/media/tours.";
      setErrorText(message);
      showToast({ variant: "error", title: message });
    } finally {
      setBusy(false);
    }
  };

  return (
    <div className="space-y-2">
      <label className="block text-xs font-semibold text-slate-700">{label}</label>
      <div className="flex flex-wrap items-center gap-2">
        <input
          value={value}
          onChange={(e) => {
            setErrorText(null);
            onChange(e.target.value);
          }}
          placeholder="https://... hoặc /uploads/tours/..."
          disabled={uploading}
          className="flex-1 min-w-[200px] rounded-xl border border-slate-300 px-3 py-2 text-sm outline-none focus:border-blue-500 disabled:bg-slate-100"
        />
        <input
          ref={inputRef}
          type="file"
          accept={TOUR_IMAGE_ACCEPT}
          onChange={(e) => void handleFileChange(e)}
          className="hidden"
          aria-label="Chọn file ảnh bìa tour"
        />
        <button
          type="button"
          disabled={uploading}
          onClick={() => inputRef.current?.click()}
          className="dpv-btn inline-flex items-center gap-1.5 rounded-xl border border-blue-200 bg-blue-50 px-3.5 py-2 text-xs font-semibold text-blue-700 hover:bg-blue-100 disabled:opacity-60 cursor-pointer whitespace-nowrap"
        >
          {uploading ? (
            <>
              <span className="h-3.5 w-3.5 animate-spin rounded-full border-2 border-blue-600 border-t-transparent" />
              Đang tải lên...
            </>
          ) : (
            "Tải ảnh lên"
          )}
        </button>
        {value ? (
          <button
            type="button"
            disabled={uploading}
            onClick={() => {
              setErrorText(null);
              onChange("");
            }}
            className="dpv-btn rounded-xl border border-rose-200 bg-rose-50 px-3 py-2 text-xs font-semibold text-rose-700 hover:bg-rose-100 disabled:opacity-60 cursor-pointer whitespace-nowrap"
          >
            Xóa ảnh
          </button>
        ) : null}
      </div>

      <p className="text-[11px] text-slate-500">
        Hỗ trợ .jpg, .jpeg, .png, .webp (tối đa 5MB) — tải trực tiếp lên <code>POST /api/v1/media/tours</code>.
      </p>

      {errorText ? <p className="text-xs font-medium text-rose-600">{errorText}</p> : null}

      {value.trim() ? (
        <div className="flex items-center gap-3 rounded-xl border border-slate-200 bg-slate-50 p-2.5">
          <div className="h-14 w-24 shrink-0 overflow-hidden rounded-lg border border-slate-200 bg-white">
            <TourMediaImage
              src={value}
              alt={previewAlt || "Xem trước ảnh bìa"}
              fallbackTitle={previewAlt || "Ảnh bìa"}
            />
          </div>
          <div className="min-w-0 flex-1">
            <p className="text-[11px] font-semibold text-slate-600">Xem trước ảnh bìa</p>
            <p className="truncate text-xs text-slate-800" title={value}>
              {value}
            </p>
          </div>
        </div>
      ) : null}
    </div>
  );
}
