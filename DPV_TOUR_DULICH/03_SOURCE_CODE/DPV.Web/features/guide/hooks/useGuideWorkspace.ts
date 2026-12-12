"use client";

import { useMemo } from "react";
import { useGuideContext } from "../components/GuideContext";
import type { GuideAssignedDeparture } from "../types/guide.types";

export function calculateDepartureProgress(departure: GuideAssignedDeparture): {
  completed: number;
  total: number;
  percent: number;
} {
  const total = departure.milestones.length;
  const completed = departure.milestones.filter((m) => m.status === "HOAN_THANH").length;
  const percent = total === 0 ? 0 : Math.round((completed / total) * 100);
  return { completed, total, percent };
}

export function useGuideWorkspace() {
  const context = useGuideContext();

  const activeDeparture = useMemo(
    () =>
      context.departures.find((d) => d.executionStatus === "DANG_DI") ??
      context.departures[0],
    [context.departures]
  );

  const upcomingDepartures = useMemo(
    () => context.departures.filter((d) => d.executionStatus === "MO_DANG_KY"),
    [context.departures]
  );

  const openIncidents = useMemo(
    () => context.incidents.filter((i) => i.status !== "DA_GIAI_QUYET"),
    [context.incidents]
  );

  const pendingTasks = useMemo(
    () => context.tasks.filter((t) => !t.isDone),
    [context.tasks]
  );

  return {
    ...context,
    activeDeparture,
    upcomingDepartures,
    openIncidents,
    pendingTasks,
  };
}
