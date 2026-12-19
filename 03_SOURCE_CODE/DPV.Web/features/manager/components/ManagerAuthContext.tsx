"use client";

import { createContext, useContext } from "react";
import type { OfficialRoleCode, RoleWorkspaceAccessResponse } from "@/lib/api/auth-client";

export interface ManagerAuthContextValue {
  accessToken: string;
  workspace: RoleWorkspaceAccessResponse;
  validRoles: OfficialRoleCode[];
  logout: () => void;
  reportForbidden: (message?: string) => void;
}

const ManagerAuthContext = createContext<ManagerAuthContextValue | null>(null);

export const ManagerAuthProvider = ManagerAuthContext.Provider;

export function useManagerAuth(): ManagerAuthContextValue {
  const ctx = useContext(ManagerAuthContext);
  if (!ctx) {
    throw new Error("useManagerAuth must be used inside ManagerShell.");
  }
  return ctx;
}
