/*
 * DPV TOURDULICH — OPTIONAL DEMO CATALOG SEED (LOCAL / DEMO ONLY)
 * Target Database: dpv_tour_dulich (override via DPV_MONGODB_DATABASE env if needed)
 *
 * PURPOSE
 *   Optional, idempotent catalog seed for local development & demonstrations:
 *   - BAN (sample departments)
 *   - QUOC_GIA (Vietnam)
 *   - TINH_THANH (provinces/cities referencing QUOC_GIA._id)
 *   - DIA_DIEM (attractions referencing TINH_THANH._id)
 *   - NGON_NGU (languages)
 *
 * SCOPE BOUNDARY
 *   - Intentionally does NOT seed TOUR, DOT_KHOI_HANH, BOOKING, HO_SO_NHAN_SU, or accounts.
 *   - Never runs automatically during schema initialization.
 *   - Uses updateOne + $setOnInsert (upsert: true) so existing records are never overwritten.
 */

'use strict';

const DATABASE_NAME = (typeof process !== 'undefined' && process.env && process.env.DPV_MONGODB_DATABASE)
  ? process.env.DPV_MONGODB_DATABASE
  : 'dpv_tour_dulich';
const TARGET_DB = db.getSiblingDB(DATABASE_NAME);
const now = new Date();

function upsertIdempotent(collection, filter, insertDoc) {
  const res = collection.updateOne(filter, { $setOnInsert: insertDoc }, { upsert: true });
  return res.upsertedCount > 0 ? 1 : 0;
}

// 1. BAN (Phòng ban nghiệp vụ mẫu)
const BAN_SEEDS = [
  {
    ma_ban: 'BAN_NOI_DIA',
    ten_ban: 'Ban Du lịch Nội địa',
    mo_ta: 'Phụ trách thiết kế và điều hành các tour nội địa Việt Nam',
    linh_vuc_phu_trach: 'NOI_DIA',
    trang_thai: 'HOAT_DONG',
    ngay_tao: now
  },
  {
    ma_ban: 'BAN_QUOC_TE',
    ten_ban: 'Ban Du lịch Quốc tế',
    mo_ta: 'Phụ trách các chương trình tour quốc tế và khách inbound/outbound',
    linh_vuc_phu_trach: 'QUOC_TE',
    trang_thai: 'HOAT_DONG',
    ngay_tao: now
  },
  {
    ma_ban: 'BAN_TOUR_RIENG',
    ten_ban: 'Ban Thiết kế Tour riêng',
    mo_ta: 'Tiếp nhận và báo giá các yêu cầu tour thiết kế theo đoàn riêng',
    linh_vuc_phu_trach: 'TOUR_RIENG',
    trang_thai: 'HOAT_DONG',
    ngay_tao: now
  }
];

let insertedBan = 0;
for (const ban of BAN_SEEDS) {
  insertedBan += upsertIdempotent(TARGET_DB.BAN, { ma_ban: ban.ma_ban }, ban);
}

// 2. NGON_NGU
const LANGUAGE_SEEDS = [
  { ma_ngon_ngu: 'VI', ten_ngon_ngu: 'Tiếng Việt', trang_thai: 'HOAT_DONG' },
  { ma_ngon_ngu: 'EN', ten_ngon_ngu: 'Tiếng Anh', trang_thai: 'HOAT_DONG' },
  { ma_ngon_ngu: 'JA', ten_ngon_ngu: 'Tiếng Nhật', trang_thai: 'HOAT_DONG' },
  { ma_ngon_ngu: 'KO', ten_ngon_ngu: 'Tiếng Hàn', trang_thai: 'HOAT_DONG' },
  { ma_ngon_ngu: 'ZH', ten_ngon_ngu: 'Tiếng Trung', trang_thai: 'HOAT_DONG' }
];

let insertedLanguages = 0;
for (const lang of LANGUAGE_SEEDS) {
  insertedLanguages += upsertIdempotent(TARGET_DB.NGON_NGU, { ma_ngon_ngu: lang.ma_ngon_ngu }, lang);
}

// 3. QUOC_GIA
let insertedCountries = 0;
insertedCountries += upsertIdempotent(
  TARGET_DB.QUOC_GIA,
  { ma_quoc_gia: 'VN' },
  { ma_quoc_gia: 'VN', ten_quoc_gia: 'Việt Nam', trang_thai: 'HOAT_DONG' }
);

const vietnamDoc = TARGET_DB.QUOC_GIA.findOne({ ma_quoc_gia: 'VN' });
if (!vietnamDoc) {
  throw new Error('Không tìm thấy bản ghi QUOC_GIA (VN) sau khi upsert.');
}

// 4. TINH_THANH (tham chiếu ObjectId sang QUOC_GIA._id)
const PROVINCE_SEEDS = [
  { ma_tinh_thanh: 'VN-DN', ten_tinh_thanh: 'Đà Nẵng' },
  { ma_tinh_thanh: 'VN-QN', ten_tinh_thanh: 'Quảng Ninh' },
  { ma_tinh_thanh: 'VN-LD', ten_tinh_thanh: 'Lâm Đồng' },
  { ma_tinh_thanh: 'VN-KH', ten_tinh_thanh: 'Khánh Hòa' },
  { ma_tinh_thanh: 'VN-KG', ten_tinh_thanh: 'Kiên Giang' }
];

