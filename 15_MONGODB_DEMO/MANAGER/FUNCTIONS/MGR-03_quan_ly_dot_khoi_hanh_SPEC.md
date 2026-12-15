# MGR-03 — Quản lý đợt khởi hành

**Role:** `QUAN_LY_TONG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho manager tạo/cập nhật departure gắn với tour demo.

## 2. Luồng nghiệp vụ
1. Manager chọn tour → danh sách departures.
2. Tạo departure với tour_id, start_date, capacity, status.
3. Backend kiểm tra tour tồn tại, capacity >= 1, ngày hợp lệ.
4. Manager xem/cập nhật status theo state rule.

## 3. Quy tắc bắt buộc
- departures fields: tour_id, start_date, capacity, status.
- Status OPEN/FULL/CANCELLED/COMPLETED.
- Không có booked_seats/remaining_seats field.
- Không tuyên bố capacity reservation atomic đã có; script chưa định nghĩa logic giữ chỗ.
- Không thêm HDV assignment/itinerary vào demo.

## 4. Dữ liệu và nguồn liên quan
- Collections: departures, tours, bookings.
- Nguồn UI/source: scripts/01_init_demo.js; DPV.Application/Features/Departures scaffold.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Departure tham chiếu tour tồn tại.
- Capacity là số nguyên >= 1.
- CANCELLED/COMPLETED không phải lựa chọn đặt mới.
- State transition được backend kiểm tra.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
