# BACKEND RULES — ASP.NET Core .NET 10 Modular Monolith

**Solution:** `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`  
**Quyết định liên quan:** `ADR-005`, `ADR-007`, `ADR-008`, `ADR-009`, `ADR-010`, `DEC-009` (APPROVED)

## 1. Trách nhiệm từng Project & Project References
- `DPV.Domain` → Entities, ValueObjects, Enums, Events, Exceptions, Common. **Không** tham chiếu project nào khác và **không** tham chiếu `MongoDB.*`.
- `DPV.Application` → chỉ tham chiếu `DPV.Domain`; **không** tham chiếu `DPV.Infrastructure`, `DPV_BACKEND` (kể cả `DPV_BACKEND/Contracts`) hay `MongoDB.Driver`.
  - Gốc `DPV.Application` giữ `Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/`, `DependencyInjection/` và `Features/`.
  - `Commands/`, `Queries/`, `DTOs/`, `Validators/` của từng nghiệp vụ đặt **bên trong** `Features/<Module>/` (16 module đã chuẩn hóa gồm cả `CustomTours`, giữ nguyên `Users` & `RolesAndPermissions`).
- `DPV.Infrastructure` → tham chiếu `DPV.Application` và `DPV.Domain`; **không** tham chiếu `DPV_BACKEND`. Chứa `Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/`, `Caching/`, `Storage/`, `Payments/`, `Email/`, `Notifications/`, `DependencyInjection/`.
- `DPV_BACKEND` (API — giữ nguyên tên) → tham chiếu `DPV.Application` và `DPV.Infrastructure`. Chứa `Controllers/` (mỏng), `Contracts/<Module>/{Requests,Responses}/`, `Common/` (`ApiResponse`, `ApiError`), `Middleware/`, `Filters/`, `Extensions/`, `Configuration/`.
- `tests/`: `DPV.UnitTests`, `DPV.IntegrationTests`, `DPV.ArchitectureTests` (kiểm tra tự động ranh giới layer bằng reflection).

## 2. Quy tắc bắt buộc
- Backend là nguồn thực thi duy nhất cho business rules, authn/authz/ownership/state và tính giá.
- Tách biệt API DTOs, Domain Entities và MongoDB Documents.
- Không đổi tên project, không tự ý đổi tên folder module trong `Features/` trước khi `DEC-009` được duyệt.
- Không tự tạo folder/interface trùng lặp; khi thiếu folder/interface dùng chung thì báo reviewer.
- Verify trước khi bàn giao: `dotnet build DPV_BACKEND.slnx` và `dotnet test DPV_BACKEND.slnx` (tại `03_SOURCE_CODE/DPV.Backend`).
