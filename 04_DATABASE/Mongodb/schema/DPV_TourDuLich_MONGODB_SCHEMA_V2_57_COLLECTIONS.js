/*
 * DPV TOURDULICH — MONGODB DATABASE SCHEMA (STRUCTURE ONLY)
 * Version: 2.1.0 (organization normalized + AUTH-03 OTP pending registration)
 * Target: MongoDB 7.0+ / mongosh 2.x
 * Database: dpv_tour_dulich
 *
 * PURPOSE
 *   One-file, repeatable, structure-only database bootstrap: 57 collections,
 *   JSON Schema validators, indexes, and TTL index for DANG_KY_CHO_XAC_MINH.
 *   Reference seed data (VAI_TRO, LOAI_TOUR) and account bootstrap are intentionally
 *   separated into 04_DATABASE/seed/ and Backend CLI (--seed-admin).
 *
 * SOURCE BASELINE
 *   - DPV_TourDuLich SQL FINAL V2 (56 relational tables; supplied source)
 *   - DPV TourDuLich Flow / State Specification v1.0
 *   - DPV TourDuLich QA / Permission / API Contract
 *   - DPV TourDuLich UX/UI Master Spec
 *   - DPV Technical Blueprint & Project Rules v1.0
 *
 * IMPORTANT DATA-MODEL DECISION
 *   Direct mapping: all 56 SQL tables become 56 MongoDB collections, plus
 *   DANG_KY_CHO_XAC_MINH (collection #57, approved in AUTH-03 D1-D3) for
 *   email OTP registration pending verification with TTL expiration.
 *   This keeps detail records separate for a clear, lossless first migration.
 *   Embedding can be considered later after API lifecycle and update patterns
 *   are measured.
 *
 * SAFETY
 *   - Targets dpv_tour_dulich, keeping the existing DPV_TourDuLich database untouched.
 *   - Does NOT drop the database, collections, indexes, or existing documents.
 *   - Safe to re-run: createCollection is skipped when collection exists;
 *     indexes use stable names; existing documents are never modified or deleted.
 *   - Existing collections receive collMod validators. This does not rewrite or
 *     delete existing documents, but future writes must satisfy known field types.
 *   - Run first against a new/local database. Back up before applying to a DB
 *     containing real data.
 *
 * BUSINESS RULES THAT MUST ALSO BE IMPLEMENTED IN ASP.NET CORE SERVICES
 *   MongoDB validators/indexes do not replace foreign keys, authorization,
 *   ownership, department scope, workflow/state transitions, or transactions.
 *   Booking capacity must be reserved atomically; payment callbacks must be
 *   verified and idempotent; multi-document business operations must use a
 *   transaction on a replica set/sharded cluster. Never trust amounts or final
 *   states sent by Web/Mobile clients.
 */

'use strict';

const DATABASE_NAME = (typeof process !== 'undefined' && process.env && process.env.DPV_MONGODB_DATABASE)
  ? process.env.DPV_MONGODB_DATABASE
  : 'dpv_tour_dulich';
const TARGET_DB = db.getSiblingDB(DATABASE_NAME);
const SCHEMA_VERSION = '2.1.0';

const T = {
  s: { bsonType: 'string' },
  sN: { bsonType: ['string', 'null'] },
  i: { bsonType: ['int', 'long'] },
  iN: { bsonType: ['int', 'long', 'null'] },
  n: { bsonType: ['int', 'long', 'double', 'decimal'] },
  nN: { bsonType: ['int', 'long', 'double', 'decimal', 'null'] },
  d: { bsonType: 'date' },
  dN: { bsonType: ['date', 'null'] },
  oid: { bsonType: 'objectId' },
  oidN: { bsonType: ['objectId', 'null'] },
  dec: { bsonType: 'decimal' },
  decN: { bsonType: ['decimal', 'null'] },
  b: { bsonType: 'bool' },
  bN: { bsonType: ['bool', 'null'] },
  obj: { bsonType: 'object' },
  objN: { bsonType: ['object', 'null'] },
  arr: { bsonType: 'array' },
  arrN: { bsonType: ['array', 'null'] }
};

function objIdArray(items) {
  return { bsonType: 'array', items: { bsonType: 'object', properties: items, additionalProperties: true } };
}
function strArray() { return { bsonType: 'array', items: { bsonType: 'string' } }; }
function embeddedArray(properties, required) {
  return { bsonType: 'array', items: { bsonType: 'object', required: required || [], properties, additionalProperties: true } };
}
function schema(required, properties) {
  return {
    $jsonSchema: {
      bsonType: 'object',
      required: required || [],
      properties: Object.assign({ _id: T.oid }, properties || {}),
      additionalProperties: true
    }
  };
}

const embedded = {
  tourPlace: embeddedArray({
    dia_diem_id: T.oid, thu_tu: T.i, ghi_chu: T.sN
  }, ['dia_diem_id', 'thu_tu']),
  itinerary: embeddedArray({
    _id: T.oid, ngay_thu: T.i, tieu_de: T.s, noi_dung: T.sN,
    dia_diem_id: T.oidN, gio_bat_dau: T.sN, gio_ket_thuc: T.sN, thu_tu: T.i
  }, ['_id', 'ngay_thu', 'tieu_de', 'thu_tu']),
  cancellationRules: embeddedArray({
    _id: T.oid, tu_so_ngay: T.i, den_so_ngay: T.iN,
    phan_tram_hoan: T.dec, ghi_chu: T.sN
  }, ['_id', 'tu_so_ngay', 'phan_tram_hoan']),
  requestedPlaces: embeddedArray({
    _id: T.oid, dia_diem_id: T.oid, thu_tu: T.i,
    so_ngay_du_kien: T.iN, ghi_chu: T.sN
  }, ['_id', 'dia_diem_id', 'thu_tu']),
  quotationItems: embeddedArray({
    _id: T.oid, ten_hang_muc: T.s, so_luong: T.dec,
    don_gia: T.dec, thanh_tien: T.dec, ghi_chu: T.sN
  }, ['_id', 'ten_hang_muc', 'so_luong', 'don_gia', 'thanh_tien']),
  budgetItems: embeddedArray({
    _id: T.oid, ten_hang_muc: T.s, so_tien_du_kien: T.dec, ghi_chu: T.sN
  }, ['_id', 'ten_hang_muc', 'so_tien_du_kien']),
  tourImages: {
    bsonType: ['array', 'null'],
    items: {
      bsonType: 'object',
      required: ['url', 'vi_tri', 'thu_tu'],
      properties: {
        url: T.s,
        tieu_de: T.sN,
        mo_ta: T.sN,
        vi_tri: { bsonType: 'string', enum: ['GALLERY', 'GIOI_THIEU', 'DIEM_DEN', 'LICH_TRINH'] },
        thu_tu: T.i
      },
      additionalProperties: true
    }
  }
};

