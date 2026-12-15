---
name: dpv-repository-analysis
description: >-
  Phân tích chính xác repository DPV TOUR (VanQuyVuong/DPV_TOUR) trước khi đề xuất thiết kế hoặc viết code.
  Sử dụng skill này khi cần khảo sát cấu trúc repo, đọc tài liệu quản lý dự án, kiểm tra Backend Solution
  (DPV_BACKEND.slnx), đối chiếu project/class/file hiện có và truy vết luồng nghiệp vụ từ API đến Database.
---

# DPV Repository Analysis Skill

Skill này hướng dẫn AI khảo sát và phân tích chính xác thực trạng repository **DPV TOUR** trước khi đề xuất phương án kỹ thuật, kiến trúc hoặc thay đổi mã nguồn.

## Nguyên tắc bắt buộc

- **Chỉ kết luận dựa trên dữ liệu đã đọc thực tế** trong repository; không tự suy diễn tên class, namespace, đường dẫn file, bảng/collection hoặc luồng xử lý.
- **Tách bạch 3 nhóm trạng thái** trong mọi phân tích:
  1. **Đã tồn tại (Hiện có):** File, class, interface, config đã kiểm chứng trực tiếp trên đĩa.
  2. **Còn thiếu:** Thành phần cần cho yêu cầu nhưng chưa có trong codebase.
  3. **Chỉ mới đề xuất:** Ý tưởng thiết kế hoặc mã nguồn gợi ý, chưa được triển khai.
- **Không tự ý sửa mã nguồn, tạo Solution/Project mới, thay đổi database hay commit/push** trong quá trình phân tích.
- **Mọi kết quả báo cáo phải viết bằng tiếng Việt**, luôn đính kèm đường dẫn file thực tế tương ứng.

---

## Quy trình phân tích chuẩn

### Bước 1: Đọc quy tắc và tài liệu quản lý dự án

Trước khi khảo sát code, đọc các tài liệu nền tảng tại thư mục gốc repository:

1. `AGENTS.md` — Quy tắc vào việc, cấu trúc repo chính thức, bảng project references được phép và ranh giới quyền hạn.
2. `00_PROJECT_CONTROL/PROJECT_STATUS.md` — Trạng thái hiện tại của dự án và các giai đoạn đã/chưa triển khai.
3. `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md` và `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md` — Ngữ cảnh tổng quan và nguồn sự thật chính thức.
4. `10_AI_WORKFLOW/AI_CONTEXT_MAP.md` (và các file rule liên quan trong `10_AI_WORKFLOW/rules/`) — Bản đồ tài liệu theo từng loại tác vụ.
5. `13_DECISIONS/DECISION_LOG.md` và các ADR liên quan trong `13_DECISIONS/adr/` — Kiểm tra trạng thái tài liệu (`APPROVED` vs `DRAFT`/`CANDIDATE`).

> Nếu phát hiện mâu thuẫn giữa các tài liệu hoặc giữa tài liệu với code thực tế, phải ghi nhận rõ hai phía thay vì tự chọn.

### Bước 2: Khảo sát toàn bộ cấu trúc repository

1. Xác nhận thư mục gốc repository (thư mục chứa trực tiếp `AGENTS.md` và `00_PROJECT_CONTROL/`).
2. Liệt kê các khu vực chính:
   - `03_SOURCE_CODE/DPV.Backend/` — Backend (.NET Modular Monolith).
   - `03_SOURCE_CODE/DPV.Web/` — Web Frontend (Next.js + TypeScript).
   - `03_SOURCE_CODE/DPV.Mobile/dpv_mobile/` — Mobile (Flutter).
   - `03_SOURCE_CODE/DPV.Desktop/` — Desktop (WPF MVVM).
   - `04_DATABASE/` — Tài liệu thiết kế, schema, script, seed và verification database.
   - `05_API/`, `06_SECURITY/`, `07_UI_UX/`, `08_TESTING_QA/` — Tài liệu API, bảo mật, giao diện và kiểm thử.
3. Ghi nhận rõ khu vực nào chỉ mới có khung thư mục (`.gitkeep`) và khu vực nào đã có mã nguồn thực tế.

### Bước 3: Kiểm tra Backend Solution, Project, Folder, Class và Project References

Khi phân tích Backend tại `03_SOURCE_CODE/DPV.Backend/`:

1. Đọc file solution `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx` để xác nhận danh sách project chính thức trong solution.
2. Đọc từng file `.csproj` của các project hiện có (ví dụ `DPV_BACKEND`, `DPV.Application`, `DPV.Domain`, `DPV.Infrastructure`, và các project trong `tests/`) để kiểm tra:
   - `TargetFramework` và các package NuGet đã cài thực tế.
   - Danh sách `<ProjectReference>` thực tế.
   - Đối chiếu `<ProjectReference>` thực tế với bảng quy định tại mục 3 của `AGENTS.md` để phát hiện vi phạm (nếu có).
