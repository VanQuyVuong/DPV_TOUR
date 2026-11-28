# Platform Decisions — Current Position

**Updated:** 2026-11-28  
**Reference ADR:** [ADR-007](../13_DECISIONS/adr/ADR-007__platform-technology-stack.md) (APPROVED by Project Owner — D1, D2, D3)

| Platform | IDE / Tooling | Approved Technology | Actual Path in `03_SOURCE_CODE/` | Status |
|---|---|---|---|---|
| **Backend** | Visual Studio / .NET CLI | ASP.NET Core Web API, `.NET 10` (`net10.0`) — Modular Monolith | `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx` (`DPV_BACKEND`, `DPV.Application`, `DPV.Domain`, `DPV.Infrastructure`, `tests/*`) | APPROVED (ADR-007) |
| **Web** | VS Code / Node.js | Next.js (`16.4.6`) + React (`19.3.0`) + TypeScript + Tailwind CSS (`4.3.3`) | `03_SOURCE_CODE/DPV.Web/` | APPROVED (ADR-007) |
| **Mobile** | Android Studio / VS Code | Flutter (Dart SDK `^3.13.5`) | `03_SOURCE_CODE/DPV.Mobile/dpv_mobile/` | APPROVED (ADR-007) |
| **Desktop** | Visual Studio / .NET CLI | WPF, `.NET 10` (`net10.0-windows`) — MVVM | `03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP.slnx` (`DPV_DESKTOP`, `tests/DPV.Desktop.UnitTests`) | APPROVED (ADR-007) |
| **Database** | MongoDB | MongoDB (redesign from approved business requirements) | `04_DATABASE/` (documentation structure only; MongoDB not started) | APPROVED direction (ADR-003) / Schema TBD |

## Quy tắc nền tảng

1. Giữ nguyên tên các project đã tạo (`DPV_BACKEND`, `DPV_DESKTOP`, `dpv_mobile`). Không đổi tên hoặc di chuyển project.
2. Tất cả client (Web, Mobile, Desktop) chỉ gọi Backend API; tuyệt đối không kết nối trực tiếp MongoDB.
3. Không tự ý đổi framework hoặc cài thêm package nền tảng khi chưa có Task/ADR được duyệt.
