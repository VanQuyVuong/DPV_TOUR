/*
 * DPV TOURDULICH — OPTIONAL DEMO OPERATIONAL SEED (LOCAL / DEV TESTING ONLY)
 * Target Database: dpv_tour_dulich (override via DPV_MONGODB_DATABASE env if needed)
 *
 * PURPOSE
 *   Optional, idempotent operational dataset strictly conforming to MongoDB Schema V2
 *   (57 collections) so developers can immediately test ADMIN, TRUONG_BAN (TB-01..TB-06)
 *   and HDV (HDV-01..HDV-03) on Web & WPF Desktop without waiting for Manager/Customer UI:
 *   - HO_SO_NHAN_SU for demo_quanly (creator), demo_truongban (department head), demo_hdv (guide)
 *   - PHAN_CONG_BAN assigning demo_truongban as TRUONG_BAN of BAN_NOI_DIA
 *   - 3 TOUR records in BAN_NOI_DIA (2 CHO_DUYET ready for Approve / Request-Changes, 1 CONG_KHAI)
 *   - TOUR_DIA_DIEM links to DIA_DIEM seeded by 03_seed_demo_catalog.js
 *   - 2 DOT_KHOI_HANH departures (MO_DANG_KY)
 *   - PHAN_CONG_HDV assigning demo_hdv as HDV_CHINH
 *   - LICH_TRINH (day-by-day itinerary) & TIEN_TRINH_TOUR (read-only operational note)
 *   - 1 demo KHACH_HANG + 1 paid BOOKING (DA_THANH_TOAN) + 3 HANH_KHACH (1 contact + 2 companions)
 *
 * PREREQUISITES
 *   1. 04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js
 *   2. 04_DATABASE/seed/01_seed_reference_data.js
 *   3. 04_DATABASE/seed/02_seed_default_accounts.js
 *   4. 04_DATABASE/seed/03_seed_demo_catalog.js
 *
 * SAFETY
 *   - Refuses to run in production environments.
 *   - NEVER modifies TAI_KHOAN, passwords, roles, or drops/overwrites existing documents.
 *   - Uses updateOne + $setOnInsert (upsert: true) throughout for 100% idempotency.
 */

'use strict';

const env = (typeof process !== 'undefined' && process && process.env) ? process.env : {};
const DATABASE_NAME = env.DPV_MONGODB_DATABASE || 'dpv_tour_dulich';

const envMarkers = [env.NODE_ENV, env.ASPNETCORE_ENVIRONMENT, env.DPV_ENV]
  .filter(Boolean)
  .map(v => String(v).toLowerCase());
if (envMarkers.includes('production') || /prod/i.test(DATABASE_NAME)) {
  throw new Error('[BLOCKED] 04_seed_demo_operations.js is strictly for Development/Testing and refuses to run in Production.');
}

const TARGET_DB = db.getSiblingDB(DATABASE_NAME);
const now = new Date();
const daysFromNow = (d) => new Date(now.getTime() + d * 24 * 60 * 60 * 1000);
const dec = (str) => NumberDecimal(str);

function upsertIdempotent(collection, filter, insertDoc) {
  const res = collection.updateOne(filter, { $setOnInsert: insertDoc }, { upsert: true });
  return res.upsertedCount > 0 ? 1 : 0;
}

function requireDoc(collection, filter, label) {
  const doc = collection.findOne(filter);
  if (!doc) {
    throw new Error('[PREREQUISITE MISSING] Không tìm thấy ' + label + '. Hãy chạy đủ 01_seed_reference_data.js, 02_seed_default_accounts.js và 03_seed_demo_catalog.js trước.');
  }
  return doc;
}

// 0. Resolve prerequisites from TAI_KHOAN, BAN, LOAI_TOUR, DIA_DIEM
const accManager = requireDoc(TARGET_DB.TAI_KHOAN, { ten_dang_nhap: 'demo_quanly' }, 'TAI_KHOAN(demo_quanly)');
const accTruongBan = requireDoc(TARGET_DB.TAI_KHOAN, { ten_dang_nhap: 'demo_truongban' }, 'TAI_KHOAN(demo_truongban)');
const accHdv = requireDoc(TARGET_DB.TAI_KHOAN, { ten_dang_nhap: 'demo_hdv' }, 'TAI_KHOAN(demo_hdv)');

