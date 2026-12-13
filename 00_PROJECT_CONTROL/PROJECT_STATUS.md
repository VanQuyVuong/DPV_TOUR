# DPV Project Status

**Status:** PHASE 02 MODULE SCAFFOLDING & CLEANUP COMPLETE — 4 PLATFORM SOLUTIONS BUILD-VERIFIED (NO BUSINESS IMPLEMENTATION YET)  
**Updated:** 2026-11-28  
**Owner:** Project Owner (Decisions D1–D9 applied)  
**Next review:** Before Phase 01 Discovery / MongoDB Design (`DB-001`–`DB-004`)

## Current phase

`PHASE 00/01 — FOUNDATION & MODULE SCAFFOLDING COMPLETE → READY FOR DISCOVERY & DB DESIGN`

## Confirmed & Approved Decisions (2026-11-28)

- [x] **D1–D3 (`ADR-007`):** Repo root = thư mục chứa trực tiếp `00_PROJECT_CONTROL/`; stack duyệt gồm Backend ASP.NET Core `.NET 10`, Web Next.js, Mobile Flutter, Desktop WPF `.NET 10`; giữ nguyên tên project (`DPV_BACKEND`, `DPV_DESKTOP`, `dpv_mobile`).
- [x] **D4 (`ADR-008`):** `DPV.Application` giữ `Common/{Interfaces,Behaviors,Exceptions}/`, `DependencyInjection/`, và `Features/<Module>/{Commands,Queries,DTOs,Validators}/`.
- [x] **D6 (`ADR-009`, `DEC-009` APPROVED):** Thêm `CustomTours` vào `DPV.Application/Features/` (tổng 16 module), giữ nguyên `Users` và `RolesAndPermissions`.
- [x] **D7 (`ADR-009`):** Đã xóa 5 folder rỗng ở gốc `DPV.Application/` (`Commands`, `Queries`, `DTOs`, `Validators`, `Interfaces`) và xóa `WeatherForecast.cs`, `Controllers/WeatherForecastController.cs`.
- [x] **D8 (`ADR-009`):** Đã di chuyển `DPV.Infrastructure/Repositories/` vào `DPV.Infrastructure/Persistence/MongoDB/Repositories/`.
- [x] **D9 (`ADR-009`):** Tiếp tục giữ nguyên tên các project hiện có.
- [x] **ADR-010:** Tạo `DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/` cho toàn bộ 16 module (tách biệt với `DPV.Application`), tạo `DPV_BACKEND/Common/` và `DPV.Application/Common/{Models,Mappings}/`.
- [x] **ADR-003:** Thiết kế lại MongoDB từ nghiệp vụ; **MongoDB chưa được khởi chạy, chưa tạo DB/collection/seed/migration**.

## Phase 2 Module Scaffolding Completed (2026-11-28)

- [x] **Backend:** 16 module trong `DPV.Application/Features/` có `Commands/`, `Queries/`, `DTOs/`, `Validators/`; 16 module tương ứng trong `DPV_BACKEND/Contracts/` có `Requests/`, `Responses/`; bổ sung `DPV_BACKEND/Common/` và `DPV.Application/Common/{Models,Mappings}/`.
- [x] **Web:** 8 feature chuẩn trong `DPV.Web/features/` (`auth`, `tours`, `bookings`, `payments`, `custom-tours`, `profile`, `guide`, `manager`), mỗi feature có `components/`, `hooks/`, `services/`, `types/`.
- [x] **Mobile:** 8 feature chuẩn đồng bộ trong `dpv_mobile/lib/features/` (`auth`, `tours`, `bookings`, `payments`, `custom_tours`, `profile`, `guide`, `manager`), mỗi feature có `data/`, `domain/`, `presentation/`.
- [x] **Desktop:** Cập nhật `DPV.Desktop/README.md` với quy ước phân nhóm `Views/` & `ViewModels/` theo vai trò (`admin`, `department-manager`, `manager`, `guide`) và nguyên tắc chỉ gọi Backend API.
- [x] **Docs hygiene:** Loại bỏ đường dẫn tuyệt đối `D:\...` khỏi `AGENTS.md` và `ADR-007`; đồng bộ `DECISION_LOG.md`, `BACKEND_RULES.md`, và README các nền tảng.

## Verified Build & Test Baseline (2026-11-28 — Post Phase 2)

- [x] Backend build (`dotnet build DPV_BACKEND.slnx --nologo`): **PASS** (`0 Warning(s)`, `0 Error(s)` — 7 projects).
- [x] Backend tests (`dotnet test DPV_BACKEND.slnx --no-build --nologo`): **PASS** (`DPV.ArchitectureTests`: 5/5 passed; `DPV.UnitTests` & `DPV.IntegrationTests`: 0 tests yet).
- [x] Desktop build (`dotnet build DPV_DESKTOP.slnx --nologo`): **PASS** (`0 Warning(s)`, `0 Error(s)` — 2 projects).
- [x] Desktop tests (`dotnet test DPV_DESKTOP.slnx --no-build --nologo`): **Exit 0** (0 tests yet).
- [x] Web lint & build (`npm run lint`, `npm run build` in `03_SOURCE_CODE/DPV.Web`): **PASS** (exit 0).
- [x] Mobile static analysis (`flutter analyze` in `03_SOURCE_CODE/DPV.Mobile/dpv_mobile`): **PASS** (`No issues found!`).

## Not yet completed / not verified

- [ ] Phê duyệt chính thức `ADR-005` (Backend Modular Monolith — hiện `PROPOSED`).
- [ ] Business requirements revalidated with customer (`GOV-001`, `BA-001`–`BA-003`).
- [ ] Review 51 UX/UI prototypes (`UX-001`).
- [ ] Design & approve MongoDB domain model, collections, validators, indexes (`DB-001`–`DB-004`) và chốt `ADR-006` (MongoDB topology).
- [ ] Approve/freeze API Master Contract (`API-001`, `API-002`).
- [ ] Implement business features and unit/integration/E2E/security/performance tests.
- [ ] Staging/production deployment and backup/restore verification.

## Evidence policy

A checked box here reflects only verified files or commands executed on the stated date. Business features, database runtime, and deployment remain unimplemented and unverified.