let insertedProvinces = 0;
const provinceIdByCode = {};
for (const prov of PROVINCE_SEEDS) {
  insertedProvinces += upsertIdempotent(
    TARGET_DB.TINH_THANH,
    { quoc_gia_id: vietnamDoc._id, ten_tinh_thanh: prov.ten_tinh_thanh },
    {
      quoc_gia_id: vietnamDoc._id,
      ma_tinh_thanh: prov.ma_tinh_thanh,
      ten_tinh_thanh: prov.ten_tinh_thanh,
      trang_thai: 'HOAT_DONG'
    }
  );
  const doc = TARGET_DB.TINH_THANH.findOne({
    quoc_gia_id: vietnamDoc._id,
    ten_tinh_thanh: prov.ten_tinh_thanh
  });
  provinceIdByCode[prov.ma_tinh_thanh] = doc._id;
}

// 5. DIA_DIEM (tham chiếu ObjectId sang TINH_THANH._id)
const PLACE_SEEDS = [
  {
    provinceCode: 'VN-DN',
    ma_dia_diem: 'DD-BANAHILLS',
    ten_dia_diem: 'Bà Nà Hills',
    dia_chi: 'Hòa Ninh, Hòa Vang, Đà Nẵng',
    mo_ta: 'Khu du lịch nghỉ dưỡng và Cầu Vàng nổi tiếng tại Đà Nẵng',
    loai_dia_diem: 'KHU_DU_LICH'
  },
  {
    provinceCode: 'VN-QN',
    ma_dia_diem: 'DD-HALONG',
    ten_dia_diem: 'Vịnh Hạ Long',
    dia_chi: 'Thành phố Hạ Long, Quảng Ninh',
    mo_ta: 'Di sản thiên nhiên thế giới UNESCO với hàng nghìn đảo đá vôi',
    loai_dia_diem: 'DANH_LAM_THANG_CANH'
  },
  {
    provinceCode: 'VN-LD',
    ma_dia_diem: 'DD-DALAT-XUANHUONG',
    ten_dia_diem: 'Hồ Xuân Hương — Đà Lạt',
    dia_chi: 'Trung tâm Thành phố Đà Lạt, Lâm Đồng',
    mo_ta: 'Điểm tham quan trung tâm đặc trưng của thành phố ngàn hoa',
    loai_dia_diem: 'THANG_CANH'
  },
  {
    provinceCode: 'VN-KH',
    ma_dia_diem: 'DD-VINWONDERS-NT',
    ten_dia_diem: 'Đảo Hòn Tre — Nha Trang',
    dia_chi: 'Vĩnh Nguyên, Nha Trang, Khánh Hòa',
    mo_ta: 'Tổ hợp vui chơi và nghỉ dưỡng biển đảo tại vịnh Nha Trang',
    loai_dia_diem: 'BIEN_DAO'
  },
  {
    provinceCode: 'VN-KG',
    ma_dia_diem: 'DD-PHUQUOC-NAMDAO',
    ten_dia_diem: 'Nam Đảo Phú Quốc',
    dia_chi: 'An Thới, Phú Quốc, Kiên Giang',
    mo_ta: 'Quần đảo nghỉ dưỡng và trải nghiệm lặn ngắm san hô',
    loai_dia_diem: 'BIEN_DAO'
  }
];

let insertedPlaces = 0;
for (const place of PLACE_SEEDS) {
  const provinceId = provinceIdByCode[place.provinceCode];
  insertedPlaces += upsertIdempotent(
    TARGET_DB.DIA_DIEM,
    { tinh_thanh_id: provinceId, ten_dia_diem: place.ten_dia_diem },
    {
      tinh_thanh_id: provinceId,
      ma_dia_diem: place.ma_dia_diem,
      ten_dia_diem: place.ten_dia_diem,
      dia_chi: place.dia_chi,
      mo_ta: place.mo_ta,
      loai_dia_diem: place.loai_dia_diem,
      trang_thai: 'HOAT_DONG'
    }
  );
}

print('=== DPV OPTIONAL DEMO CATALOG SEED ===');
print('Database: ' + DATABASE_NAME);
print('BAN inserted: ' + insertedBan + ' (total: ' + TARGET_DB.BAN.countDocuments({}) + ')');
print('NGON_NGU inserted: ' + insertedLanguages + ' (total: ' + TARGET_DB.NGON_NGU.countDocuments({}) + ')');
print('QUOC_GIA inserted: ' + insertedCountries + ' (total: ' + TARGET_DB.QUOC_GIA.countDocuments({}) + ')');
print('TINH_THANH inserted: ' + insertedProvinces + ' (total: ' + TARGET_DB.TINH_THANH.countDocuments({}) + ')');
print('DIA_DIEM inserted: ' + insertedPlaces + ' (total: ' + TARGET_DB.DIA_DIEM.countDocuments({}) + ')');
print('SUCCESS: Optional demo catalog seed completed idempotently.');
