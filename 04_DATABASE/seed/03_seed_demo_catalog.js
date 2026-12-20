/*
 * DPV TOURDULICH — OPTIONAL DEMO CATALOG SEED (LOCAL / DEMO ONLY)
 * Target Database: dpv_tour_dulich (override via DPV_MONGODB_DATABASE env if needed)
 *
 * PURPOSE
 *   Optional, idempotent catalog seed for local development & demonstrations:
 *   - BAN (sample departments)
 *   - QUOC_GIA (10 popular domestic & international travel countries)
 *   - TINH_THANH (26 provinces/cities referencing QUOC_GIA._id)
 *   - DIA_DIEM (35 famous tourist attractions referencing TINH_THANH._id)
 *   - NGON_NGU (languages)
 *
 * SCOPE BOUNDARY
 *   - Intentionally does NOT seed TOUR, DOT_KHOI_HANH, BOOKING, HO_SO_NHAN_SU, or accounts.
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
  { ma_ngon_ngu: 'ZH', ten_ngon_ngu: 'Tiếng Trung', trang_thai: 'HOAT_DONG' },
  { ma_ngon_ngu: 'FR', ten_ngon_ngu: 'Tiếng Pháp', trang_thai: 'HOAT_DONG' }
];

let insertedLanguages = 0;
for (const lang of LANGUAGE_SEEDS) {
  insertedLanguages += upsertIdempotent(TARGET_DB.NGON_NGU, { ma_ngon_ngu: lang.ma_ngon_ngu }, lang);
}

// 3. QUOC_GIA (10 quốc gia du lịch trọng điểm)
const COUNTRY_SEEDS = [
  {
    ma_quoc_gia: 'VN',
    ten_quoc_gia: 'Việt Nam',
    mo_ta: 'Hành trình khám phá di sản thiên nhiên, biển đảo nhiệt đới và bản sắc văn hóa 3 miền Bắc – Trung – Nam.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'CN',
    ten_quoc_gia: 'Trung Quốc',
    mo_ta: 'Chiêm ngưỡng kỳ quan Vạn Lý Trường Thành, Trương Gia Giới, Phượng Hoàng Cổ Trấn và Hàng Châu thơ mộng.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'JP',
    ten_quoc_gia: 'Nhật Bản',
    mo_ta: 'Xứ sở hoa anh đào với núi Phú Sĩ hùng vĩ, cố đô Kyoto trầm mặc, ẩm thực tinh tế và suối khoáng Onsen.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'KR',
    ten_quoc_gia: 'Hàn Quốc',
    mo_ta: 'Xứ sở kim chi sôi động với cung điện Gyeongbokgung, đảo Nami lãng mạn, đảo Jeju và văn hóa K-Pop.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'TH',
    ten_quoc_gia: 'Thái Lan',
    mo_ta: 'Xứ sở chùa Vàng rực rỡ sắc màu với Bangkok sôi động, biển đảo Phuket – Pattaya và ẩm thực đường phố đặc sắc.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'SG',
    ten_quoc_gia: 'Singapore',
    mo_ta: 'Đảo quốc Sư Tử xanh sạch hiện đại với Gardens by the Bay, Marina Bay Sands và đảo giải trí Sentosa.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'MY',
    ten_quoc_gia: 'Malaysia',
    mo_ta: 'Giao thoa văn hóa đa sắc tộc tại Kuala Lumpur, tháp đôi Petronas, cao nguyên Genting và phố cổ Penang.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'FR',
    ten_quoc_gia: 'Pháp',
    mo_ta: 'Kinh đô ánh sáng Paris hoa lệ với tháp Eiffel, bảo tàng Louvre, sông Seine thơ mộng và vùng quê Provence.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'IT',
    ten_quoc_gia: 'Ý',
    mo_ta: 'Cái nôi văn minh châu Âu với Đấu trường La Mã Colosseum, thành phố kênh đào Venice và tháp nghiêng Pisa.',
    trang_thai: 'HOAT_DONG'
  },
  {
    ma_quoc_gia: 'US',
    ten_quoc_gia: 'Hoa Kỳ',
    mo_ta: 'Hành trình khám phá Bờ Đông – Bờ Tây nước Mỹ với tượng Nữ Thần Tự Do, Quảng trường Thời Đại và Hollywood.',
    trang_thai: 'HOAT_DONG'
  }
];

let insertedCountries = 0;
const countryIdByCode = {};
for (const c of COUNTRY_SEEDS) {
  insertedCountries += upsertIdempotent(TARGET_DB.QUOC_GIA, { ma_quoc_gia: c.ma_quoc_gia }, c);
  const doc = TARGET_DB.QUOC_GIA.findOne({ ma_quoc_gia: c.ma_quoc_gia });
  if (doc) {
    // Also backfill mo_ta if existing country had none
    if (!doc.mo_ta && c.mo_ta) {
      TARGET_DB.QUOC_GIA.updateOne({ _id: doc._id }, { $set: { mo_ta: c.mo_ta } });
    }
    countryIdByCode[c.ma_quoc_gia] = doc._id;
  }
}

// 4. TINH_THANH (26 tỉnh / thành phố tham chiếu ObjectId sang QUOC_GIA._id)
const PROVINCE_SEEDS = [
  // Việt Nam
  { countryCode: 'VN', ma_tinh_thanh: 'VN-HN', ten_tinh_thanh: 'Hà Nội' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-HCM', ten_tinh_thanh: 'TP. Hồ Chí Minh' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-DN', ten_tinh_thanh: 'Đà Nẵng' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-QN', ten_tinh_thanh: 'Quảng Ninh' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-LD', ten_tinh_thanh: 'Lâm Đồng' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-KH', ten_tinh_thanh: 'Khánh Hòa' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-KG', ten_tinh_thanh: 'Kiên Giang' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-HUE', ten_tinh_thanh: 'Thừa Thiên Huế' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-LC', ten_tinh_thanh: 'Lào Cai' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-CT', ten_tinh_thanh: 'Cần Thơ' },
  { countryCode: 'VN', ma_tinh_thanh: 'VN-QNM', ten_tinh_thanh: 'Quảng Nam' },
  // Trung Quốc
  { countryCode: 'CN', ma_tinh_thanh: 'CN-HZ', ten_tinh_thanh: 'Hàng Châu' },
  { countryCode: 'CN', ma_tinh_thanh: 'CN-ZJJ', ten_tinh_thanh: 'Trương Gia Giới' },
  { countryCode: 'CN', ma_tinh_thanh: 'CN-BJ', ten_tinh_thanh: 'Bắc Kinh' },
  { countryCode: 'CN', ma_tinh_thanh: 'CN-SH', ten_tinh_thanh: 'Thượng Hải' },
  // Nhật Bản
  { countryCode: 'JP', ma_tinh_thanh: 'JP-TYO', ten_tinh_thanh: 'Tokyo' },
  { countryCode: 'JP', ma_tinh_thanh: 'JP-KYO', ten_tinh_thanh: 'Kyoto' },
  { countryCode: 'JP', ma_tinh_thanh: 'JP-OSA', ten_tinh_thanh: 'Osaka' },
  // Hàn Quốc
  { countryCode: 'KR', ma_tinh_thanh: 'KR-SEL', ten_tinh_thanh: 'Seoul' },
  { countryCode: 'KR', ma_tinh_thanh: 'KR-CJU', ten_tinh_thanh: 'Jeju' },
  // Thái Lan
  { countryCode: 'TH', ma_tinh_thanh: 'TH-BKK', ten_tinh_thanh: 'Bangkok' },
  { countryCode: 'TH', ma_tinh_thanh: 'TH-HKT', ten_tinh_thanh: 'Phuket' },
  // Singapore
  { countryCode: 'SG', ma_tinh_thanh: 'SG-SIN', ten_tinh_thanh: 'Singapore' },
  // Malaysia
  { countryCode: 'MY', ma_tinh_thanh: 'MY-KUL', ten_tinh_thanh: 'Kuala Lumpur' },
  { countryCode: 'MY', ma_tinh_thanh: 'MY-PEN', ten_tinh_thanh: 'Penang' },
  // Âu - Mỹ
  { countryCode: 'FR', ma_tinh_thanh: 'FR-PAR', ten_tinh_thanh: 'Paris' },
  { countryCode: 'IT', ma_tinh_thanh: 'IT-ROM', ten_tinh_thanh: 'Rome' },
  { countryCode: 'US', ma_tinh_thanh: 'US-NYC', ten_tinh_thanh: 'New York' }
];

let insertedProvinces = 0;
const provinceIdByCode = {};
for (const prov of PROVINCE_SEEDS) {
  const countryId = countryIdByCode[prov.countryCode];
  if (!countryId) continue;
  insertedProvinces += upsertIdempotent(
    TARGET_DB.TINH_THANH,
    { quoc_gia_id: countryId, ten_tinh_thanh: prov.ten_tinh_thanh },
    {
      quoc_gia_id: countryId,
      ma_tinh_thanh: prov.ma_tinh_thanh,
      ten_tinh_thanh: prov.ten_tinh_thanh,
      trang_thai: 'HOAT_DONG'
    }
  );
  const doc = TARGET_DB.TINH_THANH.findOne({
    quoc_gia_id: countryId,
    ten_tinh_thanh: prov.ten_tinh_thanh
  });
  if (doc) provinceIdByCode[prov.ma_tinh_thanh] = doc._id;
}

// 5. DIA_DIEM (35 địa điểm du lịch tham chiếu ObjectId sang TINH_THANH._id)
const PLACE_SEEDS = [
  // Việt Nam
  { provinceCode: 'VN-DN', ma_dia_diem: 'DD-BANAHILLS', ten_dia_diem: 'Bà Nà Hills', dia_chi: 'Hòa Ninh, Hòa Vang, Đà Nẵng', mo_ta: 'Khu du lịch nghỉ dưỡng và Cầu Vàng nổi tiếng tại Đà Nẵng', loai_dia_diem: 'KHU_DU_LICH' },
  { provinceCode: 'VN-DN', ma_dia_diem: 'DD-MYKHE', ten_dia_diem: 'Biển Mỹ Khê — Bán đảo Sơn Trà', dia_chi: 'Sơn Trà, Đà Nẵng', mo_ta: 'Bãi biển quyến rũ hàng đầu châu Á và chùa Linh Ứng', loai_dia_diem: 'BIEN_DAO' },
  { provinceCode: 'VN-QNM', ma_dia_diem: 'DD-HOIAN', ten_dia_diem: 'Phố cổ Hội An', dia_chi: 'Thành phố Hội An, Quảng Nam', mo_ta: 'Di sản văn hóa thế giới rực rỡ ánh đèn lồng bên sông Hoài', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'VN-QN', ma_dia_diem: 'DD-HALONG', ten_dia_diem: 'Vịnh Hạ Long', dia_chi: 'Thành phố Hạ Long, Quảng Ninh', mo_ta: 'Di sản thiên nhiên thế giới UNESCO với hàng nghìn đảo đá vôi', loai_dia_diem: 'DANH_LAM_THANG_CANH' },
  { provinceCode: 'VN-LD', ma_dia_diem: 'DD-DALAT-XUANHUONG', ten_dia_diem: 'Hồ Xuân Hương — Đà Lạt', dia_chi: 'Trung tâm Thành phố Đà Lạt, Lâm Đồng', mo_ta: 'Điểm tham quan trung tâm đặc trưng của thành phố ngàn hoa', loai_dia_diem: 'THANG_CANH' },
  { provinceCode: 'VN-LD', ma_dia_diem: 'DD-LANGBIANG', ten_dia_diem: 'Đỉnh Langbiang — Thung Lũng Tình Yêu', dia_chi: 'Lạc Dương, Lâm Đồng', mo_ta: 'Khám phá cao nguyên Lâm Viên và văn hóa cồng chiêng Tây Nguyên', loai_dia_diem: 'KHU_DU_LICH' },
  { provinceCode: 'VN-KH', ma_dia_diem: 'DD-VINWONDERS-NT', ten_dia_diem: 'Đảo Hòn Tre — Nha Trang', dia_chi: 'Vĩnh Nguyên, Nha Trang, Khánh Hòa', mo_ta: 'Tổ hợp vui chơi và nghỉ dưỡng biển đảo tại vịnh Nha Trang', loai_dia_diem: 'BIEN_DAO' },
  { provinceCode: 'VN-KG', ma_dia_diem: 'DD-PHUQUOC-NAMDAO', ten_dia_diem: 'Nam Đảo Phú Quốc', dia_chi: 'An Thới, Phú Quốc, Kiên Giang', mo_ta: 'Quần đảo nghỉ dưỡng và trải nghiệm cáp treo Hòn Thơm, lặn san hô', loai_dia_diem: 'BIEN_DAO' },
  { provinceCode: 'VN-HN', ma_dia_diem: 'DD-HOANKIEM', ten_dia_diem: 'Hồ Hoàn Kiếm — Phố cổ Hà Nội', dia_chi: 'Quận Hoàn Kiếm, Hà Nội', mo_ta: 'Trái tim nghìn năm văn hiến với 36 phố phường và cầu Thê Húc', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'VN-HCM', ma_dia_diem: 'DD-BENTHANH', ten_dia_diem: 'Dinh Độc Lập — Chợ Bến Thành', dia_chi: 'Quận 1, TP. Hồ Chí Minh', mo_ta: 'Biểu tượng văn hóa – lịch sử sôi động của Sài Gòn', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'VN-HUE', ma_dia_diem: 'DD-DAINOIHUE', ten_dia_diem: 'Đại Nội Huế — Chùa Thiên Mụ', dia_chi: 'Thành phố Huế, Thừa Thiên Huế', mo_ta: 'Quần thể di tích Cố đô Huế trầm mặc bên dòng sông Hương', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'VN-LC', ma_dia_diem: 'DD-FANSIPAN', ten_dia_diem: 'Đỉnh Fansipan — Bản Cát Cát (Sa Pa)', dia_chi: 'Thị xã Sa Pa, Lào Cai', mo_ta: 'Chinh phục nóc nhà Đông Dương và săn mây vùng cao Tây Bắc', loai_dia_diem: 'THANG_CANH' },
  { provinceCode: 'VN-CT', ma_dia_diem: 'DD-CAIRANG', ten_dia_diem: 'Chợ nổi Cái Răng — Miền Tây sông nước', dia_chi: 'Quận Cái Răng, Cần Thơ', mo_ta: 'Trải nghiệm văn hóa giao thương trên sông và miệt vườn trái cây', loai_dia_diem: 'VAN_HOA' },
  // Trung Quốc
  { provinceCode: 'CN-HZ', ma_dia_diem: 'DD-TAYHO-HZ', ten_dia_diem: 'Tây Hồ Hàng Châu', dia_chi: 'Hàng Châu, Chiết Giang, Trung Quốc', mo_ta: 'Thắng cảnh non nước hữu tình nổi danh "Thiên đường hạ giới"', loai_dia_diem: 'DANH_LAM_THANG_CANH' },
  { provinceCode: 'CN-HZ', ma_dia_diem: 'DD-OTRAN', ten_dia_diem: 'Cổ trấn Ô Trấn (Wuzhen)', dia_chi: 'Gia Hưng – Hàng Châu, Trung Quốc', mo_ta: 'Thủy trấn nghìn năm tuổi tuyệt đẹp vùng Giang Nam', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'CN-ZJJ', ma_dia_diem: 'DD-THIENMONSON', ten_dia_diem: 'Thiên Môn Sơn — Cầu Kính Trương Gia Giới', dia_chi: 'Trương Gia Giới, Hồ Nam, Trung Quốc', mo_ta: 'Cổng Trời 999 bậc thang và công viên rừng quốc gia Avatar', loai_dia_diem: 'DANH_LAM_THANG_CANH' },
  { provinceCode: 'CN-ZJJ', ma_dia_diem: 'DD-PHUONGHOANG', ten_dia_diem: 'Phượng Hoàng Cổ Trấn', dia_chi: 'Tương Tây, Hồ Nam, Trung Quốc', mo_ta: 'Cổ trấn lung linh ánh đèn bên dòng Đà Giang cổ kính', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'CN-BJ', ma_dia_diem: 'DD-VANLYTT', ten_dia_diem: 'Vạn Lý Trường Thành — Tử Cấm Thành', dia_chi: 'Bắc Kinh, Trung Quốc', mo_ta: 'Kỳ quan kiến trúc vĩ đại và hoàng cung triều Minh – Thanh', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'CN-SH', ma_dia_diem: 'DD-BENTHUONGHAI', ten_dia_diem: 'Bến Thượng Hải — Tháp Minh Châu Phương Đông', dia_chi: 'Thượng Hải, Trung Quốc', mo_ta: 'Đường chân trời hiện đại rực rỡ bên sông Hoàng Phố', loai_dia_diem: 'DO_THI' },
  // Nhật Bản
  { provinceCode: 'JP-TYO', ma_dia_diem: 'DD-PHUSI', ten_dia_diem: 'Núi Phú Sĩ — Làng cổ Oshino Hakkai', dia_chi: 'Yamanashi – Tokyo, Nhật Bản', mo_ta: 'Ngọn núi biểu tượng tuyết trắng quanh năm của Nhật Bản', loai_dia_diem: 'DANH_LAM_THANG_CANH' },
  { provinceCode: 'JP-TYO', ma_dia_diem: 'DD-ASAKUSA', ten_dia_diem: 'Chùa Asakusa Kannon — Tháp Tokyo Skytree', dia_chi: 'Taito, Tokyo, Nhật Bản', mo_ta: 'Ngôi chùa cổ linh thiêng nhất thủ đô Tokyo', loai_dia_diem: 'VAN_HOA' },
  { provinceCode: 'JP-KYO', ma_dia_diem: 'DD-FUSHIMI', ten_dia_diem: 'Đền Nghìn Cổng Fushimi Inari — Chùa Vàng Kinkakuji', dia_chi: 'Kyoto, Nhật Bản', mo_ta: 'Di sản văn hóa cố đô Kyoto tuyệt đẹp mùa hoa anh đào và lá đỏ', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'JP-OSA', ma_dia_diem: 'DD-OSAKACASTLE', ten_dia_diem: 'Lâu đài Osaka — Phố ẩm thực Dotonbori', dia_chi: 'Osaka, Nhật Bản', mo_ta: 'Biểu tượng lịch sử và thiên đường ẩm thực miền Tây Nhật Bản', loai_dia_diem: 'VAN_HOA' },
  // Hàn Quốc
  { provinceCode: 'KR-SEL', ma_dia_diem: 'DD-GYEONGBOK', ten_dia_diem: 'Cung điện Gyeongbokgung — Tháp Namsan', dia_chi: 'Seoul, Hàn Quốc', mo_ta: 'Trải nghiệm mặc Hanbok dạo cung điện hoàng gia triều Joseon', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'KR-CJU', ma_dia_diem: 'DD-JEJU', ten_dia_diem: 'Đảo Jeju — Đỉnh Nhật Xuất Seongsan', dia_chi: 'Jeju, Hàn Quốc', mo_ta: 'Hòn đảo núi lửa lãng mạn với vườn quýt và bãi biển xanh ngọc', loai_dia_diem: 'BIEN_DAO' },
  // Thái Lan
  { provinceCode: 'TH-BKK', ma_dia_diem: 'DD-WATARUN', ten_dia_diem: 'Chùa Bình Minh Wat Arun — Hoàng cung Bangkok', dia_chi: 'Bangkok, Thái Lan', mo_ta: 'Kiến trúc chùa vàng lộng lẫy bên dòng sông Chao Phraya', loai_dia_diem: 'VAN_HOA' },
  { provinceCode: 'TH-HKT', ma_dia_diem: 'DD-PHIPHI', ten_dia_diem: 'Vịnh Maya — Đảo Phi Phi (Phuket)', dia_chi: 'Phuket, Thái Lan', mo_ta: 'Thiên đường biển đảo với làn nước trong vắt màu ngọc bích', loai_dia_diem: 'BIEN_DAO' },
  // Singapore & Malaysia
  { provinceCode: 'SG-SIN', ma_dia_diem: 'DD-GARDENSBAY', ten_dia_diem: 'Gardens by the Bay — Marina Bay Sands', dia_chi: 'Marina Bay, Singapore', mo_ta: 'Siêu cây năng lượng và công viên thực vật biểu tượng đảo quốc', loai_dia_diem: 'KHU_DU_LICH' },
  { provinceCode: 'SG-SIN', ma_dia_diem: 'DD-SENTOSA', ten_dia_diem: 'Đảo Sentosa — Universal Studios Singapore', dia_chi: 'Sentosa, Singapore', mo_ta: 'Tổ hợp giải trí, thủy cung và bãi biển hàng đầu Đông Nam Á', loai_dia_diem: 'KHU_DU_LICH' },
  { provinceCode: 'MY-KUL', ma_dia_diem: 'DD-PETRONAS', ten_dia_diem: 'Tháp đôi Petronas — Động Batu', dia_chi: 'Kuala Lumpur, Malaysia', mo_ta: 'Biểu tượng kiến trúc chọc trời và thánh địa văn hóa Ấn Độ giáo', loai_dia_diem: 'DO_THI' },
  { provinceCode: 'MY-KUL', ma_dia_diem: 'DD-GENTING', ten_dia_diem: 'Cao nguyên Genting — Phố cổ Malacca', dia_chi: 'Pahang – Kuala Lumpur, Malaysia', mo_ta: 'Thành phố trên mây mát mẻ quanh năm và di sản phố cổ', loai_dia_diem: 'KHU_DU_LICH' },
  { provinceCode: 'MY-PEN', ma_dia_diem: 'DD-GEORGETOWN', ten_dia_diem: 'Phố cổ George Town (Penang)', dia_chi: 'Penang, Malaysia', mo_ta: 'Di sản UNESCO nổi tiếng với nghệ thuật đường phố và ẩm thực', loai_dia_diem: 'DI_SAN' },
  // Pháp, Ý, Hoa Kỳ
  { provinceCode: 'FR-PAR', ma_dia_diem: 'DD-EIFFEL', ten_dia_diem: 'Tháp Eiffel — Bảo tàng Louvre & Sông Seine', dia_chi: 'Paris, Pháp', mo_ta: 'Biểu tượng lãng mạn và nghệ thuật hàng đầu châu Âu', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'IT-ROM', ma_dia_diem: 'DD-COLOSSEUM', ten_dia_diem: 'Đấu trường La Mã Colosseum — Đài phun nước Trevi', dia_chi: 'Rome, Ý', mo_ta: 'Kỳ quan kiến trúc La Mã cổ đại giữa lòng thành phố vĩnh hằng', loai_dia_diem: 'DI_SAN' },
  { provinceCode: 'US-NYC', ma_dia_diem: 'DD-LIBERTY', ten_dia_diem: 'Tượng Nữ Thần Tự Do — Quảng trường Thời Đại', dia_chi: 'New York, Hoa Kỳ', mo_ta: 'Biểu tượng tự do và trung tâm tài chính – giải trí sôi động bậc nhất thế giới', loai_dia_diem: 'DO_THI' }
];

let insertedPlaces = 0;
for (const place of PLACE_SEEDS) {
  const provinceId = provinceIdByCode[place.provinceCode];
  if (!provinceId) continue;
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
