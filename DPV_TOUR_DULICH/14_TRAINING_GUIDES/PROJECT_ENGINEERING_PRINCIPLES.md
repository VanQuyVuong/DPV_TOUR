# DPV Project Engineering Principles — Tài liệu bắt buộc cho cả nhóm

Tài liệu này giải thích các quy tắc nền tảng. Đây là nguyên tắc đề xuất của dự án; những mục liên quan nghiệp vụ cụ thể chỉ có hiệu lực khi được PO/technical owner duyệt.

## 1. Single Source of Truth — một nguồn chuẩn cho mỗi loại thông tin

Không để cùng một API, quyền hay state được mô tả khác nhau ở 3 file. Mỗi loại thông tin có một file canonical; file khác dẫn link. Khi đổi quyết định, ghi ADR, cập nhật canonical và đánh dấu bản cũ.

**Ví dụ DPV:** Role Matrix là nơi chuẩn về quyền. Không tự tạo thêm bảng quyền riêng trong Web README rồi để nó khác Backend.

## 2. Backend is the Business Authority — backend giữ quyền quyết định nghiệp vụ

Web/Mobile/Desktop hiển thị và gửi yêu cầu; Backend xác minh quyền, giá, trạng thái booking, điều kiện hủy, sức chứa và kết quả payment. Không tin giá/tổng tiền/state do client tự gửi.

**Ví dụ:** Client gửi yêu cầu đặt tour; backend tự lấy giá và kiểm tra chỗ còn, không chấp nhận `totalPrice` do trình duyệt quyết định.

## 3. No Direct Database Access from Clients

Client không chứa MongoDB URI và không kết nối MongoDB trực tiếp. Nếu làm vậy, người dùng có thể trích xuất thông tin kết nối, bypass business rules và permission.

## 4. Contract First — thống nhất hợp đồng trước khi tích hợp

API Contract mô tả method/path, request/response, auth, permission, validation, error, pagination, idempotency. Web và Mobile không tự đoán tên field hoặc response.

## 5. Least Privilege — chỉ cấp quyền cần thiết

Role không đồng nghĩa quyền truy cập mọi bản ghi. Cần kiểm tra permission + ownership + department scope + state. Ẩn nút trên UI không phải bảo mật.

**Ví dụ:** Nhân viên phòng A không được xem booking phòng B chỉ vì cùng role Staff.

## 6. Explicit State Transition — chuyển trạng thái có quy tắc

Không cho phép update state tùy ý. Mỗi transition có actor, điều kiện, state trước/sau, side effect, audit và test.

**Ví dụ:** Booking không tự chuyển Confirmed chỉ vì client gửi `{status:"Confirmed"}`.

## 7. Data Model follows business lifecycle and query patterns

MongoDB không phải cứ chuyển mỗi SQL table thành một collection. Xem aggregate, dữ liệu đọc cùng nhau, vòng đời, tần suất cập nhật, concurrency, query và kích thước document trước khi embed/reference.

## 8. Evidence-Based Completion — hoàn thành phải có bằng chứng

Không nói "đã test" nếu chỉ nhìn code. Ghi command, môi trường, commit, output, test IDs và ảnh/log đã redact. Build pass không có nghĩa business acceptance pass.

## 9. Test Alongside Development

Mỗi chức năng cần positive, negative, boundary, permission, state, concurrency (nếu cần), UI state và regression. QA không phải bước cuối cùng mới bắt đầu.

## 10. No Unapproved Destructive Changes

Không tự drop database/collection, xóa dữ liệu, chạy migration production, thay đổi secret hay deploy. Phải có backup, dry-run, approval và rollback plan.

## 11. Small, Reviewable Changes

Một task nên có phạm vi rõ, thay đổi ít file cần thiết, có lý do. Không refactor toàn hệ thống khi task chỉ sửa một chức năng.

## 12. Security and Privacy by Default

Không commit secret; không đưa PII vào prompt; phân quyền server-side; log không chứa token/password/OTP/payment secret; file upload phải kiểm tra.

## 13. Documentation follows approved decisions

Khi API/schema/role/state đổi, cập nhật tài liệu canonical và test cùng PR. Không để docs chỉ mô tả ý tưởng đã lỗi thời.

## 14. Human accountability

AI có thể tạo code, test, phân tích; con người chịu trách nhiệm review, phê duyệt nghiệp vụ, bảo mật, database production, release và nghiệm thu khách hàng.

## 15. Không nhầm trạng thái

`FOUND` chỉ có nghĩa tìm thấy. `APPROVED` là được duyệt. `VERIFIED` là có bằng chứng. Một file có thể FOUND nhưng chưa APPROVED/VERIFIED.
