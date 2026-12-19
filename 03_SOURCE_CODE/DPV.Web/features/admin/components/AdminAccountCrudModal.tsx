"use client";

import { useState, type FormEvent } from "react";
import { OFFICIAL_ROLE_CODES, OFFICIAL_ROLE_LABELS } from "@/lib/api/auth-client";
import { useToast } from "@/components/ui/DpvToast";
import {
  createAdminAccount,
  updateAdminAccount,
} from "../services/admin-accounts.service";
import type { AdminAccountSummary } from "../types/admin-accounts.types";

interface Props {
  open: boolean;
  accessToken: string;
  editTarget: AdminAccountSummary | null;
  onClose: () => void;
  onSaved: () => void;
}

export function AdminAccountCrudModal({
  open,
  accessToken,
  editTarget,
  onClose,
  onSaved,
}: Props) {
  const { showToast } = useToast();
  const isEdit = Boolean(editTarget);

  const [username, setUsername] = useState(editTarget?.username ?? "");
  const [email, setEmail] = useState(editTarget?.email ?? "");
  const [password, setPassword] = useState("");
  const [phoneNumber, setPhoneNumber] = useState(editTarget?.phoneNumber ?? "");
  const [fullName, setFullName] = useState(editTarget?.staffName ?? "");
  const [selectedRoles, setSelectedRoles] = useState<string[]>(
    editTarget?.roles?.length ? editTarget.roles : ["HDV"]
  );
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  if (!open) return null;

  const toggleRole = (code: string) => {
    setSelectedRoles((prev) =>
      prev.includes(code) ? prev.filter((r) => r !== code) : [...prev, code]
    );
  };

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError(null);
    setSubmitting(true);
    try {
      if (isEdit && editTarget) {
        const res = await updateAdminAccount(accessToken, editTarget.accountId, {
          email: email.trim(),
          phoneNumber: phoneNumber.trim() || null,
          newPassword: password.trim() || null,
          fullName: fullName.trim() || null,
        });
        showToast({ variant: "success", title: res.message || "Đã cập nhật tài khoản." });
      } else {
        if (selectedRoles.length === 0) {
          setError("Vui lòng chọn ít nhất một vai trò.");
          setSubmitting(false);
          return;
        }
        const res = await createAdminAccount(accessToken, {
          username: username.trim(),
          email: email.trim(),
          password,
          phoneNumber: phoneNumber.trim() || null,
          fullName: fullName.trim() || null,
          roleCodes: selectedRoles,
        });
        showToast({ variant: "success", title: res.message || "Đã tạo tài khoản mới." });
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
      <div className="dpv-scale-in w-full max-w-lg overflow-hidden rounded-2xl border border-slate-200 bg-white shadow-2xl">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
          <div>
            <p className="text-xs font-bold uppercase tracking-wider text-blue-600">ADM-01</p>
            <h3 className="text-lg font-bold text-slate-900">
              {isEdit ? `Chỉnh sửa tài khoản ${editTarget?.username}` : "Thêm tài khoản mới"}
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
                Tên đăng nhập *
              </label>
              <input
                type="text"
                required
                value={username}
                onChange={(e) => setUsername(e.target.value)}
                placeholder="vd: nv_minh_anh"
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
          ) : null}

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">Email *</label>
            <input
              type="email"
              required
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="name@dpv-tour.local"
              className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700 mb-1">
              {isEdit ? "Đổi mật khẩu mới (để trống nếu giữ nguyên)" : "Mật khẩu *"}
            </label>
            <input
              type="password"
              required={!isEdit}
              minLength={6}
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder={isEdit ? "•••••••• (tùy chọn)" : "Tối thiểu 6 ký tự"}
              className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
            />
          </div>

          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Số điện thoại</label>
              <input
                type="text"
                value={phoneNumber}
                onChange={(e) => setPhoneNumber(e.target.value)}
                placeholder="0901234567"
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Họ tên nhân sự (nếu là nội bộ)
              </label>
              <input
                type="text"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                placeholder="Nguyễn Minh Anh"
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
              />
            </div>
          </div>

          {!isEdit ? (
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1.5">
                Vai trò ban đầu *
              </label>
              <div className="flex flex-wrap gap-2">
                {OFFICIAL_ROLE_CODES.map((code) => {
                  const checked = selectedRoles.includes(code);
                  return (
                    <button
                      key={code}
                      type="button"
                      onClick={() => toggleRole(code)}
                      className={`rounded-xl border px-3 py-1.5 text-xs font-semibold transition cursor-pointer ${
                        checked
                          ? "border-blue-600 bg-blue-600 text-white"
                          : "border-slate-300 bg-white text-slate-700 hover:bg-slate-50"
                      }`}
                    >
                      {OFFICIAL_ROLE_LABELS[code]} ({code})
                    </button>
                  );
                })}
              </div>
            </div>
          ) : null}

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
              {submitting ? "Đang lưu..." : isEdit ? "Lưu thay đổi" : "Tạo tài khoản"}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
