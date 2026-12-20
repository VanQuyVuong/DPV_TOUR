"use client";

import { AdminHeroBanner } from "./AdminHeroBanner";

import { useEffect, useMemo, useState, type ChangeEvent, type FormEvent } from "react";
import { DpvConfirmDialog } from "@/components/ui/DpvConfirmDialog";
import { RowActionMenu } from "@/components/ui/RowActionMenu";
import { AuthApiError } from "@/lib/api/auth-client";
import { useAdminCatalogs } from "../hooks/useAdminDashboard";
import {
  createAdminCatalogRecord,
  deleteAdminCatalogRecord,
  fetchPublicDestinations,
  updateAdminCatalogRecord,
  type PublicDestinationsCatalog,
} from "../services/admin-dashboard.service";
import { uploadAdminTourImage } from "../services/admin-tours.service";
import {
  ADMIN_CATALOG_TABS,
  type AdminCatalogItem,
  type AdminCatalogType,
} from "../types/admin-dashboard.types";
import { useAdminAuth } from "./AdminAuthContext";

interface EditorState {
  catalogType: AdminCatalogType;
  id: string | null;
  code: string;
  name: string;
  countryId: string;
  provinceId: string;
  address: string;
  description: string;
  bannerImageUrl: string;
}

const HAS_BANNER_TABS: AdminCatalogType[] = ["countries", "provinces", "places"];

