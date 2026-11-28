# ADR-007 — Approved Platform Technology Stack & Existing Project Names

- **Status:** APPROVED
- **Date:** 2026-11-28
- **Decision owner / approver:** Project Owner (Decisions D1, D2, D3)

## Context and problem

Các tài liệu khởi tạo ban đầu (`ADR-001`, `ADR-002`, `ADR-004`, `PLATFORM_DECISIONS.md`) để trạng thái Mobile/Desktop là `UNDECIDED` và chưa có source code. Tuy nhiên, nhóm đã khởi tạo 4 nền tảng trong `03_SOURCE_CODE/` và chủ dự án đã phê duyệt chính thức bộ công nghệ cùng quy ước giữ nguyên tên project hiện có để chuẩn hóa nền repository cho Giai đoạn 1.

## Options considered

1. Giữ trạng thái `UNDECIDED` và tiếp tục spike trước khi chuẩn hóa cấu trúc.
2. Đổi tên hoặc tái tạo toàn bộ các project hiện có để đồng nhất naming.
3. **Phê duyệt chính thức bộ công nghệ đang có và giữ nguyên tên project hiện có (`DPV_BACKEND`, `DPV_DESKTOP`, `dpv_mobile`, `DPV.Web`).**

## Decision

- **Repository Root (D1):** Thư mục chứa trực tiếp `00_PROJECT_CONTROL/`.
- **Technology Stack (D2):**
  - **Backend:** ASP.NET Core Web API, `.NET 10` (`net10.0`) theo kiến trúc Modular Monolith (`03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`).
  - **Web:** Next.js + React + TypeScript (`03_SOURCE_CODE/DPV.Web/`).
  - **Mobile:** Flutter (`03_SOURCE_CODE/DPV.Mobile/dpv_mobile/`).
  - **Desktop:** WPF, `.NET 10` (`net10.0-windows`) theo pattern MVVM (`03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP.slnx`).
  - **Database:** MongoDB (thiết kế lại từ nghiệp vụ ở giai đoạn riêng; chưa khởi chạy/chưa chốt schema ở Giai đoạn 1).
- **Project Naming Stability (D3):** Giữ nguyên tên các project hiện có (`DPV_BACKEND`, `DPV_DESKTOP`, `dpv_mobile`). Không đổi tên, không di chuyển project.

## Consequences / trade-offs

- Tài liệu kiến trúc, AI rules và source code đồng bộ hoàn toàn.
- Tránh rủi ro vỡ solution/IDE config khi đổi tên project đã tồn tại.
- Tên project API (`DPV_BACKEND`) và Desktop (`DPV_DESKTOP`) dùng `UPPER_SNAKE` trong khi các layer mới (`DPV.Domain`, `DPV.Application`, `DPV.Infrastructure`) dùng `PascalCase` có dấu chấm; cả team cần tuân thủ đúng tên thực tế này và không tạo project trùng.

## Security, data and operations impact

- Web, Mobile và Desktop bắt buộc giao tiếp qua Backend API; tuyệt đối không kết nối trực tiếp MongoDB.
- Không có thay đổi nào tới production hoặc database ở quyết định này.

## Supersedes / related decisions

- Supersedes: `ADR-001` (Mobile undecided), `ADR-002` (Desktop undecided), `ADR-004` (No solution code created).
- Related: `ADR-003` (MongoDB redesign — vẫn còn hiệu lực), `ADR-005` (Backend Modular Monolith), `ADR-008` (Application feature structure).

## Review trigger

Khi có yêu cầu thay đổi phiên bản LTS/SDK, bổ sung nền tảng mới hoặc điều chỉnh kiến trúc triển khai.
