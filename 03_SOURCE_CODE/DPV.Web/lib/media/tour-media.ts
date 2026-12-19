import { getApiBaseUrl } from "@/lib/api/auth-client";

export interface TourImageItemDto {
  url: string;
  title?: string | null;
  caption?: string | null;
  placement: string;
  order: number;
}

export const TOUR_IMAGE_PLACEMENT_LABELS: Record<string, string> = {
  GALLERY: "Thư viện ảnh",
  GIOI_THIEU: "Giới thiệu hành trình",
  DIEM_DEN: "Điểm đến nổi bật",
  LICH_TRINH: "Khoảnh khắc lịch trình",
};

export function getPlacementLabel(placement?: string | null): string {
  if (!placement) return TOUR_IMAGE_PLACEMENT_LABELS.GALLERY;
  return TOUR_IMAGE_PLACEMENT_LABELS[placement] ?? placement;
}

export function resolveTourMediaUrl(rawUrl?: string | null): string | null {
  if (!rawUrl || !rawUrl.trim()) {
    return null;
  }

  const trimmed = rawUrl.trim();
  if (/^(https?:)?\/\//i.test(trimmed) || trimmed.startsWith("data:") || trimmed.startsWith("blob:")) {
    return trimmed;
  }

  const base = getApiBaseUrl();
  const normalizedPath = trimmed.startsWith("/") ? trimmed : `/${trimmed}`;
  return `${base}${normalizedPath}`;
}