3. Liệt kê thư mục và file `.cs` thực tế trong từng tầng thay vì đoán từ tên module:
   - API / Presentation (`DPV_BACKEND/`): `Controllers/`, `Contracts/<Module>/{Requests,Responses}/`, `Common/`, `Middleware/`, `Filters/`, `Extensions/`, `Configuration/`.
   - Application (`DPV.Application/`): `Features/<Module>/{Commands,Queries,DTOs,Validators}/`, `Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/`, `DependencyInjection/`.
   - Domain (`DPV.Domain/`): `Entities/`, `ValueObjects/`, `Enums/`, `Events/`, `Exceptions/`, `Common/`.
   - Infrastructure (`DPV.Infrastructure/`): `Persistence/`, `Caching/`, `Storage/`, `Payments/`, `Email/`, `Notifications/`, `DependencyInjection/`.
4. Đọc trực tiếp file nguồn để xác nhận chính xác tên `namespace`, `class`, `interface`, `record`, phương thức và đăng ký DI trước khi nhắc đến chúng.

### Bước 4: Xác định chính xác file và class hiện có trước khi đề xuất code

Trước khi gợi ý tạo mới hoặc chỉnh sửa bất kỳ thành phần nào:

1. Tìm kiếm và liệt kê toàn bộ file/class đã tồn tại liên quan đến tính năng cần phân tích.
2. Kiểm tra xem đã có interface, model, DTO, validator, repository hay helper dùng chung chưa để tránh đề xuất trùng lặp.
3. Đối chiếu vị trí đặt file dự kiến với bảng quy ước tại mục 4 của `AGENTS.md`.
4. Nếu thiếu folder, module hoặc interface dùng chung, ghi rõ vào mục **Còn thiếu** và đề xuất phương án để reviewer xác nhận trước khi tạo.

### Bước 5: Truy vết luồng chức năng end-to-end theo kiến trúc thực tế

Khi phân tích một chức năng cụ thể, truy vết theo đúng thứ tự các tầng thực tế có trong codebase:

1. **API Layer (`DPV_BACKEND`):** Xác định Endpoint/Controller, HTTP Request/Response contract, filter/middleware xác thực & phân quyền, và cách gọi xuống Application.
2. **Application Layer (`DPV.Application`):** Xác định Command/Query, Handler, Validator, DTO, Mapping và các interface phụ thuộc tại `Common/Interfaces/`.
3. **Domain Layer (`DPV.Domain`):** Xác định Entity, Value Object, Enum, Domain Event, Domain Exception và quy tắc nghiệp vụ cốt lõi.
4. **Infrastructure Layer (`DPV.Infrastructure`):** Xác định cách cài đặt Repository, Document/Model ánh xạ, cấu hình kết nối, dịch vụ ngoài và đăng ký DI.
5. **Database (`04_DATABASE`):** Đối chiếu với tài liệu collection/bảng, index, validator, seed hoặc ghi nhận rõ nếu tầng dữ liệu chưa được chốt/triển khai.

> Tại mỗi bước truy vết, nếu tầng nào chưa có file hoặc mới chỉ có `.gitkeep`, phải ghi rõ **"Chưa triển khai"** kèm đường dẫn thư mục thực tế, không tự điền giả định.

---

## Định dạng báo cáo đầu ra (Bắt buộc bằng tiếng Việt)

Mọi kết quả phân tích khi dùng skill này nên trình bày rõ theo cấu trúc sau:

1. **Tài liệu đã đọc:** Danh sách tài liệu quản lý dự án đã kiểm tra và trạng thái (`APPROVED` / `DRAFT` / `CANDIDATE`).
2. **Cấu trúc & phạm vi thực tế:** Đường dẫn các solution/project/thư mục liên quan đã xác minh.
3. **Phân loại hiện trạng:**
   - **Code / File đã tồn tại:** Kèm đường dẫn file, namespace và tên class/interface chính xác.
   - **Thành phần còn thiếu:** Nêu rõ thiếu ở tầng nào và đường dẫn dự kiến theo `AGENTS.md`.
   - **Nội dung đề xuất (chưa triển khai):** Tách riêng khỏi thực trạng để tránh nhầm lẫn.
4. **Truy vết luồng chức năng (nếu phân tích tính năng):** `API → Application → Domain → Infrastructure → Database`, ghi rõ điểm đã có và điểm đang trống.
5. **Rủi ro, mâu thuẫn hoặc điểm cần xác nhận:** Liệt kê các điểm chưa rõ trong tài liệu hoặc kiến trúc để con người quyết định.
