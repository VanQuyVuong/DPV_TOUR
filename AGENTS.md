# AGENTS.md — DPV Agent Entry Rules

> Đây là điểm vào chung cho Codex, Antigravity, Claude, Cursor, Copilot và các AI Agent khác. Các file `CLAUDE.md`, `GEMINI.md`, `.cursor/rules/00-project.mdc`, `.github/copilot-instructions.md` chỉ trỏ về và bổ sung cho tài liệu này, không được mâu thuẫn.

## 1. Bắt buộc trước khi làm

1. Đọc `00_PROJECT_CONTROL/PROJECT_STATUS.md`.
2. Đọc `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md` và `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md` nếu chưa có ngữ cảnh.
3. Đọc Task ID được giao; nếu không có Task ID, chỉ được phân tích và hỏi người giao xác nhận phạm vi trước khi sửa file.
4. Tra `10_AI_WORKFLOW/AI_CONTEXT_MAP.md` và rule riêng tại `10_AI_WORKFLOW/rules/` để đọc đúng tài liệu.
5. Kiểm tra trạng thái tài liệu: `DRAFT`/`CANDIDATE` không phải quyết định đã duyệt.

## 2. Cấu trúc Repository chính thức (ADR-007, ADR-008, ADR-009, ADR-010)

- **Thư mục gốc repository:** thư mục chứa trực tiếp `00_PROJECT_CONTROL/`.
- **Source code (`03_SOURCE_CODE/`):**
  - **Backend (ASP.NET Core .NET 10 Modular Monolith):** `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`
    - `DPV_BACKEND` (API / Presentation — giữ nguyên tên project)
    - `DPV.Application` (Application)
    - `DPV.Domain` (Domain)
    - `DPV.Infrastructure` (Infrastructure)
    - `tests/DPV.UnitTests`, `tests/DPV.IntegrationTests`, `tests/DPV.ArchitectureTests`
  - **Web (Next.js + React + TypeScript):** `03_SOURCE_CODE/DPV.Web/`
  - **Mobile (Flutter):** `03_SOURCE_CODE/DPV.Mobile/dpv_mobile/`
  - **Desktop (WPF .NET 10 MVVM):** `03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP.slnx` (`DPV_DESKTOP`, `tests/DPV.Desktop.UnitTests`)
- **Database docs (`04_DATABASE/`):** `design/`, `collections/`, `indexes/`, `validators/`, `scripts/`, `seed/`, `migrations/`, `verification/`, `local-dev/`. *(Chưa khởi chạy MongoDB, chưa chốt schema ở Giai đoạn 1.)*
- **Testing & QA (`08_TESTING_QA/`):** `test-cases/`, `automation/`, `test-runs/`, `evidence/`.

## 3. Bảng Project References được phép (Backend & Clients)

| Project / Platform | Được phép tham chiếu | Bị CẤM tham chiếu |
|---|---|---|
| `DPV.Domain` | *(Không tham chiếu project nào)* | `DPV.Application`, `DPV.Infrastructure`, `DPV_BACKEND`, `MongoDB.*` |
| `DPV.Application` | `DPV.Domain` | `DPV.Infrastructure`, `DPV_BACKEND`, `MongoDB.Driver` |
| `DPV.Infrastructure` | `DPV.Application`, `DPV.Domain` | `DPV_BACKEND` |
| `DPV_BACKEND` (API) | `DPV.Application`, `DPV.Infrastructure` | *(Không tạo vòng ngược)* |
| `DPV.UnitTests` | `DPV.Domain`, `DPV.Application` | `DPV_BACKEND`, `DPV.Infrastructure` |
| `DPV.IntegrationTests` | `DPV_BACKEND`, `DPV.Application`, `DPV.Infrastructure`, `DPV.Domain` | *(Không gọi DB production)* |
| `DPV.ArchitectureTests` | `DPV.Domain`, `DPV.Application`, `DPV.Infrastructure`, `DPV_BACKEND` | *(Chỉ test kiến trúc hạ tầng)* |
| `DPV.Web` / `dpv_mobile` / `DPV_DESKTOP` | **Chỉ gọi DPV Backend API qua HTTP** | **Tuyệt đối không kết nối trực tiếp MongoDB** |

## 4. Quy ước nơi đặt Class / File mới

- **Backend API (`DPV_BACKEND/`):** `Controllers/` (mỏng, không chứa business rule), `Contracts/<Module>/{Requests,Responses}/` (khớp 16 module với `DPV.Application/Features/`; `DPV.Application` không tham chiếu `Contracts`), `Common/` (`ApiResponse`, `ApiError` dùng chung), `Middleware/`, `Filters/`, `Extensions/`, `Configuration/`.
- **Backend Application (`DPV.Application/`):**
  - `Features/<Module>/{Commands,Queries,DTOs,Validators}/` — đặt Commands/Queries/DTOs/Validators **bên trong từng feature** (ADR-008, ADR-009).
  - `Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/` — thành phần dùng chung toàn Application (ADR-008, ADR-010).
  - `DependencyInjection/` — đăng ký DI của Application.

### Bảng đặt file Backend (Request / Response / DTO / Command / Query → đặt ở đâu)

