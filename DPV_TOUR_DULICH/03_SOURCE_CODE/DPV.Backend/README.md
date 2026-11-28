# DPV.Backend — ASP.NET Core Web API (.NET 10 Modular Monolith)

**Solution:** `DPV_BACKEND.slnx`  
**Framework:** `.NET 10` (`net10.0`)  
**Decisions:** `ADR-005`, `ADR-007`, `ADR-008`, `ADR-009`, `DEC-009` (APPROVED)

## 1. Cấu trúc Solution & Project

| Project | Layer | Đường dẫn | Nhiệm vụ |
|---|---|---|---|
| `DPV_BACKEND` | API / Presentation | `DPV_BACKEND/` | HTTP entry point, controllers mỏng, middleware, filters, DI composition root, OpenAPI (giữ nguyên tên). |
| `DPV.Application` | Application | `DPV.Application/` | Use cases theo `Features/<Module>/`, shared `Common/` và `DependencyInjection/`. |
| `DPV.Domain` | Domain | `DPV.Domain/` | Entities/Aggregates, ValueObjects, Enums, Events, Exceptions, Common. |
| `DPV.Infrastructure` | Infrastructure | `DPV.Infrastructure/` | Persistence (`Persistence/MongoDB/`), Repositories, Caching, Storage, Payments, Email, Notifications, DI. |
| `DPV.UnitTests` | Unit Tests | `tests/DPV.UnitTests/` | Unit test cho `DPV.Domain` và `DPV.Application`. |
| `DPV.IntegrationTests` | Integration Tests | `tests/DPV.IntegrationTests/` | Integration test cho API và Persistence/External adapters. |
| `DPV.ArchitectureTests` | Architecture Tests | `tests/DPV.ArchitectureTests/` | Kiểm tra tự động ranh giới layer bằng reflection và chống dependency vòng. |

## 2. Quy tắc Project References (bắt buộc)

- `DPV.Domain` → không tham chiếu project nào khác và không cài `MongoDB.*`.
- `DPV.Application` → chỉ tham chiếu `DPV.Domain`; không tham chiếu `DPV.Infrastructure`, `DPV_BACKEND` hay `MongoDB.Driver`.
- `DPV.Infrastructure` → tham chiếu `DPV.Application` và `DPV.Domain`; không tham chiếu `DPV_BACKEND`.
- `DPV_BACKEND` (API) → tham chiếu `DPV.Application` và `DPV.Infrastructure`.

## 3. Nơi đặt Class mới

- **API (`DPV_BACKEND/`):** `Controllers/`, `Middleware/`, `Filters/`, `Extensions/`, `Configuration/`.
- **Application (`DPV.Application/`):**
  - `Features/<Module>/{Commands,Queries,DTOs,Validators}/` — 16 module chuẩn (`Bookings`, `CustomTours`, `Departments`, `Departures`, `Guides`, `Identity`, `Media`, `Notifications`, `Payments`, `Refunds`, `Reports`, `Reviews`, `RolesAndPermissions`, `Staff`, `Tours`, `Users`) (ADR-008, ADR-009).
  - `Common/{Interfaces,Behaviors,Exceptions}/` (dùng chung toàn Application).
  - `DependencyInjection/`.
- **Domain (`DPV.Domain/`):** `Entities/`, `ValueObjects/`, `Enums/`, `Events/`, `Exceptions/`, `Common/`.
- **Infrastructure (`DPV.Infrastructure/`):** `Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/`, `Caching/`, `Storage/`, `Payments/`, `Email/`, `Notifications/`, `DependencyInjection/`.

## 4. Lệnh build và test

```bash
cd 03_SOURCE_CODE/DPV.Backend
dotnet build DPV_BACKEND.slnx
dotnet test DPV_BACKEND.slnx
```

> **Lưu ý:** Chưa cài `MongoDB.Driver` và chưa kết nối MongoDB; thiết kế DB thực hiện ở giai đoạn riêng.