// 57 collections: 56 SQL-mapped collections from V2 baseline + DANG_KY_CHO_XAC_MINH (AUTH-03).
const COLLECTIONS = [
  ['TAI_KHOAN', ['ten_dang_nhap','email','password_hash','trang_thai'], {
    ten_dang_nhap:T.s, email:T.s, password_hash:T.s, trang_thai:T.s,
    lan_dang_nhap_cuoi:T.dN, ngay_tao:T.d, ngay_cap_nhat:T.d,
    email_da_xac_thuc:T.bN, so_dien_thoai:T.sN, so_lan_dang_nhap_that_bai:T.iN,
    khoa_den:T.dN
  }],
  ['VAI_TRO', ['ma_vai_tro','ten_vai_tro'], { ma_vai_tro:T.s, ten_vai_tro:T.s, mo_ta:T.sN }],
  ['QUYEN', ['ma_quyen','ten_quyen'], { ma_quyen:T.s, ten_quyen:T.s, nhom_quyen:T.sN, mo_ta:T.sN }],
  ['TAI_KHOAN_VAI_TRO', ['tai_khoan_id','vai_tro_id','ngay_gan'], {
    tai_khoan_id:T.oid, vai_tro_id:T.oid, ngay_gan:T.d,
    ngay_ket_thuc:T.dN, nguoi_gan_id:T.oidN, ly_do:T.sN
  }],
  ['VAI_TRO_QUYEN', ['vai_tro_id','quyen_id'], { vai_tro_id:T.oid, quyen_id:T.oid }],
  ['HO_SO_NHAN_SU', ['tai_khoan_id','ma_nhan_su','ho_ten','trang_thai'], {
    tai_khoan_id:T.oid, ma_nhan_su:T.s, ho_ten:T.s, ngay_sinh:T.dN,
    gioi_tinh:T.sN, so_dien_thoai:T.sN, dia_chi:T.sN, ngay_vao_lam:T.dN,
    trang_thai:T.s, ghi_chu:T.sN
  }],
  ['BAN', ['ma_ban','ten_ban','trang_thai'], {
    ma_ban:T.s, ten_ban:T.s, mo_ta:T.sN, linh_vuc_phu_trach:T.sN,
    trang_thai:T.s, ngay_tao:T.d
  }],
  ['PHAN_CONG_BAN', ['nhan_su_id','ban_id','vi_tri_trong_ban','ngay_bat_dau','trang_thai'], {
    nhan_su_id:T.oid, ban_id:T.oid, vi_tri_trong_ban:{bsonType:'string', enum:['TRUONG_BAN','HDV']},
    ngay_bat_dau:T.d, ngay_ket_thuc:T.dN, trang_thai:T.s, nguoi_phan_cong_id:T.oidN, ghi_chu:T.sN
  }],
  ['CHUYEN_MON_HDV', ['nhan_su_id','ten_chuyen_mon'], {
    nhan_su_id:T.oid, ten_chuyen_mon:T.s, cap_do:T.sN, ghi_chu:T.sN
  }],
  ['NGON_NGU', ['ma_ngon_ngu','ten_ngon_ngu','trang_thai'], {
    ma_ngon_ngu:T.s, ten_ngon_ngu:T.s, trang_thai:T.s
  }],
  ['HO_SO_NHAN_SU_NGON_NGU', ['nhan_su_id','ngon_ngu_id'], {
    nhan_su_id:T.oid, ngon_ngu_id:T.oid, trinh_do:T.sN
  }],
  ['KHACH_HANG', ['tai_khoan_id','ma_khach_hang','ho_ten'], {
    tai_khoan_id:T.oid, ma_khach_hang:T.s, ho_ten:T.s, ngay_sinh:T.dN,
    gioi_tinh:T.sN, so_dien_thoai:T.sN, dia_chi:T.sN, quoc_tich:T.sN,
    ngay_tao:T.d
  }],
  ['QUOC_GIA', ['ma_quoc_gia','ten_quoc_gia','trang_thai'], {
    ma_quoc_gia:T.s, ten_quoc_gia:T.s, trang_thai:T.s
  }],
  ['TINH_THANH', ['quoc_gia_id','ten_tinh_thanh','trang_thai'], {
    quoc_gia_id:T.oid, ma_tinh_thanh:T.sN, ten_tinh_thanh:T.s, trang_thai:T.s
  }],
  ['DIA_DIEM', ['tinh_thanh_id','ten_dia_diem','trang_thai'], {
    tinh_thanh_id:T.oid, ma_dia_diem:T.sN, ten_dia_diem:T.s,
    dia_chi:T.sN, mo_ta:T.sN, loai_dia_diem:T.sN, trang_thai:T.s
  }],
  ['LOAI_TOUR', ['ma_loai_tour','ten_loai_tour','trang_thai'], {
    ma_loai_tour:T.s, ten_loai_tour:T.s, mo_ta:T.sN,
    trang_thai:T.s, ngay_tao:T.d, ngay_cap_nhat:T.d
  }],
  ['TOUR', ['ma_tour','ten_tour','so_ngay','so_dem','gia_nguoi_lon','so_nguoi_toi_thieu','loai_tour_id','ban_id','trang_thai','nguoi_tao_id'], {
    ma_tour:T.s, ten_tour:T.s, mo_ta_ngan:T.sN, mo_ta:T.sN,
    so_ngay:T.i, so_dem:T.i, gia_nguoi_lon:T.dec, gia_tre_em:T.decN,
    gia_em_be:T.decN, so_nguoi_toi_thieu:T.i, so_nguoi_toi_da:T.iN,
    loai_tour_id:T.oid, ban_id:T.oid, trang_thai:{bsonType:'string', enum:['NHAP','CHO_DUYET','DA_DUYET','TU_CHOI','CONG_KHAI','NGUNG_BAN']},
    nguoi_tao_id:T.oid, nguoi_duyet_id:T.oidN, ngay_tao:T.d,
    ngay_duyet:T.dN, ly_do_tu_choi:T.sN,
    anh_bia:T.sN, hinh_anh:embedded.tourImages
  }],
  ['DOT_KHOI_HANH', ['tour_id','ma_dot','ngay_khoi_hanh','ngay_ket_thuc','so_cho_toi_da','so_cho_da_dat','gia_nguoi_lon','trang_thai'], {
    tour_id:T.oid, ma_dot:T.s, ngay_khoi_hanh:T.d, ngay_ket_thuc:T.d,
    so_cho_toi_da:T.i, so_cho_da_dat:T.i, gia_nguoi_lon:T.dec,
    gia_tre_em:T.decN, gia_em_be:T.decN,
    trang_thai:{bsonType:'string', enum:['MOI_TAO','MO_DANG_KY','DA_DAY','DONG_DANG_KY','DA_KHOI_HANH','DANG_DI','DA_HOAN_THANH','DA_HUY']},
    ngay_tao:T.d
  }],
  ['PHAN_CONG_HDV', ['dot_khoi_hanh_id','nhan_su_id','vai_tro','trang_thai'], {
    dot_khoi_hanh_id:T.oid, nhan_su_id:T.oid,
    vai_tro:T.s,
    ngay_phan_cong:T.d, trang_thai:T.s, ghi_chu:T.sN
  }],
  ['TIEN_TRINH_TOUR', ['dot_khoi_hanh_id','nhan_su_id','noi_dung','thoi_gian_cap_nhat'], {
    dot_khoi_hanh_id:T.oid, nhan_su_id:T.oid, lich_trinh_id:T.oidN,
    noi_dung:T.s, thoi_gian_cap_nhat:T.d
  }],
  ['HINH_ANH_TIEN_TRINH', ['tien_trinh_id','duong_dan'], {
    tien_trinh_id:T.oid, duong_dan:T.s, mo_ta:T.sN
  }],
  ['CHINH_SACH_HUY', ['ten_chinh_sach','ngay_ap_dung'], {
    ten_chinh_sach:T.s, mo_ta:T.sN, trang_thai:T.s,
    ngay_ap_dung:T.d, ngay_ket_thuc:T.dN
  }],
  ['BOOKING', ['ma_booking','khach_hang_id','dot_khoi_hanh_id','tong_so_nguoi','tong_tien','trang_thai','payment_status'], {
    ma_booking:T.s, khach_hang_id:T.oid, dot_khoi_hanh_id:T.oid,
    chinh_sach_huy_id:T.oidN, thoi_gian_dat:T.d, thoi_gian_het_han_giu_cho:T.dN,
    so_nguoi_lon:T.i, so_tre_em:T.i, so_em_be:T.i, tong_so_nguoi:T.i,
    gia_nguoi_lon:T.dec, gia_tre_em:T.decN, gia_em_be:T.decN, tong_tien:T.dec,
    trang_thai:{bsonType:'string', enum:['CHO_THANH_TOAN','DA_THANH_TOAN','DA_XAC_NHAN','HOAN_THANH','DA_HUY','HET_HAN']},
    payment_status:{bsonType:'string', enum:['CHO_THANH_TOAN','DANG_XU_LY','THANH_CONG','THAT_BAI']},
    ghi_chu:T.sN, currency:T.s,
    capacity_seats:T.i, price_snapshot_at:T.d
  }],
  ['TOUR_DIA_DIEM', ['tour_id','dia_diem_id','thu_tu'], { tour_id:T.oid, dia_diem_id:T.oid, thu_tu:T.i, ghi_chu:T.sN }],
  ['LICH_TRINH', ['dot_khoi_hanh_id','ngay_thu','tieu_de','thu_tu'], { dot_khoi_hanh_id:T.oid, ngay_thu:T.i, tieu_de:T.s, noi_dung:T.sN, dia_diem_id:T.oidN, gio_bat_dau:T.sN, gio_ket_thuc:T.sN, thu_tu:T.i }],
  ['QUY_TAC_HUY', ['chinh_sach_huy_id','tu_so_ngay','phan_tram_hoan'], { chinh_sach_huy_id:T.oid, tu_so_ngay:T.i, den_so_ngay:T.iN, phan_tram_hoan:T.dec, ghi_chu:T.sN }],
  ['YEU_CAU_TOUR_DIA_DIEM', ['yeu_cau_tour_id','dia_diem_id','thu_tu'], { yeu_cau_tour_id:T.oid, dia_diem_id:T.oid, thu_tu:T.i, so_ngay_du_kien:T.iN, ghi_chu:T.sN }],
  ['CHI_TIET_BAO_GIA', ['bao_gia_id','ten_hang_muc','so_luong','don_gia','thanh_tien'], { bao_gia_id:T.oid, ten_hang_muc:T.s, so_luong:T.dec, don_gia:T.dec, thanh_tien:T.dec, ghi_chu:T.sN }],
  ['CHI_TIET_NGAN_SACH', ['ngan_sach_dot_id','ten_hang_muc','so_tien_du_kien'], { ngan_sach_dot_id:T.oid, ten_hang_muc:T.s, so_tien_du_kien:T.dec, ghi_chu:T.sN }],
  ['HANH_KHACH', ['booking_id','ho_ten','loai_hanh_khach','la_nguoi_lien_he'], {
    booking_id:T.oid, ho_ten:T.s, ngay_sinh:T.dN, gioi_tinh:T.sN,
    loai_hanh_khach:T.s, so_giay_to:T.sN, quoc_tich:T.sN,
    so_dien_thoai:T.sN, email:T.sN, la_nguoi_lien_he:T.b, ghi_chu:T.sN
  }],
  ['THANH_TOAN', ['booking_id','ma_giao_dich','so_tien','phuong_thuc','loai_thanh_toan','trang_thai'], {
    booking_id:T.oid, ma_giao_dich:T.s, so_tien:T.dec, phuong_thuc:T.s,
    loai_thanh_toan:T.s,
    trang_thai:{bsonType:'string', enum:['CHO_THANH_TOAN','DANG_XU_LY','THANH_CONG','THAT_BAI']},
    thoi_gian_thanh_toan:T.dN, du_lieu_giao_dich:T.objN, ghi_chu:T.sN,
    provider_reference:T.sN, idempotency_key:T.sN
  }],
  ['DOI_SOAT_GIAO_DICH', ['thanh_toan_id','nguoi_doi_soat_id','trang_thai','thoi_gian_doi_soat'], {
    thanh_toan_id:T.oid, nguoi_doi_soat_id:T.oid, trang_thai:T.s,
    ghi_chu:T.sN, thoi_gian_doi_soat:T.d
  }],
  ['HUY_BOOKING', ['booking_id','loai_nguoi_huy','ly_do','phan_tram_hoan','so_tien_hoan_du_kien','trang_thai'], {
    booking_id:T.oid, nguoi_huy_id:T.oidN, loai_nguoi_huy:T.s,
    ly_do:T.s, thoi_gian_huy:T.d, phan_tram_hoan:T.dec,
    so_tien_hoan_du_kien:T.dec, trang_thai:T.s
  }],
  ['HOAN_TIEN', ['booking_id','so_tien','trang_thai','thoi_gian_tao'], {
    booking_id:T.oid, huy_booking_id:T.oidN, so_tien:T.dec, ly_do:T.sN,
    trang_thai:T.s, nguoi_xu_ly_id:T.oidN, thoi_gian_tao:T.d,
    thoi_gian_hoan:T.dN, ma_giao_dich_hoan:T.sN, ghi_chu:T.sN,
    thanh_toan_id:T.oidN, idempotency_key:T.sN
  }],
  ['YEU_CAU_TOUR_RIENG', ['ma_yeu_cau','khach_hang_id','ten_yeu_cau','trang_thai'], {
    ma_yeu_cau:T.s, khach_hang_id:T.oid, ten_yeu_cau:T.s,
    ngay_khoi_hanh_du_kien:T.dN, ngay_ket_thuc_du_kien:T.dN,
    so_nguoi_lon:T.i, so_tre_em:T.i, so_em_be:T.i,
    ngan_sach_du_kien:T.decN, yeu_cau_dac_biet:T.sN,
    trang_thai:{bsonType:'string', enum:['MOI_TAO','DA_TIEP_NHAN','DANG_XU_LY','CHO_BAO_GIA','DA_BAO_GIA','KHACH_DANG_XEM','KHACH_DA_XAC_NHAN','HOAN_TAT','KHACH_TU_CHOI','HUY']},
    ngay_tao:T.d, ngay_cap_nhat:T.d
  }],
  ['PHAN_CONG_YEU_CAU_TOUR', ['yeu_cau_tour_id','ban_id','nguoi_phan_cong_id','trang_thai'], {
    yeu_cau_tour_id:T.oid, ban_id:T.oid, nguoi_phan_cong_id:T.oid,
    nguoi_tiep_nhan_id:T.oidN, trang_thai:T.s,
    ngay_phan_cong:T.d, ngay_phan_hoi:T.dN, ghi_chu:T.sN
  }],
  ['BAO_GIA_TOUR_RIENG', ['yeu_cau_tour_id','ma_bao_gia','phien_ban','tong_so_tien','trang_thai','nguoi_lap_id'], {
    yeu_cau_tour_id:T.oid, ma_bao_gia:T.s, phien_ban:T.i,
    tong_so_tien:T.dec, thoi_gian_hieu_luc_den:T.dN,
    trang_thai:T.s, nguoi_lap_id:T.oid, ngay_tao:T.d,
    ghi_chu:T.sN
  }],
  ['TOUR_TU_YEU_CAU', ['yeu_cau_tour_id','bao_gia_id','tour_id','nguoi_tao_id'], {
    yeu_cau_tour_id:T.oid, bao_gia_id:T.oid, tour_id:T.oid,
    nguoi_tao_id:T.oid, ngay_tao:T.d, dot_khoi_hanh_id:T.oidN
  }],
  ['NGAN_SACH_DOT', ['dot_khoi_hanh_id','tong_ngan_sach','nguoi_lap_id'], {
    dot_khoi_hanh_id:T.oid, tong_ngan_sach:T.dec,
    nguoi_lap_id:T.oid, ngay_lap:T.d, ghi_chu:T.sN,
    chi_tiet:embedded.budgetItems
  }],
  ['CHI_PHI', ['dot_khoi_hanh_id','nguoi_tao_id','ten_chi_phi','so_tien','loai_chi_phi','la_phat_sinh','thoi_gian_chi','trang_thai'], {
    dot_khoi_hanh_id:T.oid, nguoi_tao_id:T.oid, ten_chi_phi:T.s,
    so_tien:T.dec, loai_chi_phi:T.s, la_phat_sinh:T.b,
    thoi_gian_chi:T.d, trang_thai:T.s, ghi_chu:T.sN, ngay_tao:T.d
  }],
  ['CHUNG_TU_CHI_PHI', ['chi_phi_id','loai_chung_tu','duong_dan'], {
    chi_phi_id:T.oid, loai_chung_tu:T.s, duong_dan:T.s,
    mo_ta:T.sN, ngay_tao:T.d
  }],
  ['DUYET_CHI_PHI', ['chi_phi_id','nguoi_duyet_id','hanh_dong','thoi_gian'], {
    chi_phi_id:T.oid, nguoi_duyet_id:T.oid, hanh_dong:T.s,
    ghi_chu:T.sN, thoi_gian:T.d
  }],
  ['SU_CO_TOUR', ['dot_khoi_hanh_id','nguoi_bao_cao_id','tieu_de','mo_ta','loai_su_co','muc_do','thoi_gian_xay_ra','trang_thai'], {
    dot_khoi_hanh_id:T.oid, nguoi_bao_cao_id:T.oid, tieu_de:T.s,
    mo_ta:T.s, loai_su_co:T.s, muc_do:T.s, thoi_gian_xay_ra:T.d,
    trang_thai:T.s, phuong_an_xu_ly:T.sN, ngay_tao:T.d
  }],
  ['CHUNG_TU_SU_CO', ['su_co_id','loai_chung_tu','duong_dan'], {
    su_co_id:T.oid, loai_chung_tu:T.s, duong_dan:T.s,
    mo_ta:T.sN, ngay_tao:T.d
  }],
  ['THAY_DOI_LICH_TRINH', ['dot_khoi_hanh_id','nguoi_de_xuat_id','noi_dung_moi','ly_do','trang_thai'], {
    dot_khoi_hanh_id:T.oid, su_co_id:T.oidN, nguoi_de_xuat_id:T.oid,
    noi_dung_cu:T.sN, noi_dung_moi:T.s, ly_do:T.s,
    trang_thai:T.s, ngay_de_xuat:T.d, ngay_xu_ly:T.dN
  }],
  ['PHAN_HOI_THAY_DOI', ['thay_doi_id','booking_id','trang_thai'], {
    thay_doi_id:T.oid, booking_id:T.oid, trang_thai:T.s,
    thoi_gian_phan_hoi:T.dN, ghi_chu:T.sN
  }],
  ['HUY_DOT_KHOI_HANH', ['dot_khoi_hanh_id','nguoi_huy_id','ly_do','trang_thai','phuong_an_xu_ly'], {
    dot_khoi_hanh_id:T.oid, su_co_id:T.oidN, nguoi_huy_id:T.oid,
    ly_do:T.s, thoi_gian_huy:T.d, trang_thai:T.s,
    phuong_an_xu_ly:T.s, ghi_chu:T.sN
  }],
  ['CHUYEN_BOOKING', ['booking_id','dot_khoi_hanh_cu_id','dot_khoi_hanh_moi_id','ly_do','nguoi_xu_ly_id','trang_thai'], {
    booking_id:T.oid, dot_khoi_hanh_cu_id:T.oid,
    dot_khoi_hanh_moi_id:T.oid, ly_do:T.s, nguoi_xu_ly_id:T.oid,
    thoi_gian_chuyen:T.d, trang_thai:T.s, ghi_chu:T.sN
  }],
  ['DANH_GIA_TOUR', ['booking_id','khach_hang_id','so_sao','ngay_danh_gia','trang_thai'], {
    booking_id:T.oid, khach_hang_id:T.oid, so_sao:{bsonType:['int','long'], minimum:1, maximum:5},
    noi_dung:T.sN, ngay_danh_gia:T.d, trang_thai:T.s
  }],
  ['TOUR_YEU_THICH', ['khach_hang_id','tour_id','ngay_tao'], {
    khach_hang_id:T.oid, tour_id:T.oid, ngay_tao:T.d
  }],
  ['THONG_BAO', ['nguoi_nhan_id','tieu_de','noi_dung','loai_thong_bao','da_doc','ngay_tao'], {
    nguoi_nhan_id:T.oid, tieu_de:T.s, noi_dung:T.s,
    loai_thong_bao:T.s, da_doc:T.b, duong_dan:T.sN, ngay_tao:T.d,
    resource_type:T.sN, resource_id:T.oidN, read_at:T.dN
  }],
  ['NHAT_KY_HE_THONG', ['hanh_dong','ngay_tao'], {
    tai_khoan_id:T.oidN, hanh_dong:T.s, ten_bang:T.sN,
    id_ban_ghi:T.oidN, du_lieu_cu:T.objN, du_lieu_moi:T.objN,
    dia_chi_ip:T.sN, ngay_tao:T.d, resource_type:T.sN,
    resource_id:T.oidN, ket_qua:T.sN, correlation_id:T.sN
  }],
  ['LIEN_HE', ['ho_ten','chu_de','noi_dung','trang_thai','ngay_tao'], {
    khach_hang_id:T.oidN, ho_ten:T.s, email:T.sN,
    so_dien_thoai:T.sN, chu_de:T.s, noi_dung:T.s,
    trang_thai:T.s, nguoi_xu_ly_id:T.oidN, ngay_tao:T.d, ngay_xu_ly:T.dN
  }],
  ['PHIEN_DANG_NHAP', ['tai_khoan_id','refresh_token_hash','thoi_gian_tao','thoi_gian_het_han','trang_thai'], {
    tai_khoan_id:T.oid, refresh_token_hash:T.s,
    thoi_gian_tao:T.d, thoi_gian_het_han:T.d,
    thoi_gian_dang_xuat:T.dN, trang_thai:T.s,
    dia_chi_ip:T.sN, user_agent:T.sN, token_family_id:T.oidN,
    replaced_by_session_id:T.oidN
  }],
  ['DAT_LAI_MAT_KHAU', ['tai_khoan_id','token_hash','thoi_gian_tao','thoi_gian_het_han','trang_thai'], {
    tai_khoan_id:T.oid, token_hash:T.s, thoi_gian_tao:T.d,
    thoi_gian_het_han:T.d, thoi_gian_su_dung:T.dN, trang_thai:T.s
  }],
  ['LICH_SU_VAI_TRO', ['tai_khoan_id','vai_tro_id','hanh_dong','ngay_tao'], {
    tai_khoan_id:T.oid, vai_tro_id:T.oid, hanh_dong:T.s,
    thoi_gian_bat_dau:T.dN, thoi_gian_ket_thuc:T.dN,
    nguoi_thuc_hien_id:T.oidN, ly_do:T.sN, ngay_tao:T.d
  }],
  ['DANG_KY_CHO_XAC_MINH', [
    'ten_dang_nhap','email','password_hash','otp_hash',
    'thoi_gian_het_han_otp','so_lan_nhap_sai','so_lan_gui_otp',
    'thoi_gian_gui_lai_tiep_theo','trang_thai_gui_otp',
    'ngay_tao','ngay_cap_nhat','thoi_gian_het_han'
  ], {
    ten_dang_nhap:T.s, email:T.s, password_hash:T.s, otp_hash:T.s,
    thoi_gian_het_han_otp:T.d,
    so_lan_nhap_sai:{ bsonType: ['int', 'long'], minimum: 0 },
    so_lan_gui_otp:{ bsonType: ['int', 'long'], minimum: 0 },
    thoi_gian_gui_lai_tiep_theo:T.d,
    trang_thai_gui_otp:{ bsonType: 'string', enum: ['DANG_GUI', 'DA_GUI', 'GUI_THAT_BAI'] },
    otp_hash_truoc:T.sN,
    thoi_gian_het_han_otp_truoc:T.dN,
    so_lan_nhap_sai_truoc:T.iN,
    ngay_tao:T.d, ngay_cap_nhat:T.d, thoi_gian_het_han:T.d
  }]
];

