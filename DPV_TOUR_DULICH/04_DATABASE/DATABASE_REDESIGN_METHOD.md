# MongoDB Redesign Method — From Business to Collections

## 1. Không bắt đầu bằng đếm số collection

Bắt đầu từ use case và câu hỏi: ai tạo dữ liệu, ai sở hữu, dữ liệu thay đổi cùng nhau thế nào, truy vấn nào thường xuyên, cần consistency nào, retention ra sao.

## 2. Xác định aggregate boundary

Một aggregate là ranh giới mà backend bảo vệ invariant nghiệp vụ. Ví dụ booking có thể chứa snapshot thông tin tour/giá tại thời điểm đặt, nhưng có thể tham chiếu customer, departure, payment tùy vòng đời và truy vấn. Đây chỉ là ví dụ minh họa, không phải schema đã chốt.

## 3. Embed hay Reference

Embed khi dữ liệu con thường được đọc cùng parent, có vòng đời phụ thuộc, kích thước có giới hạn và cập nhật phù hợp. Reference khi dữ liệu có vòng đời độc lập, dùng chung nhiều nơi, tăng trưởng lớn hoặc cần cập nhật riêng.

## 4. Thiết kế theo truy vấn và invariant

Liệt kê query/read/write patterns, sort/filter/pagination, expected cardinality, update frequency, concurrency, uniqueness. Tránh thiết kế chỉ dựa trên quan hệ ERD SQL.

## 5. Chọn BSON types

- Tiền: Decimal128; không dùng floating point.
- Thời gian: BSON Date UTC; quy định rõ local timezone và date-only.
- ID: ObjectId hoặc UUID theo convention được duyệt; thống nhất toàn hệ thống.
- Enum/status: value ổn định, có migration plan khi đổi.
- PII: tối thiểu hóa, phân quyền, retention và encryption strategy.

## 6. Index

Mỗi index phải gắn với query hoặc constraint cụ thể; cân nhắc compound order, selectivity, write overhead, unique partial index, TTL chỉ khi lifecycle yêu cầu. Đo explain plan trên dữ liệu đại diện.

## 7. Consistency & concurrency

Ưu tiên atomic single-document update. Multi-document transaction cần replica set/sharded cluster và thiết kế ngắn gọn. Booking capacity, payment callback, refund phải có idempotency/concurrency tests.

## 8. Schema validation

MongoDB flexible không có nghĩa dữ liệu tùy tiện. Dùng JSON Schema validator phù hợp, validation trong application, migration/versioning và test invalid documents.

## 9. Approval gates

Không tạo production init script cho đến khi domain model, data dictionary, indexes, validation, migration/rollback, backup/restore và test evidence được duyệt.
