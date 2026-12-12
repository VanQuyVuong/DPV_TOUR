"use client";

import { createContext, useCallback, useContext, useMemo, useState, type ReactNode } from "react";
import {
  INITIAL_ASSIGNED_DEPARTURES,
  INITIAL_GUIDE_INCIDENTS,
  INITIAL_GUIDE_NOTIFICATIONS,
  INITIAL_GUIDE_TASKS,
  MOCK_GUIDE_PROFILE,
} from "../services/guide.mock";
import type {
  CreateGuideIncidentInput,
  GuideAssignedDeparture,
  GuideChecklistTask,
  GuideIncidentReport,
  GuideNotificationItem,
  GuideProfile,
  GuideStatusTone,
  GuideToastMessage,
  UpdateMilestoneInput,
} from "../types/guide.types";

export interface GuideContextValue {
  profile: GuideProfile;
  departures: GuideAssignedDeparture[];
  tasks: GuideChecklistTask[];
  incidents: GuideIncidentReport[];
  notifications: GuideNotificationItem[];
  toasts: GuideToastMessage[];
  unreadNotificationsCount: number;
  pushToast: (title: string, message: string, tone?: GuideStatusTone) => void;
  dismissToast: (id: string) => void;
  markAllNotificationsRead: () => void;
  markNotificationRead: (id: string) => void;
  toggleTaskDone: (taskId: string) => void;
  confirmAssignment: (departureId: string) => void;
  togglePassengerCheckIn: (departureId: string, passengerId: string) => void;
  checkInAllPassengers: (departureId: string) => void;
  updateMilestoneProgress: (input: UpdateMilestoneInput) => void;
  createIncidentReport: (input: CreateGuideIncidentInput) => GuideIncidentReport | null;
}

const GuideContext = createContext<GuideContextValue | null>(null);

function formatNowShort(): string {
  const now = new Date();
  const dd = String(now.getDate()).padStart(2, "0");
  const mm = String(now.getMonth() + 1).padStart(2, "0");
  const hh = String(now.getHours()).padStart(2, "0");
  const min = String(now.getMinutes()).padStart(2, "0");
  return `${dd}/${mm} ${hh}:${min}`;
}