const banNoiDia = requireDoc(TARGET_DB.BAN, { ma_ban: 'BAN_NOI_DIA' }, 'BAN(BAN_NOI_DIA)');
const loaiThamQuan = requireDoc(TARGET_DB.LOAI_TOUR, { ma_loai_tour: 'THAM_QUAN' }, 'LOAI_TOUR(THAM_QUAN)');
const loaiNghiDuong = requireDoc(TARGET_DB.LOAI_TOUR, { ma_loai_tour: 'NGHI_DUONG' }, 'LOAI_TOUR(NGHI_DUONG)');

const placeHaLong = requireDoc(TARGET_DB.DIA_DIEM, { ma_dia_diem: 'DD-HALONG' }, 'DIA_DIEM(DD-HALONG)');
const placeBaNa = requireDoc(TARGET_DB.DIA_DIEM, { ma_dia_diem: 'DD-BANAHILLS' }, 'DIA_DIEM(DD-BANAHILLS)');
const placeDaLat = requireDoc(TARGET_DB.DIA_DIEM, { ma_dia_diem: 'DD-DALAT-XUANHUONG' }, 'DIA_DIEM(DD-DALAT-XUANHUONG)');

// 1. HO_SO_NHAN_SU (trang_thai = 'HOAT_DONG' matching TourReviewRules.StaffActiveStatus)
let insertedStaff = 0;
insertedStaff += upsertIdempotent(
  TARGET_DB.HO_SO_NHAN_SU,
  { tai_khoan_id: accManager._id },
  {
    tai_khoan_id: accManager._id,
    ma_nhan_su: 'NS-DEMO-QLT01',
    ho_ten: 'Lê Hoàng Quản Lý',
    gioi_tinh: 'NAM',
    so_dien_thoai: '0901000101',
    dia_chi: 'Quận 1, TP. Hồ Chí Minh',
    ngay_vao_lam: daysFromNow(-365),
    trang_thai: 'HOAT_DONG',
    ghi_chu: 'Hồ sơ nhân sự mẫu cho Quản lý tổng (tạo sản phẩm tour)'
  }
);
insertedStaff += upsertIdempotent(
  TARGET_DB.HO_SO_NHAN_SU,
  { tai_khoan_id: accTruongBan._id },
  {
    tai_khoan_id: accTruongBan._id,
    ma_nhan_su: 'NS-DEMO-TB01',
    ho_ten: 'Trần Minh Trưởng Ban',
    gioi_tinh: 'NAM',
    so_dien_thoai: '0902000202',
    dia_chi: 'Quận 3, TP. Hồ Chí Minh',
    ngay_vao_lam: daysFromNow(-300),
    trang_thai: 'HOAT_DONG',
    ghi_chu: 'Trưởng ban phụ trách Ban Du lịch Nội địa'
  }
);
insertedStaff += upsertIdempotent(
  TARGET_DB.HO_SO_NHAN_SU,
  { tai_khoan_id: accHdv._id },
  {
    tai_khoan_id: accHdv._id,
    ma_nhan_su: 'NS-DEMO-HDV01',
    ho_ten: 'Nguyễn Tuấn Anh',
    gioi_tinh: 'NAM',
    so_dien_thoai: '0903000303',
    dia_chi: 'Quận Hải Châu, Đà Nẵng',
    ngay_vao_lam: daysFromNow(-240),
    trang_thai: 'HOAT_DONG',
    ghi_chu: 'Hướng dẫn viên nội địa chuyên tuyến Miền Bắc & Miền Trung'
  }
);

const staffManager = TARGET_DB.HO_SO_NHAN_SU.findOne({ tai_khoan_id: accManager._id });
const staffTruongBan = TARGET_DB.HO_SO_NHAN_SU.findOne({ tai_khoan_id: accTruongBan._id });
const staffHdv = TARGET_DB.HO_SO_NHAN_SU.findOne({ tai_khoan_id: accHdv._id });

