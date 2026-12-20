"use client";

import { useState, type FormEvent } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { createAdminRole, updateAdminRole } from "../services/admin-roles.service";
import type { AdminRoleCatalogItem } from "../types/admin-roles.types";

interface Props {
  open: boolean;
  accessToken: string;
  editTarget: AdminRoleCatalogItem | null;
  onClose: () => void;
  onSaved: () => void;
}

export function AdminRoleCrudModal({
  open,
  accessToken,
  editTarget,
  onClose,
  onSaved,
}: Props) {
  const { showToast } = useToast();
  const isEdit = Boolean(editTarget);

  const [roleCode, setRoleCode] = useState(editTarget?.roleCode ?? "");
  const [roleName, setRoleName] = useState(editTarget?.roleName ?? "");
  const [description, setDescription] = useState(editTarget?.description ?? "");
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  if (!open) return null;

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      if (isEdit && editTarget) {
        const res = await updateAdminRole(accessToken, editTarget.roleId, {
          roleName: roleName.trim(),
          description: description.trim() || null,
        });
        showToast({ variant: "success", title: res.message || "Đã cập nhật vai trò." });
      } else {
        const res = await createAdminRole(accessToken, {
          roleCode: roleCode.trim().toUpperCase(),
          roleName: roleName.trim(),
          description: description.trim() || null,
        });
        showToast({ variant: "success", title: res.message || "Đã tạo vai trò mới." });
      }
      onSaved();
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Thao tác không thành công.");
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div
      className="dpv-fade-in fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-xs"
      role="dialog"
      aria-modal="true"
    >
      <div className="dpv-scale-in w-full max-w-md overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
          <div>
            <p className="text-xs font-bold uppercase tracking-wider text-blue-600">ADM-02</p>
            <h3 className="text-lg font-bold text-slate-900">
              {isEdit ? `Chỉnh sửa vai trò ${editTarget?.roleCode}` : "Thêm vai trò mới"}
            </h3>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
          >
            Đóng
          </button>
        </div>

        <form onSubmit={handleSubmit} className="space-y-4 px-6 py-5">
          {error ? (
            <div className="rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-xs font-medium text-rose-700">
              {error}
            </div>
          ) : null}

          {!isEdit ? (
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Mã vai trò (viết HOA, không dấu) *
              </label>
              <input
                type="text"
                required
                value={roleCode}
                onChange={(e) => setRoleCode(e.target.value.toUpperCase())}
                placeholder="VD: KE_TOAN hoặc CSKH"
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm font-mono"
              />
            </div>
          ) : null}

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">Tên vai trò *</label>
            <input
              type="text"
              required
              value={roleName}
              onChange={(e) => setRoleName(e.target.value)}
              placeholder="VD: Nhân viên chăm sóc khách hàng"
              className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">Mô tả</label>
            <textarea
              rows={3}
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              placeholder="Mô tả phạm vi nhiệm vụ của vai trò..."
              className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <button
              type="button"
              onClick={onClose}
              className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
            >
              Hủy
            </button>
            <button
              type="submit"
              disabled={submitting}
              className="dpv-btn rounded-xl bg-blue-600 px-5 py-2 text-xs font-bold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
            >
              {submitting ? "Đang lưu..." : isEdit ? "Lưu thay đổi" : "Tạo vai trò"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
