/*
 * DPV TOURDULICH — SAFE IN-PLACE UTF-8 REPAIR FOR REFERENCE DATA
 * Target Database: dpv_tour_dulich (override via DPV_MONGODB_DATABASE env if needed)
 *
 * PURPOSE
 *   Fixes double-encoded UTF-8 mojibake (e.g. "Quáº£n trá»‹ viÃªn") in existing
 *   VAI_TRO and LOAI_TOUR documents created by an older schema script.
 *
 * SAFETY
 *   - Updates ONLY matching records IN-PLACE by ma_vai_tro / ma_loai_tour.
 *   - NEVER deletes or recreates documents; preserves all existing _id ObjectIds.
 *   - Only modifies fields that actually contain mojibake or missing timestamps on LOAI_TOUR.
 *   - Fully idempotent: running again after repair performs 0 writes.
 */

'use strict';

const DATABASE_NAME = (typeof process !== 'undefined' && process.env && process.env.DPV_MONGODB_DATABASE)
  ? process.env.DPV_MONGODB_DATABASE
  : 'dpv_tour_dulich';
const TARGET_DB = db.getSiblingDB(DATABASE_NAME);
const now = new Date();

function hasMojibake(value) {
  if (typeof value !== 'string') return false;
  return /[ÃÂÄÆ]|á[º»]/.test(value);
}

const CANONICAL_ROLES = {
  ADMIN: { ten_vai_tro: 'Quản trị viên', mo_ta: 'Quản lý toàn bộ hệ thống' },
  QUAN_LY_TONG: { ten_vai_tro: 'Quản lý tổng', mo_ta: 'Quản lý tổng thể' },
  TRUONG_BAN: { ten_vai_tro: 'Trưởng ban', mo_ta: 'Quản lý một ban' },
  HDV: { ten_vai_tro: 'Hướng dẫn viên', mo_ta: 'Thực hiện tour' },
  KHACH_HANG: { ten_vai_tro: 'Khách hàng', mo_ta: 'Người sử dụng dịch vụ' }
};

const CANONICAL_TOUR_TYPES = {
  THAM_QUAN: { ten_loai_tour: 'Tham quan', mo_ta: 'Tour tham quan, khám phá các điểm đến' },
  NGHI_DUONG: { ten_loai_tour: 'Nghỉ dưỡng', mo_ta: 'Tour nghỉ dưỡng' },
  KHAI_PHA: { ten_loai_tour: 'Khám phá', mo_ta: 'Tour khám phá, trải nghiệm' },
  VAN_HOA: { ten_loai_tour: 'Văn hóa', mo_ta: 'Tour trải nghiệm văn hóa, lịch sử' },
  MAO_HIEM: { ten_loai_tour: 'Mạo hiểm', mo_ta: 'Tour trải nghiệm, hoạt động mạo hiểm' },
  TOUR_RIENG: { ten_loai_tour: 'Tour riêng', mo_ta: 'Tour được thiết kế theo yêu cầu khách hàng' }
};

let repairedRoles = 0;
for (const [code, clean] of Object.entries(CANONICAL_ROLES)) {
  const existing = TARGET_DB.VAI_TRO.findOne({ ma_vai_tro: code });
  if (!existing) continue;

  const updates = {};
  if (hasMojibake(existing.ten_vai_tro)) updates.ten_vai_tro = clean.ten_vai_tro;
  if (hasMojibake(existing.mo_ta)) updates.mo_ta = clean.mo_ta;

  if (Object.keys(updates).length > 0) {
    TARGET_DB.VAI_TRO.updateOne({ _id: existing._id }, { $set: updates });
    repairedRoles++;
  }
}

let repairedTourTypes = 0;
for (const [code, clean] of Object.entries(CANONICAL_TOUR_TYPES)) {
  const existing = TARGET_DB.LOAI_TOUR.findOne({ ma_loai_tour: code });
  if (!existing) continue;

  const updates = {};
  if (hasMojibake(existing.ten_loai_tour)) updates.ten_loai_tour = clean.ten_loai_tour;
  if (hasMojibake(existing.mo_ta)) updates.mo_ta = clean.mo_ta;
  if (!existing.ngay_tao) updates.ngay_tao = now;
  if (!existing.ngay_cap_nhat) updates.ngay_cap_nhat = now;

  if (Object.keys(updates).length > 0) {
    TARGET_DB.LOAI_TOUR.updateOne({ _id: existing._id }, { $set: updates });
    repairedTourTypes++;
  }
}

print('=== DPV UTF-8 IN-PLACE REPAIR ===');
print('Database: ' + DATABASE_NAME);
print('VAI_TRO repaired in-place: ' + repairedRoles);
print('LOAI_TOUR repaired in-place: ' + repairedTourTypes);
print('SUCCESS: Existing _id values preserved; no documents deleted.');
