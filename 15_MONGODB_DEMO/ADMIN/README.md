# ADMIN — Mini Web scope

ADMIN là nhóm chức năng quản trị được giới hạn trong Mini Web, không phải hệ thống quản trị đầy đủ.

Functions:
- ADM-01: account management.
- ADM-02: role catalogue/assignment.
- ADM-03: audit log lookup.
- ADM-04: admin profile và privileged-account bootstrap theo quy trình được duyệt.
- ADM-05: dashboard/reference data trong scope được duyệt.

Mọi chức năng phải dùng role/permission và collection của DPV TOUR main model sau khi được phê duyệt. Không tạo collection ADMIN riêng, không tự seed tài khoản đặc quyền, không cho public registration tự chọn role. Xem `../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md` và `../COMMON/` trước khi triển khai.