// 2. PHAN_CONG_BAN (demo_truongban -> TRUONG_BAN @ BAN_NOI_DIA, demo_hdv -> HDV @ BAN_NOI_DIA)
let insertedDeptAssign = 0;
insertedDeptAssign += upsertIdempotent(
  TARGET_DB.PHAN_CONG_BAN,
  { nhan_su_id: staffTruongBan._id, ban_id: banNoiDia._id, vi_tri_trong_ban: 'TRUONG_BAN' },
  {
    nhan_su_id: staffTruongBan._id,
    ban_id: banNoiDia._id,
    vi_tri_trong_ban: 'TRUONG_BAN',
    ngay_bat_dau: daysFromNow(-180),
    ngay_ket_thuc: null,
    trang_thai: 'DANG_THAM_GIA',
    nguoi_phan_cong_id: staffManager._id,
    ghi_chu: 'Phân công mẫu Trưởng ban phụ trách Ban Du lịch Nội địa'
  }
);
insertedDeptAssign += upsertIdempotent(
  TARGET_DB.PHAN_CONG_BAN,
  { nhan_su_id: staffHdv._id, ban_id: banNoiDia._id, vi_tri_trong_ban: 'HDV' },
  {
    nhan_su_id: staffHdv._id,
    ban_id: banNoiDia._id,
    vi_tri_trong_ban: 'HDV',
    ngay_bat_dau: daysFromNow(-150),
    ngay_ket_thuc: null,
    trang_thai: 'DANG_THAM_GIA',
    nguoi_phan_cong_id: staffManager._id,
    ghi_chu: 'Hướng dẫn viên trực thuộc Ban Du lịch Nội địa'
  }
);

// 3. TOUR (3 tours in BAN_NOI_DIA created by staffManager so staffTruongBan can approve/reject)
let insertedTours = 0;
insertedTours += upsertIdempotent(
  TARGET_DB.TOUR,
  { ma_tour: 'TOUR-DEMO-HL01' },
  {
    ma_tour: 'TOUR-DEMO-HL01',
    ten_tour: 'Khám phá Vịnh Hạ Long — Du thuyền 5 sao 3N2Đ',
    mo_ta_ngan: 'Hành trình du thuyền vịnh di sản, chèo kayak hang Luồn và tham quan đảo Ti Tốp.',
    mo_ta: 'Chương trình 3 ngày 2 đêm khởi hành từ Hà Nội đến Vịnh Hạ Long, bao gồm du thuyền 5 sao, ẩm thực hải sản và hướng dẫn viên suốt tuyến.',
    so_ngay: NumberInt(3),
    so_dem: NumberInt(2),
    gia_nguoi_lon: dec('4290000.00'),
    gia_tre_em: dec('2990000.00'),
    gia_em_be: dec('500000.00'),
    so_nguoi_toi_thieu: NumberInt(4),
    so_nguoi_toi_da: NumberInt(25),
    loai_tour_id: loaiThamQuan._id,
    ban_id: banNoiDia._id,
    trang_thai: 'CHO_DUYET',
    nguoi_tao_id: staffManager._id,
    nguoi_duyet_id: null,
    ngay_tao: daysFromNow(-3),
    ngay_duyet: null,
    ly_do_tu_choi: null
  }
);
insertedTours += upsertIdempotent(
  TARGET_DB.TOUR,
  { ma_tour: 'TOUR-DEMO-DL02' },
  {
    ma_tour: 'TOUR-DEMO-DL02',
    ten_tour: 'Nghỉ dưỡng Đà Lạt Săn Mây — Hồ Xuân Hương 3N2Đ',
    mo_ta_ngan: 'Trải nghiệm khí hậu cao nguyên, săn mây Cầu Đất và nghỉ dưỡng biệt thự thông.',
    mo_ta: 'Tour nghỉ dưỡng 3 ngày 2 đêm tại Đà Lạt dành cho gia đình và nhóm bạn, lịch trình thư giãn và ẩm thực địa phương.',
    so_ngay: NumberInt(3),
    so_dem: NumberInt(2),
    gia_nguoi_lon: dec('3450000.00'),
    gia_tre_em: dec('2350000.00'),
    gia_em_be: dec('400000.00'),
    so_nguoi_toi_thieu: NumberInt(6),
    so_nguoi_toi_da: NumberInt(20),
    loai_tour_id: loaiNghiDuong._id,
    ban_id: banNoiDia._id,
    trang_thai: 'CHO_DUYET',
    nguoi_tao_id: staffManager._id,
    nguoi_duyet_id: null,
    ngay_tao: daysFromNow(-2),
    ngay_duyet: null,
    ly_do_tu_choi: null
  }
);
insertedTours += upsertIdempotent(
  TARGET_DB.TOUR,
  { ma_tour: 'TOUR-DEMO-DN03' },
  {
    ma_tour: 'TOUR-DEMO-DN03',
    ten_tour: 'Đà Nẵng — Bà Nà Hills — Phố cổ Hội An 4N3Đ',
    mo_ta_ngan: 'Hành trình miền Trung trọn gói: Cầu Vàng Bà Nà Hills, Ngũ Hành Sơn và đêm đèn lồng Hội An.',
    mo_ta: 'Chương trình công khai hàng tuần khởi hành tại Đà Nẵng, kết hợp nghỉ dưỡng biển Mỹ Khê và khám phá di sản miền Trung.',
    so_ngay: NumberInt(4),
    so_dem: NumberInt(3),
    gia_nguoi_lon: dec('5190000.00'),
    gia_tre_em: dec('3690000.00'),
    gia_em_be: dec('600000.00'),
    so_nguoi_toi_thieu: NumberInt(4),
    so_nguoi_toi_da: NumberInt(30),
    loai_tour_id: loaiThamQuan._id,
    ban_id: banNoiDia._id,
    trang_thai: 'CONG_KHAI',
    nguoi_tao_id: staffManager._id,
    nguoi_duyet_id: staffTruongBan._id,
    ngay_tao: daysFromNow(-14),
    ngay_duyet: daysFromNow(-10),
    ly_do_tu_choi: null
  }
);

