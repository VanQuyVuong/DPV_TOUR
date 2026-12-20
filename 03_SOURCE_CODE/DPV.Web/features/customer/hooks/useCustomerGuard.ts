"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import {
  clearAuthSession,
  fetchRoleWorkspaceAccess,
  getStoredAccessToken,
  type RoleWorkspaceAccessResponse,
} from "@/lib/api/auth-client";

export interface CustomerGuardState {
  loading: boolean;
  error: string | null;
  workspace: RoleWorkspaceAccessResponse | null;
}

export function useCustomerGuard(): CustomerGuardState {
  const router = useRouter();
  const [state, setState] = useState<CustomerGuardState>({
    loading: true,
    error: null,
    workspace: null,
  });

  useEffect(() => {
    let active = true;
    const token = getStoredAccessToken();
    if (!token) {
      router.replace("/auth/login");
      return;
    }

    fetchRoleWorkspaceAccess("KHACH_HANG", token)
      .then((workspace) => {
        if (active) setState({ loading: false, error: null, workspace });
      })
      .catch((err: unknown) => {
        if (!active) return;
        const msg = err instanceof Error ? err.message : "Không có quyền truy cập phân hệ Khách hàng.";
        if (msg.includes("hết hạn") || msg.includes("401")) {
          clearAuthSession();
          router.replace("/auth/login");
          return;
        }
        setState({ loading: false, error: msg, workspace: null });
      });

    return () => {
      active = false;
    };
  }, [router]);

  return state;
}
