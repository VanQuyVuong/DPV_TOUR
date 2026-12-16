"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import {
  fetchAdminSelfProfile,
  updateAdminSelfProfile,
} from "../services/admin-profile.service";
import type {
  AdminSelfProfileResponse,
  UpdateAdminSelfProfileRequest,
} from "../types/admin-profile.types";

export interface ProfileBannerMessage {
  kind: "success" | "error";
  text: string;
}

export function useAdminProfile(
  accessToken: string | null,
  onForbidden: (message?: string) => void
) {
  const router = useRouter();

  const [profile, setProfile] = useState<AdminSelfProfileResponse | null>(null);
  const [loadedKey, setLoadedKey] = useState("");
  const [loadError, setLoadError] = useState<string | null>(null);
  const [reloadTick, setReloadTick] = useState(0);

  const [saving, setSaving] = useState(false);
  const [saveError, setSaveError] = useState<string | null>(null);
  const [banner, setBanner] = useState<ProfileBannerMessage | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const queryKey = `${accessToken ?? ""}|${reloadTick}`;
  const loading = Boolean(accessToken) && loadedKey !== queryKey;

  useEffect(() => {
    if (!accessToken) return;
    let active = true;

    async function load() {
      try {
        const res = await fetchAdminSelfProfile(accessToken!);
        if (!active) return;
        setProfile(res);
        setLoadError(null);
        setLoadedKey(queryKey);
      } catch (err) {
        if (!active) return;
        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            handleUnauthorized();
            return;
          }
          if (err.status === 403) {
            onForbidden(err.message);
            return;
          }
        }
        setLoadError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải hồ sơ quản trị từ Backend."
        );
        setLoadedKey(queryKey);
      }
    }

    void load();
    return () => {
      active = false;
    };
  }, [accessToken, queryKey, handleUnauthorized, onForbidden]);

  const saveProfile = async (
    payload: UpdateAdminSelfProfileRequest
  ): Promise<boolean> => {
    if (!accessToken) return false;
    setSaving(true);
    setSaveError(null);

    try {
      const res = await updateAdminSelfProfile(accessToken, payload);
      setProfile(res.profile);
      setBanner({
        kind: "success",
        text: `${res.message} (Mã nhật ký: ${res.auditLogId})`,
      });
      return true;
    } catch (err) {
      if (err instanceof AuthApiError) {
        if (err.status === 401) {
          handleUnauthorized();
          return false;
        }
        if (err.status === 403) {
          onForbidden(err.message);
          return false;
        }
      }
      setSaveError(
        err instanceof AuthApiError
          ? err.message
          : "Không thể cập nhật hồ sơ quản trị."
      );
      return false;
    } finally {
      setSaving(false);
    }
  };

  return {
    profile,
    loading,
    loadError,
    reload: () => setReloadTick((n) => n + 1),
    saving,
    saveError,
    clearSaveError: () => setSaveError(null),
    banner,
    dismissBanner: () => setBanner(null),
    saveProfile,
  };
}
