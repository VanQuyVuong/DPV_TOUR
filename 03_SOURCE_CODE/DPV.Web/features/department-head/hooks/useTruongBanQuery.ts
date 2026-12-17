"use client";

import { useCallback, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import { useTruongBanAuth } from "../components/TruongBanAuthContext";

export interface TruongBanQueryError {
  code?: string;
  message: string;
}

export function useTruongBanQuery<T>(
  fetcher: (accessToken: string) => Promise<T>,
  fallbackErrorMessage: string
) {
  const router = useRouter();
  const { accessToken, reportForbidden } = useTruongBanAuth();
  const [data, setData] = useState<T | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<TruongBanQueryError | null>(null);
  const [reloadTick, setReloadTick] = useState(0);

  useEffect(() => {
    let active = true;

    async function run() {
      try {
        const res = await fetcher(accessToken);
        if (!active) return;
        setData(res);
        setError(null);
      } catch (err) {
        if (!active) return;
        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            clearAuthSession();
            router.replace("/auth/login");
            return;
          }
          if (err.status === 403 && err.code !== "DEPARTMENT_SCOPE_NOT_ASSIGNED") {
            reportForbidden(err.message);
            return;
          }
          setError({ code: err.code, message: err.message });
        } else {
          setError({ message: fallbackErrorMessage });
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }

    void run();
    return () => {
      active = false;
    };
  }, [accessToken, fallbackErrorMessage, fetcher, reloadTick, reportForbidden, router]);

  const reload = useCallback(() => {
    setLoading(true);
    setError(null);
    setReloadTick((t) => t + 1);
  }, []);

  return { data, loading, error, reload };
}
