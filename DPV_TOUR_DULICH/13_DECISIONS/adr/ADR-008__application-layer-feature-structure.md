# ADR-008 — Backend Application Layer Feature-Folder Structure

- **Status:** APPROVED
- **Date:** 2026-11-28
- **Decision owner / approver:** Project Owner (Decisions D4, D5)

## Context and problem

Trong `DPV.Application`, việc có đồng thời các thư mục gốc `Commands/`, `Queries/`, `DTOs/`, `Validators/`, `Interfaces/` và thư mục `Features/<Module>/` dễ gây nhầm lẫn cho thành viên về nơi đặt file mới. Ngoài ra, danh sách folder module hiện có trong `Features/` có một số điểm khác tên so với danh sách chuẩn tham chiếu trong `02_ARCHITECTURE/BACKEND_MODULAR_MONOLITH.md`.

## Options considered

1. Đặt tất cả Commands/Queries/DTOs/Validators ở gốc `DPV.Application/`.
2. **Đặt Commands/Queries/DTOs/Validators theo từng feature bên trong `Features/<Module>/`, gốc `DPV.Application/` chỉ giữ `Common/` và `DependencyInjection/`.**

## Decision

- **Feature-first layout (D4):**
  - `Commands/`, `Queries/`, `DTOs/`, `Validators/` của từng nghiệp vụ được đặt **bên trong** `DPV.Application/Features/<Module>/`.
  - Thư mục gốc `DPV.Application/` chỉ giữ:
    - `Common/` gồm `Interfaces/`, `Behaviors/`, `Exceptions/` (các contract/behavior/exception dùng chung toàn Application).
    - `DependencyInjection/` (đăng ký DI của Application).
    - `Features/` (các module nghiệp vụ).
  - Các folder gốc rỗng hiện có (`Commands/`, `Queries/`, `DTOs/`, `Validators/`, `Interfaces/`) không bị tự ý xóa; được liệt kê đề xuất xóa chờ chủ dự án duyệt.
- **Module reference list (D5):**
  - Dùng danh sách module trong `02_ARCHITECTURE/BACKEND_MODULAR_MONOLITH.md` làm chuẩn tham chiếu (`Identity, AccessControl, Customers, Tours, Departures, Bookings, Payments, Refunds, CustomTours, Guides, Staff, Departments, Reviews, Notifications, Media, Reports`).
  - Ghi nhận sai khác với folder hiện tại (`RolesAndPermissions`, `Users` vs `AccessControl`, `Customers`; thiếu `CustomTours`) trong `13_DECISIONS/DECISION_LOG.md`; **không tự ý đổi tên folder** trước khi có quyết định riêng.

## Consequences / trade-offs

- Thành viên tìm và bảo trì toàn bộ code của một nghiệp vụ trong cùng một nhánh thư mục `Features/<Module>/`, giảm xung đột merge.
- Cần chốt đồng nhất tên module (`RolesAndPermissions`/`Users` vs `AccessControl`/`Customers` và bổ sung `CustomTours`) trước khi bắt đầu Giai đoạn triển khai nghiệp vụ.

## Security, data and operations impact

- `DPV.Application` chỉ được tham chiếu `DPV.Domain`, không được tham chiếu `DPV.Infrastructure`, `DPV_BACKEND` hay `MongoDB.Driver` (được kiểm tra tự động bởi `DPV.ArchitectureTests`).

## Supersedes / related decisions

- Related: `ADR-005` (Backend Modular Monolith), `ADR-007` (Approved Platform Stack).

## Review trigger

Khi hoàn tất Business Discovery (`BA-001`, `BA-002`) và chốt danh sách module nghiệp vụ chính thức.