const INDEXES = {
  TAI_KHOAN: [
    [{ten_dang_nhap:1},{unique:true,name:'uq_tai_khoan_ten_dang_nhap'}],
    [{email:1},{unique:true,name:'uq_tai_khoan_email'}],
    [{trang_thai:1},{name:'ix_tai_khoan_trang_thai'}]
  ],
  VAI_TRO: [[{ma_vai_tro:1},{unique:true,name:'uq_vai_tro_ma'}]],
  QUYEN: [[{ma_quyen:1},{unique:true,name:'uq_quyen_ma'}]],
  TAI_KHOAN_VAI_TRO: [
    [{tai_khoan_id:1,vai_tro_id:1},{unique:true,name:'uq_tai_khoan_vai_tro'}],
    [{tai_khoan_id:1,ngay_ket_thuc:1},{name:'ix_tkv_tai_khoan_hieu_luc'}]
  ],
  VAI_TRO_QUYEN: [[{vai_tro_id:1,quyen_id:1},{unique:true,name:'uq_vai_tro_quyen'}]],
  HO_SO_NHAN_SU: [
    [{tai_khoan_id:1},{unique:true,name:'uq_ho_so_nhan_su_tai_khoan'}],
    [{ma_nhan_su:1},{unique:true,name:'uq_ho_so_nhan_su_ma'}],
    [{trang_thai:1},{name:'ix_ho_so_nhan_su_trang_thai'}]
  ],
  BAN: [[{ma_ban:1},{unique:true,name:'uq_ban_ma'}]],
  PHAN_CONG_BAN: [
    [{nhan_su_id:1,ban_id:1,trang_thai:1},{name:'ix_phan_cong_ban_staff_department_status'}],
    [{ban_id:1,vi_tri_trong_ban:1,trang_thai:1},{name:'ix_phan_cong_ban_department_position'}],
    [{ban_id:1},{unique:true,partialFilterExpression:{vi_tri_trong_ban:'TRUONG_BAN',trang_thai:'DANG_THAM_GIA',ngay_ket_thuc:null},name:'uq_one_active_department_leader'}],
    [{nhan_su_id:1,ban_id:1},{unique:true,partialFilterExpression:{trang_thai:'DANG_THAM_GIA',ngay_ket_thuc:null},name:'uq_active_staff_department'}]
  ],
  CHUYEN_MON_HDV: [[{nhan_su_id:1},{name:'ix_chuyen_mon_hdv_nhan_su'}]],
  NGON_NGU: [[{ma_ngon_ngu:1},{unique:true,name:'uq_ngon_ngu_ma'}]],
  HO_SO_NHAN_SU_NGON_NGU: [[{nhan_su_id:1,ngon_ngu_id:1},{unique:true,name:'uq_ho_so_nhan_su_ngon_ngu'}]],
  KHACH_HANG: [
    [{tai_khoan_id:1},{unique:true,name:'uq_khach_hang_tai_khoan'}],
    [{ma_khach_hang:1},{unique:true,name:'uq_khach_hang_ma'}]
  ],
  QUOC_GIA: [
    [{ma_quoc_gia:1},{unique:true,name:'uq_quoc_gia_ma'}],
    [{ten_quoc_gia:1},{unique:true,name:'uq_quoc_gia_ten'}]
  ],
  TINH_THANH: [[{quoc_gia_id:1,ten_tinh_thanh:1},{unique:true,name:'uq_tinh_thanh_quoc_gia_ten'}]],
  DIA_DIEM: [
    [{tinh_thanh_id:1,ten_dia_diem:1},{unique:true,name:'uq_dia_diem_tinh_ten'}],
    [{ten_dia_diem:'text',mo_ta:'text'},{name:'tx_dia_diem_tim_kiem'}]
  ],
  LOAI_TOUR: [
    [{ma_loai_tour:1},{unique:true,name:'uq_loai_tour_ma'}],
    [{ten_loai_tour:1},{unique:true,name:'uq_loai_tour_ten'}]
  ],
  TOUR: [
    [{ban_id:1,trang_thai:1},{name:'ix_tour_department_status'}],
    [{ma_tour:1},{unique:true,name:'uq_tour_ma'}],
    [{trang_thai:1,ngay_tao:-1},{name:'ix_tour_trang_thai_created'}],
    [{loai_tour_id:1,trang_thai:1},{name:'ix_tour_loai_trang_thai'}],
    [{ten_tour:'text',mo_ta:'text',mo_ta_ngan:'text'},{name:'tx_tour_tim_kiem'}]
  ],
  DOT_KHOI_HANH: [
    [{ma_dot:1},{unique:true,name:'uq_dot_ma'}],
    [{tour_id:1,ngay_khoi_hanh:1},{name:'ix_dot_tour_ngay'}],
    [{trang_thai:1,ngay_khoi_hanh:1},{name:'ix_dot_trang_thai_ngay'}]
  ],
  PHAN_CONG_HDV: [
    [{dot_khoi_hanh_id:1,nhan_su_id:1,trang_thai:1},{name:'ix_phan_cong_hdv_guide_status'}],
    [{nhan_su_id:1,trang_thai:1},{name:'ix_phan_cong_hdv_guide'}]
  ],
  TIEN_TRINH_TOUR: [[{dot_khoi_hanh_id:1,thoi_gian_cap_nhat:-1},{name:'ix_tien_trinh_dot_time'}]],
  HINH_ANH_TIEN_TRINH: [[{tien_trinh_id:1},{name:'ix_hinh_anh_tien_trinh'}]],
  CHINH_SACH_HUY: [[{trang_thai:1,ngay_ap_dung:1,ngay_ket_thuc:1},{name:'ix_chinh_sach_huy_hieu_luc'}]],
  BOOKING: [
    [{ma_booking:1},{unique:true,name:'uq_booking_ma'}],
    [{khach_hang_id:1,thoi_gian_dat:-1},{name:'ix_booking_customer_date'}],
    [{dot_khoi_hanh_id:1,trang_thai:1},{name:'ix_booking_departure_status'}],
    [{trang_thai:1,thoi_gian_het_han_giu_cho:1},{name:'ix_booking_expiry_worker'}]
  ],
  TOUR_DIA_DIEM: [[{tour_id:1,thu_tu:1},{unique:true,name:'uq_tour_dia_diem_order'}],[{dia_diem_id:1},{name:'ix_tour_dia_diem_place'}]],
  LICH_TRINH: [[{dot_khoi_hanh_id:1,ngay_thu:1,thu_tu:1},{unique:true,name:'uq_lich_trinh_order'}],[{dia_diem_id:1},{name:'ix_lich_trinh_place'}]],
  QUY_TAC_HUY: [[{chinh_sach_huy_id:1,tu_so_ngay:1},{name:'ix_quy_tac_huy_policy'}]],
  YEU_CAU_TOUR_DIA_DIEM: [[{yeu_cau_tour_id:1,thu_tu:1},{unique:true,name:'uq_yct_dia_diem_order'}],[{dia_diem_id:1},{name:'ix_yct_dia_diem_place'}]],
  CHI_TIET_BAO_GIA: [[{bao_gia_id:1},{name:'ix_chi_tiet_bao_gia_parent'}]],
  CHI_TIET_NGAN_SACH: [[{ngan_sach_dot_id:1},{name:'ix_chi_tiet_ngan_sach_parent'}]],
  HANH_KHACH: [[{booking_id:1},{name:'ix_hanh_khach_booking'}]],
  THANH_TOAN: [
    [{ma_giao_dich:1},{unique:true,name:'uq_thanh_toan_ma_giao_dich'}],
    [{booking_id:1,ngay_tao:-1},{name:'ix_thanh_toan_booking'}],
    [{idempotency_key:1},{unique:true,partialFilterExpression:{idempotency_key:{$type:'string'}},name:'uq_thanh_toan_idempotency'}]
  ],
  DOI_SOAT_GIAO_DICH: [[{thanh_toan_id:1,thoi_gian_doi_soat:-1},{name:'ix_doi_soat_thanh_toan'}]],
  HUY_BOOKING: [[{booking_id:1,thoi_gian_huy:-1},{name:'ix_huy_booking_booking'}]],
  HOAN_TIEN: [
    [{booking_id:1,thoi_gian_tao:-1},{name:'ix_hoan_tien_booking'}],
    [{ma_giao_dich_hoan:1},{unique:true,partialFilterExpression:{ma_giao_dich_hoan:{$type:'string'}},name:'uq_hoan_tien_ma_giao_dich'}],
    [{idempotency_key:1},{unique:true,partialFilterExpression:{idempotency_key:{$type:'string'}},name:'uq_hoan_tien_idempotency'}]
  ],
  YEU_CAU_TOUR_RIENG: [
    [{ma_yeu_cau:1},{unique:true,name:'uq_yeu_cau_tour_ma'}],
    [{khach_hang_id:1,ngay_tao:-1},{name:'ix_yeu_cau_tour_customer'}],
    [{trang_thai:1,ngay_tao:-1},{name:'ix_yeu_cau_tour_state'}]
  ],
  PHAN_CONG_YEU_CAU_TOUR: [
    [{yeu_cau_tour_id:1,ban_id:1},{name:'ix_phan_cong_yct_request_department'}],
    [{ban_id:1,trang_thai:1},{name:'ix_phan_cong_yct_department_state'}]
  ],
  BAO_GIA_TOUR_RIENG: [
    [{ma_bao_gia:1},{unique:true,name:'uq_bao_gia_ma'}],
    [{yeu_cau_tour_id:1,phien_ban:1},{unique:true,name:'uq_bao_gia_request_version'}]
  ],
  TOUR_TU_YEU_CAU: [
    [{yeu_cau_tour_id:1},{unique:true,name:'uq_tour_tu_yeu_cau_request'}],
    [{tour_id:1},{name:'ix_tour_tu_yeu_cau_tour'}]
  ],
  NGAN_SACH_DOT: [[{dot_khoi_hanh_id:1},{name:'ix_ngan_sach_departure'}]],
  CHI_PHI: [
    [{dot_khoi_hanh_id:1,thoi_gian_chi:-1},{name:'ix_chi_phi_departure_date'}],
    [{trang_thai:1,ngay_tao:-1},{name:'ix_chi_phi_status'}]
  ],
  CHUNG_TU_CHI_PHI: [[{chi_phi_id:1},{name:'ix_chung_tu_chi_phi'}]],
  DUYET_CHI_PHI: [[{chi_phi_id:1,thoi_gian:-1},{name:'ix_duyet_chi_phi_history'}]],
  SU_CO_TOUR: [
    [{dot_khoi_hanh_id:1,trang_thai:1},{name:'ix_su_co_departure_status'}],
    [{thoi_gian_xay_ra:-1},{name:'ix_su_co_time'}]
  ],
  CHUNG_TU_SU_CO: [[{su_co_id:1},{name:'ix_chung_tu_su_co'}]],
  THAY_DOI_LICH_TRINH: [[{dot_khoi_hanh_id:1,trang_thai:1},{name:'ix_thay_doi_lich_trinh_state'}]],
  PHAN_HOI_THAY_DOI: [[{thay_doi_id:1,booking_id:1},{unique:true,name:'uq_phan_hoi_thay_doi_booking'}]],
  HUY_DOT_KHOI_HANH: [[{dot_khoi_hanh_id:1},{unique:true,name:'uq_huy_dot_khoi_hanh'}]],
  CHUYEN_BOOKING: [
    [{booking_id:1,thoi_gian_chuyen:-1},{name:'ix_chuyen_booking_booking'}],
    [{dot_khoi_hanh_moi_id:1,trang_thai:1},{name:'ix_chuyen_booking_departure_new'}]
  ],
  DANH_GIA_TOUR: [
    [{booking_id:1,khach_hang_id:1},{unique:true,name:'uq_danh_gia_booking_customer'}],
    [{trang_thai:1,ngay_danh_gia:-1},{name:'ix_danh_gia_public'}]
  ],
  TOUR_YEU_THICH: [[{khach_hang_id:1,tour_id:1},{unique:true,name:'uq_tour_yeu_thich_customer_tour'}]],
  THONG_BAO: [[{nguoi_nhan_id:1,da_doc:1,ngay_tao:-1},{name:'ix_thong_bao_inbox'}]],
  NHAT_KY_HE_THONG: [
    [{tai_khoan_id:1,ngay_tao:-1},{name:'ix_nhat_ky_actor_date'}],
    [{resource_type:1,resource_id:1,ngay_tao:-1},{name:'ix_nhat_ky_resource'}]
  ],
  LIEN_HE: [[{trang_thai:1,ngay_tao:-1},{name:'ix_lien_he_status_date'}]],
  PHIEN_DANG_NHAP: [
    [{refresh_token_hash:1},{unique:true,name:'uq_phien_dang_nhap_refresh_hash'}],
    [{tai_khoan_id:1,trang_thai:1},{name:'ix_phien_dang_nhap_account_status'}],
    [{thoi_gian_het_han:1,trang_thai:1},{name:'ix_phien_dang_nhap_expiry'}]
  ],
  DAT_LAI_MAT_KHAU: [
    [{token_hash:1},{unique:true,name:'uq_dat_lai_mat_khau_token_hash'}],
    [{tai_khoan_id:1,trang_thai:1},{name:'ix_dat_lai_mat_khau_account'}]
  ],
  LICH_SU_VAI_TRO: [[{tai_khoan_id:1,ngay_tao:-1},{name:'ix_lich_su_vai_tro_account'}]],
  DANG_KY_CHO_XAC_MINH: [
    [{email:1},{unique:true,name:'uq_dang_ky_cho_xac_minh_email'}],
    [{ten_dang_nhap:1},{name:'ix_dang_ky_cho_xac_minh_ten_dang_nhap'}],
    [{thoi_gian_het_han:1},{expireAfterSeconds:0,name:'ttl_dang_ky_cho_xac_minh_het_han'}]
  ]
};

