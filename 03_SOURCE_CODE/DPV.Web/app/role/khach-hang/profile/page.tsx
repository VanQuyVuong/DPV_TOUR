"use client";

import { useEffect, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import {
  fetchCustomerProfileApi,
  updateCustomerProfileApi,
} from "@/features/customer/services/customer-api.service";
import type { CustomerProfileDto } from "@/features/customer/types/customer-api.types";

export default function KhachHangProfilePage() {
  const { showToast } = useToast();
  const [profile, setProfile] = useState<CustomerProfileDto | null>(null);
  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [address, setAddress] = useState("");
  const [nationality, setNationality] = useState("");
  const [gender, setGender] = useState("");
  const [dateOfBirth, setDateOfBirth] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [savedMsg, setSavedMsg] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    fetchCustomerProfileApi()
      .then((p) => {
        if (!active) return;
        setProfile(p);
        setFullName(p.fullName);
        setPhone(p.phone ?? "");
        setAddress(p.address ?? "");
        setNationality(p.nationality ?? "");
        setGender(p.gender ?? "");
        setDateOfBirth(p.dateOfBirthUtc ? p.dateOfBirthUtc.slice(0, 10) : "");
      })
      .catch((err: unknown) => {
        if (active) setError(err instanceof Error ? err.message : "Không thể tải hồ sơ cá nhân.");
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, []);

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    setSaving(true);
    setError(null);
    setSavedMsg(null);
    try {
      const updated = await updateCustomerProfileApi({
        fullName: fullName.trim(),
        phone: phone.trim() || null,
        address: address.trim() || null,
        nationality: nationality.trim() || null,
        gender: gender || null,
        dateOfBirthUtc: dateOfBirth ? new Date(dateOfBirth).toISOString() : null,
      });
      setProfile(updated);
      setSavedMsg("Đã cập nhật hồ sơ cá nhân thành công.");
      showToast({
        variant: "success",
        title: "Đã lưu hồ sơ cá nhân",
        description: `Mã khách hàng: ${updated.customerCode}`,
      });
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : "Không thể lưu hồ sơ.";
      setError(msg);
      showToast({ variant: "error", title: "Lưu hồ sơ thất bại", description: msg });
    } finally {
      setSaving(false);
    }
  }

  if (loading) return <div className="dpv-skeleton h-72 max-w-2xl rounded-2xl border border-slate-200" />;

  return (
    <div className="max-w-2xl space-y-5 dpv-fade-up">
      <div>
        <h1 className="text-2xl font-bold text-slate-900">Hồ sơ cá nhân</h1>
        {profile ? (
          <p className="text-sm text-emerald-700 font-semibold mt-1">Mã khách hàng: {profile.customerCode}</p>
        ) : null}
      </div>

      {error ? <div className="p-4 rounded-xl bg-red-50 text-red-700 text-sm">{error}</div> : null}
      {savedMsg ? <div className="p-4 rounded-xl bg-emerald-50 text-emerald-800 text-sm">{savedMsg}</div> : null}

      <form onSubmit={handleSave} className="bg-white rounded-xl border border-slate-200 p-6 space-y-4">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <div className="space-y-1">
            <label className="text-xs font-medium text-slate-600">Họ và tên *</label>
            <input
              required
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
            />
          </div>
          <div className="space-y-1">
            <label className="text-xs font-medium text-slate-600">Số điện thoại</label>
            <input
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
            />
          </div>
          <div className="space-y-1">
            <label className="text-xs font-medium text-slate-600">Ngày sinh</label>
            <input
              type="date"
              value={dateOfBirth}
              onChange={(e) => setDateOfBirth(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
            />
          </div>
          <div className="space-y-1">
            <label className="text-xs font-medium text-slate-600">Giới tính</label>
            <select
              value={gender}
              onChange={(e) => setGender(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
            >
              <option value="">-- Chọn --</option>
              <option value="NAM">Nam</option>
              <option value="NU">Nữ</option>
              <option value="KHAC">Khác</option>
            </select>
          </div>
          <div className="space-y-1">
            <label className="text-xs font-medium text-slate-600">Quốc tịch</label>
            <input
              value={nationality}
              onChange={(e) => setNationality(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
            />
          </div>
          <div className="space-y-1">
            <label className="text-xs font-medium text-slate-600">Địa chỉ</label>
            <input
              value={address}
              onChange={(e) => setAddress(e.target.value)}
              className="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm"
            />
          </div>
        </div>
        <div className="flex justify-end">
          <button
            type="submit"
            disabled={saving}
            className="dpv-btn px-5 py-2.5 rounded-xl bg-emerald-600 text-white text-sm font-semibold hover:bg-emerald-700 disabled:opacity-50"
          >
            {saving ? "Đang lưu..." : "Lưu hồ sơ"}
          </button>
        </div>
      </form>
    </div>
  );
}
