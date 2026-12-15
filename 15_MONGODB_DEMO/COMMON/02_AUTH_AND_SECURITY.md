# AUTHENTICATION & SECURITY — DEMO CONTRACT

## Luồng đã mô tả trong `01_DESIGN/AUTH_FLOW.md`
### Đăng ký khách hàng
1. Khách gửi thông tin đăng ký.
2. Backend chỉ tạo role `KHACH_HANG`, account ở trạng thái `PENDING_EMAIL`.
3. Backend tạo OTP challenge mục đích `REGISTER_VERIFY`, gửi email qua provider.
4. Khách gửi OTP xác minh.
5. Backend kiểm tra hash, expiry, attempts và consumed state; thành công mới kích hoạt account.

### Đăng nhập OTP
1. `POST /auth/login/request-otp`.
2. Gửi OTP purpose `LOGIN`.
3. `POST /auth/login/verify-otp`.
4. Backend cấp access JWT ngắn hạn và refresh cookie theo thiết kế trong AUTH_FLOW.
5. `POST /auth/refresh` rotation refresh session.
6. `POST /auth/logout` revoke session và clear cookie.
7. `GET /auth/me` trả identity hiện tại.

Các route trên là route flow được ghi trong tài liệu demo; kiểm tra source/API contract trước khi tích hợp client. API Master Contract toàn dự án hiện là DRAFT, chưa freeze endpoint.

## Collection mapping
- `accounts`: account identity, status và role_codes.
- `email_otp_challenges`: chỉ lưu `otp_hash`, purpose, expiry, attempts, consumed timestamp.
- `refresh_sessions`: chỉ lưu `token_hash`, family, expiry, revoked timestamp, replacement reference.
- `audit_logs`: ghi các security/admin events phù hợp.
- `customer_profiles` / `admin_profiles`: hồ sơ theo account.

## Bắt buộc
- Public registration chỉ tạo `KHACH_HANG`. Không nhận role từ client.
- ADMIN và QUAN_LY_TONG được cấp qua quy trình bootstrap nội bộ có kiểm soát; không public signup.
- OTP sinh bằng cryptographically secure random generator; không hardcode, không trả OTP trong API response, không log plaintext.
- OTP phải có expiry, giới hạn attempts, resend cooldown và rate limit.
- Refresh token raw chỉ gửi qua cookie `HttpOnly`, `Secure` (HTTPS), `SameSite` phù hợp; DB chỉ lưu hash.
- Refresh rotation: token cũ bị revoke, token mới được tạo; reuse detection revoke token family.
- Access JWT không cần lưu nguyên văn trong MongoDB.
- Kiểm tra account status ở bước xác thực; account `LOCKED` hoặc `DISABLED` không được đăng nhập.
- Backend là ranh giới bảo mật. Ẩn menu/nút ở frontend không thay thế authorization.
- Không log password, OTP, JWT, refresh token, signing secret hoặc connection string.

## Chưa được xác định
JWT issuer/audience/algorithm/key rotation, access-token TTL, refresh TTL, cookie domain/path, CSRF strategy, email provider, OTP TTL/cooldown/attempt limits, rate-limit thresholds và account lock policy chi tiết phải được cấu hình/duyệt trong backend. Không tự đặt các giá trị production.