print('=== DPV TourDuLich MongoDB schema setup ===');
print('Database: ' + DATABASE_NAME);
print('Schema version: ' + SCHEMA_VERSION);
print('');

let createdCount = 0;
let updatedValidatorCount = 0;

for (const [name, required, properties] of COLLECTIONS) {
  const validator = schema(required, properties);
  const exists = TARGET_DB.getCollectionInfos({ name }).length > 0;
  if (!exists) {
    TARGET_DB.createCollection(name, {
      validator,
      validationLevel: 'strict',
      validationAction: 'error'
    });
    createdCount++;
    print('[CREATED] ' + name);
  } else {
    TARGET_DB.runCommand({
      collMod: name,
      validator,
      validationLevel: 'strict',
      validationAction: 'error'
    });
    updatedValidatorCount++;
    print('[VALIDATOR UPDATED] ' + name);
  }
}

let indexCount = 0;
for (const [collectionName, definitions] of Object.entries(INDEXES)) {
  for (const [keys, options] of definitions) {
    TARGET_DB.getCollection(collectionName).createIndex(keys, options);
    indexCount++;
  }
}
print('');
print('[INDEXES] Ensured ' + indexCount + ' indexes.');

// Seed data (VAI_TRO, LOAI_TOUR, ADMIN bootstrap, optional demo catalog) is intentionally
// separated from schema initialization. Run 04_DATABASE/seed/01_seed_reference_data.js
// after schema setup.

