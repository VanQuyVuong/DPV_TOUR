/*
 * DPV TOURDULICH — MANDATORY REFERENCE SEED (UTF-8)
 * Target Database: dpv_tour_dulich (override via DPV_MONGODB_DATABASE env if needed)
 *
 * PURPOSE
 *   Idempotent mandatory reference data required by the application:
 *   - 5 official roles in VAI_TRO (ADMIN, QUAN_LY_TONG, TRUONG_BAN, HDV, KHACH_HANG)
 *   - 6 official tour categories in LOAI_TOUR
 *
 * SAFETY
 *   - Uses updateOne + $setOnInsert with upsert: true.
 *   - NEVER drops collections, deletes documents, or overwrites existing business records.
 *   - Does NOT create user accounts, passwords, or demo business records.
 */

'use strict';

const DATABASE_NAME = (typeof process !== 'undefined' && process.env && process.env.DPV_MONGODB_DATABASE)
  ? process.env.DPV_MONGODB_DATABASE
  : 'dpv_tour_dulich';
const TARGET_DB = db.getSiblingDB(DATABASE_NAME);
const now = new Date();

const ROLE_SEEDS = [
  {
    ma_vai_tro: 'ADMIN',
    ten_vai_tro: 'Quản trị viên',
    mo_ta: 'Quản lý toàn bộ hệ thống'
  },
  {
    ma_vai_tro: 'QUAN_LY_TONG',
    ten_vai_tro: 'Quản lý tổng',
    mo_ta: 'Quản lý tổng thể'
  },
  {
    ma_vai_tro: 'TRUONG_BAN',
    ten_vai_tro: 'Trưởng ban',
    mo_ta: 'Quản lý một ban'
  },
  {
    ma_vai_tro: 'HDV',
    ten_vai_tro: 'Hướng dẫn viên',
    mo_ta: 'Thực hiện tour'
  },
  {
    ma_vai_tro: 'KHACH_HANG',
    ten_vai_tro: 'Khách hàng',
    mo_ta: 'Người sử dụng dịch vụ'
  }
];

const TOUR_TYPE_SEEDS = [
  {
    ma_loai_tour: 'THAM_QUAN',
    ten_loai_tour: 'Tham quan',
    mo_ta: 'Tour tham quan, khám phá các điểm đến'
  },
  {
    ma_loai_tour: 'NGHI_DUONG',
    ten_loai_tour: 'Nghỉ dưỡng',
    mo_ta: 'Tour nghỉ dưỡng'
  },
  {
    ma_loai_tour: 'KHAI_PHA',
    ten_loai_tour: 'Khám phá',
    mo_ta: 'Tour khám phá, trải nghiệm'
  },
  {
    ma_loai_tour: 'VAN_HOA',
    ten_loai_tour: 'Văn hóa',
    mo_ta: 'Tour trải nghiệm văn hóa, lịch sử'
  },
  {
    ma_loai_tour: 'MAO_HIEM',
    ten_loai_tour: 'Mạo hiểm',
    mo_ta: 'Tour trải nghiệm, hoạt động mạo hiểm'
  },
  {
    ma_loai_tour: 'TOUR_RIENG',
    ten_loai_tour: 'Tour riêng',
    mo_ta: 'Tour được thiết kế theo yêu cầu khách hàng'
  }
];

let insertedRoles = 0;
let existingRoles = 0;
for (const role of ROLE_SEEDS) {
  const res = TARGET_DB.VAI_TRO.updateOne(
    { ma_vai_tro: role.ma_vai_tro },
    { $setOnInsert: role },
    { upsert: true }
  );
  if (res.upsertedCount > 0) insertedRoles++;
  else existingRoles++;
}

let insertedTourTypes = 0;
let existingTourTypes = 0;
for (const item of TOUR_TYPE_SEEDS) {
  const res = TARGET_DB.LOAI_TOUR.updateOne(
    { ma_loai_tour: item.ma_loai_tour },
    {
      $setOnInsert: {
        ma_loai_tour: item.ma_loai_tour,
        ten_loai_tour: item.ten_loai_tour,
        mo_ta: item.mo_ta,
        trang_thai: 'HOAT_DONG',
        ngay_tao: now,
        ngay_cap_nhat: now
      }
    },
    { upsert: true }
  );
  if (res.upsertedCount > 0) insertedTourTypes++;
  else existingTourTypes++;
}

print('=== DPV MANDATORY REFERENCE SEED ===');
print('Database: ' + DATABASE_NAME);
print('VAI_TRO -> inserted: ' + insertedRoles + ', skipped (existing): ' + existingRoles + ', total: ' + TARGET_DB.VAI_TRO.countDocuments({}));
print('LOAI_TOUR -> inserted: ' + insertedTourTypes + ', skipped (existing): ' + existingTourTypes + ', total: ' + TARGET_DB.LOAI_TOUR.countDocuments({}));
print('SUCCESS: Mandatory reference seed completed idempotently.');
