# Application Features — Module Convention (ADR-008, ADR-009, ADR-010)

## 1. Quy ước đặt class bên trong mỗi module

Toàn bộ `Commands/`, `Queries/`, `DTOs/`, `Validators/` của từng nghiệp vụ đặt **bên trong** `Features/<Module>/`:

```text
Features/<Module>/
  Commands/
  Queries/
  DTOs/
  Validators/
```

Các thành phần dùng chung toàn Application đặt tại `DPV.Application/Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/`.

## 2. Bảng đặt file (Request / Response / DTO / Command / Query → đặt ở đâu)

| Loại class | Vị trí đặt | Ghi chú |
|---|---|---|
| HTTP Request | `DPV_BACKEND/Contracts/<Module>/Requests/` | Tầng API; `DPV.Application` **không** tham chiếu `Contracts`. |
| HTTP Response | `DPV_BACKEND/Contracts/<Module>/Responses/` | Tầng API; `DPV.Application` **không** tham chiếu `Contracts`. |
| API Common (`ApiResponse`, `ApiError`) | `DPV_BACKEND/Common/` | Envelope/error HTTP dùng chung. |
| Command | `DPV.Application/Features/<Module>/Commands/` | Use case thay đổi trạng thái nghiệp vụ. |
| Query | `DPV.Application/Features/<Module>/Queries/` | Use case truy vấn dữ liệu. |
| Application DTO | `DPV.Application/Features/<Module>/DTOs/` | Dữ liệu trả về từ tầng Application cho API map sang Response. |
| Validator | `DPV.Application/Features/<Module>/Validators/` | Validation cho Command/Query của module. |
| Shared Models / Mappings | `DPV.Application/Common/{Models,Mappings}/` | Model & mapping dùng chung giữa nhiều module. |

## 3. Danh sách 16 module đã phê duyệt (D6 / ADR-009 / DEC-009 APPROVED)

`Bookings`, `CustomTours`, `Departments`, `Departures`, `Guides`, `Identity`, `Media`, `Notifications`, `Payments`, `Refunds`, `Reports`, `Reviews`, `RolesAndPermissions`, `Staff`, `Tours`, `Users`.

- Giữ nguyên tên `Users` và `RolesAndPermissions` (tương ứng `Customers` và `AccessControl` trong tài liệu tham chiếu `02_ARCHITECTURE/BACKEND_MODULAR_MONOLITH.md`).
- Không tự ý tạo thêm module trùng chức năng khi chưa có Task/ADR duyệt.