const tourHaLong = TARGET_DB.TOUR.findOne({ ma_tour: 'TOUR-DEMO-HL01' });
const tourDaLat = TARGET_DB.TOUR.findOne({ ma_tour: 'TOUR-DEMO-DL02' });
const tourDaNang = TARGET_DB.TOUR.findOne({ ma_tour: 'TOUR-DEMO-DN03' });

// 3b. Ensure optional cover & multi-slot images on demo tours (never overwrites existing custom media)
function ensureDemoTourMedia(maTour, anhBia, hinhAnh) {
  TARGET_DB.TOUR.updateOne(
    { ma_tour: maTour, $or: [{ anh_bia: { $exists: false } }, { anh_bia: null }, { anh_bia: '' }] },
    { $set: { anh_bia: anhBia } }
  );
  TARGET_DB.TOUR.updateOne(
    { ma_tour: maTour, $or: [{ hinh_anh: { $exists: false } }, { hinh_anh: null }, { hinh_anh: { $size: 0 } }] },
    { $set: { hinh_anh: hinhAnh } }
  );
}

ensureDemoTourMedia('TOUR-DEMO-DN03', '/uploads/tours/da-nang-cover.svg', [
  {
    url: '/uploads/tours/ba-na-golden-bridge.svg',
    tieu_de: 'Cầu Vàng Bà Nà Hills trên mây',
    mo_ta: 'Check-in biểu tượng kiến trúc nổi tiếng nhất Đà Nẵng ở độ cao 1.400m.',
    vi_tri: 'GALLERY',
    thu_tu: NumberInt(1)
  },
  {
    url: '/uploads/tours/hoi-an-lanterns.svg',
    tieu_de: 'Phố cổ Hội An rực rỡ đêm đèn lồng',
    mo_ta: 'Thả hoa đăng trên sông Hoài và dạo bước qua Chùa Cầu cổ kính.',
    vi_tri: 'GALLERY',
    thu_tu: NumberInt(2)
  },
  {
    url: '/uploads/tours/my-khe-beach.svg',
    tieu_de: 'Biển Mỹ Khê nắng vàng cát mịn',
    mo_ta: 'Nghỉ dưỡng khách sạn 4 sao sát biển, tắm biển bình minh và thưởng thức hải sản tươi sống.',
    vi_tri: 'GIOI_THIEU',
    thu_tu: NumberInt(3)
  },
  {
    url: '/uploads/tours/ba-na-golden-bridge.svg',
    tieu_de: 'Tuyến cáp treo Bà Nà & Làng Pháp',
    mo_ta: 'Điểm nhấn ngày 2 của hành trình với buffet trưa trên đỉnh núi Chúa.',
    vi_tri: 'DIEM_DEN',
    thu_tu: NumberInt(4)
  },
  {
    url: '/uploads/tours/hoi-an-lanterns.svg',
    tieu_de: 'Đêm phố cổ & đặc sản Cao Lầu',
    mo_ta: 'Trải nghiệm ẩm thực phố Hội trong tối ngày 3 của lịch trình.',
    vi_tri: 'LICH_TRINH',
    thu_tu: NumberInt(5)
  }
]);

