# CUS-04 — Quản lý hồ sơ cá nhân

**Role:** `KHACH_HANG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho khách xem/cập nhật hồ sơ customer profile của chính mình.

## 2. Luồng nghiệp vụ
1. Khách đăng nhập → mở hồ sơ.
2. Backend lấy account_id từ principal, truy vấn customer_profiles.account_id.
3. Khách sửa full_name/phone.
4. Backend validate, lưu và trả profile mới.

## 3. Quy tắc bắt buộc
- customer_profiles fields account_id, full_name, phone; account_id unique.
- Chỉ sửa profile của principal hiện tại.
- Email/status nằm trong accounts; không đổi email nếu chưa có verification flow.
- Không nhận customer_id từ body làm owner identity.

## 4. Dữ liệu và nguồn liên quan
- Collections: customer_profiles, accounts.
- Nguồn UI/source: scripts/01_init_demo.js; Web features/profile scaffold.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Customer chỉ xem/sửa hồ sơ mình.
- IDOR đổi account_id bị 403/404.
- Unique account_id không tạo duplicate.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
