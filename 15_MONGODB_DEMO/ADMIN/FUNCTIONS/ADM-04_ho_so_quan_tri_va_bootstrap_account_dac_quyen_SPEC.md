# ADM-04 — Hồ sơ quản trị và bootstrap account đặc quyền

**Role:** `ADMIN`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho ADMIN xem profile gắn với account hiện tại; quy định bootstrap account ADMIN/QUAN_LY_TONG qua quy trình nội bộ.

## 2. Luồng nghiệp vụ
1. ADMIN đăng nhập; backend lấy identity từ token.
2. Tra admin_profiles bằng account_id của principal.
3. Xem display_name; cập nhật chỉ khi API contract cho phép.
4. Account đặc quyền chỉ tạo qua seed/bootstrap nội bộ có kiểm soát, không qua public signup.

## 3. Quy tắc bắt buộc
- admin_profiles có account_id unique, display_name.
- Không nhận account_id từ client để đọc profile người khác.
- Script chỉ seed role definitions, KHÔNG seed admin account.
- Không tạo public endpoint cấp ADMIN/QUAN_LY_TONG.
- Bootstrap credential/secret phải do owner/security reviewer duyệt, không lưu trong repository.

## 4. Dữ liệu và nguồn liên quan
- Collections: admin_profiles, accounts, roles.
- Nguồn UI/source: scripts/01_init_demo.js; 15_MONGODB_DEMO/README.md.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- ADMIN chỉ xem/sửa profile của mình.
- Không public signup role đặc quyền.
- Thiếu quyết định bootstrap thì BLOCKED, không tạo account giả.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