ensureDemoTourMedia('TOUR-DEMO-HL01', '/uploads/tours/ha-long-cover.svg', [
  {
    url: '/uploads/tours/ha-long-cover.svg',
    tieu_de: 'Du thuyền 5 sao giữa Vịnh Hạ Long',
    mo_ta: 'Ngắm hàng nghìn đảo đá vôi kỳ vĩ trên mặt nước ngọc bích.',
    vi_tri: 'GALLERY',
    thu_tu: NumberInt(1)
  },
  {
    url: '/uploads/tours/my-khe-beach.svg',
    tieu_de: 'Chèo kayak và ngắm hoàng hôn trên vịnh',
    mo_ta: 'Trải nghiệm thư giãn trên boong tàu kèm tiệc trà chiều ngắm biển.',
    vi_tri: 'GIOI_THIEU',
    thu_tu: NumberInt(2)
  }
]);

ensureDemoTourMedia('TOUR-DEMO-DL02', '/uploads/tours/da-lat-cover.svg', [
  {
    url: '/uploads/tours/da-lat-cover.svg',
    tieu_de: 'Săn mây bình minh đồi chè Cầu Đất',
    mo_ta: 'Đón ánh nắng đầu ngày xuyên qua biển mây bồng bềnh giữa đồi thông.',
    vi_tri: 'GALLERY',
    thu_tu: NumberInt(1)
  }
]);

// 4. TOUR_DIA_DIEM
let insertedTourPlaces = 0;
insertedTourPlaces += upsertIdempotent(
  TARGET_DB.TOUR_DIA_DIEM,
  { tour_id: tourHaLong._id, thu_tu: NumberInt(1) },
  { tour_id: tourHaLong._id, dia_diem_id: placeHaLong._id, thu_tu: NumberInt(1), ghi_chu: 'Lên du thuyền tại cảng Tuần Châu' }
);
insertedTourPlaces += upsertIdempotent(
  TARGET_DB.TOUR_DIA_DIEM,
  { tour_id: tourDaLat._id, thu_tu: NumberInt(1) },
  { tour_id: tourDaLat._id, dia_diem_id: placeDaLat._id, thu_tu: NumberInt(1), ghi_chu: 'Tham quan trung tâm thành phố Đà Lạt' }
);
insertedTourPlaces += upsertIdempotent(
  TARGET_DB.TOUR_DIA_DIEM,
  { tour_id: tourDaNang._id, thu_tu: NumberInt(1) },
  { tour_id: tourDaNang._id, dia_diem_id: placeBaNa._id, thu_tu: NumberInt(1), ghi_chu: 'Cáp treo Bà Nà Hills & Cầu Vàng' }
);

// 5. DOT_KHOI_HANH (3 upcoming departures for multi-schedule departure cards, TB-06 & HDV-01..03)
let insertedDepartures = 0;
insertedDepartures += upsertIdempotent(
  TARGET_DB.DOT_KHOI_HANH,
  { ma_dot: 'DEP-DEMO-DN01' },
  {
    tour_id: tourDaNang._id,
    ma_dot: 'DEP-DEMO-DN01',
    ngay_khoi_hanh: daysFromNow(7),
    ngay_ket_thuc: daysFromNow(10),
    so_cho_toi_da: NumberInt(25),
    so_cho_da_dat: NumberInt(3),
    gia_nguoi_lon: dec('5190000.00'),
    gia_tre_em: dec('3690000.00'),
    gia_em_be: dec('600000.00'),
    trang_thai: 'MO_DANG_KY',
    ngay_tao: daysFromNow(-9)
  }
);
insertedDepartures += upsertIdempotent(
  TARGET_DB.DOT_KHOI_HANH,
  { ma_dot: 'DEP-DEMO-DN03' },
  {
    tour_id: tourDaNang._id,
    ma_dot: 'DEP-DEMO-DN03',
    ngay_khoi_hanh: daysFromNow(14),
    ngay_ket_thuc: daysFromNow(17),
    so_cho_toi_da: NumberInt(22),
    so_cho_da_dat: NumberInt(4),
    gia_nguoi_lon: dec('5250000.00'),
    gia_tre_em: dec('3750000.00'),
    gia_em_be: dec('600000.00'),
    trang_thai: 'MO_DANG_KY',
    ngay_tao: daysFromNow(-7)
  }
);
insertedDepartures += upsertIdempotent(
  TARGET_DB.DOT_KHOI_HANH,
  { ma_dot: 'DEP-DEMO-DN02' },
  {
    tour_id: tourDaNang._id,
    ma_dot: 'DEP-DEMO-DN02',
    ngay_khoi_hanh: daysFromNow(21),
    ngay_ket_thuc: daysFromNow(24),
    so_cho_toi_da: NumberInt(20),
    so_cho_da_dat: NumberInt(0),
    gia_nguoi_lon: dec('5290000.00'),
    gia_tre_em: dec('3790000.00'),
    gia_em_be: dec('600000.00'),
    trang_thai: 'MO_DANG_KY',
    ngay_tao: daysFromNow(-5)
  }
);

