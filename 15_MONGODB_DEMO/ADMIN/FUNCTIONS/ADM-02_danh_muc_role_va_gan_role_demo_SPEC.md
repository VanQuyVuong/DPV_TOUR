# ADM-02 — Danh mục role và gán role demo

**Role:** `ADMIN`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho ADMIN xem 3 role seed và gán role code hợp lệ cho account theo chính sách demo.

## 2. Luồng nghiệp vụ
1. ADMIN đọc danh sách roles.
2. ADMIN chọn account và role code cần gán/bỏ.
3. Backend kiểm tra ADMIN, account tồn tại, role code hợp lệ và chính sách bảo vệ admin cuối cùng nếu đã được duyệt.
4. Cập nhật accounts.role_codes và ghi audit.

## 3. Quy tắc bắt buộc
- roles chỉ seed ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không có permissions/role_permissions collection hoặc dynamic permission CRUD.
- Public registration luôn gán KHACH_HANG; client không được gửi role để tự nâng quyền.
- Không gán TRUONG_BAN/HDV dù UI template cũ có hiển thị.
- Quy tắc không được tước quyền ADMIN cuối cùng cần owner chốt; không tự đặt.

## 4. Dữ liệu và nguồn liên quan
- Collections: roles, accounts, audit_logs.
- Nguồn UI/source: scripts/01_init_demo.js: roleSeeds, accounts.role_codes; Desktop AdminQuanLyTaiKhoanViewModel.cs.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Role list đúng 3 role seed.
- Không thể gán role ngoài 3 role demo.
- Customer/manager không thể gán role.
- Role change có audit actor/event nếu audit được bật.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
