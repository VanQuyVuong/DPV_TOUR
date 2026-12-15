# CUS-01 — Đăng ký và xác minh email OTP

**Role:** `KHACH_HANG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho khách tự đăng ký KHACH_HANG và xác minh email bằng OTP challenge.

## 2. Luồng nghiệp vụ
1. Khách nhập thông tin → backend validate.
2. Tạo account PENDING_EMAIL, gán KHACH_HANG, tạo OTP challenge REGISTER_VERIFY.
3. Email provider gửi OTP.
4. Backend kiểm tra otp_hash, expires_at, attempts, consumed_at; hợp lệ thì activate account.

## 3. Quy tắc bắt buộc
- Public registration chỉ tạo KHACH_HANG; role không nhận từ client.
- Collections accounts, email_otp_challenges, customer_profiles.
- OTP plaintext không lưu/không trả response/không log.
- TTL, attempt limit, cooldown, rate limit lấy từ backend config đã duyệt.
- MÂU THUẪN: RegisterScreen.tsx yêu cầu password/confirmPassword nhưng accounts validator demo không có password_hash; AUTH_FLOW mô tả OTP. Không tự lưu password hoặc sửa UI/schema để giải quyết.

## 4. Dữ liệu và nguồn liên quan
- Collections: accounts, email_otp_challenges, customer_profiles.
- Nguồn UI/source: AUTH_FLOW.md; scripts/01_init_demo.js; Web features/auth/components/RegisterScreen.tsx, VerifyEmailOtpScreen.tsx.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Email duplicate bị xử lý an toàn.
- Account pending chưa active.
- OTP sai/hết hạn/đã dùng/quá attempts bị từ chối.
- Không thể đăng ký role khác.
- Mâu thuẫn password phải được owner chốt.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
