"use client";

import { useEffect, useState, type ChangeEvent, type FormEvent } from "react";
import { AuthApiError } from "@/lib/api/auth-client";
import { useAdminCatalogs } from "../hooks/useAdminDashboard";
import {
  createAdminCountry,
  createAdminPlace,
  deleteAdminCountry,
  deleteAdminPlace,
  fetchAdminCatalog,
  fetchPublicDestinations,
  updateAdminCountry,
  updateAdminPlace,
  type PublicDestinationsCatalog,
} from "../services/admin-dashboard.service";
import { uploadAdminTourImage } from "../services/admin-tours.service";
import {
  ADMIN_CATALOG_TABS,
  type AdminCatalogItem,
} from "../types/admin-dashboard.types";
import { useAdminAuth } from "./AdminAuthContext";

interface EditorState {
  kind: "country" | "place";
  id: string | null;
  code: string;
  name: string;
  provinceId: string;
  address: string;
  description: string;
  bannerImageUrl: string;
}

export function AdminCatalogsView() {
  const { accessToken, reportForbidden } = useAdminAuth();
  const vm = useAdminCatalogs(accessToken, reportForbidden);

  const [publicDest, setPublicDest] = useState<PublicDestinationsCatalog | null>(null);
  const [provinces, setProvinces] = useState<AdminCatalogItem[]>([]);
  const [editor, setEditor] = useState<EditorState | null>(null);
  const [saving, setSaving] = useState(false);
  const [uploading, setUploading] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionNotice, setActionNotice] = useState<string | null>(null);

  const currentTab =
    ADMIN_CATALOG_TABS.find((t) => t.type === vm.catalogType) ??
    ADMIN_CATALOG_TABS[0];

  const isEditableTab = vm.catalogType === "countries" || vm.catalogType === "places";

  const refreshPublicDestinations = () => {
    void fetchPublicDestinations()
      .then((data) => setPublicDest(data))
      .catch(() => {});
  };

  useEffect(() => {
    refreshPublicDestinations();
    if (!accessToken) return;
    void fetchAdminCatalog(accessToken, "provinces", { page: 1, pageSize: 100 })
      .then((res) => setProvinces(res.items))
      .catch(() => {});
  }, [accessToken]);

  const getBannerForItem = (item: AdminCatalogItem): string | null => {
    if (!publicDest) return null;
    if (vm.catalogType === "countries") {
      return publicDest.countries.find((c) => c.id === item.id)?.bannerImageUrl ?? null;
    }
    if (vm.catalogType === "places") {
      return publicDest.places.find((p) => p.id === item.id)?.bannerImageUrl ?? null;
    }
    return null;
  };

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault();
    vm.applySearch();
  };

  const openCreateModal = () => {
    setActionError(null);
    setActionNotice(null);
    if (vm.catalogType === "countries") {
      setEditor({
        kind: "country",
        id: null,
        code: "",
        name: "",
        provinceId: "",
        address: "",
        description: "",
        bannerImageUrl: "",
      });
    } else if (vm.catalogType === "places") {
      setEditor({
        kind: "place",
        id: null,
        code: "",
        name: "",
        provinceId: provinces[0]?.id ?? "",
        address: "",
        description: "",
        bannerImageUrl: "",
      });
    }
  };

  const openEditModal = (item: AdminCatalogItem) => {
    setActionError(null);
    setActionNotice(null);
    const banner = getBannerForItem(item) ?? "";
    if (vm.catalogType === "countries") {
      const pub = publicDest?.countries.find((c) => c.id === item.id);
      setEditor({
        kind: "country",
        id: item.id,
        code: item.code ?? "",
        name: item.name,
        provinceId: "",
        address: "",
        description: pub?.description ?? item.description ?? "",
        bannerImageUrl: banner,
      });
    } else if (vm.catalogType === "places") {
      const pub = publicDest?.places.find((p) => p.id === item.id);
      setEditor({
        kind: "place",
        id: item.id,
        code: "",
        name: item.name,
        provinceId: item.parentId ?? provinces[0]?.id ?? "",
        address: item.address ?? "",
        description: pub?.description ?? item.description ?? "",
        bannerImageUrl: banner,
      });
    }
  };

  const handleBannerUpload = async (e: ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file || !accessToken || !editor) return;
    setUploading(true);
    setActionError(null);
    try {
      const url = await uploadAdminTourImage(accessToken, file);
      setEditor({ ...editor, bannerImageUrl: url });
    } catch (err) {
      setActionError(err instanceof AuthApiError ? err.message : "Không thể tải ảnh nền lên.");
    } finally {
      setUploading(false);
      e.target.value = "";
    }
  };

  const handleSaveEditor = async (e: FormEvent) => {
    e.preventDefault();
    if (!accessToken || !editor) return;
    setSaving(true);
    setActionError(null);
    setActionNotice(null);
    try {
      if (editor.kind === "country") {
        const payload = {
          code: editor.code.trim().toUpperCase(),
          name: editor.name.trim(),
          description: editor.description.trim() || null,
          bannerImageUrl: editor.bannerImageUrl.trim() || null,
        };
        if (editor.id) {
          await updateAdminCountry(accessToken, editor.id, payload);
          setActionNotice(`Đã cập nhật quốc gia "${payload.name}".`);
        } else {
          await createAdminCountry(accessToken, payload);
          setActionNotice(`Đã thêm quốc gia "${payload.name}" vào hệ thống.`);
        }
      } else {
        const payload = {
          name: editor.name.trim(),
          provinceId: editor.provinceId || null,
          address: editor.address.trim() || null,
          description: editor.description.trim() || null,
          bannerImageUrl: editor.bannerImageUrl.trim() || null,
        };
        if (editor.id) {
          await updateAdminPlace(accessToken, editor.id, payload);
          setActionNotice(`Đã cập nhật địa điểm "${payload.name}".`);
        } else {
          await createAdminPlace(accessToken, payload);
          setActionNotice(`Đã thêm địa điểm "${payload.name}" vào hệ thống.`);
        }
      }
      setEditor(null);
      vm.reload();
      refreshPublicDestinations();
    } catch (err) {
      setActionError(err instanceof AuthApiError ? err.message : "Không thể lưu danh mục.");
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (item: AdminCatalogItem) => {
    if (!accessToken) return;
    const confirmed = window.confirm(`Xác nhận xóa "${item.name}" khỏi ${currentTab.collectionName}?`);
    if (!confirmed) return;
    setActionError(null);
    setActionNotice(null);
    try {
      if (vm.catalogType === "countries") {
        await deleteAdminCountry(accessToken, item.id);
      } else if (vm.catalogType === "places") {
        await deleteAdminPlace(accessToken, item.id);
      }
      setActionNotice(`Đã xóa "${item.name}".`);
      vm.reload();
      refreshPublicDestinations();
    } catch (err) {
      setActionError(err instanceof AuthApiError ? err.message : "Không thể xóa mục này.");
    }
  };

  const hasFilters = Boolean(vm.appliedSearch || vm.statusFilter);

  return (
    <div className="dpv-fade-up space-y-6">
      <div className="flex flex-wrap items-start justify-between gap-4">
        <div className="space-y-1">
          <p className="text-xs font-bold uppercase tracking-wider text-blue-600">
            ADM-05 • Quản trị 6 danh mục chuẩn Schema V2
          </p>
          <h2 className="text-2xl font-bold tracking-tight text-slate-900">
            Danh mục quốc gia, địa điểm & phân loại
          </h2>
          <p className="text-sm text-slate-600">
            Quản lý <strong>Quốc gia (QUOC_GIA)</strong> và <strong>Địa điểm (DIA_DIEM)</strong> kèm mô tả & ảnh nền banner để hiển thị tự động trên trang tìm kiếm tour khách hàng.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          {isEditableTab ? (
            <button
              type="button"
              onClick={openCreateModal}
              className="dpv-btn rounded-xl bg-gradient-to-r from-sky-600 to-blue-600 px-4 py-2 text-xs font-bold text-white shadow-sm hover:from-sky-500 hover:to-blue-500 cursor-pointer"
            >
              + Thêm {vm.catalogType === "countries" ? "quốc gia" : "địa điểm"}
            </button>
          ) : null}
          <button
            type="button"
            onClick={() => {
              vm.reload();
              refreshPublicDestinations();
            }}
            disabled={vm.loading}
            className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 disabled:opacity-50 cursor-pointer"
          >
            {vm.loading ? "Đang tải..." : "Làm mới"}
          </button>
        </div>
      </div>

      {actionNotice ? (
        <div className="rounded-xl border border-emerald-200 bg-emerald-50 px-4 py-3 text-sm font-medium text-emerald-800">
          {actionNotice}
        </div>
      ) : null}
      {actionError && !editor ? (
        <div className="rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm font-medium text-rose-700">
          {actionError}
        </div>
      ) : null}

      {/* Tabs */}
      <div className="flex flex-wrap gap-2">
        {ADMIN_CATALOG_TABS.map((tab) => {
          const active = tab.type === vm.catalogType;
          const editable = tab.type === "countries" || tab.type === "places";
          return (
            <button
              key={tab.type}
              type="button"
              onClick={() => {
                setActionError(null);
                setActionNotice(null);
                vm.selectTab(tab.type);
              }}
              className={`dpv-btn rounded-xl px-3.5 py-2 text-xs font-semibold cursor-pointer ${
                active
                  ? "bg-blue-600 text-white shadow-xs"
                  : "border border-slate-200 bg-white text-slate-700 hover:bg-slate-50"
              }`}
            >
              {tab.label}{" "}
              <span
                className={`ml-1 font-mono text-[10px] ${
                  active ? "text-blue-100" : "text-slate-400"
                }`}
              >
                ({tab.collectionName})
              </span>
              {editable ? (
                <span
                  className={`ml-1.5 rounded-full px-1.5 py-0.5 text-[9px] font-bold ${
                    active ? "bg-white/20 text-white" : "bg-sky-50 text-sky-700"
                  }`}
                >
                  CRUD
                </span>
              ) : null}
            </button>
          );
        })}
      </div>

      {/* Filter Bar */}
      <section className="rounded-2xl border border-slate-200 bg-white p-4 shadow-xs space-y-3">
        <form onSubmit={handleSubmit} className="grid grid-cols-1 md:grid-cols-12 gap-3">
          <div className="md:col-span-6">
            <input
              type="text"
              value={vm.searchInput}
              onChange={(e) => vm.setSearchInput(e.target.value)}
              placeholder={`Tìm trong ${currentTab.label} (${currentTab.collectionName})...`}
              maxLength={100}
              className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm text-slate-900 focus:border-blue-500 focus:outline-none focus:ring-2 focus:ring-blue-500/20"
            />
          </div>

          <div className="md:col-span-3">
            <select
              value={vm.statusFilter}
              onChange={(e) => vm.setStatusFilter(e.target.value)}
              className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm text-slate-800"
            >
              <option value="">Tất cả trạng thái</option>
              <option value="HOAT_DONG">HOAT_DONG</option>
              <option value="NGUNG_HOAT_DONG">NGUNG_HOAT_DONG</option>
            </select>
          </div>

          <div className="md:col-span-3 flex items-center gap-2">
            <button
              type="submit"
              className="dpv-btn flex-1 rounded-xl bg-blue-600 px-4 py-2 text-xs font-semibold text-white hover:bg-blue-700 cursor-pointer"
            >
              Tìm kiếm
            </button>
            {hasFilters ? (
              <button
                type="button"
                onClick={vm.resetFilters}
                className="dpv-btn rounded-xl border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-600 cursor-pointer"
              >
                Xóa lọc
              </button>
            ) : null}
          </div>
        </form>

        <div className="flex flex-wrap items-center justify-between gap-2 text-xs text-slate-500 border-t border-slate-100 pt-2.5">
          <span>
            Tổng bản ghi trong <strong>{currentTab.collectionName}</strong>:{" "}
            <strong className="text-slate-900">
              {vm.data ? vm.data.totalCount : "—"}
            </strong>
          </span>
          <code className="font-mono text-[11px]">
            /api/v1/admin/catalogs/{vm.catalogType}
          </code>
        </div>
      </section>

      {/* Catalog Table */}
      <section className="rounded-2xl border border-slate-200 bg-white shadow-xs overflow-hidden">
        {vm.error ? (
          <div className="p-8 text-center space-y-3">
            <p className="text-sm font-semibold text-red-700">{vm.error}</p>
            <button
              type="button"
              onClick={vm.reload}
              className="rounded-xl bg-slate-900 px-4 py-2 text-xs font-semibold text-white cursor-pointer"
            >
              Thử lại
            </button>
          </div>
        ) : vm.loading ? (
          <div className="p-6 space-y-3" aria-busy="true">
            {[1, 2, 3, 4].map((row) => (
              <div key={row} className="dpv-skeleton h-11 rounded-xl" />
            ))}
          </div>
        ) : !vm.data || vm.data.items.length === 0 ? (
          <div className="p-10 text-center space-y-2">
            <p className="text-sm font-semibold text-slate-700">
              Chưa có bản ghi nào trong {currentTab.collectionName}.
            </p>
            {isEditableTab ? (
              <button
                type="button"
                onClick={openCreateModal}
                className="dpv-btn mt-2 rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
              >
                + Tạo {vm.catalogType === "countries" ? "quốc gia" : "địa điểm"} đầu tiên
              </button>
            ) : null}
          </div>
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse text-sm">
                <thead>
                  <tr className="border-b border-slate-200 bg-slate-50/80 text-[11px] font-bold uppercase tracking-wider text-slate-500">
                    {isEditableTab ? <th className="px-4 py-3">Banner</th> : null}
                    <th className="px-5 py-3">Mã</th>
                    <th className="px-4 py-3">Tên danh mục</th>
                    <th className="px-4 py-3">Thuộc / Phân loại</th>
                    <th className="px-4 py-3">Mô tả / Địa chỉ</th>
                    <th className="px-5 py-3 text-right">Trạng thái</th>
                    {isEditableTab ? <th className="px-5 py-3 text-right">Thao tác</th> : null}
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {vm.data.items.map((item) => {
                    const bannerUrl = isEditableTab ? getBannerForItem(item) : null;
                    return (
                      <tr key={item.id} className="dpv-row-hover">
                        {isEditableTab ? (
                          <td className="px-4 py-3">
                            {bannerUrl ? (
                              // eslint-disable-next-line @next/next/no-img-element
                              <img
                                src={bannerUrl}
                                alt={item.name}
                                className="h-10 w-16 rounded-lg object-cover border border-slate-200"
                              />
                            ) : (
                              <div className="flex h-10 w-16 items-center justify-center rounded-lg border border-dashed border-slate-200 bg-slate-50 text-[10px] text-slate-400">
                                Chưa có
                              </div>
                            )}
                          </td>
                        ) : null}
                        <td className="px-5 py-3 font-mono text-xs font-semibold text-blue-700">
                          {item.code || "—"}
                        </td>
                        <td className="px-4 py-3 font-semibold text-slate-900">
                          {item.name}
                        </td>
                        <td className="px-4 py-3 text-xs text-slate-600">
                          {item.parentName || item.category || "—"}
                        </td>
                        <td className="px-4 py-3 text-xs text-slate-600 max-w-xs truncate">
                          {item.address
                            ? `${item.address}${item.description ? ` — ${item.description}` : ""}`
                            : item.description || "—"}
                        </td>
                        <td className="px-5 py-3 text-right">
                          <span
                            className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                              item.status === "HOAT_DONG"
                                ? "bg-emerald-100 text-emerald-800"
                                : "bg-slate-100 text-slate-700"
                            }`}
                          >
                            {item.status || "—"}
                          </span>
                        </td>
                        {isEditableTab ? (
                          <td className="px-5 py-3 text-right whitespace-nowrap">
                            <div className="inline-flex items-center gap-1.5">
                              <button
                                type="button"
                                onClick={() => openEditModal(item)}
                                className="rounded-lg border border-sky-200 bg-sky-50 px-2.5 py-1 text-xs font-semibold text-sky-700 hover:bg-sky-100 cursor-pointer"
                              >
                                Sửa
                              </button>
                              <button
                                type="button"
                                onClick={() => void handleDelete(item)}
                                className="rounded-lg border border-rose-200 bg-rose-50 px-2.5 py-1 text-xs font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                              >
                                Xóa
                              </button>
                            </div>
                          </td>
                        ) : null}
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>

            <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-200 bg-slate-50/70 px-5 py-3 text-xs text-slate-600">
              <span>
                Trang <strong>{vm.data.page}</strong> /{" "}
                <strong>{Math.max(1, vm.data.totalPages)}</strong> ({vm.data.totalCount} bản ghi)
              </span>
              <div className="flex items-center gap-2">
                <button
                  type="button"
                  disabled={vm.data.page <= 1}
                  onClick={() => vm.setPage(Math.max(1, vm.page - 1))}
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-40 cursor-pointer"
                >
                  Trang trước
                </button>
                <button
                  type="button"
                  disabled={vm.data.page >= vm.data.totalPages}
                  onClick={() => vm.setPage(vm.page + 1)}
                  className="dpv-btn rounded-lg border border-slate-300 bg-white px-3 py-1.5 font-semibold text-slate-700 hover:bg-slate-100 disabled:opacity-40 cursor-pointer"
                >
                  Trang sau
                </button>
              </div>
            </div>
          </>
        )}
      </section>

      {/* Country / Place CRUD Modal */}
      {editor ? (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-xs"
          onClick={() => setEditor(null)}
        >
          <div
            className="w-full max-w-xl rounded-2xl border border-slate-200 bg-white p-6 shadow-2xl space-y-4 max-h-[90vh] overflow-y-auto"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="text-xs font-bold uppercase tracking-wider text-sky-600">
                  {editor.kind === "country" ? "QUOC_GIA" : "DIA_DIEM"}
                </p>
                <h3 className="text-lg font-bold text-slate-900">
                  {editor.id ? "Chỉnh sửa" : "Thêm mới"}{" "}
                  {editor.kind === "country" ? "Quốc gia" : "Địa điểm du lịch"}
                </h3>
              </div>
              <button
                type="button"
                onClick={() => setEditor(null)}
                className="rounded-lg border border-slate-200 px-2.5 py-1 text-xs font-semibold text-slate-600 hover:bg-slate-50 cursor-pointer"
              >
                Đóng
              </button>
            </div>

            {actionError ? (
              <div className="rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-xs font-medium text-rose-700">
                {actionError}
              </div>
            ) : null}

            <form onSubmit={(e) => void handleSaveEditor(e)} className="space-y-4">
              {editor.kind === "country" ? (
                <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Mã quốc gia *
                    </label>
                    <input
                      type="text"
                      required
                      disabled={Boolean(editor.id)}
                      value={editor.code}
                      onChange={(e) => setEditor({ ...editor, code: e.target.value.toUpperCase() })}
                      placeholder="VD: SG, JP, CN"
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm font-mono uppercase disabled:bg-slate-100"
                    />
                  </div>
                  <div className="sm:col-span-2">
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Tên quốc gia *
                    </label>
                    <input
                      type="text"
                      required
                      value={editor.name}
                      onChange={(e) => setEditor({ ...editor, name: e.target.value })}
                      placeholder="VD: Singapore, Nhật Bản, Trung Quốc..."
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                </div>
              ) : (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Tên địa điểm *
                    </label>
                    <input
                      type="text"
                      required
                      value={editor.name}
                      onChange={(e) => setEditor({ ...editor, name: e.target.value })}
                      placeholder="VD: Vịnh Hạ Long, Trương Gia Giới..."
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Tỉnh / Thành phố
                    </label>
                    <select
                      value={editor.provinceId}
                      onChange={(e) => setEditor({ ...editor, provinceId: e.target.value })}
                      className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    >
                      <option value="">— Tự động / Mặc định —</option>
                      {provinces.map((p) => (
                        <option key={p.id} value={p.id}>
                          {p.name}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="sm:col-span-2">
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Địa chỉ / Khu vực
                    </label>
                    <input
                      type="text"
                      value={editor.address}
                      onChange={(e) => setEditor({ ...editor, address: e.target.value })}
                      placeholder="VD: Tỉnh Hồ Nam, Trung Quốc"
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                </div>
              )}

              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">
                  Giới thiệu ngắn (hiển thị trên Banner trang tìm kiếm tour khách hàng)
                </label>
                <textarea
                  rows={3}
                  value={editor.description}
                  onChange={(e) => setEditor({ ...editor, description: e.target.value })}
                  placeholder="Mô tả nổi bật về quốc gia hoặc điểm đến du lịch này..."
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                />
              </div>

              <div className="space-y-2">
                <label className="block text-xs font-semibold text-slate-700">
                  Ảnh nền Banner quảng cáo
                </label>
                <div className="flex flex-wrap items-center gap-2">
                  <input
                    type="text"
                    value={editor.bannerImageUrl}
                    onChange={(e) => setEditor({ ...editor, bannerImageUrl: e.target.value })}
                    placeholder="https://... hoặc tải ảnh từ máy"
                    className="flex-1 min-w-[200px] rounded-xl border border-slate-300 px-3 py-2 text-xs"
                  />
                  <label className="inline-flex items-center gap-1.5 rounded-xl border border-sky-200 bg-sky-50 px-3 py-2 text-xs font-semibold text-sky-700 hover:bg-sky-100 cursor-pointer">
                    <span>{uploading ? "Đang tải..." : "Tải ảnh lên"}</span>
                    <input
                      type="file"
                      accept="image/*"
                      disabled={uploading}
                      onChange={(e) => void handleBannerUpload(e)}
                      className="hidden"
                    />
                  </label>
                </div>
                {editor.bannerImageUrl ? (
                  <div className="relative mt-2 overflow-hidden rounded-xl border border-slate-200">
                    {/* eslint-disable-next-line @next/next/no-img-element */}
                    <img
                      src={editor.bannerImageUrl}
                      alt="Banner preview"
                      className="h-36 w-full object-cover"
                    />
                  </div>
                ) : null}
              </div>

              <div className="flex items-center justify-end gap-2 pt-2 border-t border-slate-100">
                <button
                  type="button"
                  onClick={() => setEditor(null)}
                  className="rounded-xl border border-slate-300 px-4 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                >
                  Hủy
                </button>
                <button
                  type="submit"
                  disabled={saving || uploading}
                  className="dpv-btn rounded-xl bg-blue-600 px-5 py-2 text-xs font-bold text-white hover:bg-blue-700 disabled:opacity-50 cursor-pointer"
                >
                  {saving ? "Đang lưu..." : editor.id ? "Lưu thay đổi" : "Tạo mới"}
                </button>
              </div>
            </form>
          </div>
        </div>
      ) : null}
    </div>
  );
}