// Store a schema marker for diagnostics; never overwrite existing initialization timestamp.
TARGET_DB.getCollection('SCHEMA_VERSION').updateOne(
  { _id: 'DPV_TOUR_DULICH' },
  {
    $setOnInsert: { database: DATABASE_NAME, initialized_at: new Date() },
    $set: { version: SCHEMA_VERSION, updated_at: new Date() }
  },
  { upsert: true }
);

const actualCollections = TARGET_DB.getCollectionNames().sort();
const expectedNames = COLLECTIONS.map(x => x[0]).sort();
const missing = expectedNames.filter(x => !actualCollections.includes(x));
const counts = {};
for (const name of expectedNames) counts[name] = TARGET_DB.getCollection(name).countDocuments({});

print('');
print('=== VERIFICATION (SCHEMA STRUCTURE ONLY) ===');
print('Expected domain collections: ' + expectedNames.length);
print('Created in this run: ' + createdCount);
print('Existing validators updated: ' + updatedValidatorCount);
print('Indexes ensured: ' + indexCount);
print('Missing expected collections: ' + (missing.length ? missing.join(', ') : 'none'));
print('Total existing documents preserved across expected collections: ' + Object.values(counts).reduce((a,b) => a+b,0));

if (missing.length) {
  throw new Error('Schema verification failed. Missing collections: ' + missing.join(', '));
}

print('');
print('SUCCESS: DPV TourDuLich MongoDB schema (57 collections) is initialized.');
print('NOTE: SCHEMA_VERSION is a metadata collection; official schema collection count is ' + expectedNames.length + '.');
print('NEXT: run 04_DATABASE/seed/01_seed_reference_data.js for mandatory reference data, then Backend CLI --seed-admin.');
