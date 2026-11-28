# Application Features — Module Convention (ADR-008, ADR-009)

## 1. Quy ước đặt class bên trong mỗi module

Toàn bộ `Commands/`, `Queries/`, `DTOs/`, `Validators/` của từng nghiệp vụ đặt **bên trong** `Features/<Module>/`:

```text
Features/<Module>/
  Commands/
  Queries/
  DTOs/
  Validators/
```

Các interface, behavior và exception dùng chung đặt tại `DPV.Application/Common/{Interfaces,Behaviors,Exceptions}/`.

## 2. Danh sách 16 module đã phê duyệt (D6 / ADR-009 / DEC-009 APPROVED)

`Bookings`, `CustomTours`, `Departments`, `Departures`, `Guides`, `Identity`, `Media`, `Notifications`, `Payments`, `Refunds`, `Reports`, `Reviews`, `RolesAndPermissions`, `Staff`, `Tours`, `Users`.

- Giữ nguyên tên `Users` và `RolesAndPermissions` (tương ứng `Customers` và `AccessControl` trong tài liệu tham chiếu `02_ARCHITECTURE/BACKEND_MODULAR_MONOLITH.md`).
- Không tự ý tạo thêm module trùng chức năng khi chưa có Task/ADR duyệt.
