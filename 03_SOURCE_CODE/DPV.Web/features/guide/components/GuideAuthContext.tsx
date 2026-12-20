"use client";

import { createContext, useContext } from "react";
import type {
  OfficialRoleCode,
  RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

export interface GuideAuthContextValue {
  accessToken: string;
  workspace: RoleWorkspaceAccessResponse;
  validRoles: OfficialRoleCode[];
  logout: () => void;
  reportForbidden: (message?: string) => void;
}

const GuideAuthContext = createContext<GuideAuthContextValue | null>(null);

export const GuideAuthProvider = GuideAuthContext.Provider;

export function useGuideAuth(): GuideAuthContextValue {
  const ctx = useContext(GuideAuthContext);
  if (!ctx) {
    throw new Error("useGuideAuth must be used inside GuidePortalShell.");
  }
  return ctx;
}
