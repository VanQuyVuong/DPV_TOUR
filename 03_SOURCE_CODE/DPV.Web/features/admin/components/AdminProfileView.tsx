"use client";

import { AdminHeroBanner } from "./AdminHeroBanner";

import { useState, type FormEvent } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { useAdminProfile } from "../hooks/useAdminProfile";
import type {
  AdminSelfProfileResponse,
  UpdateAdminSelfProfileRequest,
} from "../types/admin-profile.types";
import { useAdminAuth } from "./AdminAuthContext";

function formatDateTime(iso: string | null | undefined): string {
  if (!iso) return "—";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "short",
    timeStyle: "short",
  }).format(d);
}

function toDateInputValue(iso: string | null | undefined): string {
  if (!iso) return "";
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return "";
  return d.toISOString().slice(0, 10);
}

interface ProfileEditFormProps {
  profile: AdminSelfProfileResponse;
  saving: boolean;
  saveError: string | null;
  onSave: (payload: UpdateAdminSelfProfileRequest) => Promise<boolean>;
}

function ProfileEditForm({ profile, saving, saveError, onSave }: ProfileEditFormProps) {
  const [phoneNumber, setPhoneNumber] = useState(profile.account.phoneNumber ?? "");
  const [fullName, setFullName] = useState(profile.staffProfile?.fullName ?? "");
  const [birthDate, setBirthDate] = useState(
    toDateInputValue(profile.staffProfile?.birthDateUtc)
  );
  const [gender, setGender] = useState(profile.staffProfile?.gender ?? "");
  const [address, setAddress] = useState(profile.staffProfile?.address ?? "");
  const [note, setNote] = useState(profile.staffProfile?.note ?? "");

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    const payload: UpdateAdminSelfProfileRequest = {
      phoneNumber: phoneNumber.trim(),
    };

    if (profile.staffProfile) {
      payload.fullName = fullName.trim();
      if (birthDate) {
        payload.birthDateUtc = new Date(`${birthDate}T00:00:00.000Z`).toISOString();
      } else if (profile.staffProfile.birthDateUtc) {
        payload.clearBirthDate = true;
      }
      payload.gender = gender.trim();
      payload.address = address.trim();
      payload.note = note.trim();
    }

    await onSave(payload);
  };

  return (
    <form
      onSubmit={(e) => void handleSubmit(e)}
      className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4"
    >
      <div>
        <h3 className="text-sm font-bold text-slate-900">
          Cập nhật thông tin liên hệ cá nhân
        </h3>
        <p className="text-xs text-slate-500 mt-0.5">
          Chỉ cho phép tự cập nhật số điện thoại (và thông tin hồ sơ nhân sự nếu đã liên kết). Mọi cập nhật đều ghi nhật ký UPDATE_ADMIN_PROFILE.
        </p>
      </div>

      {saveError ? (
        <div className="rounded-xl border border-red-200 bg-red-50 px-3.5 py-2.5 text-xs font-medium text-red-700">
          {saveError}
        </div>
      ) : null}

      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
        <div>
          <label className="block text-xs font-semibold text-slate-700 mb-1">
            Số điện thoại (TAI_KHOAN.so_dien_thoai)
          </label>
          <input
            type="text"
            value={phoneNumber}
            onChange={(e) => setPhoneNumber(e.target.value)}
            placeholder="VD: 0909123456 (để trống để xóa)"
            maxLength={20}
            className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
          />
        </div>

        {profile.staffProfile ? (
          <>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Họ và tên (HO_SO_NHAN_SU.ho_ten)
              </label>
              <input
                type="text"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                required
                maxLength={150}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Ngày sinh
              </label>
              <input
                type="date"
                value={birthDate}
                onChange={(e) => setBirthDate(e.target.value)}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900"
              />
            </div>

            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Giới tính
              </label>
              <input
                type="text"
                value={gender}
                onChange={(e) => setGender(e.target.value)}
                maxLength={30}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900"
              />
            </div>

            <div className="sm:col-span-2">
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Địa chỉ
              </label>
              <input
                type="text"
                value={address}
                onChange={(e) => setAddress(e.target.value)}
                maxLength={300}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900"
              />
            </div>

            <div className="sm:col-span-2">
              <label className="block text-xs font-semibold text-slate-700 mb-1">
                Ghi chú cá nhân
              </label>
              <textarea
                value={note}
                onChange={(e) => setNote(e.target.value)}
                maxLength={500}
                rows={2}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm text-slate-900"
              />
            </div>
          </>
        ) : null}
      </div>

      <div className="flex items-center justify-end pt-1">
        <button
          type="submit"
          disabled={saving}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 disabled:opacity-50 cursor-pointer"
        >
          {saving ? "Đang lưu..." : "Lưu thay đổi hồ sơ"}
        </button>
      </div>
    </form>
  );
}

