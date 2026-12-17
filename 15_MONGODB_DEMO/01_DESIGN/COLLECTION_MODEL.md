# Main MongoDB Model Mapping — Mini Web (Schema V2 — 57 Collections)

> **Tài liệu này không định nghĩa một database riêng.** Nó đối chiếu các phân hệ Mini Web (5 vai trò) với **Schema V2 duy nhất của DPV TOUR**.

---

## 1. Nguồn dữ liệu duy nhất

- **File Schema chính thức hiện hành:** `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js` (v2.1.0, **57 collections**, 101 indexes, `validationLevel: strict` — gồm 56 collections V2 gốc + `DANG_KY_CHO_XAC_MINH` cho AUTH-03).
- **Database đích:** `dpv_tour_dulich` (đọc từ cấu hình `MongoDb:DatabaseName`, không hard-code; sử dụng Replica Set `rs0` để hỗ trợ MongoDB Transaction).
- **Bộ Seed tách biệt tại `04_DATABASE/seed/`:**
  - `01_seed_reference_data.js` (Mandatory: 5 `VAI_TRO` + 6 `LOAI_TOUR`).
  - `02_seed_default_accounts.js` (Dev/Test only: 4 tài khoản nội bộ `demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv` — **không** tạo sẵn `demo_khachhang`, **không** tạo `HO_SO_NHAN_SU`/`TOUR`/`BOOKING`).
  - `03_seed_demo_catalog.js` (Optional: danh mục mẫu `BAN`, `QUOC_GIA`, `TINH_THANH`, `DIA_DIEM`, `NGON_NGU`).
- **Ghi nhận minh bạch về quản trị tài liệu:** Trong `00_PROJECT_CONTROL/PROJECT_STATUS.md` (cập nhật 2026-11-28) và `13_DECISIONS/DECISION_LOG.md`, trạng thái phê duyệt DB chính thức (`ADR-006`) vẫn chưa được cập nhật theo tiến độ Schema V2.1.0 mới nhất. Do đó, mọi đề xuất **thay đổi hoặc bổ sung** collection/field/index ngoài file Schema V2 57 collections hiện hành vẫn phải qua phê duyệt chủ dự án.

---

## 2. Bảng ánh xạ Collections Schema V2 theo 5 vai trò