export function GuideProvider({ children }: { children: ReactNode }) {
  const [departures, setDepartures] = useState<GuideAssignedDeparture[]>(INITIAL_ASSIGNED_DEPARTURES);
  const [tasks, setTasks] = useState<GuideChecklistTask[]>(INITIAL_GUIDE_TASKS);
  const [incidents, setIncidents] = useState<GuideIncidentReport[]>(INITIAL_GUIDE_INCIDENTS);
  const [notifications, setNotifications] = useState<GuideNotificationItem[]>(INITIAL_GUIDE_NOTIFICATIONS);
  const [toasts, setToasts] = useState<GuideToastMessage[]>([]);

  const dismissToast = useCallback((id: string) => {
    setToasts((prev) => prev.filter((t) => t.id !== id));
  }, []);

  const pushToast = useCallback((title: string, message: string, tone: GuideStatusTone = "INFO") => {
    const id = `${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;
    setToasts((prev) => [...prev.slice(-2), { id, title, message, tone }]);
    setTimeout(() => {
      setToasts((prev) => prev.filter((t) => t.id !== id));
    }, 4500);
  }, []);

  const markAllNotificationsRead = useCallback(() => {
    setNotifications((prev) => prev.map((n) => ({ ...n, isRead: true })));
  }, []);

  const markNotificationRead = useCallback((id: string) => {
    setNotifications((prev) => prev.map((n) => (n.id === id ? { ...n, isRead: true } : n)));
  }, []);

  const toggleTaskDone = useCallback(
    (taskId: string) => {
      setTasks((prev) =>
        prev.map((task) => {
          if (task.id !== taskId) return task;
          const nextDone = !task.isDone;
          pushToast(
            nextDone ? "Đã hoàn thành công việc" : "Đã mở lại công việc",
            task.title,
            nextDone ? "SUCCESS" : "INFO"
          );
          return {
            ...task,
            isDone: nextDone,
            dueLabel: nextDone ? `Đã xong lúc ${formatNowShort()}` : task.dueLabel,
          };
        })
      );
    },
    [pushToast]
  );

  const confirmAssignment = useCallback(
    (departureId: string) => {
      setDepartures((prev) =>
        prev.map((dep) =>
          dep.id === departureId ? { ...dep, assignmentStatus: "DA_XAC_NHAN" } : dep
        )
      );
      setTasks((prev) =>
        prev.map((t) =>
          t.departureCode === departureId && !t.isDone
            ? { ...t, isDone: true, dueLabel: `Đã xác nhận lúc ${formatNowShort()}` }
            : t
        )
      );
      pushToast(
        "Đã xác nhận phân công (Demo)",
        `Bạn đã xác nhận sẵn sàng nhận đợt ${departureId}.`,
        "SUCCESS"
      );
    },
    [pushToast]
  );

  const togglePassengerCheckIn = useCallback((departureId: string, passengerId: string) => {
    setDepartures((prev) =>
      prev.map((dep) => {
        if (dep.id !== departureId) return dep;
        return {
          ...dep,
          passengers: dep.passengers.map((p) =>
            p.id === passengerId ? { ...p, isCheckedIn: !p.isCheckedIn } : p
          ),
        };
      })
    );
  }, []);

  const checkInAllPassengers = useCallback(
    (departureId: string) => {
      setDepartures((prev) =>
        prev.map((dep) =>
          dep.id === departureId
            ? { ...dep, passengers: dep.passengers.map((p) => ({ ...p, isCheckedIn: true })) }
            : dep
        )
      );
      pushToast("Đã điểm danh đầy đủ (Demo)", `Đánh dấu có mặt toàn bộ danh sách mẫu đoàn ${departureId}.`, "SUCCESS");
    },
    [pushToast]
  );

  const updateMilestoneProgress = useCallback(
    (input: UpdateMilestoneInput) => {
      const stamp = formatNowShort();
      setDepartures((prev) =>
        prev.map((dep) => {
          if (dep.id !== input.departureId) return dep;
          return {
            ...dep,
            milestones: dep.milestones.map((m) => {
              if (m.id !== input.milestoneId) return m;
              const nextPhotos = input.newPhotoCaption?.trim()
                ? [
                    ...m.photos,
                    {
                      id: `PH-${Date.now()}`,
                      caption: input.newPhotoCaption.trim(),
                      capturedAt: stamp,
                      tag: "Ảnh hiện trường (Demo)",
                    },
                  ]
                : m.photos;
              return {
                ...m,
                status: input.status,
                completedAt: input.status === "HOAN_THANH" ? stamp : m.completedAt,
                guideNote: input.guideNote.trim(),
                extraIssueNote: input.extraIssueNote?.trim() || undefined,
                photos: nextPhotos,
              };
            }),
          };
        })
      );

      pushToast(
        "Đã lưu tiến độ hiện trường (Demo)",
        `Cập nhật mốc tiến độ cho đoàn ${input.departureId} lúc ${stamp}.`,
        "SUCCESS"
      );
    },
    [pushToast]
  );

  const createIncidentReport = useCallback(
    (input: CreateGuideIncidentInput): GuideIncidentReport | null => {
      const departure = departures.find((d) => d.id === input.departureId);
      if (!departure) return null;

      const nextNumber = 43 + incidents.length;
      const stamp = formatNowShort();
      const created: GuideIncidentReport = {
        id: `INC-${Date.now()}`,
        code: `INC-2026-0${nextNumber}`,
        departureId: departure.id,
        departureCode: departure.departureCode,
        tourName: departure.tourName,
        category: input.category,
        severity: input.severity,
        occurredAt: input.occurredAt.trim() || stamp,
        location: input.location.trim(),
        description: input.description.trim(),
        immediateAction: input.immediateAction.trim(),
        status: "MOI_BAO_CAO",
        managerFeedback: "Đã gửi tín hiệu tới Quản lý tổng & Ban Điều hành (mô phỏng).",
        photos: input.photos,
        reportedAt: stamp,
      };

      setIncidents((prev) => [created, ...prev]);
      setNotifications((prev) => [
        {
          id: `NTF-${Date.now()}`,
          timeLabel: "Vừa xong",
          title: `Đã gửi báo cáo sự cố #${created.code}`,
          body: `${departure.departureCode} — Đang chờ Quản lý tổng tiếp nhận xử lý.`,
          tone: input.severity === "NGHIEM_TRONG" ? "ERROR" : "WARNING",
          href: "/guide/incidents",
          isRead: false,
        },
        ...prev,
      ]);

      pushToast(
        `Đã gửi báo cáo sự cố #${created.code} (Demo)`,
        `Thông báo đã chuyển tới Ban Điều hành cho đợt ${departure.departureCode}.`,
        input.severity === "NGHIEM_TRONG" ? "ERROR" : "WARNING"
      );

      return created;
    },
    [departures, incidents.length, pushToast]
  );

  const unreadNotificationsCount = useMemo(
    () => notifications.filter((n) => !n.isRead).length,
    [notifications]
  );

  const value = useMemo<GuideContextValue>(
    () => ({
      profile: MOCK_GUIDE_PROFILE,
      departures,
      tasks,
      incidents,
      notifications,
      toasts,
      unreadNotificationsCount,
      pushToast,
      dismissToast,
      markAllNotificationsRead,
      markNotificationRead,
      toggleTaskDone,
      confirmAssignment,
      togglePassengerCheckIn,
      checkInAllPassengers,
      updateMilestoneProgress,
      createIncidentReport,
    }),
    [
      departures,
      tasks,
      incidents,
      notifications,
      toasts,
      unreadNotificationsCount,
      pushToast,
      dismissToast,
      markAllNotificationsRead,
      markNotificationRead,
      toggleTaskDone,
      confirmAssignment,
      togglePassengerCheckIn,
      checkInAllPassengers,
      updateMilestoneProgress,
      createIncidentReport,
    ]
  );

  return <GuideContext.Provider value={value}>{children}</GuideContext.Provider>;
}

export function useGuideContext(): GuideContextValue {
  const ctx = useContext(GuideContext);
  if (!ctx) {
    throw new Error("useGuideContext must be used inside GuideProvider");
  }
  return ctx;
}