export function AdminProfileView() {
  const { showToast } = useToast();
  const { accessToken, reportForbidden } = useAdminAuth();
  const vm = useAdminProfile(accessToken, reportForbidden);

  const handleSaveProfile = async (payload: UpdateAdminSelfProfileRequest) => {
    const ok = await vm.saveProfile(payload);
    if (ok) {
      showToast({
        variant: "success",
        title: "Đã cập nhật hồ sơ quản trị",
        description: "Thông tin cá nhân và nhật ký cập nhật đã được lưu.",
      });
    }
    return ok;
  };

  return (
    <div className="dpv-fade-up space-y-6">
      <AdminHeroBanner>
        <div className="relative overflow-hidden rounded-2xl border border-sky-200/80 bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 p-5 sm:p-6 text-white shadow-md shadow-sky-600/20">
          <div className="relative flex flex-wrap items-start justify-between gap-4">
            <div className="space-y-1 max-w-2xl">
              <p className="text-[11px] font-bold uppercase tracking-wider text-sky-100">
                ADM-04 • Hồ sơ bản thân (TAI_KHOAN • HO_SO_NHAN_SU) &amp; Tài khoản đặc quyền
              </p>
              <h2 className="text-2xl font-extrabold tracking-tight text-white">
                Hồ sơ quản trị &amp; chính sách tài khoản đặc quyền
              </h2>
              <p className="text-sm text-sky-100/95">
                Danh tính được xác định 100% từ JWT đã xác thực trên Backend; không nhận accountId từ phía trình duyệt.
              </p>
            </div>

            <button
              type="button"
              onClick={vm.reload}
              disabled={vm.loading}
              className="dpv-btn rounded-xl border border-white/30 bg-white/15 px-4 py-2 text-xs font-bold text-white backdrop-blur-xs hover:bg-white/25 disabled:opacity-50 cursor-pointer"
            >
              {vm.loading ? "Đang tải..." : "↻ Làm mới"}
            </button>
          </div>
        </div>
      </AdminHeroBanner>

      {vm.banner ? (
        <div className="dpv-fade-in flex items-start justify-between gap-4 rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
          <p className="font-medium break-words">{vm.banner.text}</p>
          <button
            type="button"
            onClick={vm.dismissBanner}
            className="shrink-0 text-xs font-bold underline cursor-pointer"
          >
            Đóng
          </button>
        </div>
      ) : null}

      {vm.loadError ? (
        <div className="rounded-2xl border border-red-200 bg-red-50 p-6 text-center space-y-3">
          <p className="text-sm font-semibold text-red-700">{vm.loadError}</p>
          <button
            type="button"
            onClick={vm.reload}
            className="rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white cursor-pointer"
          >
            Thử lại
          </button>
        </div>
      ) : vm.loading || !vm.profile ? (
        <div className="rounded-2xl border border-slate-200 bg-white p-10 text-center space-y-2">
          <div className="mx-auto h-7 w-7 animate-spin rounded-full border-2 border-slate-200 border-t-blue-600" />
          <p className="text-sm text-slate-500">Đang tải hồ sơ quản trị...</p>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            {/* Account Summary */}
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
              <div className="flex items-center justify-between">
                <h3 className="text-sm font-bold text-slate-900">
                  Tài khoản quản trị (TAI_KHOAN)
                </h3>
                <span className="rounded-full bg-emerald-100 px-2.5 py-0.5 text-xs font-semibold text-emerald-800">
                  {vm.profile.account.status}
                </span>
              </div>

              <dl className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">Tên đăng nhập (Cố định)</dt>
                  <dd className="font-bold text-slate-900 mt-0.5">
                    {vm.profile.account.username}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">Email (Cố định)</dt>
                  <dd className="font-semibold text-slate-900 break-all mt-0.5">
                    {vm.profile.account.email}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">Số điện thoại</dt>
                  <dd className="font-semibold text-slate-900 mt-0.5">
                    {vm.profile.account.phoneNumber || "Chưa cập nhật"}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">Đăng nhập gần nhất</dt>
                  <dd className="font-semibold text-slate-900 mt-0.5">
                    {formatDateTime(vm.profile.account.lastLoginAtUtc)}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">Ngày tạo</dt>
                  <dd className="font-medium text-slate-800 mt-0.5">
                    {formatDateTime(vm.profile.account.createdAtUtc)}
                  </dd>
                </div>
                <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                  <dt className="text-slate-500">Cập nhật gần nhất</dt>
                  <dd className="font-medium text-slate-800 mt-0.5">
                    {formatDateTime(vm.profile.account.updatedAtUtc)}
                  </dd>
                </div>
              </dl>

              <div className="space-y-2 pt-1">
                <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
                  Vai trò hiệu lực
                </p>
                <div className="flex flex-wrap gap-2">
                  {vm.profile.activeRoles.map((r) => (
                    <span
                      key={r.roleCode}
                      className="inline-flex items-center gap-1.5 rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1 text-xs font-bold text-blue-700"
                    >
                      <span>{r.roleCode}</span>
                      <span className="font-normal text-blue-600">({r.roleName})</span>
                    </span>
                  ))}
                </div>
              </div>
            </section>

            {/* Linked Staff Profile */}
            <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
              <h3 className="text-sm font-bold text-slate-900">
                Hồ sơ nhân sự liên kết (HO_SO_NHAN_SU)
              </h3>
              {!vm.profile.staffProfile ? (
                <div className="rounded-xl border border-dashed border-slate-300 bg-slate-50/80 p-5 space-y-2">
                  <p className="text-sm font-semibold text-slate-700">
                    Chưa có bản ghi HO_SO_NHAN_SU liên kết
                  </p>
                  <p className="text-xs text-slate-600 leading-relaxed">
                    Theo Schema V2 chính thức, không tạo collection <code className="font-mono">admin_profiles</code> riêng. Các tài khoản quản trị khởi tạo qua seed/CLI mặc định chỉ có bản ghi trong <code className="font-mono">TAI_KHOAN</code> và <code className="font-mono">TAI_KHOAN_VAI_TRO</code>. Bạn vẫn có thể cập nhật số điện thoại tài khoản bên dưới.
                  </p>
                </div>
              ) : (
                <dl className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
                  <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                    <dt className="text-slate-500">Mã nhân sự</dt>
                    <dd className="font-bold text-slate-900 mt-0.5">
                      {vm.profile.staffProfile.staffCode}
                    </dd>
                  </div>
                  <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                    <dt className="text-slate-500">Họ và tên</dt>
                    <dd className="font-bold text-slate-900 mt-0.5">
                      {vm.profile.staffProfile.fullName}
                    </dd>
                  </div>
                  <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                    <dt className="text-slate-500">Ngày sinh / Giới tính</dt>
                    <dd className="font-medium text-slate-800 mt-0.5">
                      {formatDateTime(vm.profile.staffProfile.birthDateUtc)} •{" "}
                      {vm.profile.staffProfile.gender || "—"}
                    </dd>
                  </div>
                  <div className="rounded-xl bg-slate-50 border border-slate-200 p-3">
                    <dt className="text-slate-500">Trạng thái nhân sự</dt>
                    <dd className="font-semibold text-slate-900 mt-0.5">
                      {vm.profile.staffProfile.status}
                    </dd>
                  </div>
                  <div className="sm:col-span-2 rounded-xl bg-slate-50 border border-slate-200 p-3">
                    <dt className="text-slate-500">Địa chỉ</dt>
                    <dd className="font-medium text-slate-800 mt-0.5">
                      {vm.profile.staffProfile.address || "—"}
                    </dd>
                  </div>
                </dl>
              )}
            </section>
          </div>

          {/* Safe Self-Update Form */}
          <ProfileEditForm
            key={`${vm.profile.account.updatedAtUtc}-${vm.profile.staffProfile?.staffProfileId ?? "none"}`}
            profile={vm.profile}
            saving={vm.saving}
            saveError={vm.saveError}
            onSave={handleSaveProfile}
          />

          {/* Privileged Provisioning Policy */}
          <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-xs space-y-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <div>
                <h3 className="text-sm font-bold text-slate-900">
                  Quy trình cấp phát tài khoản đặc quyền (Kiểm soát chặt)
                </h3>
                <p className="text-xs text-slate-500">
                  Tài khoản đặc quyền không được tạo qua đăng ký công khai và không mở API tạo trực tiếp trên Web trong phạm vi Mini Web.
                </p>
              </div>
              <span className="rounded-full border border-amber-200 bg-amber-50 px-3 py-1 text-xs font-bold text-amber-800">
                Web Privileged Create: TẮT
              </span>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-3 text-xs">
              <div className="rounded-xl border border-slate-200 bg-slate-50 p-3.5 space-y-1">
                <p className="font-bold text-slate-700">Đăng ký công khai (/auth/register)</p>
                <p className="text-slate-600">
                  Chỉ cấp vai trò:{" "}
                  <strong className="text-slate-900">
                    {vm.profile.privilegedPolicy.publicSignupAllowedRoles.join(", ")}
                  </strong>{" "}
                  (gán phía Backend sau xác minh Email OTP).
                </p>
              </div>
              <div className="rounded-xl border border-slate-200 bg-slate-50 p-3.5 space-y-1">
                <p className="font-bold text-slate-700">
                  Cơ chế bootstrap tài khoản quản trị ({vm.profile.privilegedPolicy.privilegedBootstrapMethod})
                </p>
                <p className="font-mono text-[11px] text-slate-700 break-words">
                  {vm.profile.privilegedPolicy.bootstrapCommandHint}
                </p>
              </div>
            </div>

            <div className="space-y-2">
              <p className="text-xs font-bold uppercase tracking-wider text-slate-500">
                Thống kê tài khoản nội bộ đang hoạt động (Số liệu thật MongoDB)
              </p>
              <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
                {vm.profile.privilegedPolicy.internalRoleCounts.map((item) => (
                  <div
                    key={item.roleCode}
                    className="rounded-xl border border-slate-200 bg-slate-50/70 p-3.5"
                  >
                    <p className="text-[11px] font-bold text-blue-700">{item.roleCode}</p>
                    <p className="text-xs text-slate-500 truncate">{item.roleName}</p>
                    <p className="text-2xl font-extrabold text-slate-900 mt-1">
                      {item.activeAccountCount}
                    </p>
                  </div>
                ))}
              </div>
            </div>
          </section>
        </>
      )}
    </div>
  );
}