| Nhóm nghiệp vụ | Collection Schema V2 | Vai trò sử dụng chính | Ghi chú kỹ thuật & Ràng buộc Schema V2 quan trọng |
|---|---|---|---|
| Xác thực & Đăng ký OTP | `TAI_KHOAN`, `DANG_KY_CHO_XAC_MINH` | Dùng chung 5 vai trò (AUTH-03) | `TAI_KHOAN` có `ten_dang_nhap` (unique), `email` (unique), `password_hash` (cấm expose), `trang_thai`, `so_lan_dang_nhap_that_bai` (`Int32`), `khoa_den`. `DANG_KY_CHO_XAC_MINH` có TTL index trên `thoi_gian_het_han`. |
| Vai trò, Quyền & Lịch sử | `VAI_TRO`, `TAI_KHOAN_VAI_TRO`, `LICH_SU_VAI_TRO`, `QUYEN`, `VAI_TRO_QUYEN` | Auth dùng chung + `ADMIN` (`ADM-01`, `ADM-02`) | `uq_tai_khoan_vai_tro` là unique toàn bảng `{ tai_khoan_id, vai_tro_id }` → gán lại vai trò đã thu hồi phải **reactivate** bản ghi cũ và ghi append-only vào `LICH_SU_VAI_TRO`. `QUYEN`/`VAI_TRO_QUYEN` hiện chưa seed chuẩn (đọc nguyên trạng, không bịa mã quyền). |
| Nhật ký hệ thống | `NHAT_KY_HE_THONG` | `ADMIN` (`ADM-01`..`ADM-04`), `TRUONG_BAN` (`TB-04`) | Append-only (không API sửa/xóa); không lưu `password_hash`, token, OTP hay secret trong `du_lieu_cu`/`du_lieu_moi`. |
| Hồ sơ nhân sự & Phòng ban | `HO_SO_NHAN_SU`, `BAN`, `PHAN_CONG_BAN` | `ADMIN` (`ADM-01`, `ADM-04`, `ADM-05`), `QUAN_LY_TONG` (`MGR-01`), `TRUONG_BAN` (`TB-01`..`TB-06`), `HDV` (`HDV-01`..`HDV-03`) | `HO_SO_NHAN_SU.tai_khoan_id` (unique) nối từ JWT `sub` sang `nhan_su_id`. `PHAN_CONG_BAN` dùng `vi_tri_trong_ban` (`TRUONG_BAN`/`HDV`) và `trang_thai = "DANG_THAM_GIA"` để suy phạm vi ban của `TRUONG_BAN`. Lưu ý: 4 tài khoản dev mặc định chưa tự có `HO_SO_NHAN_SU`. |
| Danh mục địa lý & Loại tour | `LOAI_TOUR`, `QUOC_GIA`, `TINH_THANH`, `DIA_DIEM`, `NGON_NGU` | `ADMIN` (`ADM-05` read-only), `QUAN_LY_TONG` (`MGR-02`), `TRUONG_BAN`, `HDV`, `KHACH_HANG` | Dùng làm danh mục tham chiếu chuẩn; không tạo collection trùng. |
| Sản phẩm Tour | `TOUR`, `TOUR_DIA_DIEM` | `QUAN_LY_TONG` (`MGR-02`), `TRUONG_BAN` (`TB-01`..`TB-05`), `HDV` (`HDV-01`, `HDV-02`), `KHACH_HANG` (`CUS-03`), `ADMIN` (`ADM-05` đếm) | `TOUR.trang_thai` có enum 6 giá trị (`NHAP`, `CHO_DUYET`, `DA_DUYET`, `TU_CHOI`, `CONG_KHAI`, `NGUNG_BAN`). `nguoi_tao_id`/`nguoi_duyet_id` tham chiếu **`HO_SO_NHAN_SU._id`**. Các trường giá dùng **`Decimal128`**. Không có field ảnh/dịch vụ bao gồm/lịch trình cấp tour trong Schema V2 hiện tại. |
| Đợt khởi hành & Lịch trình | `DOT_KHOI_HANH`, `LICH_TRINH`, `PHAN_CONG_HDV`, `TIEN_TRINH_TOUR` | `QUAN_LY_TONG` (`MGR-03`), `TRUONG_BAN` (`TB-01`, `TB-06`), `HDV` (`HDV-01`..`HDV-03`), `KHACH_HANG` (`CUS-03`, `CUS-05`), `ADMIN` (`ADM-05` đếm) | `DOT_KHOI_HANH.trang_thai` có enum 8 giá trị (`MOI_TAO`, `MO_DANG_KY`, `DA_DAY`, `DONG_DANG_KY`, `DA_KHOI_HANH`, `DANG_DI`, `DA_HOAN_THANH`, `DA_HUY`). `PHAN_CONG_HDV` liên kết `dot_khoi_hanh_id` ↔ `nhan_su_id` (`HO_SO_NHAN_SU._id`). `TIEN_TRINH_TOUR` hiện chỉ đọc trong `HDV-02`. |
| Khách hàng, Yêu thích, Booking & Thanh toán mô phỏng | `KHACH_HANG`, `COUNTERS`, `TOUR_YEU_THICH`, `BOOKING`, `HANH_KHACH`, `THANH_TOAN` | `KHACH_HANG` (`CUS-03`, `CUS-04`, `CUS-05`), `TRUONG_BAN` (`TB-06` chỉ đếm tổng), `HDV` (`HDV-03` manifest tối thiểu), `ADMIN` (`ADM-01`, `ADM-05` đếm) | Mã `ma_khach_hang` (`KH-000001`) sinh tuần tự từ `COUNTERS`. `TOUR_YEU_THICH` có unique index `uq_tour_yeu_thich_customer_tour` (`{ khach_hang_id, tour_id }`). Giỏ hàng lưu tạm phía Web *(1A, không tạo collection `GIO_HANG`)*. Thanh toán mô phỏng *(3A)* ghi thật vào `THANH_TOAN` (`ma_giao_dich`, `so_tien` `Decimal128`, `trang_thai`, `idempotency_key`) và cập nhật `BOOKING` (`CHO_THANH_TOAN → DA_THANH_TOAN`, `payment_status = "THANH_CONG"`) trong cùng MongoDB Transaction. Hóa đơn + QR *(2A)* tổng hợp trực tiếp từ `BOOKING` + `HANH_KHACH` + `THANH_TOAN` (không tạo collection `HOA_DON`). `HANH_KHACH` không có trường điểm danh (`HDV-04` hoãn). |
| Ngoài phạm vi Mini Web *(KHÔNG đọc/ghi)* | `DOI_SOAT_GIAO_DICH`, `HUY_BOOKING`, `HOAN_TIEN`, `HOA_HONG`, `CHI_PHI`, `SU_CO_TOUR` *(ghi)*, v.v. | — | Đã cắt giảm khỏi phạm vi Mini Web hiện tại; không tự ý mở lại. |

---

## 3. Các hành vi bị cấm tuyệt đối

- Không sử dụng POC database `DPV_MongoDB_Demo`, POC collections (`accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions`, `audit_logs`, `departments`, `tours`, `departures`, `bookings`, `guides`, `passengers`) hoặc chạy `15_MONGODB_DEMO/scripts/*.js`.
- Không tạo collection, field, enum, index hoặc validator mới ngoài Schema V2 khi chưa có đề xuất và phê duyệt của chủ dự án.
- Không seed dữ liệu test vào database runtime `dpv_tour_dulich`; kiểm thử persistence phải dùng database kiểm thử cô lập (ví dụ `dpv_tour_dulich_test_*`) và dọn sạch sau test.
