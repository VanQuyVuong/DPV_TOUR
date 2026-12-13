# Discovery inputs required before business feature coding

**Mục đích:** lấp các chỗ TBD trong tài liệu hiện tại. Không dùng ví dụ minh họa làm quy tắc thật.

## A. Bắt buộc PO/khách hàng xác nhận

| Nhóm | Nội dung cần chốt | Tài liệu cần cập nhật |
|---|---|---|
| Scope | Người dùng/đơn vị sử dụng, chức năng nằm trong release đầu, ngoài phạm vi | `PROJECT_OVERVIEW.md`, `REQUIREMENTS_REGISTER.md` |
| Actor | Role thực tế, quyền theo chức danh, phạm vi department/assigned/own | `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`, `06_SECURITY/ROLE_PERMISSION_MATRIX.md` |
| Tour | Tour, lịch khởi hành, sức chứa, giá, phụ phí, điều kiện đóng/mở bán | Requirements + Business Rules |
| Booking | Tạo/giữ chỗ/xác nhận/hủy, timeout, chống đặt vượt chỗ, ai được thao tác | Business Rules + state machine |
| Payment | Nhà cung cấp, phương thức, callback/webhook, idempotency, đối soát | API contract + payment rules |
| Refund | Điều kiện, mốc thời gian, phí, người duyệt, trạng thái hoàn | Business Rules + refund state machine |
| Guide/Staff | Phân công, đổi guide, check-in, điểm danh, quyền cập nhật | Requirements + permission matrix |
| Reporting | Báo cáo nào, bộ lọc, timezone, quyền xem, cách tính số liệu | Requirements + API contract |
| Media | Loại file, giới hạn, quyền truy cập, lưu trữ, retention | Media/API + storage decision |
| UX | 51 prototype nào được duyệt cho release, màn hình nào cần chỉnh | `SCREEN_INVENTORY.md` + design handoff |

## B. API contract cho từng vertical slice

Mỗi endpoint phải có: API ID, method/path, actor, authentication, permission + ownership/scope, request/response schema, validation, status/error codes, pagination/filter/sort, idempotency/concurrency, rate limit, audit, data read/write, state transition và test cases.

## C. MongoDB design trước khi implement persistence

Với từng aggregate/collection: purpose, fields + BSON types, required/optional, ownership, references/embedded data, lifecycle/status, unique constraints, indexes theo query thực, validator, retention/audit, transaction/concurrency rule, sample documents (synthetic) và verification tests.

## D. Quy tắc chốt

- Mỗi quyết định có người duyệt, ngày, nguồn và ID.
- Nếu chưa biết: ghi `TBD` và không implement giả định.
- Không dùng tài liệu trong `99_ARCHIVE/` như schema hoặc API hiện hành nếu chưa review/approve.
- Bắt đầu với một vertical slice nhỏ, end-to-end; không code tất cả module song song.
