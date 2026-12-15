# DEMO DATA CONTRACT — DPV_MongoDB_Demo

**Nguồn chuẩn cấu trúc:** `15_MONGODB_DEMO/scripts/01_init_demo.js`. Đây là contract của MongoDB Demo, không phải schema 56 collections của hệ thống đầy đủ.

## Database và collections
Database: `DPV_MongoDB_Demo`. Script hiện định nghĩa 11 collections:

| Collection | Mục đích | Field chính được script xác định |
|---|---|---|
| `roles` | Danh mục 3 role demo | `code`, `name`, `description`, `created_at` |
| `accounts` | Danh tính và trạng thái tài khoản | `email`, `status`, `role_codes[]`, `email_verified_at`, `created_at`, `updated_at` |
| `email_otp_challenges` | OTP challenge đã hash | `account_id`, `email`, `purpose`, `otp_hash`, `expires_at`, `consumed_at`, `attempts`, `created_at` |
| `refresh_sessions` | Refresh session đã hash | `account_id`, `token_hash`, `family_id`, `expires_at`, `revoked_at`, `replaced_by_session_id`, `created_at` |
| `audit_logs` | Sự kiện kiểm toán | `actor_account_id`, `event`, `target_type`, `target_id`, `ip_address`, `created_at` |
| `admin_profiles` | Hồ sơ bổ sung của ADMIN | `account_id`, `display_name` |
| `departments` | Phòng ban demo | `code`, `name`, `manager_account_id`, `status` |
| `tours` | Sản phẩm tour | `code`, `name`, `department_id`, `status` |
| `departures` | Đợt khởi hành | `tour_id`, `start_date`, `capacity`, `status` |
| `customer_profiles` | Hồ sơ khách | `account_id`, `full_name`, `phone` |
| `bookings` | Booking mẫu | `code`, `customer_id`, `departure_id`, `status`, `created_at` |

Tất cả document dùng `_id: ObjectId` theo validator trong script. Reference field dùng ObjectId. Backend phải tự kiểm tra document được tham chiếu vì MongoDB không tự enforce foreign key.

## Enum đã được script xác định
- Account status: `PENDING_EMAIL`, `ACTIVE`, `LOCKED`, `DISABLED`.
- Account role codes: `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG`.
- OTP purpose: `REGISTER_VERIFY`, `LOGIN`.
- Department status: `ACTIVE`, `INACTIVE`.
- Tour status: `DRAFT`, `PUBLISHED`, `INACTIVE`.
- Departure status: `OPEN`, `FULL`, `CANCELLED`, `COMPLETED`.
- Booking status: `PENDING`, `CONFIRMED`, `CANCELLED`.

Không dùng enum ở schema hệ thống đầy đủ nếu nó không có trong demo script.

## Index đã được script xác định
- `roles.code` unique.
- `accounts.email` unique; index `status + role_codes`.
- `email_otp_challenges.email + purpose + created_at`; TTL trên `expires_at`.
- `refresh_sessions.token_hash` unique; index `account_id + family_id`.
- `audit_logs.created_at` descending.
- `admin_profiles.account_id` unique.
- `departments.code` unique.
- `tours.code` unique; index `department_id + status`.
- `departures.tour_id + start_date`.
- `customer_profiles.account_id` unique.
- `bookings.code` unique; index `customer_id + created_at` descending.

## Những dữ liệu KHÔNG có trong schema demo hiện tại
Không có collections riêng cho permission, payment, refund, passenger, guide, guide assignment, itinerary, incidents, notifications, favorites, reviews, country/province/location/tour type/language/specialization, department membership hoặc approval history.

Không tự tạo các collections này trong task của demo. Nếu UI template đang hiển thị các chức năng tương ứng, đánh dấu ngoài phạm vi hoặc đề xuất change request riêng.

## Quy tắc thay đổi schema
Mọi thay đổi collection/field/type/enum/index phải:
1. Nêu nhu cầu nghiệp vụ và ảnh hưởng các role.
2. Đối chiếu code hiện tại và script bootstrap.
3. Cập nhật contract + validator + index + verification script đồng bộ sau khi được duyệt.
4. Có dữ liệu mẫu tổng hợp và test.
5. Không drop database/collection hoặc xóa dữ liệu hiện có.
