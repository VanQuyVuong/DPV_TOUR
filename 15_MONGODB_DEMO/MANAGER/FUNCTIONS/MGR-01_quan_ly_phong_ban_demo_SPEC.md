# MGR-01 — Quản lý phòng ban demo

**Role:** `QUAN_LY_TONG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho QUAN_LY_TONG tạo, xem, cập nhật và ngừng hoạt động phòng ban trong DB demo.

## 2. Luồng nghiệp vụ
1. Manager mở departments → backend xác thực role.
2. Tạo department với code, name, status, manager_account_id nếu được phép.
3. Backend kiểm tra code unique và account reference nếu có.
4. Xem/cập nhật hoặc chuyển ACTIVE/INACTIVE.

## 3. Quy tắc bắt buộc
- departments fields: code, name, manager_account_id, status.
- Status ACTIVE/INACTIVE; code unique.
- manager_account_id nullable ObjectId; phải kiểm tra account tồn tại.
- Không tự thêm cây phòng ban, thành viên hoặc chức danh.

## 4. Dữ liệu và nguồn liên quan
- Collections: departments, accounts.
- Nguồn UI/source: scripts/01_init_demo.js; 15_MONGODB_DEMO/MANAGER/README.md.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Chỉ manager thao tác department.
- Không lưu reference account không tồn tại.
- Code unique được enforce.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