const depDn01 = TARGET_DB.DOT_KHOI_HANH.findOne({ ma_dot: 'DEP-DEMO-DN01' });
const depDn03 = TARGET_DB.DOT_KHOI_HANH.findOne({ ma_dot: 'DEP-DEMO-DN03' });
const depDn02 = TARGET_DB.DOT_KHOI_HANH.findOne({ ma_dot: 'DEP-DEMO-DN02' });

// 6. PHAN_CONG_HDV (assign demo_hdv to departures)
let insertedGuideAssign = 0;
insertedGuideAssign += upsertIdempotent(
  TARGET_DB.PHAN_CONG_HDV,
  { dot_khoi_hanh_id: depDn01._id, nhan_su_id: staffHdv._id },
  {
    dot_khoi_hanh_id: depDn01._id,
    nhan_su_id: staffHdv._id,
    vai_tro: 'HDV_CHINH',
    ngay_phan_cong: daysFromNow(-6),
    trang_thai: 'DA_XAC_NHAN',
    ghi_chu: 'Phụ trách đón đoàn tại sân bay Đà Nẵng và điều phối tuyến Bà Nà Hills.'
  }
);
insertedGuideAssign += upsertIdempotent(
  TARGET_DB.PHAN_CONG_HDV,
  { dot_khoi_hanh_id: depDn03._id, nhan_su_id: staffHdv._id },
  {
    dot_khoi_hanh_id: depDn03._id,
    nhan_su_id: staffHdv._id,
    vai_tro: 'HDV_CHINH',
    ngay_phan_cong: daysFromNow(-4),
    trang_thai: 'DA_XAC_NHAN',
    ghi_chu: 'Đợt khởi hành giữa tháng, xác nhận vé cáp treo Bà Nà và bàn ăn Hội An.'
  }
);
insertedGuideAssign += upsertIdempotent(
  TARGET_DB.PHAN_CONG_HDV,
  { dot_khoi_hanh_id: depDn02._id, nhan_su_id: staffHdv._id },
  {
    dot_khoi_hanh_id: depDn02._id,
    nhan_su_id: staffHdv._id,
    vai_tro: 'HDV_CHINH',
    ngay_phan_cong: daysFromNow(-3),
    trang_thai: 'DA_PHAN_CONG',
    ghi_chu: 'Đợt khởi hành cuối tháng, chuẩn bị danh sách đón khách trước 24 giờ.'
  }
);

// 7. LICH_TRINH & TIEN_TRINH_TOUR (full 4-day itinerary for all 3 demo departures)
let insertedItinerary = 0;
const ITINERARY_TEMPLATE = [
  {
    ngay_thu: 1,
    thu_tu: 1,
    tieu_de: 'Đón khách tại sân bay Đà Nẵng & nhận phòng khách sạn ven biển',
    noi_dung: 'HDV đón đoàn tại sảnh đến quốc nội, di chuyển về trung tâm nhận phòng, ăn trưa đặc sản Mì Quảng và tự do tắm biển Mỹ Khê.',
    dia_diem_id: null,
    gio_bat_dau: '09:00',
    gio_ket_thuc: '17:30'
  },
  {
    ngay_thu: 2,
    thu_tu: 1,
    tieu_de: 'Tham quan Bà Nà Hills — Cầu Vàng — Làng Pháp',
    noi_dung: 'Khởi hành đi khu du lịch Bà Nà Hills, đi tuyến cáp treo, check-in Cầu Vàng, vườn hoa Le Jardin và dùng buffet trưa.',
    dia_diem_id: placeBaNa._id,
    gio_bat_dau: '07:30',
    gio_ket_thuc: '16:30'
  },
  {
    ngay_thu: 3,
    thu_tu: 1,
    tieu_de: 'Ngũ Hành Sơn — Phố cổ Hội An đêm đèn lồng',
    noi_dung: 'Tham quan danh thắng Ngũ Hành Sơn, làng đá Non Nước; chiều dạo phố cổ Hội An, Chùa Cầu, thưởng thức Cao Lầu và thả hoa đăng sông Hoài.',
    dia_diem_id: null,
    gio_bat_dau: '08:30',
    gio_ket_thuc: '21:00'
  },
  {
    ngay_thu: 4,
    thu_tu: 1,
    tieu_de: 'Chợ Hàn mua sắm đặc sản — Tiễn sân bay Đà Nẵng',
    noi_dung: 'Dùng buffet sáng tại khách sạn, tự do mua sắm đặc sản miền Trung tại Chợ Hàn, làm thủ tục trả phòng và tiễn đoàn ra sân bay.',
    dia_diem_id: null,
    gio_bat_dau: '08:00',
    gio_ket_thuc: '13:00'
  }
];

