# ROLE & PERMISSION MATRIX — MONGODB DEMO

**Scope:** Chỉ 3 role có trong seed `scripts/01_init_demo.js`.

| Chức năng demo | ADMIN | QUAN_LY_TONG | KHACH_HANG |
|---|---|---|---|
| Xem role catalogue demo | Read | Không | Không |
| Xem/quản lý tài khoản demo | Có, theo policy | Không trong demo hiện tại | Chỉ trạng thái/tài khoản của mình qua Auth |
| Gán role code cho account | Có, thao tác nhạy cảm | Không | Không |
| Xem audit events | Có | Không | Không |
| Xem/cập nhật admin profile | Chính mình | Không | Không |
| Quản lý departments | Không thuộc module demo Admin | Có | Không |
| Quản lý tours | Không thuộc module demo Admin | Có | Chỉ xem tour PUBLISHED |
| Quản lý departures | Không thuộc module demo Admin | Có | Chỉ xem departure OPEN/FULL phù hợp |
| Quản lý customer profile | Không xem/sửa thay khách trong luồng thông thường | Không | Chỉ hồ sơ của mình |
| Tạo/xem booking | Không | Không | Chỉ booking của mình |

## Enforcement
- Default deny.
- Backend xác định actor từ access token đã xác thực; không tin `account_id`, `role_codes` hoặc owner ID do client gửi.
- ADMIN không thể gán role ngoài 3 role demo.
- Manager chỉ thao tác dữ liệu demo vận hành; không có quyền quản trị account/role.
- Customer chỉ đọc/sửa profile và booking thuộc identity của mình.
- Mọi truy cập resource bằng ID phải có ownership/scope check chống BOLA/IDOR.
- Permission collection không tồn tại trong demo. Không tự tạo RBAC permission CRUD; demo dùng role codes cố định trong `roles` và `accounts.role_codes[]`.
