# CUS-05 — Tạo và xem booking của tôi

**Role:** `KHACH_HANG`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho khách tạo booking mẫu cho departure và chỉ xem booking thuộc account của mình.

## 2. Luồng nghiệp vụ
1. Khách chọn departure hợp lệ.
2. Backend lấy customer identity từ token, kiểm tra departure tồn tại/trạng thái.
3. Tạo booking code, customer_id, departure_id, status=PENDING, created_at.
4. Khách list/detail booking của mình.

## 3. Quy tắc bắt buộc
- bookings fields code, customer_id, departure_id, status, created_at.
- Status PENDING/CONFIRMED/CANCELLED.
- Không có payment, passenger, price snapshot, seat counter, cancellation/refund trong demo.
- Không tin customer_id client gửi.
- Không khẳng định chống overbooking/capacity reservation đã hoàn chỉnh.

## 4. Dữ liệu và nguồn liên quan
- Collections: bookings, departures, accounts.
- Nguồn UI/source: scripts/01_init_demo.js; Web features/bookings scaffold.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Booking owner lấy từ principal.
- Customer chỉ list/detail booking của mình.
- Departure không hợp lệ bị từ chối.
- Request lặp/concurrent phải ghi rõ giới hạn nếu chưa có idempotency/capacity design.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
