---
name: dpv-backend-implementation
description: >-
  Quy trình triển khai Backend ASP.NET Core .NET 10 Modular Monolith cho repository DPV TOUR
  (VanQuyVuong/DPV_TOUR). Sử dụng skill này trước khi viết hoặc sửa mã nguồn trong
  03_SOURCE_CODE/DPV.Backend/ để đảm bảo tuân thủ AGENTS.md, Clean Architecture, kiểm thử
  bắt buộc và quy trình commit/push từng phần nhỏ trên feature branch.
---

# DPV Backend Implementation Skill

Skill này quy định quy trình bắt buộc cho AI Agent khi triển khai mã nguồn Backend tại `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`.

## 1. Điều kiện tiên quyết trước khi sửa code

1. Đọc `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md`, `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md`, `10_AI_WORKFLOW/rules/BACKEND_RULES.md` và `13_DECISIONS/DECISION_LOG.md`.
2. Thực hiện khảo sát thực trạng theo skill `.agents/skills/dpv-repository-analysis/SKILL.md`.
3. Xác minh trực tiếp các file, class, interface, namespace, `.csproj` và `<ProjectReference>` hiện có trên đĩa.
4. Kiểm tra Git branch hiện tại và `git status`:
   - Không tạo lại branch nếu branch mục tiêu đã tồn tại ở local.
   - Không chuyển branch khi working tree còn thay đổi chưa được bảo vệ.
   - Không tự ý `reset --hard`, `clean`, `stash` hoặc làm mất thay đổi của người dùng.

---

## 2. Quy tắc kiến trúc và ranh giới tuyệt đối

- **Không tạo Solution hoặc Project mới** khi chưa có phê duyệt rõ ràng.
- **Không đổi tên, di chuyển project hiện có** (`DPV_BACKEND`, `DPV.Application`, `DPV.Domain`, `DPV.Infrastructure`, `tests/*`).
- **Không tạo hoặc sửa code trong các thư mục sai vị trí** (`DPV_BACKEND/DPV.Application/`, `DPV_BACKEND/DPV.Infrastructure/`, `DPV_BACKEND/tests/`).
- **Tuân thủ Clean Architecture & bảng Project References của `AGENTS.md`:**
  - `DPV.Domain`: Không tham chiếu project nào khác và không tham chiếu `MongoDB.*`.
  - `DPV.Application`: Chỉ tham chiếu `DPV.Domain`; không tham chiếu `DPV.Infrastructure`, `DPV_BACKEND` (kể cả `Contracts`) hoặc `MongoDB.Driver`.
  - `DPV.Infrastructure`: Chỉ tham chiếu `DPV.Application` và `DPV.Domain`; không tham chiếu `DPV_BACKEND`.
  - `DPV_BACKEND`: Tham chiếu `DPV.Application` và `DPV.Infrastructure`; Controller phải mỏng, **không đưa business logic vào Controller**.
- **Không tạo class hoặc interface trùng chức năng** với thành phần đã tồn tại; luôn tái sử dụng thành phần dùng chung hiện có.
- **Không tự ý thay đổi** kiến trúc, database schema, naming convention, API contract, role/permission, trạng thái nghiệp vụ hoặc thêm NuGet package mới khi chưa được tài liệu duyệt hoặc chủ dự án xác nhận.
- **Không tự tạo API, DTO, collection hoặc field chưa được tài liệu xác nhận.** Nếu thiếu quyết định về Database, bảo mật hoặc kiến trúc, **dừng đúng phần đó và báo cáo để chủ dự án quyết định**.
- **Kiểm tra ảnh hưởng chéo:** Trước khi chỉnh sửa bất kỳ thành phần dùng chung nào (`Program.cs`, `Common/`, `DependencyInjection/`, `Middleware/`, `Configuration/`), phải đánh giá và nêu rõ ảnh hưởng tới các module khác.

---

## 3. Quy trình triển khai theo từng phần nhỏ

1. Chia nhiệm vụ thành từng phần nhỏ, độc lập, có thể build và kiểm thử riêng.
2. Đặt file đúng vị trí theo `AGENTS.md` và `ADR-008` / `ADR-010`:
   - HTTP Request/Response: `DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/`
   - API Common (`ApiResponse`, `ApiError`): `DPV_BACKEND/Common/`
   - Command/Query/Handler/DTO/Validator: `DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators}/`
   - Shared Application interfaces/models/exceptions: `DPV.Application/Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/`
   - Domain entities/enums/value objects/exceptions: `DPV.Domain/{Entities,Enums,ValueObjects,Events,Exceptions,Common}/`
   - MongoDB persistence & external services: `DPV.Infrastructure/Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/` và các thư mục chuyên biệt (`Email/`, `Caching/`, `DependencyInjection/`...).
3. Viết Unit Test (`tests/DPV.UnitTests`) và Integration Test (`tests/DPV.IntegrationTests`) tương ứng cho từng phần đã triển khai; không bỏ qua negative security tests.
4. Chạy build và test thực tế tại `03_SOURCE_CODE/DPV.Backend`:
   ```powershell
   dotnet build DPV_BACKEND.slnx --nologo
   dotnet test DPV_BACKEND.slnx --nologo
   ```
   - Đảm bảo `DPV.ArchitectureTests` luôn PASS.
   - Không tuyên bố PASS hoặc hoàn thành nếu chưa thực sự chạy lệnh và xác minh kết quả.

---

## 4. Quy tắc Git Commit & Push

- **Hoàn thành từng phần nhỏ → Build/Test PASS → Xem diff → Stage đúng phạm vi → Commit riêng → Push ngay lên feature branch đang làm việc.**
- Không gom nhiều phần độc lập thành một commit duy nhất ở cuối.
- Không commit code chưa kiểm thử, code dở dang hoặc test đang lỗi.
- **Tuyệt đối không tự merge vào `main` hoặc `develop`.**

---

## 5. Báo cáo bắt buộc sau mỗi phiên

Mỗi lần hoàn thành một phần hoặc kết thúc phiên, báo cáo rõ bằng tiếng Việt:

1. Phạm vi / phần nhỏ đã thực hiện.
2. Danh sách file đã tạo và file đã sửa (đường dẫn đầy đủ từ repo root).
3. Lệnh build/test đã chạy và kết quả thực tế (Warning, Error, Passed/Failed).
4. Commit hash, commit message và trạng thái push lên feature branch.
5. Phần còn thiếu, rủi ro, giả định hoặc quyết định cần chủ dự án phê duyệt trước khi sang bước tiếp theo.
