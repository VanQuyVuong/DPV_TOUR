# ADR-010 — Backend HTTP Contracts & Shared Common Folder Conventions

- **Status:** APPROVED
- **Date:** 2026-11-28
- **Decision owner / approver:** Project Owner

## Context and problem

Cần tách biệt rõ giữa **HTTP API Contracts** (Request/Response ở tầng Presentation/API) với **Application DTOs / Commands / Queries** (bên trong `DPV.Application`), đồng thời chuẩn bị thư mục dùng chung cho response/error envelope ở tầng API (`ApiResponse`, `ApiError`) và shared models/mappings ở tầng Application.

## Options considered

1. Trả trực tiếp Application DTOs hoặc nhận trực tiếp Application Commands/Queries ở HTTP Controller.
2. **Đặt HTTP Request/Response tách biệt trong `DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/`, giữ `DPV.Application` không phụ thuộc `Contracts`, và bổ sung `DPV_BACKEND/Common/` + `DPV.Application/Common/{Models,Mappings}/`.**

## Decision

- **HTTP Contracts (`DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/`):**
  - Tạo cho toàn bộ 16 module khớp chính xác tên với `DPV.Application/Features/` (`Bookings`, `CustomTours`, `Departments`, `Departures`, `Guides`, `Identity`, `Media`, `Notifications`, `Payments`, `Refunds`, `Reports`, `Reviews`, `RolesAndPermissions`, `Staff`, `Tours`, `Users`).
  - `DPV.Application` **tuyệt đối không** tham chiếu `DPV_BACKEND/Contracts` (được bảo vệ bởi `DPV.ArchitectureTests`).
- **API Shared Common (`DPV_BACKEND/Common/`):** Nơi đặt các HTTP envelope dùng chung như `ApiResponse`, `ApiError`.
- **Application Shared Common (`DPV.Application/Common/`):** Bổ sung `Models/` và `Mappings/` bên cạnh `Interfaces/`, `Behaviors/`, `Exceptions/` đã có từ `ADR-008`.

## Consequences / trade-offs

- API contract ổn định khi refactor nội bộ Application/Domain; tách biệt hoàn toàn payload HTTP khỏi Command/Query/DTO nội bộ.
- Controller cần mapping mỏng giữa `Contracts/<Module>/{Requests,Responses}` và `Features/<Module>/{Commands,Queries,DTOs}`.

## Security, data and operations impact

- Giảm nguy cơ over-posting / data leakage khi bind HTTP request trực tiếp vào domain/application models.
- Không tạo class nghiệp vụ, không cài package mới, không tác động database/production.

## Supersedes / related decisions

- Related: `ADR-005`, `ADR-007`, `ADR-008`, `ADR-009`.

## Review trigger

Khi có thay đổi lớn về API versioning hoặc cấu trúc response envelope trong `05_API/API_GOVERNANCE.md`.