export function AdminCatalogsView() {
  const { accessToken, reportForbidden } = useAdminAuth();
  const vm = useAdminCatalogs(accessToken, reportForbidden);

  const [publicDest, setPublicDest] = useState<PublicDestinationsCatalog>({
    countries: [],
    provinces: [],
    places: [],
  });
  const [editor, setEditor] = useState<EditorState | null>(null);
  const [saving, setSaving] = useState(false);
  const [uploading, setUploading] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionNotice, setActionNotice] = useState<string | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<AdminCatalogItem | null>(null);
  const [deleting, setDeleting] = useState(false);

  const currentTab =
    ADMIN_CATALOG_TABS.find((t) => t.type === vm.catalogType) ??
    ADMIN_CATALOG_TABS[0];

  const hasBannerColumn = HAS_BANNER_TABS.includes(vm.catalogType);

  const refreshPublicDestinations = () => {
    void fetchPublicDestinations()
      .then((data) => setPublicDest(data))
      .catch(() => {});
  };

  useEffect(() => {
    refreshPublicDestinations();
  }, []);

  const filteredProvincesForEditor = useMemo(() => {
    if (!editor || editor.catalogType !== "places") return publicDest.provinces;
    if (!editor.countryId) return publicDest.provinces;
    return publicDest.provinces.filter((p) => p.countryId === editor.countryId);
  }, [editor, publicDest.provinces]);

  const getBannerForItem = (item: AdminCatalogItem): string | null => {
    if (vm.catalogType === "countries") {
      return publicDest.countries.find((c) => c.id === item.id)?.bannerImageUrl ?? null;
    }
    if (vm.catalogType === "provinces") {
      return publicDest.provinces.find((p) => p.id === item.id)?.bannerImageUrl ?? null;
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
    const defaultCountryId = publicDest.countries[0]?.id ?? "";
    const defaultProvinceId =
      publicDest.provinces.find((p) => p.countryId === defaultCountryId)?.id ??
      publicDest.provinces[0]?.id ??
      "";
    setEditor({
      catalogType: vm.catalogType,
      id: null,
      code: "",
      name: "",
      countryId: defaultCountryId,
      provinceId: defaultProvinceId,
      address: "",
      description: "",
      bannerImageUrl: "",
    });
  };

  const openEditModal = (item: AdminCatalogItem) => {
    setActionError(null);
    setActionNotice(null);
    const banner = getBannerForItem(item) ?? "";

    let countryId = publicDest.countries[0]?.id ?? "";
    let provinceId = item.parentId ?? "";
    let description = item.description ?? "";

    if (vm.catalogType === "countries") {
      const found = publicDest.countries.find((c) => c.id === item.id);
      if (found?.description) description = found.description;
    } else if (vm.catalogType === "provinces") {
      const found = publicDest.provinces.find((p) => p.id === item.id);
      countryId = found?.countryId || item.parentId || countryId;
      if (found?.description) description = found.description;
    } else if (vm.catalogType === "places") {
      const found = publicDest.places.find((p) => p.id === item.id);
      provinceId = found?.provinceId || item.parentId || "";
      countryId = found?.countryId || "";
      if (found?.description) description = found.description;
    }

    setEditor({
      catalogType: vm.catalogType,
      id: item.id,
      code: item.code ?? "",
      name: item.name,
      countryId,
      provinceId,
      address: item.address ?? "",
      description,
      bannerImageUrl: banner,
    });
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
      let payload;
      if (editor.catalogType === "countries") {
        payload = {
          code: editor.code.trim().toUpperCase(),
          name: editor.name.trim(),
          description: editor.description.trim() || null,
          bannerImageUrl: editor.bannerImageUrl.trim() || null,
        };
      } else if (editor.catalogType === "provinces") {
        payload = {
          countryId: editor.countryId,
          code: editor.code.trim().toUpperCase() || null,
          name: editor.name.trim(),
          description: editor.description.trim() || null,
          bannerImageUrl: editor.bannerImageUrl.trim() || null,
        };
      } else if (editor.catalogType === "places") {
        payload = {
          name: editor.name.trim(),
          provinceId: editor.provinceId || null,
          address: editor.address.trim() || null,
          description: editor.description.trim() || null,
          bannerImageUrl: editor.bannerImageUrl.trim() || null,
        };
      } else {
        payload = {
          code: editor.code.trim().toUpperCase(),
          name: editor.name.trim(),
          description: editor.description.trim() || null,
        };
      }

      if (editor.id) {
        await updateAdminCatalogRecord(accessToken, editor.catalogType, editor.id, payload);
        setActionNotice(`Đã cập nhật "${editor.name.trim()}" trong ${currentTab.collectionName}.`);
      } else {
        await createAdminCatalogRecord(accessToken, editor.catalogType, payload);
        setActionNotice(`Đã thêm "${editor.name.trim()}" vào ${currentTab.collectionName}.`);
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

  const handleConfirmDelete = async () => {
    if (!accessToken || !deleteTarget) return;
    setDeleting(true);
    setActionError(null);
    setActionNotice(null);
    try {
      await deleteAdminCatalogRecord(accessToken, vm.catalogType, deleteTarget.id);
      setActionNotice(`Đã xóa "${deleteTarget.name}" khỏi ${currentTab.collectionName}.`);
      setDeleteTarget(null);
      vm.reload();
      refreshPublicDestinations();
    } catch (err) {
      setActionError(err instanceof AuthApiError ? err.message : "Không thể xóa mục này.");
    } finally {
      setDeleting(false);
    }
  };

  const hasFilters = Boolean(vm.appliedSearch || vm.statusFilter);

  return (
    <div className="dpv-fade-up space-y-6">
      <AdminHeroBanner>
        <div className="relative overflow-hidden rounded-2xl border border-sky-200/80 bg-gradient-to-r from-sky-600 via-blue-600 to-indigo-600 p-5 sm:p-6 text-white shadow-md shadow-sky-600/20">
          <div className="relative flex flex-wrap items-start justify-between gap-4">
            <div className="space-y-1 max-w-2xl">
              <p className="text-[11px] font-bold uppercase tracking-wider text-sky-100">
                ADM-05 • Quản trị toàn bộ 6 danh mục liên kết (MongoDB Schema V2)
              </p>
              <h2 className="text-2xl font-extrabold tracking-tight text-white">
                Quốc gia → Tỉnh/Thành → Địa điểm &amp; Danh mục hệ thống
              </h2>
              <p className="text-sm text-sky-100/95">
                Thêm / sửa / xóa trực tiếp tất cả danh mục liên kết 3 cấp (<strong className="text-white">QUOC_GIA → TINH_THANH → DIA_DIEM</strong>) cùng <strong className="text-white">LOAI_TOUR</strong>, <strong className="text-white">BAN</strong> và <strong className="text-white">NGON_NGU</strong>.
              </p>
            </div>

            <div className="flex flex-wrap items-center gap-2">
              <button
                type="button"
                onClick={openCreateModal}
                className="dpv-btn rounded-xl bg-white px-4 py-2 text-xs font-bold text-blue-700 shadow-sm hover:bg-sky-50 cursor-pointer"
              >
                + Thêm {currentTab.label.toLowerCase()}
              </button>
              <button
                type="button"
                onClick={() => {
                  vm.reload();
                  refreshPublicDestinations();
                }}
                disabled={vm.loading}
                className="dpv-btn rounded-xl border border-white/30 bg-white/15 px-4 py-2 text-xs font-bold text-white backdrop-blur-xs hover:bg-white/25 disabled:opacity-50 cursor-pointer"
              >
                {vm.loading ? "Đang tải..." : "↻ Làm mới"}
              </button>
            </div>
          </div>
        </div>
      </AdminHeroBanner>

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
                  ? "bg-gradient-to-r from-blue-600 to-indigo-600 text-white shadow-sm"
                  : "border border-slate-200 bg-white text-slate-700 hover:bg-sky-50"
              }`}
            >
              {tab.label}{" "}
              <span
                className={`ml-1 font-mono text-[10px] ${
                  active ? "text-sky-100" : "text-slate-400"
                }`}
              >
                ({tab.collectionName})
              </span>
            </button>
          );
        })}
      </div>

      {/* Filter Bar */}
      <section className="sticky top-[84px] z-10 rounded-2xl border border-slate-200 bg-white/95 backdrop-blur p-4 shadow-sm space-y-3">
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
            <button
              type="button"
              onClick={openCreateModal}
              className="dpv-btn mt-2 rounded-xl bg-blue-600 px-4 py-2 text-xs font-bold text-white hover:bg-blue-700 cursor-pointer"
            >
              + Thêm {currentTab.label.toLowerCase()} đầu tiên
            </button>
          </div>
        ) : (
          <>
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse text-sm">
                <thead>
                  <tr className="border-b border-slate-200 bg-slate-50/80 text-[11px] font-bold uppercase tracking-wider text-slate-500">
                    {hasBannerColumn ? <th className="px-4 py-3">Banner</th> : null}
                    <th className="px-5 py-3">Mã</th>
                    <th className="px-4 py-3">Tên danh mục</th>
                    <th className="px-4 py-3">Thuộc cấp trên</th>
                    <th className="px-4 py-3">Mô tả / Địa chỉ</th>
                    <th className="px-5 py-3 text-right">Trạng thái</th>
                    <th className="px-5 py-3 text-right">Thao tác</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {vm.data.items.map((item) => {
                    const bannerUrl = hasBannerColumn ? getBannerForItem(item) : null;
                    return (
                      <tr
                        key={item.id}
                        onClick={() => openEditModal(item)}
                        className="dpv-row-hover cursor-pointer hover:bg-sky-50/60 transition-colors"
                      >
                        {hasBannerColumn ? (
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
                        <td className="px-5 py-3 text-right whitespace-nowrap">
                          <RowActionMenu
                            ariaLabel={`Thao tác ${item.name}`}
                            items={[
                              {
                                label: "Xem / Chỉnh sửa",
                                icon: "✏️",
                                tone: "primary",
                                onClick: () => openEditModal(item),
                              },
                              {
                                label: "Xóa mục này",
                                icon: "🗑️",
                                tone: "danger",
                                onClick: () => setDeleteTarget(item),
                              },
                            ]}
                          />
                        </td>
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

      {/* Universal 6-Catalog CRUD Modal */}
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
                  {currentTab.collectionName}
                </p>
                <h3 className="text-lg font-bold text-slate-900">
                  {editor.id ? "Chỉnh sửa" : "Thêm mới"} {currentTab.label}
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
              {editor.catalogType === "provinces" ? (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                  <div className="sm:col-span-2">
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Thuộc Quốc gia (QUOC_GIA) *
                    </label>
                    <select
                      required
                      value={editor.countryId}
                      onChange={(e) => setEditor({ ...editor, countryId: e.target.value })}
                      className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    >
                      <option value="">-- Chọn quốc gia --</option>
                      {publicDest.countries.map((c) => (
                        <option key={c.id} value={c.id}>
                          {c.name} ({c.code})
                        </option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Mã tỉnh/thành (tùy chọn)
                    </label>
                    <input
                      type="text"
                      value={editor.code}
                      onChange={(e) => setEditor({ ...editor, code: e.target.value.toUpperCase() })}
                      placeholder="VD: HZ, KUL, HN"
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm font-mono uppercase"
                    />
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Tên Tỉnh / Thành phố *
                    </label>
                    <input
                      type="text"
                      required
                      value={editor.name}
                      onChange={(e) => setEditor({ ...editor, name: e.target.value })}
                      placeholder="VD: Hàng Châu, Kuala Lumpur, Đà Nẵng..."
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                </div>
              ) : editor.catalogType === "places" ? (
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Lọc theo Quốc gia
                    </label>
                    <select
                      value={editor.countryId}
                      onChange={(e) => {
                        const nextCountry = e.target.value;
                        const firstProv =
                          publicDest.provinces.find((p) => p.countryId === nextCountry)?.id ?? "";
                        setEditor({ ...editor, countryId: nextCountry, provinceId: firstProv });
                      }}
                      className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    >
                      <option value="">Tất cả quốc gia</option>
                      {publicDest.countries.map((c) => (
                        <option key={c.id} value={c.id}>
                          {c.name}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Thuộc Tỉnh / Thành phố *
                    </label>
                    <select
                      required
                      value={editor.provinceId}
                      onChange={(e) => setEditor({ ...editor, provinceId: e.target.value })}
                      className="w-full rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    >
                      <option value="">-- Chọn tỉnh/thành --</option>
                      {filteredProvincesForEditor.map((p) => (
                        <option key={p.id} value={p.id}>
                          {p.name} {p.countryName ? `(${p.countryName})` : ""}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="sm:col-span-2">
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Tên Địa điểm du lịch *
                    </label>
                    <input
                      type="text"
                      required
                      value={editor.name}
                      onChange={(e) => setEditor({ ...editor, name: e.target.value })}
                      placeholder="VD: Tây Hồ Hàng Châu, Tháp đôi Petronas, Bà Nà Hills..."
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                  <div className="sm:col-span-2">
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Địa chỉ / Khu vực cụ thể
                    </label>
                    <input
                      type="text"
                      value={editor.address}
                      onChange={(e) => setEditor({ ...editor, address: e.target.value })}
                      placeholder="VD: Chiết Giang, Trung Quốc"
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                </div>
              ) : (
                <div className="grid grid-cols-1 sm:grid-cols-3 gap-3">
                  <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Mã danh mục *
                    </label>
                    <input
                      type="text"
                      required
                      disabled={Boolean(editor.id)}
                      value={editor.code}
                      onChange={(e) => setEditor({ ...editor, code: e.target.value.toUpperCase() })}
                      placeholder="VD: MY, CN, SG..."
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm font-mono uppercase disabled:bg-slate-100"
                    />
                  </div>
                  <div className="sm:col-span-2">
                    <label className="block text-xs font-semibold text-slate-700 mb-1">
                      Tên {currentTab.label.toLowerCase()} *
                    </label>
                    <input
                      type="text"
                      required
                      value={editor.name}
                      onChange={(e) => setEditor({ ...editor, name: e.target.value })}
                      placeholder={`Nhập tên ${currentTab.label.toLowerCase()}...`}
                      className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                    />
                  </div>
                </div>
              )}

              {editor.catalogType !== "languages" ? (
                <div>
                  <label className="block text-xs font-semibold text-slate-700 mb-1">
                    Mô tả / Giới thiệu ngắn
                  </label>
                  <textarea
                    rows={3}
                    value={editor.description}
                    onChange={(e) => setEditor({ ...editor, description: e.target.value })}
                    placeholder="Dòng mô tả ngắn (với Quốc gia/Tỉnh/Địa điểm sẽ hiển thị trên Banner khách hàng)..."
                    className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm"
                  />
                </div>
              ) : null}

              {HAS_BANNER_TABS.includes(editor.catalogType) ? (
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
              ) : null}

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

      <DpvConfirmDialog
        open={Boolean(deleteTarget)}
        title={`Xóa "${deleteTarget?.name ?? ""}"?`}
        description={`Bản ghi sẽ bị xóa khỏi danh mục ${currentTab.collectionName}. Nếu đang có dữ liệu con liên kết, hệ thống sẽ tự chặn để bảo vệ toàn vẹn dữ liệu.`}
        confirmLabel="Xác nhận xóa"
        variant="danger"
        busy={deleting}
        onCancel={() => setDeleteTarget(null)}
        onConfirm={handleConfirmDelete}
      />
    </div>
  );
}
