"use client";

import { useCallback, useEffect, useRef, useState } from "react";
import { useRouter } from "next/navigation";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import { useManagerAuth } from "../components/ManagerAuthContext";
import { invalidateManagerCache } from "../services/manager-cache";

export interface ManagerQueryError {
  code?: string;
  message: string;
}

const REQUEST_TIMEOUT_MS = 15_000;

function withTimeout<T>(promise: Promise<T>, timeoutMs: number): Promise<T> {
  return new Promise<T>((resolve, reject) => {
    const timer = window.setTimeout(() => {
      reject(
        new AuthApiError(
          0,
          "REQUEST_TIMEOUT",
          "Yêu cầu mất quá nhiều thời gian phản hồi. Vui lòng thử lại."
        )
      );
    }, timeoutMs);

    promise.then(
      (value) => {
        window.clearTimeout(timer);
        resolve(value);
      },
      (err) => {
        window.clearTimeout(timer);
        reject(err);
      }
    );
  });
}

export function useDebouncedValue<T>(value: T, delayMs = 250): T {
  const [debounced, setDebounced] = useState(value);

  useEffect(() => {
    const timer = window.setTimeout(() => setDebounced(value), delayMs);
    return () => window.clearTimeout(timer);
  }, [value, delayMs]);

  return debounced;
}

export function useManagerQuery<T>(
  fetcher: (accessToken: string) => Promise<T>,
  fallbackErrorMessage: string
) {
  const router = useRouter();
  const { accessToken, reportForbidden } = useManagerAuth();
  const [data, setData] = useState<T | null>(null);
  const [settledFetcher, setSettledFetcher] = useState<((token: string) => Promise<T>) | null>(null);
  const [settledTick, setSettledTick] = useState(-1);
  const [error, setError] = useState<ManagerQueryError | null>(null);
  const [reloadTick, setReloadTick] = useState(0);
  const requestIdRef = useRef(0);

  useEffect(() => {
    let active = true;
    const currentRequestId = ++requestIdRef.current;

    async function run() {
      try {
        const res = await withTimeout(fetcher(accessToken), REQUEST_TIMEOUT_MS);
        if (!active || currentRequestId !== requestIdRef.current) return;
        setData(res);
        setError(null);
      } catch (err) {
        if (!active || currentRequestId !== requestIdRef.current) return;
        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            invalidateManagerCache();
            clearAuthSession();
            router.replace("/auth/login");
            return;
          }
          if (err.status === 403) {
            invalidateManagerCache();
            reportForbidden(err.message);
            return;
          }
          setError({ code: err.code, message: err.message });
        } else {
          setError({ message: fallbackErrorMessage });
        }
      } finally {
        if (active && currentRequestId === requestIdRef.current) {
          setSettledFetcher(() => fetcher);
          setSettledTick(reloadTick);
        }
      }
    }

    void run();
    return () => {
      active = false;
    };
  }, [accessToken, fallbackErrorMessage, fetcher, reloadTick, reportForbidden, router]);

  const reload = useCallback(() => {
    setError(null);
    setReloadTick((t) => t + 1);
  }, []);

  const isCurrentSettled = settledFetcher === fetcher && settledTick === reloadTick;
  const hasData = data !== null;
  const loading = !hasData && !isCurrentSettled && error === null;
  const isFetching = hasData && !isCurrentSettled;

  return { data, loading, isFetching, error, reload };
}
