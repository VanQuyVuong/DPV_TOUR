"use client";

import { useCallback, useState } from "react";
import { useToast } from "@/components/ui/DpvToast";
import { AuthApiError } from "@/lib/api/auth-client";
import { useDebouncedValue, useManagerQuery } from "../hooks/useManagerQuery";
import { useManagerAuth } from "./ManagerAuthContext";
import {
  assignDepartmentStaff,
  createManagerDepartment,
  endDepartmentAssignment,
  fetchManagerDepartmentDetail,
  fetchManagerDepartments,
  fetchManagerLookups,
  updateManagerDepartment,
  updateManagerDepartmentStatus,
} from "../services/manager.service";
import type { ManagerDepartmentDetail, ManagerDepartmentSummary } from "../types/manager.types";
import { ManagerStatusBadge, formatUtcDate } from "./ManagerStatusBadge";
import {
  ManagerEmptyState,
  ManagerErrorState,
  ManagerLoadingSkeleton,
  ManagerModalOverlay,
  ManagerPaginationBar,
} from "./ManagerStateViews";

export function ManagerDepartmentsView() {
  const { accessToken, reportForbidden } = useManagerAuth();
  const { showToast } = useToast();

  const [search, setSearch] = useState("");
  const debouncedSearch = useDebouncedValue(search, 250);
  const [statusFilter, setStatusFilter] = useState("");
  const [page, setPage] = useState(1);
  const [submitting, setSubmitting] = useState(false);

  // Create / Edit modal state
  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<ManagerDepartmentSummary | null>(null);
  const [code, setCode] = useState("");
  const [name, setName] = useState("");
  const [domainArea, setDomainArea] = useState("");
  const [description, setDescription] = useState("");

  // Detail & Assignment modal state
  const [detail, setDetail] = useState<ManagerDepartmentDetail | null>(null);
  const [detailLoading, setDetailLoading] = useState(false);
  const [assignStaffId, setAssignStaffId] = useState("");
  const [assignPosition, setAssignPosition] = useState<"TRUONG_BAN" | "HDV">("TRUONG_BAN");
  const [assignNote, setAssignNote] = useState("");

  const fetcher = useCallback(
    (token: string) =>
      fetchManagerDepartments(token, { search: debouncedSearch.trim(), status: statusFilter, page, pageSize: 20 }),
    [debouncedSearch, statusFilter, page]
  );
  const { data, loading, isFetching, error, reload } = useManagerQuery(
    fetcher,
    "Không thể tải danh sách phòng ban."
  );

  const lookupsFetcher = useCallback((token: string) => fetchManagerLookups(token), []);
  const { data: lookups } = useManagerQuery(lookupsFetcher, "Không thể tải danh mục nhân sự.");

  const handleError = (err: unknown, fallback: string) => {
    if (err instanceof AuthApiError && err.status === 403) {
      reportForbidden(err.message);
      return;
    }
    showToast({
      variant: "error",
      title: err instanceof AuthApiError ? err.message : fallback,
    });
  };

  const openCreate = () => {
    setEditing(null);
    setCode("");
    setName("");
    setDomainArea("");
    setDescription("");
    setFormOpen(true);
  };

  const openEdit = (dept: ManagerDepartmentSummary) => {
    setEditing(dept);
    setCode(dept.code);
    setName(dept.name);
    setDomainArea(dept.domainArea ?? "");
    setDescription(dept.description ?? "");
    setFormOpen(true);
  };

  const handleSaveForm = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      if (editing) {
        await updateManagerDepartment(accessToken, editing.departmentId, {
          name,
          domainArea: domainArea || undefined,
          description: description || undefined,
        });
        showToast({ variant: "success", title: "Đã cập nhật phòng ban." });
      } else {
        await createManagerDepartment(accessToken, {
          code,
          name,
          domainArea: domainArea || undefined,
          description: description || undefined,
        });
        showToast({ variant: "success", title: "Đã tạo phòng ban mới." });
      }
      setFormOpen(false);
      reload();
    } catch (err) {
      handleError(err, "Không thể lưu phòng ban.");
    } finally {
      setSubmitting(false);
    }
  };

  const handleToggleStatus = async (dept: ManagerDepartmentSummary) => {
    const nextStatus = dept.status === "HOAT_DONG" ? "NGUNG_HOAT_DONG" : "HOAT_DONG";
    try {
      await updateManagerDepartmentStatus(accessToken, dept.departmentId, nextStatus);
      showToast({
        variant: "success",
        title:
          nextStatus === "HOAT_DONG"
            ? `Đã kích hoạt lại ${dept.name}.`
            : `Đã ngừng hoạt động ${dept.name}.`,
      });
      reload();
    } catch (err) {
      handleError(err, "Không thể đổi trạng thái phòng ban.");
    }
  };

  const openDetail = async (departmentId: string) => {
    setDetailLoading(true);
    try {
      const res = await fetchManagerDepartmentDetail(accessToken, departmentId);
      setDetail(res);
      setAssignStaffId("");
      setAssignNote("");
    } catch (err) {
      handleError(err, "Không thể tải chi tiết phòng ban.");
    } finally {
      setDetailLoading(false);
    }
  };

  const handleAssignStaff = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!detail || !assignStaffId) return;
    setSubmitting(true);
    try {
      await assignDepartmentStaff(accessToken, detail.departmentId, {
        staffProfileId: assignStaffId,
        position: assignPosition,
        note: assignNote || undefined,
      });
      showToast({ variant: "success", title: "Đã phân công nhân sự vào phòng ban." });
      await openDetail(detail.departmentId);
      reload();
    } catch (err) {
      handleError(err, "Không thể phân công nhân sự.");
    } finally {
      setSubmitting(false);
    }
  };

  const handleEndAssignment = async (assignmentId: string) => {
    if (!detail) return;
    try {
      await endDepartmentAssignment(accessToken, detail.departmentId, assignmentId);
      showToast({ variant: "info", title: "Đã kết thúc phân công nhân sự." });
      await openDetail(detail.departmentId);
      reload();
    } catch (err) {
      handleError(err, "Không thể kết thúc phân công.");
    }
  };

  const candidateList =
    assignPosition === "TRUONG_BAN"
      ? lookups?.departmentHeadCandidates ?? []
      : lookups?.guideCandidates ?? [];

  return (
    <div className="dpv-fade-up space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <p className="text-sm text-slate-600">
            Quản lý danh mục <strong>BAN</strong> và phân công <strong>TRUONG_BAN / HDV</strong> trong{" "}
            <strong>PHAN_CONG_BAN</strong>.
          </p>
        </div>
        <button
          type="button"
          onClick={openCreate}
          className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 shadow-xs cursor-pointer"
        >
          + Tạo phòng ban
        </button>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-4 flex flex-wrap gap-3">
        <input
          type="text"
          value={search}
          onChange={(e) => {
            setSearch(e.target.value);
            setPage(1);
          }}
          placeholder="Tìm theo mã, tên phòng ban, lĩnh vực hoặc mô tả..."
          className="flex-1 min-w-[220px] rounded-xl border border-slate-300 px-3.5 py-2 text-sm outline-none focus:border-blue-500"
        />
        <select
          value={statusFilter}
          onChange={(e) => {
            setStatusFilter(e.target.value);
            setPage(1);
          }}
          className="rounded-xl border border-slate-300 bg-white px-3.5 py-2 text-sm outline-none focus:border-blue-500"
        >
          <option value="">Tất cả trạng thái</option>
          <option value="HOAT_DONG">Hoạt động</option>
          <option value="NGUNG_HOAT_DONG">Ngừng hoạt động</option>
        </select>
        <button
          type="button"
          onClick={reload}
          className="dpv-btn rounded-xl border border-slate-300 bg-white px-4 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50 cursor-pointer"
        >
          Làm mới
        </button>
      </div>

      {loading ? (
        <ManagerLoadingSkeleton />
      ) : error ? (
        <ManagerErrorState message={error.message} onRetry={reload} />
      ) : !data || data.items.length === 0 ? (
        <ManagerEmptyState
          title="Chưa có phòng ban nào"
          description="Nhấn “+ Tạo phòng ban” để khởi tạo đơn vị phụ trách tour đầu tiên."
        />
      ) : (
        <div className={`overflow-hidden rounded-2xl border border-slate-200 bg-white transition-opacity ${isFetching ? "opacity-70" : ""}`}>
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="border-b border-slate-200 bg-slate-50 text-xs font-semibold uppercase tracking-wide text-slate-500">
                <tr>
                  <th className="px-4 py-3">Mã / Tên phòng ban</th>
                  <th className="px-4 py-3">Trưởng ban</th>
                  <th className="px-4 py-3">Số tour</th>
                  <th className="px-4 py-3">Nhân sự</th>
                  <th className="px-4 py-3">Trạng thái</th>
                  <th className="px-4 py-3 text-right">Thao tác</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {data.items.map((dept) => (
                  <tr key={dept.departmentId} className="dpv-row-hover">
                    <td className="px-4 py-3.5">
                      <p className="font-semibold text-slate-900">{dept.name}</p>
                      <p className="text-xs text-slate-500">
                        {dept.code} {dept.domainArea ? `· ${dept.domainArea}` : ""}
                      </p>
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">
                      {dept.leaderName || <span className="text-xs text-amber-700">Chưa gán</span>}
                    </td>
                    <td className="px-4 py-3.5 text-slate-700">{dept.tourCount}</td>
                    <td className="px-4 py-3.5 text-slate-700">{dept.activeStaffCount}</td>
                    <td className="px-4 py-3.5">
                      <ManagerStatusBadge status={dept.status} kind="department" />
                    </td>
                    <td className="px-4 py-3.5 text-right whitespace-nowrap space-x-1.5">
                      <button
                        type="button"
                        onClick={() => void openDetail(dept.departmentId)}
                        className="dpv-btn rounded-lg border border-blue-200 bg-blue-50 px-2.5 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-100 cursor-pointer"
                      >
                        Phân công
                      </button>
                      <button
                        type="button"
                        onClick={() => openEdit(dept)}
                        className="dpv-btn rounded-lg border border-slate-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                      >
                        Sửa
                      </button>
                      <button
                        type="button"
                        onClick={() => void handleToggleStatus(dept)}
                        className="dpv-btn rounded-lg border border-slate-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
                      >
                        {dept.status === "HOAT_DONG" ? "Ngừng" : "Mở lại"}
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <ManagerPaginationBar
            page={data.page}
            totalPages={data.totalPages}
            totalCount={data.totalCount}
            itemLabel="phòng ban"
            onPageChange={setPage}
          />
        </div>
      )}

      {/* Create / Edit Modal */}
      {formOpen ? (
        <ManagerModalOverlay>
          <form
            onSubmit={handleSaveForm}
            className="dpv-scale-in my-auto w-full max-w-lg max-h-[calc(100dvh-2rem)] overflow-y-auto rounded-2xl border border-slate-200 bg-white p-6 shadow-xl space-y-4"
          >
            <h2 className="text-lg font-bold text-slate-900">
              {editing ? `Cập nhật phòng ban ${editing.code}` : "Tạo phòng ban mới"}
            </h2>
            {!editing ? (
              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">Mã phòng ban *</label>
                <input
                  required
                  value={code}
                  onChange={(e) => setCode(e.target.value)}
                  placeholder="VD: BAN_NOI_DIA"
                  className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm outline-none focus:border-blue-500"
                />
              </div>
            ) : null}
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Tên phòng ban *</label>
              <input
                required
                value={name}
                onChange={(e) => setName(e.target.value)}
                placeholder="VD: Ban Du lịch Nội địa"
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm outline-none focus:border-blue-500"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Lĩnh vực phụ trách</label>
              <input
                value={domainArea}
                onChange={(e) => setDomainArea(e.target.value)}
                placeholder="VD: Tour miền Bắc, miền Trung, miền Nam"
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm outline-none focus:border-blue-500"
              />
            </div>
            <div>
              <label className="block text-xs font-semibold text-slate-700 mb-1">Mô tả</label>
              <textarea
                rows={3}
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                className="w-full rounded-xl border border-slate-300 px-3 py-2 text-sm outline-none focus:border-blue-500"
              />
            </div>
            <div className="flex justify-end gap-2 pt-2">
              <button
                type="button"
                onClick={() => setFormOpen(false)}
                className="dpv-btn rounded-xl border border-slate-300 px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50 cursor-pointer"
              >
                Hủy
              </button>
              <button
                type="submit"
                disabled={submitting}
                className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
              >
                {submitting ? "Đang lưu..." : "Lưu phòng ban"}
              </button>
            </div>
          </form>
        </ManagerModalOverlay>
      ) : null}

      {/* Detail & Assignment Modal */}
      {detail || detailLoading ? (
        <ManagerModalOverlay>
          <div className="dpv-scale-in my-auto w-full max-w-2xl max-h-[calc(100dvh-2rem)] overflow-y-auto rounded-2xl border border-slate-200 bg-white p-6 shadow-xl space-y-5">
            {detailLoading || !detail ? (
              <p className="text-sm text-slate-500">Đang tải chi tiết phòng ban...</p>
            ) : (
              <>
                <div className="flex items-start justify-between gap-3">
                  <div>
                    <p className="text-xs font-semibold text-blue-600">{detail.code}</p>
                    <h2 className="text-lg font-bold text-slate-900">{detail.name}</h2>
                    <p className="text-xs text-slate-500 mt-0.5">
                      Số tour: {detail.tourCount} · Ngày tạo: {formatUtcDate(detail.createdAtUtc)}
                    </p>
                  </div>
                  <button
                    type="button"
                    onClick={() => setDetail(null)}
                    className="dpv-btn rounded-lg border border-slate-200 px-3 py-1.5 text-xs font-semibold text-slate-600 hover:bg-slate-50 cursor-pointer"
                  >
                    Đóng
                  </button>
                </div>

                <form
                  onSubmit={handleAssignStaff}
                  className="rounded-xl border border-slate-200 bg-slate-50 p-4 space-y-3"
                >
                  <p className="text-sm font-bold text-slate-900">Phân công nhân sự mới</p>
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                    <select
                      value={assignPosition}
                      onChange={(e) => {
                        setAssignPosition(e.target.value as "TRUONG_BAN" | "HDV");
                        setAssignStaffId("");
                      }}
                      className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    >
                      <option value="TRUONG_BAN">Trưởng ban (TRUONG_BAN)</option>
                      <option value="HDV">Hướng dẫn viên (HDV)</option>
                    </select>
                    <select
                      required
                      value={assignStaffId}
                      onChange={(e) => setAssignStaffId(e.target.value)}
                      className="rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    >
                      <option value="">-- Chọn hồ sơ nhân sự --</option>
                      {candidateList.map((s) => (
                        <option key={s.staffProfileId} value={s.staffProfileId}>
                          {s.fullName} ({s.staffCode})
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="flex flex-wrap gap-2">
                    <input
                      value={assignNote}
                      onChange={(e) => setAssignNote(e.target.value)}
                      placeholder="Ghi chú phân công (tùy chọn)"
                      className="flex-1 min-w-[200px] rounded-xl border border-slate-300 bg-white px-3 py-2 text-sm"
                    />
                    <button
                      type="submit"
                      disabled={submitting || !assignStaffId}
                      className="dpv-btn rounded-xl bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700 disabled:opacity-60 cursor-pointer"
                    >
                      Phân công
                    </button>
                  </div>
                </form>

                <div className="space-y-2">
                  <h3 className="text-sm font-bold text-slate-900">
                    Lịch sử phân công ({detail.assignments.length})
                  </h3>
                  {detail.assignments.length === 0 ? (
                    <p className="text-sm text-slate-500">Chưa có phân công nào.</p>
                  ) : (
                    <div className="divide-y divide-slate-100 rounded-xl border border-slate-200">
                      {detail.assignments.map((a) => (
                        <div key={a.assignmentId} className="p-3 flex items-center justify-between gap-3">
                          <div>
                            <p className="text-sm font-semibold text-slate-900">
                              {a.staffName} <span className="text-xs font-normal text-slate-500">({a.staffCode})</span>
                            </p>
                            <p className="text-xs text-slate-500">
                              Vị trí: <strong>{a.position}</strong> · Từ {formatUtcDate(a.startDateUtc)}
                              {a.endDateUtc ? ` đến ${formatUtcDate(a.endDateUtc)}` : ""}
                            </p>
                          </div>
                          <div className="flex items-center gap-2">
                            <ManagerStatusBadge status={a.status} kind="assignment" />
                            {a.status === "DANG_THAM_GIA" ? (
                              <button
                                type="button"
                                onClick={() => void handleEndAssignment(a.assignmentId)}
                                className="dpv-btn rounded-lg border border-rose-200 bg-rose-50 px-2.5 py-1 text-xs font-semibold text-rose-700 hover:bg-rose-100 cursor-pointer"
                              >
                                Kết thúc
                              </button>
                            ) : null}
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              </>
            )}
          </div>
        </ManagerModalOverlay>
      ) : null}
    </div>
  );
}