for (const dep of [depDn01, depDn03, depDn02]) {
  for (const step of ITINERARY_TEMPLATE) {
    insertedItinerary += upsertIdempotent(
      TARGET_DB.LICH_TRINH,
      { dot_khoi_hanh_id: dep._id, ngay_thu: NumberInt(step.ngay_thu), thu_tu: NumberInt(step.thu_tu) },
      {
        dot_khoi_hanh_id: dep._id,
        ngay_thu: NumberInt(step.ngay_thu),
        tieu_de: step.tieu_de,
        noi_dung: step.noi_dung,
        dia_diem_id: step.dia_diem_id,
        gio_bat_dau: step.gio_bat_dau,
        gio_ket_thuc: step.gio_ket_thuc,
        thu_tu: NumberInt(step.thu_tu)
      }
    );
  }
}

const firstItinerary = TARGET_DB.LICH_TRINH.findOne({ dot_khoi_hanh_id: depDn01._id, ngay_thu: NumberInt(2), thu_tu: NumberInt(1) });
let insertedNotes = 0;
insertedNotes += upsertIdempotent(
  TARGET_DB.TIEN_TRINH_TOUR,
  { dot_khoi_hanh_id: depDn01._id, noi_dung: 'Đoàn có 1 khách ăn chay trường (Nguyễn Minh Khang), đã báo trước nhà hàng Bà Nà.' },
  {
    dot_khoi_hanh_id: depDn01._id,
    nhan_su_id: staffTruongBan._id,
    lich_trinh_id: firstItinerary ? firstItinerary._id : null,
    noi_dung: 'Đoàn có 1 khách ăn chay trường (Nguyễn Minh Khang), đã báo trước nhà hàng Bà Nà.',
    thoi_gian_cap_nhat: daysFromNow(-1)
  }
);

// 8. Demo KHACH_HANG + BOOKING (DA_THANH_TOAN) + 3 HANH_KHACH (for TB-06 & HDV-03 manifest)
const syntheticCustomerAccountId = ObjectId('67a000000000000000000901');
let insertedCustomer = 0;
insertedCustomer += upsertIdempotent(
  TARGET_DB.KHACH_HANG,
  { ma_khach_hang: 'KH-000001' },
  {
    tai_khoan_id: syntheticCustomerAccountId,
    ma_khach_hang: 'KH-000001',
    ho_ten: 'Phạm Gia Huy',
    ngay_sinh: new Date('1994-05-12T00:00:00Z'),
    gioi_tinh: 'NAM',
    so_dien_thoai: '0918222333',
    dia_chi: 'Quận Bình Thạnh, TP. Hồ Chí Minh',
    quoc_tich: 'Việt Nam',
    ngay_tao: daysFromNow(-8)
  }
);
const demoCustomer = TARGET_DB.KHACH_HANG.findOne({ ma_khach_hang: 'KH-000001' });

// Keep COUNTERS.KHACH_HANG >= 1 so newly created customer profiles receive KH-000002+ without colliding with KH-000001.
TARGET_DB.COUNTERS.updateOne(
  { _id: 'KHACH_HANG' },
  { $max: { seq: NumberLong('1') } },
  { upsert: true }
);

let insertedBookings = 0;
insertedBookings += upsertIdempotent(
  TARGET_DB.BOOKING,
  { ma_booking: 'BK-DEMO-2026-001' },
  {
    ma_booking: 'BK-DEMO-2026-001',
    khach_hang_id: demoCustomer._id,
    dot_khoi_hanh_id: depDn01._id,
    chinh_sach_huy_id: null,
    thoi_gian_dat: daysFromNow(-5),
    thoi_gian_het_han_giu_cho: null,
    so_nguoi_lon: NumberInt(2),
    so_tre_em: NumberInt(1),
    so_em_be: NumberInt(0),
    tong_so_nguoi: NumberInt(3),
    gia_nguoi_lon: dec('5190000.00'),
    gia_tre_em: dec('3690000.00'),
    gia_em_be: dec('600000.00'),
    tong_tien: dec('14070000.00'),
    trang_thai: 'DA_THANH_TOAN',
    payment_status: 'THANH_CONG',
    ghi_chu: 'Booking mẫu đã thanh toán dùng kiểm thử tổng hợp TB-06 và manifest HDV-03',
    currency: 'VND',
    capacity_seats: NumberInt(3),
    price_snapshot_at: daysFromNow(-5)
  }
);
const demoBooking = TARGET_DB.BOOKING.findOne({ ma_booking: 'BK-DEMO-2026-001' });

