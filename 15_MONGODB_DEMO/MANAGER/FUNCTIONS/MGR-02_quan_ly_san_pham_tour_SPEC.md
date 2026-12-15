# MGR-02 — Quản lý sản phẩm tour

**Role:** `QUAN_LY_TONG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho manager tạo và cập nhật tour demo thuộc một department.

## 2. Luồng nghiệp vụ
1. Manager mở tours → xác thực role.
2. Tạo tour code, name, department_id, status.
3. Backend xác minh department tồn tại và code unique.
4. Manager xem/cập nhật theo trạng thái hợp lệ.

## 3. Quy tắc bắt buộc
- tours fields: code, name, department_id, status.
- Status DRAFT/PUBLISHED/INACTIVE.
- Không dùng lifecycle production NHAP/CHO_DUYET/DA_DUYET/TU_CHOI/CONG_KHAI/NGUNG_BAN.
- Không tự thêm giá, itinerary, ảnh, mô tả, loại tour nếu chưa duyệt schema change.
- Customer chỉ xem PUBLISHED.

## 4. Dữ liệu và nguồn liên quan
- Collections: tours, departments.
- Nguồn UI/source: scripts/01_init_demo.js; Web features/tours scaffold.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Tour tham chiếu department tồn tại.
- Code unique.
- Chỉ manager tạo/cập nhật.
- DRAFT/INACTIVE không xuất hiện public.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
