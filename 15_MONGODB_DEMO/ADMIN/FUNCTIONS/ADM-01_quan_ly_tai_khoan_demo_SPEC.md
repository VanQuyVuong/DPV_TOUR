# ADM-01 — Quản lý tài khoản demo

**Role:** `ADMIN`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Tra cứu tài khoản demo, xem trạng thái và thực hiện thao tác quản trị được duyệt.

## 2. Luồng nghiệp vụ
1. ADMIN mở danh sách → backend xác thực ADMIN → truy vấn accounts.
2. Mở chi tiết xem email, status, role_codes, created_at, updated_at.
3. Nếu có thao tác khóa/mở khóa/disable đã được duyệt: xác nhận → backend cập nhật accounts → ghi audit_logs.

## 3. Quy tắc bắt buộc
- Collection accounts; fields theo script: email, status, role_codes, email_verified_at, created_at, updated_at.
- Status chỉ PENDING_EMAIL, ACTIVE, LOCKED, DISABLED.
- Không hard-delete account; không trả password/OTP/token; validator demo không có password_hash.
- Desktop AdminQuanLyTaiKhoanViewModel hiện là template/mock và có role TRUONG_BAN, HDV; demo chỉ có ADMIN, QUAN_LY_TONG, KHACH_HANG.

## 4. Dữ liệu và nguồn liên quan
- Collections: accounts, audit_logs.
- Nguồn UI/source: Desktop: 03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP/ViewModels/Admin/AdminQuanLyTaiKhoanViewModel.cs; MongoDB script 01_init_demo.js.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Chỉ ADMIN xem danh sách/chi tiết account từ DB demo.
- Manager/customer bị 403; customer không xem account người khác.
- Mọi status change hợp lệ có xác nhận và audit nếu chức năng audit được triển khai.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
