# CUS-03 — Xem tour và đợt khởi hành công khai

**Role:** `KHACH_HANG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho khách duyệt tour đã publish và departure được phép hiển thị.

## 2. Luồng nghiệp vụ
1. Client gọi public tours query.
2. Backend chỉ trả tour PUBLISHED.
3. Mở tour → backend lấy departures theo tour_id và status public phù hợp.
4. UI hiển thị đúng dữ liệu API.

## 3. Quy tắc bắt buộc
- tours status DRAFT/PUBLISHED/INACTIVE; departures OPEN/FULL/CANCELLED/COMPLETED.
- Không hiển thị tour DRAFT/INACTIVE.
- Không đưa CANCELLED/COMPLETED vào lựa chọn đặt mới.
- Validator hiện không có price/itinerary/images; không dựng field từ schema production.
- Không hiển thị số chỗ còn lại vì không có booked count.

## 4. Dữ liệu và nguồn liên quan
- Collections: tours, departures.
- Nguồn UI/source: scripts/01_init_demo.js; Web features/tours scaffold.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- DRAFT/INACTIVE không public.
- Departure gắn đúng tour.
- Không hiển thị field không có trong contract.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
