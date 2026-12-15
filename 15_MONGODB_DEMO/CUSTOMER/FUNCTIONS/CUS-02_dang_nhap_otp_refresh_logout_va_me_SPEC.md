# CUS-02 — Đăng nhập OTP, refresh, logout và /me

**Role:** `KHACH_HANG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho khách đăng nhập email OTP, duy trì phiên an toàn và lấy identity hiện tại.

## 2. Luồng nghiệp vụ
1. POST /auth/login/request-otp tạo challenge LOGIN.
2. POST /auth/login/verify-otp xác minh, cấp access JWT + refresh cookie.
3. GET /auth/me trả identity hiện tại.
4. POST /auth/refresh rotation; POST /auth/logout revoke session và clear cookie.

## 3. Quy tắc bắt buộc
- Refresh raw chỉ ở HttpOnly Secure cookie; DB lưu token_hash.
- Rotation revoke token cũ, tạo token mới; reuse detection revoke family.
- Access JWT không lưu nguyên văn trong MongoDB.
- LOCKED/DISABLED không đăng nhập.
- Routes lấy từ 15 demo AUTH_FLOW; đối chiếu backend vì API_MASTER_CONTRACT toàn repo đang DRAFT.

## 4. Dữ liệu và nguồn liên quan
- Collections: accounts, email_otp_challenges, refresh_sessions.
- Nguồn UI/source: 15_MONGODB_DEMO/01_DESIGN/AUTH_FLOW.md; Web features/auth; backend Users/RolesAndPermissions scaffold.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- OTP LOGIN đúng email/purpose, chưa hết hạn/consumed.
- Refresh hết hạn/revoked/reused bị từ chối.
- Logout revoke session.
- /me lấy identity từ token, không từ account ID client.
- Customer không truy cập admin/manager APIs.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
