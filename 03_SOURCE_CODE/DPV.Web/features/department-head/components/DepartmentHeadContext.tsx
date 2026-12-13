"use client";

import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from "react";
import {
  INITIAL_DEPARTURES,
  INITIAL_GUIDES,
  INITIAL_REQUESTS,
  INITIAL_STAFF,
  INITIAL_TOURS,
  MOCK_DEPARTMENT,
  MOCK_MONTHLY_STATS,
  MOCK_PERMISSIONS,
} from "../services/department-head.mock";
import type {
  DepartmentDeparture,
  DepartmentGuide,
  DepartmentInfo,
  DepartmentMonthlyStat,
  DepartmentPermission,
  DepartmentRequest,
  DepartmentStaff,
  DepartmentTour,
  StatusTone,
  ToastMessage,
} from "../types/department-head.types";

interface DepartmentHeadContextValue {
  department: DepartmentInfo;
  permissions: DepartmentPermission[];
  staff: DepartmentStaff[];
  guides: DepartmentGuide[];
  tours: DepartmentTour[];
  departures: DepartmentDeparture[];
  requests: DepartmentRequest[];
  monthlyStats: DepartmentMonthlyStat[];
  toasts: ToastMessage[];
  unreadNotifications: number;
  markNotificationsRead: () => void;
  pushToast: (title: string, message: string, tone?: StatusTone) => void;
  dismissToast: (id: string) => void;
  handleRequest: (code: string) => void;
  proposeGuideAssignment: (departureCode: string, guideName: string) => void;
  cancelGuideProposal: (departureCode: string) => void;
}

const DepartmentHeadContext = createContext<DepartmentHeadContextValue | null>(null);

export function DepartmentHeadProvider({ children }: { children: ReactNode }) {
  const [departures, setDepartures] = useState<DepartmentDeparture[]>(INITIAL_DEPARTURES);
  const [requests, setRequests] = useState<DepartmentRequest[]>(INITIAL_REQUESTS);
  const [toasts, setToasts] = useState<ToastMessage[]>([]);
  const [unreadNotifications, setUnreadNotifications] = useState(3);

  const dismissToast = useCallback((id: string) => {
    setToasts((prev) => prev.filter((t) => t.id !== id));
  }, []);

  const pushToast = useCallback((title: string, message: string, tone: StatusTone = "INFO") => {
    const id = `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
    setToasts((prev) => [...prev.slice(-2), { id, title, message, tone }]);
    setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 4500);
  }, []);

  const markNotificationsRead = useCallback(() => {
    setUnreadNotifications(0);
  }, []);

  const handleRequest = useCallback(
    (code: string) => {
      const target = requests.find((r) => r.code === code);
      if (!target || target.statusKey !== "CHO_XU_LY") return;

      if (target.requiresUpperApproval) {
        setRequests((prev) =>
          prev.map((r) =>
            r.code === code
              ? { ...r, statusKey: "CHO_PHE_DUYET", statusLabel: "Chờ phê duyệt", statusTone: "WARNING" }
              : r
          )
        );
        pushToast("Đã gửi phê duyệt", `${code} đang chờ Quản lý tổng phê duyệt (mô phỏng).`, "INFO");
      } else {
        setRequests((prev) =>
          prev.map((r) =>
            r.code === code
              ? { ...r, statusKey: "DA_XU_LY", statusLabel: "Đã xử lý", statusTone: "SUCCESS" }
              : r
          )
        );
        pushToast("Đã xử lý yêu cầu", `${code} đã hoàn thành (mô phỏng).`, "SUCCESS");
      }
    },
    [requests, pushToast]
  );

  const proposeGuideAssignment = useCallback(
    (departureCode: string, guideName: string) => {
      setDepartures((prev) =>
        prev.map((d) =>
          d.code === departureCode
            ? {
                ...d,
                guideName,
                assignmentKey: "CHO_PHE_DUYET",
                assignmentLabel: "Chờ phê duyệt",
                assignmentTone: "WARNING",
              }
            : d
        )
      );
      pushToast(
        "Đã gửi đề xuất phân công",
        `${guideName} → ${departureCode} đang chờ Quản lý tổng phê duyệt (mô phỏng).`,
        "INFO"
      );
    },
    [pushToast]
  );

  const cancelGuideProposal = useCallback(
    (departureCode: string) => {
      setDepartures((prev) =>
        prev.map((d) =>
          d.code === departureCode && d.assignmentKey === "CHO_PHE_DUYET"
            ? {
                ...d,
                guideName: "",
                assignmentKey: "THIEU_HDV",
                assignmentLabel: "Thiếu HDV",
                assignmentTone: "ERROR",
              }
            : d
        )
      );
      pushToast("Đã thu hồi đề xuất", `Đề xuất phân công cho ${departureCode} đã được hủy.`, "SUCCESS");
    },
    [pushToast]
  );

  const value = useMemo<DepartmentHeadContextValue>(
    () => ({
      department: MOCK_DEPARTMENT,
      permissions: MOCK_PERMISSIONS,
      staff: INITIAL_STAFF,
      guides: INITIAL_GUIDES,
      tours: INITIAL_TOURS,
      departures,
      requests,
      monthlyStats: MOCK_MONTHLY_STATS,
      toasts,
      unreadNotifications,
      markNotificationsRead,
      pushToast,
      dismissToast,
      handleRequest,
      proposeGuideAssignment,
      cancelGuideProposal,
    }),
    [
      departures,
      requests,
      toasts,
      unreadNotifications,
      markNotificationsRead,
      pushToast,
      dismissToast,
      handleRequest,
      proposeGuideAssignment,
      cancelGuideProposal,
    ]
  );

  return <DepartmentHeadContext.Provider value={value}>{children}</DepartmentHeadContext.Provider>;
}

export function useDepartmentHead() {
  const ctx = useContext(DepartmentHeadContext);
  if (!ctx) {
    throw new Error("useDepartmentHead must be used inside DepartmentHeadProvider");
  }
  return ctx;
}
