"use client";

import { createContext, useContext } from "react";
import type {
  OfficialRoleCode,
  RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

export interface AdminAuthContextValue {
  accessToken: string;
  workspace: RoleWorkspaceAccessResponse;
  validRoles: OfficialRoleCode[];
  logout: () => void;
  reportForbidden: (message?: string) => void;
}

const AdminAuthContext = createContext<AdminAuthContextValue | null>(null);

export const AdminAuthProvider = AdminAuthContext.Provider;

export function useAdminAuth(): AdminAuthContextValue {
  const ctx = useContext(AdminAuthContext);
  if (!ctx) {
    throw new Error("useAdminAuth must be used inside AdminShell.");
  }
  return ctx;
}
