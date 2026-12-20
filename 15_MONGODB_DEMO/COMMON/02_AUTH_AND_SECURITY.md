# Authentication & Security Rules — Mini Web (Đồng bộ AUTH-03 thực tế)

Tài liệu này mô tả cơ chế xác thực và bảo mật **đang chạy thực tế** dùng chung cho toàn bộ 5 vai trò (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`). Không tự tạo luồng Auth thứ hai.

## 1. Hợp đồng Authentication đang triển khai (AUTH-03)

- **Đăng ký công khai (`KHACH_HANG` duy nhất — Email OTP 2 bước):**
  - `POST /api/v1/auth/register/request-otp` → lưu tạm `DANG_KY_CHO_XAC_MINH` (TTL 30 phút, OTP 6 số hash HMAC, gửi qua MailKit/Mailpit/Gmail).
  - `POST /api/v1/auth/register/verify-otp` → tạo `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO(KHACH_HANG)` trong cùng MongoDB Transaction và xóa bản ghi tạm. **Không** tự cấp JWT sau đăng ký; **không** tự tạo `KHACH_HANG` khi đăng ký.
  - `POST /api/v1/auth/register/resend-otp` → gửi lại OTP (chờ 60s, tối đa 5 lần/giờ).
  - Endpoint đăng ký trực tiếp `POST /api/v1/auth/register` đã bị **loại bỏ**.
- **Đăng nhập (`ten_dang_nhap` + `password`):**
  - `POST /api/v1/auth/login` xác thực theo **`ten_dang_nhap` (username)** + mật khẩu (`MicrosoftPasswordHasher` PBKDF2-HMAC-SHA512 V3), chỉ cho phép `trang_thai = "HOAT_DONG"`, khóa tạm 15 phút sau 5 lần sai liên tiếp (`so_lan_dang_nhap_that_bai`, `khoa_den`), cấp Access JWT ngắn hạn (15 phút).
- **Phiên hiện tại & kiểm tra quyền sống:**
  - `GET /api/v1/auth/me` (lấy identity 100% từ JWT `sub` qua `ICurrentUserService`).
  - `GET /api/v1/workspaces/{admin,quan-ly-tong,truong-ban,hdv,khach-hang}` (kiểm tra sống `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO` trong MongoDB).
- **Chưa triển khai trong đợt hiện tại (không tự thêm khi chưa duyệt):** Refresh Token, đăng nhập bằng OTP, quên/đặt lại mật khẩu, thu hồi session trên server.

## 2. Kiểm soát bảo mật bắt buộc cho cả 5 vai trò

- **Không lưu mật khẩu plaintext, JWT secret, OTP secret, SMTP App Password** vào source code, Git, log hay API response. Nạp qua `dotnet user-secrets` hoặc biến môi trường.
- **Không cho phép chọn vai trò trong payload đăng ký công khai;** mọi tài khoản nội bộ phải được cấp qua quy trình kiểm soát.
- **Backend là ranh giới bảo mật duy nhất:** mọi endpoint phải gắn đúng policy (`RequireAdmin`, `RequireQuanLyTong`, `RequireTruongBan`, `RequireHdv`, `RequireKhachHang`) và kiểm tra bổ sung:
  - Ownership (`KHACH_HANG` chỉ đọc/ghi hồ sơ & booking của mình).
  - Department scope (`TRUONG_BAN` chỉ thao tác phòng ban được gán trong `PHAN_CONG_BAN`).
  - Guide assignment (`HDV` chỉ xem đợt được phân công trong `PHAN_CONG_HDV`).
  - Resource state transition (chặn sai trạng thái & xung đột bằng `409 Conflict`).
- **Tối thiểu hóa dữ liệu (Data Minimization):** Không bao giờ trả `password_hash`, `otp_hash`, token, secret, hoặc PII/dữ liệu tài chính vượt thẩm quyền vai trò (đặc biệt trên `HDV-03` và `TB-06`).
- **Chuẩn hóa lỗi:** Dùng thống nhất `AppException` → `GlobalExceptionMiddleware` → RFC 9457 `ApiError` (`application/problem+json`).
