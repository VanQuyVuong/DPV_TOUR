"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useState } from "react";
import { AuthApiError, clearAuthSession } from "@/lib/api/auth-client";
import {
  fetchGuideDepartureDetail,
  fetchGuideDeparturePassengers,
} from "../services/guide.service";
import type {
  GuideDepartureDetailResponse,
  PagedGuidePassengersResponse,
} from "../types/guide-api.types";

export type GuideDetailErrorKind =
  | "ACCESS_DENIED"
  | "NOT_FOUND"
  | "VALIDATION"
  | "SERVER";

export interface GuideDetailErrorState {
  kind: GuideDetailErrorKind;
  code: string;
  message: string;
}

export function useGuideDepartureDetail(
  accessToken: string | null,
  departureId: string,
  onSessionForbidden: (message?: string) => void
) {
  const router = useRouter();

  const [detail, setDetail] = useState<GuideDepartureDetailResponse | null>(null);
  const [detailLoadedKey, setDetailLoadedKey] = useState("");
  const [detailError, setDetailError] = useState<GuideDetailErrorState | null>(null);
  const [detailReloadTick, setDetailReloadTick] = useState(0);

  const [paxSearchInput, setPaxSearchInput] = useState("");
  const [appliedPaxSearch, setAppliedPaxSearch] = useState("");
  const [passengerType, setPassengerType] = useState("");
  const [paxPage, setPaxPage] = useState(1);
  const [paxPageSize] = useState(50);
  const [paxReloadTick, setPaxReloadTick] = useState(0);

  const [passengersData, setPassengersData] = useState<PagedGuidePassengersResponse | null>(null);
  const [paxLoadedKey, setPaxLoadedKey] = useState("");
  const [paxError, setPaxError] = useState<string | null>(null);

  const handleUnauthorized = useCallback(() => {
    clearAuthSession();
    router.replace("/auth/login");
  }, [router]);

  const detailKey = `${accessToken ?? ""}|${departureId}|${detailReloadTick}`;
  const detailLoading = Boolean(accessToken) && detailLoadedKey !== detailKey;

  useEffect(() => {
    if (!accessToken || !departureId) {
      return;
    }

    let active = true;

    async function loadDetail() {
      try {
        const res = await fetchGuideDepartureDetail(accessToken!, departureId);
        if (!active) return;
        setDetail(res);
        setDetailError(null);
        setDetailLoadedKey(detailKey);
      } catch (err) {
        if (!active) return;

        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            handleUnauthorized();
            return;
          }

          if (err.status === 403) {
            if (err.code === "GUIDE_DEPARTURE_ACCESS_DENIED") {
              setDetail(null);
              setDetailError({
                kind: "ACCESS_DENIED",
                code: err.code,
                message: err.message,
              });
              setDetailLoadedKey(detailKey);
              return;
            }

            onSessionForbidden(err.message);
            return;
          }

          if (err.status === 404) {
            setDetail(null);
            setDetailError({
              kind: "NOT_FOUND",
              code: err.code,
              message: err.message,
            });
            setDetailLoadedKey(detailKey);
            return;
          }

          if (err.status === 400) {
            setDetail(null);
            setDetailError({
              kind: "VALIDATION",
              code: err.code,
              message: err.message,
            });
            setDetailLoadedKey(detailKey);
            return;
          }
        }

        setDetail(null);
        setDetailError({
          kind: "SERVER",
          code: err instanceof AuthApiError ? err.code : "LOAD_ERROR",
          message:
            err instanceof AuthApiError
              ? err.message
              : "Không thể tải chi tiết đợt khởi hành từ Backend.",
        });
        setDetailLoadedKey(detailKey);
      }
    }

    void loadDetail();

    return () => {
      active = false;
    };
  }, [
    accessToken,
    departureId,
    detailKey,
    handleUnauthorized,
    onSessionForbidden,
  ]);

  const canLoadPassengers = Boolean(accessToken && detail && !detailError);
  const paxKey = `${accessToken ?? ""}|${departureId}|${appliedPaxSearch}|${passengerType}|${paxPage}|${paxPageSize}|${paxReloadTick}`;
  const paxLoading = canLoadPassengers && paxLoadedKey !== paxKey;

  useEffect(() => {
    if (!canLoadPassengers || !accessToken) {
      return;
    }

    let active = true;

    async function loadPassengers() {
      try {
        const res = await fetchGuideDeparturePassengers(accessToken!, departureId, {
          search: appliedPaxSearch || undefined,
          passengerType: passengerType || undefined,
          page: paxPage,
          pageSize: paxPageSize,
        });
        if (!active) return;
        setPassengersData(res);
        setPaxError(null);
        setPaxLoadedKey(paxKey);
      } catch (err) {
        if (!active) return;

        if (err instanceof AuthApiError) {
          if (err.status === 401) {
            handleUnauthorized();
            return;
          }

          if (err.status === 403 && err.code !== "GUIDE_DEPARTURE_ACCESS_DENIED") {
            onSessionForbidden(err.message);
            return;
          }
        }

        setPaxError(
          err instanceof AuthApiError
            ? err.message
            : "Không thể tải danh sách hành khách từ Backend."
        );
        setPaxLoadedKey(paxKey);
      }
    }

    void loadPassengers();

    return () => {
      active = false;
    };
  }, [
    canLoadPassengers,
    accessToken,
    departureId,
    appliedPaxSearch,
    passengerType,
    paxPage,
    paxPageSize,
    paxKey,
    handleUnauthorized,
    onSessionForbidden,
  ]);

  const reloadDetail = useCallback(() => {
    setDetailReloadTick((n) => n + 1);
  }, []);

  const reloadPassengers = useCallback(() => {
    setPaxReloadTick((n) => n + 1);
  }, []);

  const applyPaxSearch = (value?: string) => {
    const next = value !== undefined ? value : paxSearchInput;
    setAppliedPaxSearch(next.trim());
    setPaxPage(1);
  };

  const changePassengerType = (nextType: string) => {
    setPassengerType(nextType);
    setPaxPage(1);
  };

  const resetPaxFilters = () => {
    setPaxSearchInput("");
    setAppliedPaxSearch("");
    setPassengerType("");
    setPaxPage(1);
  };

  return {
    detail,
    detailLoading,
    detailError,
    reloadDetail,
    passengersData,
    paxLoading,
    paxError,
    reloadPassengers,
    paxSearchInput,
    setPaxSearchInput,
    appliedPaxSearch,
    passengerType,
    paxPage,
    setPaxPage,
    applyPaxSearch,
    changePassengerType,
    resetPaxFilters,
  };
}