let insertedPassengers = 0;
const PASSENGER_SEEDS = [
  {
    booking_id: demoBooking._id,
    ho_ten: 'Phạm Gia Huy',
    ngay_sinh: new Date('1994-05-12T00:00:00Z'),
    gioi_tinh: 'NAM',
    loai_hanh_khach: 'NGUOI_LON',
    so_giay_to: '079094001234',
    quoc_tich: 'Việt Nam',
    so_dien_thoai: '0918222333',
    email: 'giahuy.demo@dpv-tour.local',
    la_nguoi_lien_he: true,
    ghi_chu: 'Trưởng nhóm gia đình'
  },
  {
    booking_id: demoBooking._id,
    ho_ten: 'Nguyễn Minh Khang',
    ngay_sinh: new Date('1996-08-20T00:00:00Z'),
    gioi_tinh: 'NAM',
    loai_hanh_khach: 'NGUOI_LON',
    so_giay_to: '079096005678',
    quoc_tich: 'Việt Nam',
    so_dien_thoai: '0918444555',
    email: 'minhkhang.demo@dpv-tour.local',
    la_nguoi_lien_he: false,
    ghi_chu: 'Ăn chay trường'
  },
  {
    booking_id: demoBooking._id,
    ho_ten: 'Phạm Bảo Ngọc',
    ngay_sinh: new Date('2018-03-10T00:00:00Z'),
    gioi_tinh: 'NU',
    loai_hanh_khach: 'TRE_EM',
    so_giay_to: '079218009876',
    quoc_tich: 'Việt Nam',
    so_dien_thoai: null,
    email: null,
    la_nguoi_lien_he: false,
    ghi_chu: 'Trẻ em đi cùng bố mẹ'
  }
];

for (const pax of PASSENGER_SEEDS) {
  insertedPassengers += upsertIdempotent(
    TARGET_DB.HANH_KHACH,
    { booking_id: pax.booking_id, ho_ten: pax.ho_ten },
    pax
  );
}

print('=== DPV OPTIONAL DEMO OPERATIONAL SEED ===');
print('Database: ' + DATABASE_NAME);
print('HO_SO_NHAN_SU inserted: ' + insertedStaff + ' (total: ' + TARGET_DB.HO_SO_NHAN_SU.countDocuments({}) + ')');
print('PHAN_CONG_BAN inserted: ' + insertedDeptAssign + ' (total: ' + TARGET_DB.PHAN_CONG_BAN.countDocuments({}) + ')');
print('TOUR inserted: ' + insertedTours + ' (total: ' + TARGET_DB.TOUR.countDocuments({}) + ')');
print('TOUR_DIA_DIEM inserted: ' + insertedTourPlaces + ' (total: ' + TARGET_DB.TOUR_DIA_DIEM.countDocuments({}) + ')');
print('DOT_KHOI_HANH inserted: ' + insertedDepartures + ' (total: ' + TARGET_DB.DOT_KHOI_HANH.countDocuments({}) + ')');
print('PHAN_CONG_HDV inserted: ' + insertedGuideAssign + ' (total: ' + TARGET_DB.PHAN_CONG_HDV.countDocuments({}) + ')');
print('LICH_TRINH inserted: ' + insertedItinerary + ' (total: ' + TARGET_DB.LICH_TRINH.countDocuments({}) + ')');
print('TIEN_TRINH_TOUR inserted: ' + insertedNotes + ' (total: ' + TARGET_DB.TIEN_TRINH_TOUR.countDocuments({}) + ')');
print('KHACH_HANG inserted: ' + insertedCustomer + ' (total: ' + TARGET_DB.KHACH_HANG.countDocuments({}) + ')');
print('BOOKING inserted: ' + insertedBookings + ' (total: ' + TARGET_DB.BOOKING.countDocuments({}) + ')');
print('HANH_KHACH inserted: ' + insertedPassengers + ' (total: ' + TARGET_DB.HANH_KHACH.countDocuments({}) + ')');
print('SUCCESS: Optional demo operational seed completed idempotently.');
