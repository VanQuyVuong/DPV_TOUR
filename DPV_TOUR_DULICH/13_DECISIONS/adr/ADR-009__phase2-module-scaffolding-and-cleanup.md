# ADR-009 — Phase 2 Module Scaffolding, Cleanup & Repository Placement

- **Status:** APPROVED
- **Date:** 2026-11-28
- **Decision owner / approver:** Project Owner (Decisions D6, D7, D8, D9)

## Context and problem

Sau khi hoàn thành Giai đoạn 1 (chuẩn hóa nền repository), cần giải quyết các mục mở từ `DEC-009` và các thư mục/file thừa trước khi bước vào giai đoạn thiết kế nghiệp vụ và MongoDB:
- Danh sách module trong `DPV.Application/Features/` chưa có `CustomTours` và có khác tên ở `Users` / `RolesAndPermissions` so với `BACKEND_MODULAR_MONOLITH.md`.
- 5 folder gốc rỗng trong `DPV.Application/` (`Commands`, `Queries`, `DTOs`, `Validators`, `Interfaces`) và file mẫu `WeatherForecast.cs` / `WeatherForecastController.cs` cần dọn sạch.
- `DPV.Infrastructure/Repositories/` cần đặt trong nhánh `Persistence/MongoDB/Repositories/` để phản ánh đúng phạm vi persistence MongoDB.

## Options considered

1. Đổi tên `Users` → `Customers` và `RolesAndPermissions` → `AccessControl`.
2. **Giữ nguyên `Users` và `RolesAndPermissions`, bổ sung `CustomTours`, dọn các folder/file mẫu rỗng và gom `Repositories` vào `Persistence/MongoDB/Repositories`.**

## Decision

- **D6 (Đóng `DEC-009` → APPROVED):** Thêm module `CustomTours` vào `DPV.Application/Features/` (tổng 16 module); giữ nguyên tên `Users` và `RolesAndPermissions` (không đổi tên). Mỗi module có 4 subfolder chuẩn: `Commands/`, `Queries/`, `DTOs/`, `Validators/`.
- **D7 (Dọn dẹp có kiểm soát):** Xóa 5 folder rỗng ở gốc `DPV.Application/` (`Commands`, `Queries`, `DTOs`, `Validators`, `Interfaces`) và 2 file mẫu `WeatherForecast.cs`, `Controllers/WeatherForecastController.cs` sau khi xác minh rỗng / không còn tham chiếu.
- **D8 (Cấu trúc Infrastructure Persistence):** Di chuyển `DPV.Infrastructure/Repositories/` vào `DPV.Infrastructure/Persistence/MongoDB/Repositories/`.
- **D9 (Ổn định tên project):** Tiếp tục giữ nguyên tên `DPV_BACKEND`, `DPV_DESKTOP`, `dpv_mobile`.

## Consequences / trade-offs

- Khung module đồng bộ trên Backend (16 modules), Web (8 features), Mobile (8 features) và Desktop (quy ước 4 vai trò MVVM), sẵn sàng để chia task nghiệp vụ mà không phát sinh folder trùng lặp.
- Cần nhớ mapping giữa `BACKEND_MODULAR_MONOLITH.md` (`Customers`/`AccessControl`) và tên folder thực tế (`Users`/`RolesAndPermissions`).

## Security, data and operations impact

- Không tạo class nghiệp vụ, không cài package mới, không khởi chạy MongoDB và không tác động dữ liệu/production.

## Supersedes / related decisions

- Closes: `DEC-009` (chuyển sang `APPROVED`).
- Related: `ADR-005`, `ADR-007`, `ADR-008`.

## Review trigger

Khi có yêu cầu bổ sung module nghiệp vụ mới từ kết quả Discovery (`BA-002`).