| Loại class | Vị trí đặt | Ghi chú |
|---|---|---|
| HTTP Request | `DPV_BACKEND/Contracts/<Module>/Requests/` | Payload HTTP đầu vào; `DPV.Application` không tham chiếu. |
| HTTP Response | `DPV_BACKEND/Contracts/<Module>/Responses/` | Payload HTTP đầu ra; `DPV.Application` không tham chiếu. |
| API Common (`ApiResponse`, `ApiError`) | `DPV_BACKEND/Common/` | Envelope/error HTTP dùng chung toàn API. |
| Command (+ Handler) | `DPV.Application/Features/<Module>/Commands/` | Ghi/thay đổi trạng thái nghiệp vụ. |
| Query (+ Handler) | `DPV.Application/Features/<Module>/Queries/` | Đọc/truy vấn dữ liệu nghiệp vụ. |
| Application DTO | `DPV.Application/Features/<Module>/DTOs/` | Dữ liệu truyền giữa Application và API (không dùng thay HTTP Contract). |
| Validator | `DPV.Application/Features/<Module>/Validators/` | Validation cho Command/Query của module. |
| Shared Models / Mappings | `DPV.Application/Common/{Models,Mappings}/` | PagedResult, Result model, mapping helpers dùng chung Application. |
- **Backend Domain (`DPV.Domain/`):** `Entities/`, `ValueObjects/`, `Enums/`, `Events/`, `Exceptions/`, `Common/`.
- **Backend Infrastructure (`DPV.Infrastructure/`):** `Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/`, `Caching/`, `Storage/`, `Payments/`, `Email/`, `Notifications/`, `DependencyInjection/`.
- **Web (`03_SOURCE_CODE/DPV.Web/`):** `app/` (routes/layouts mỏng), `features/{auth,tours,bookings,payments,custom-tours,profile,guide,manager}/{components,hooks,services,types}/`, `components/{ui,layout,common}/`, `lib/api/`, `hooks/`, `types/`, `utils/`, `tests/`.
- **Mobile (`03_SOURCE_CODE/DPV.Mobile/dpv_mobile/`):** `lib/app/{router,theme}/`, `lib/core/{config,constants,errors,network,storage,utils}/`, `lib/features/{auth,tours,bookings,payments,custom_tours,profile,guide,manager}/{data,domain,presentation}/`, `lib/shared/{widgets,models,extensions}/`, `test/{unit,widget}/`.
- **Desktop (`03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP/`):** `Views/` và `ViewModels/` tổ chức theo vai trò (`admin`, `department-manager`, `manager`, `guide`), cùng `Models/`, `Services/` (chỉ gọi Backend API), `Navigation/`, `Commands/`, `Converters/`, `Resources/`; unit tests tại `tests/DPV.Desktop.UnitTests/`.
- **Quy tắc thiếu cấu trúc:** Khi thiếu folder, module hoặc interface dùng chung cần thiết cho Task, **phải báo reviewer** để thống nhất trước khi tự tạo mới; **không** tự tạo folder/project trùng chức năng.

## 5. Lệnh Build và Test chuẩn

| Nền tảng | Thư mục chạy | Lệnh |
|---|---|---|
| Backend | `03_SOURCE_CODE/DPV.Backend` | `dotnet build DPV_BACKEND.slnx` & `dotnet test DPV_BACKEND.slnx` |
| Desktop | `03_SOURCE_CODE/DPV.Desktop` | `dotnet build DPV_DESKTOP.slnx` & `dotnet test DPV_DESKTOP.slnx` |
| Web | `03_SOURCE_CODE/DPV.Web` | `npm run lint` & `npm run build` |
| Mobile | `03_SOURCE_CODE/DPV.Mobile/dpv_mobile` | `flutter analyze` & `flutter test` |

## 6. Ranh giới quyền hạn mặc định

- Chỉ sửa file nằm trong `Allowed Files/Paths` của Task.
- Không đổi tên/di chuyển project hiện có (`DPV_BACKEND`, `DPV_DESKTOP`, `dpv_mobile`), không tự ý đổi framework, kiến trúc, API contract, schema, role/permission hoặc business state.
- Không tự ý xóa file/folder, cài package mới, khởi chạy MongoDB/compose, chạy migration, seed dữ liệu thật, sửa 51 UX/UI prototypes (`07_UI_UX/`), deploy hay commit/push/merge Git.
- Không kết nối production; không đưa secret, token, mật khẩu, connection string thật hoặc PII vào prompt, log, commit hay báo cáo.
- Không tuyên bố build/test/pass nếu chưa chạy thực tế và lưu bằng chứng lệnh + kết quả.

## 7. Quy trình thực hiện & Báo cáo bắt buộc cuối phiên

1. Tóm tắt yêu cầu và phạm vi; nêu tài liệu đã đọc và giả định/mâu thuẫn (nếu có mâu thuẫn, ghi vào `13_DECISIONS/DECISION_LOG.md`, không tự chọn).
2. Thực hiện thay đổi nhỏ, có thể review; chạy đúng lệnh build/test; ghi rõ lỗi nếu môi trường gặp sự cố.
3. Báo cáo cuối phiên bắt buộc có:
   - Task ID / người giao / người thực hiện
   - Tóm tắt thay đổi
   - File đã đọc
   - File đã tạo/sửa/xóa (hoặc đề xuất xóa chờ duyệt) và lý do
   - Lệnh đã chạy + kết quả thật
   - Test đã chạy / chưa chạy
   - Rủi ro, giả định, vấn đề chưa giải quyết
   - Quyết định cần con người phê duyệt
   - Việc tiếp theo

## Nguyên tắc cao nhất

AI là trợ lý thực thi trong phạm vi được giao, không phải Product Owner, người phê duyệt bảo mật, DBA production hay người quyết định thay khách hàng.
