# Main Data & Contract Rules — Mini Web (Schema V2 — 57 Collections)

Tài liệu này là hợp đồng dữ liệu dùng chung cho cả **5 vai trò** (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`), thay thế hoàn toàn mô hình POC cũ.

## 1. Quy tắc Schema & Database duy nhất

- **Nguồn schema duy nhất:** `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js` (v2.1.0, **57 collections**, 101 indexes, `validationLevel: strict`).
- **Database duy nhất:** `dpv_tour_dulich` (đọc từ `MongoDb:DatabaseName`, chạy Replica Set `rs0` để hỗ trợ MongoDB Transaction).
- **Seed chuẩn tại `04_DATABASE/seed/`:** `01_seed_reference_data.js` (5 `VAI_TRO`, 6 `LOAI_TOUR`), `02_seed_default_accounts.js` (4 tài khoản nội bộ dev/test: `demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv` — không seed `demo_khachhang`), `03_seed_demo_catalog.js` (tùy chọn).
- **Cấm tuyệt đối:**
  - Tạo database `DPV_MongoDB_Demo` hoặc tạo database/schema riêng cho từng vai trò.
  - Chạy `15_MONGODB_DEMO/scripts/01_init_demo.js`, `02_verify_demo.js` hoặc dùng `15_MONGODB_DEMO/data/`.
  - Dùng POC collections (`accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions`, `audit_logs`, `departments`, `tours`, `departures`, `bookings`, `guides`, `passengers`).
  - Tự ý tạo collection, field, enum, index hoặc sửa validator Schema V2 khi chưa được chủ dự án duyệt.

## 2. Hợp đồng dữ liệu liên phân hệ (Bắt buộc đồng bộ giữa 5 vai trò)

- **Định danh nhân sự (`HO_SO_NHAN_SU._id`):** `PHAN_CONG_BAN.nhan_su_id`, `PHAN_CONG_HDV.nhan_su_id`, `TOUR.nguoi_tao_id`, `TOUR.nguoi_duyet_id` đều tham chiếu **`HO_SO_NHAN_SU._id`** (ánh xạ từ JWT `sub` qua `HO_SO_NHAN_SU.tai_khoan_id`), không phải `TAI_KHOAN._id`.
- **Tiền tệ (`TOUR`, `DOT_KHOI_HANH`, `BOOKING`, `THANH_TOAN`):** Lưu bằng BSON **`Decimal128`** đúng validator Schema V2.
- **Trạng thái liên thông:**
  - `TOUR.trang_thai`: `NHAP`, `CHO_DUYET`, `DA_DUYET`, `TU_CHOI`, `CONG_KHAI`, `NGUNG_BAN`. (`TRUONG_BAN` duyệt `CHO_DUYET → DA_DUYET` hoặc yêu cầu sửa `CHO_DUYET → TU_CHOI + ly_do_tu_choi`; `QUAN_LY_TONG` sở hữu vòng đời tạo/sửa/công khai theo quy trình được duyệt.)
  - `DOT_KHOI_HANH.trang_thai`: `MOI_TAO`, `MO_DANG_KY`, `DA_DAY`, `DONG_DANG_KY`, `DA_KHOI_HANH`, `DANG_DI`, `DA_HOAN_THANH`, `DA_HUY`.
  - `PHAN_CONG_BAN.trang_thai`: dùng `"DANG_THAM_GIA"` cho phân công còn hiệu lực; `vi_tri_trong_ban` gồm `"TRUONG_BAN"` / `"HDV"`.
  - `PHAN_CONG_HDV.trang_thai`: phân hệ `HDV` coi là active khi thuộc `DA_PHAN_CONG | DA_XAC_NHAN | DANG_THAM_GIA` (loại trừ `DA_HUY | TU_CHOI`).
  - `BOOKING.trang_thai` & `THANH_TOAN.trang_thai`: `BOOKING` khởi tạo ở `CHO_THANH_TOAN` (`payment_status = "CHO_THANH_TOAN"`). Thanh toán mô phỏng *(3A)* ghi thật vào `THANH_TOAN` (`idempotency_key`, `trang_thai = "THANH_CONG" | "THAT_BAI"`) và chuyển `BOOKING` sang `DA_THANH_TOAN` (`payment_status = "THANH_CONG"`) trong cùng MongoDB Transaction. `TB-06` đếm tổng loại trừ `DA_HUY`, `HET_HAN`; `HDV-03` lấy manifest từ `DA_XAC_NHAN | DA_THANH_TOAN | HOAN_THANH`.
  - `TOUR_YEU_THICH`: lưu thật yêu thích theo `{ khach_hang_id, tour_id }` (`uq_tour_yeu_thich_customer_tour`). Giỏ hàng *(1A)* lưu tạm phía Web (không tạo `GIO_HANG`); Hóa đơn + QR *(2A)* tổng hợp từ snapshot `BOOKING` + `HANH_KHACH` + `THANH_TOAN` (không tạo `HOA_DON`).
- **Ràng buộc unique index & audit:**
  - `TAI_KHOAN_VAI_TRO` có unique index toàn bảng `uq_tai_khoan_vai_tro` `{ tai_khoan_id, vai_tro_id }` — khi gán lại vai trò từng thu hồi phải cập nhật/reactivate bản ghi cũ + ghi `LICH_SU_VAI_TRO`.
  - `NHAT_KY_HE_THONG` là append-only; không bao giờ lưu mật khẩu, `password_hash`, OTP, token hay secret.
- **Môi trường test:** Fixture persistence chỉ chạy trên database kiểm thử cô lập (ví dụ `dpv_tour_dulich_test_*`) và dọn sạch sau test; tuyệt đối không seed dữ liệu test vào `dpv_tour_dulich` runtime hay production.
