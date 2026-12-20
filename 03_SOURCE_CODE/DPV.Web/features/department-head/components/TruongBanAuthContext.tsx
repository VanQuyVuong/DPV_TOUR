"use client";

import { createContext, useContext } from "react";
import type {
  OfficialRoleCode,
  RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

export interface TruongBanAuthContextValue {
  accessToken: string;
  workspace: RoleWorkspaceAccessResponse;
  validRoles: OfficialRoleCode[];
  logout: () => void;
  reportForbidden: (message?: string) => void;
}

const TruongBanAuthContext = createContext<TruongBanAuthContextValue | null>(null);

export const TruongBanAuthProvider = TruongBanAuthContext.Provider;

export function useTruongBanAuth(): TruongBanAuthContextValue {
  const ctx = useContext(TruongBanAuthContext);
  if (!ctx) {
    throw new Error("useTruongBanAuth must be used inside TruongBanShell.");
  }
  return ctx;
}
