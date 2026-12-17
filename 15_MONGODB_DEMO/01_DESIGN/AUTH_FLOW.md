# Authentication Flow — DPV TOUR Mini Web (Đồng bộ AUTH-03 thực tế)

**Trạng thái:** Đã triển khai thực tế và hợp nhất trên `origin/main` (`5390735`), `origin/develop` (`67d91b9`) và `feature/admin-management` (`b6d6b9e`). Các thành viên và AI Agent của cả 5 vai trò **bắt buộc tái sử dụng nguyên trạng**, không viết lại luồng đăng ký/đăng nhập riêng.

> **Lưu ý lịch sử:** Bản nháp cũ trước đây ghi *"Email + Password không OTP, đăng ký tại `POST /api/v1/auth/register`, đăng nhập bằng Email"*. Quy trình thực tế đã chuyển sang **AUTH-03** dưới đây; endpoint đăng ký trực tiếp `POST /api/v1/auth/register` đã bị **loại bỏ**.

---

## 1. Đăng ký công khai (`KHACH_HANG` duy nhất — Email OTP 2 bước)

```text
Web /auth/register
  -> POST /api/v1/auth/register/request-otp (ten_dang_nhap, email, password)
  -> Lưu tạm vào DANG_KY_CHO_XAC_MINH (TTL 30 phút, password_hash V3, otp_hash HMAC)
  -> Gửi OTP 6 số qua MailKit (Mailpit local / Gmail SMTP)
  -> Web /auth/verify-email -> POST /api/v1/auth/register/verify-otp (email, otp)
  -> MongoDB Transaction (Replica Set rs0):
       1) Tạo TAI_KHOAN (trang_thai = "HOAT_DONG", email_da_xac_thuc = true)
       2) Tạo TAI_KHOAN_VAI_TRO (gán duy nhất VAI_TRO.ma_vai_tro = "KHACH_HANG")
       3) Xóa bản ghi tạm DANG_KY_CHO_XAC_MINH
  -> Trả thông báo thành công (KHÔNG tự cấp JWT; khách hàng tự đăng nhập)
```

Quy tắc bắt buộc:
- Chỉ khách hàng (`KHACH_HANG`) được đăng ký công khai; server luôn tự gán vai trò, không nhận role từ request.
- Hỗ trợ gửi lại OTP tại `POST /api/v1/auth/register/resend-otp` (chờ 60 giây, tối đa 5 lần/giờ; sai OTP tối đa 5 lần; OTP hết hạn sau 5 phút; OTP dùng 1 lần, so sánh constant-time, không log OTP/password).
- Đăng ký tài khoản **không** tự tạo `KHACH_HANG` (hồ sơ khách hàng được tạo khi đặt tour lần đầu hoặc qua `CUS-04` với mã `KH-000001` từ `COUNTERS`) và **không** tạo `HO_SO_NHAN_SU`.
- Phản hồi chống account enumeration khi username/email trùng.

---

## 2. Đăng nhập (`ten_dang_nhap` + `password` — dùng chung 5 vai trò)

```text
Web /auth/login
  -> POST /api/v1/auth/login (username = ten_dang_nhap, password)
  -> Kiểm tra TAI_KHOAN theo ten_dang_nhap (KHÔNG đăng nhập bằng email)
  -> Kiểm tra trang_thai == "HOAT_DONG" và không bị khóa tạm (khoa_den)
  -> Xác minh mật khẩu bằng MicrosoftPasswordHasher (PBKDF2-HMAC-SHA512 V3)
     - Sai 5 lần liên tiếp: tăng so_lan_dang_nhap_that_bai, đặt khoa_den = +15 phút (không đổi trang_thai)
     - Đúng: reset so_lan_dang_nhap_that_bai = 0, khoa_den = null, cập nhật lan_dang_nhap_cuoi
  -> Đọc danh sách vai trò hiệu lực từ TAI_KHOAN_VAI_TRO + VAI_TRO
  -> Cấp Access JWT (ngắn hạn, mặc định 15 phút)
```

- **Chưa triển khai trong giai đoạn hiện tại:** Refresh Token, Đăng nhập bằng OTP, Quên mật khẩu / Đặt lại mật khẩu.
- **Đăng xuất:** Xóa phiên/token ở client (`clearAuthSession()` trong `03_SOURCE_CODE/DPV.Web/lib/api/auth-client.ts`); chưa có bảng revoke session trên server.

---

## 3. Lấy phiên hiện tại & Kiểm tra quyền Workspace sống

- `GET /api/v1/auth/me`: Lấy danh tính 100% từ JWT `sub` (`ICurrentUserService`), trả thông tin tài khoản (không `password_hash`) và danh sách `roles` đang hiệu lực để Frontend điều hướng:
  - 1 vai trò → chuyển thẳng đến `/role/{admin,quan-ly-tong,truong-ban,hdv,khach-hang}`.
  - Nhiều vai trò → chuyển đến `/role/select`.
- `GET /api/v1/workspaces/{admin,quan-ly-tong,truong-ban,hdv,khach-hang}` (`RoleWorkspacesController.cs`): Bảo vệ bởi 5 policy `RequireAdmin`, `RequireQuanLyTong`, `RequireTruongBan`, `RequireHdv`, `RequireKhachHang` (kiểm tra sống trạng thái `TAI_KHOAN` và `TAI_KHOAN_VAI_TRO` trong MongoDB).

---

## 4. Danh sách Endpoint Auth hiện có (`AuthController.cs` & `RoleWorkspacesController.cs`)

| Method | Endpoint | Mục đích | Trạng thái |
|---|---|---|---|
| `POST` | `/api/v1/auth/register/request-otp` | Yêu cầu đăng ký khách hàng & gửi Email OTP | Đã triển khai |
| `POST` | `/api/v1/auth/register/verify-otp` | Xác minh OTP & tạo `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO(KHACH_HANG)` | Đã triển khai |
| `POST` | `/api/v1/auth/register/resend-otp` | Gửi lại OTP đăng ký | Đã triển khai |
| `POST` | `/api/v1/auth/login` | Đăng nhập bằng `ten_dang_nhap` + `password`, cấp Access JWT | Đã triển khai |
| `GET` | `/api/v1/auth/me` | Lấy thông tin tài khoản hiện tại & vai trò hiệu lực | Đã triển khai |
| `GET` | `/api/v1/workspaces/{roleSlug}` | Xác minh quyền truy cập workspace sống cho 5 vai trò | Đã triển khai |

*(Ghi chú: Cần đăng ký đồng bộ các endpoint Auth này vào `05_API/API_MASTER_CONTRACT.md` ở bước quản trị contract chung.)*
