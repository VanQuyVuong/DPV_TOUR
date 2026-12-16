# DPV TOUR Mini Web — Implementation Blueprint

**Purpose:** hướng dẫn thống nhất để phân tích, thiết kế và triển khai Mini Web trên nền repository DPV TOUR gốc.  
**Status:** Working blueprint; mọi quyết định nghiệp vụ/API/DB chưa được APPROVED vẫn phải qua owner/reviewer.  
**Platforms in scope:** Next.js Web + ASP.NET Core .NET 10 Backend + MongoDB theo thiết kế dữ liệu chính của DPV TOUR.  
**Not in scope:** Flutter Mobile, WPF Desktop, production deployment, full-system implementation.

---

## 1. Nguyên tắc cốt lõi

Mini Web là một **vertical slice thu gọn của DPV TOUR**, không phải ứng dụng demo độc lập.

- Thu gọn số chức năng được triển khai; không thay thế nền tảng kiến trúc.
- Giữ nguyên repository, solution, project, module, naming convention, dependency boundaries và Git workflow.
- Dùng dữ liệu/mô hình MongoDB của dự án chính sau khi được xác nhận/phê duyệt.
- Không tạo database/schema/collection riêng chỉ để mini web chạy.
- Không dùng `15_MONGODB_DEMO/scripts` hoặc `data/` để khởi tạo dữ liệu cho Mini Web.
- Không giả định tài liệu có chữ FINAL hoặc file candidate là quyết định đã duyệt.
- Không tự suy diễn nghiệp vụ còn thiếu. Đánh dấu TBD/BLOCKED và hỏi owner.

## 2. Nguồn chuẩn và xử lý mâu thuẫn

| Nội dung | Nguồn cần kiểm tra |
|---|---|
| Phạm vi Mini Web | Tài liệu scope được owner duyệt trong folder này |
| Yêu cầu nghiệp vụ | `02_BUSINESS/` và Function SPEC được duyệt |
| Role/permission | `06_SECURITY/ROLE_PERMISSION_MATRIX.md` + Decision Log |
| MongoDB | `04_DATABASE/`, domain model/data dictionary/schema đã APPROVED |
| API | `05_API/API_MASTER_CONTRACT.md` và OpenAPI đã APPROVED |
| Backend structure | `AGENTS.md`, `10_AI_WORKFLOW/rules/BACKEND_RULES.md`, ADR-008/009/010 |
| Web structure | `AGENTS.md`, `10_AI_WORKFLOW/rules/WEB_RULES.md`, `03_SOURCE_CODE/DPV.Web/AGENTS.md` |
| Current implementation | Source code và commit hiện tại, không phải suy đoán từ tài liệu |

Nếu nguồn mâu thuẫn: nêu file/đoạn cụ thể, tác động tới FE/BE/DB/QA, đề xuất lựa chọn; dừng phần phụ thuộc và chờ xác nhận. Không tự tạo “chuẩn mới”.

## 3. Mini Web scope

Phạm vi actor được yêu cầu cho Mini Web:
- `ADMIN`
- `QUAN_LY_TONG`
- `KHACH_HANG`

Đây là tập vai trò giới hạn cho lát cắt Mini Web, không có nghĩa hệ thống đầy đủ chỉ còn ba vai trò. Cách ánh xạ sang role IDs, permissions và collection chính thức phải theo mô hình được duyệt. Không tạo role catalogue riêng.

Các nhóm chức năng được lập kế hoạch từ bộ Function IDs hiện có:

| Nhóm | Function ID | Mục tiêu nghiệp vụ |
|---|---|---|
| ADMIN | ADM-01 | Quản lý tài khoản trong phạm vi được duyệt |
| ADMIN | ADM-02 | Tra cứu/điều chỉnh role assignment theo permission được duyệt |
| ADMIN | ADM-03 | Tra cứu nhật ký/audit |
| ADMIN | ADM-04 | Hồ sơ quản trị và quy trình tạo tài khoản đặc quyền được kiểm soát |
| ADMIN | ADM-05 | Tổng quan và danh mục nằm trong scope |
| MANAGER | MGR-01 | Quản lý phòng ban theo quyền và phạm vi dữ liệu |
| MANAGER | MGR-02 | Quản lý sản phẩm tour |
| MANAGER | MGR-03 | Quản lý đợt khởi hành |
| CUSTOMER | CUS-01 | Đăng ký Email + Password |
| CUSTOMER | CUS-02 | Đăng nhập, đăng xuất và lấy tài khoản hiện tại |
| CUSTOMER | CUS-03 | Xem tour/đợt khởi hành công khai |
| CUSTOMER | CUS-04 | Xem/cập nhật hồ sơ của chính mình |
| CUSTOMER | CUS-05 | Tạo và xem booking của chính mình |

Danh sách trên là scope chức năng, không tự động phê duyệt workflow, API hay schema. Các điều kiện nghiệp vụ, state transition, field và quyền phải đối chiếu nguồn chuẩn.

## 4. Authentication đã thống nhất về nghiệp vụ

Giai đoạn đầu:
- Email + Password.
- Password được hash bằng cơ chế adaptive password hashing phù hợp .NET; không lưu plaintext.
- Đăng ký công khai chỉ tạo `KHACH_HANG`; role do server quyết định.
- Không cho client truyền role đặc quyền.
- Chưa triển khai OTP, refresh token, forgot/reset password trong giai đoạn đầu.
- Không giả lập email đã xác minh.
- Cho phép đăng nhập khi email chưa xác minh theo quyết định nghiệp vụ đã trao đổi; cách lưu trạng thái phải khớp data model chính đã được duyệt.

Schema candidate hiện có `TAI_KHOAN.password_hash` và các collection liên quan `VAI_TRO`, `QUYEN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO_QUYEN`; `KHACH_HANG` liên kết tài khoản. Tuy nhiên, repository status/Decision Log ghi DB design còn chờ phê duyệt. Vì vậy đây là căn cứ để đối chiếu, **không phải quyền tự chạy schema hoặc tự sửa schema**.

## 5. Kiến trúc runtime end-to-end

```text
Browser
  |
  | HTTPS + JSON + Bearer access token (khi endpoint yêu cầu)
  v
Next.js App Router / React UI
  |
  | feature service -> shared API client
  v
ASP.NET Core Web API (.NET 10)
  |
  | middleware: exception handling, authentication, authorization
  v
Controller (HTTP binding only)
  |
  v
Application Use Case (Command/Query + Validator + Handler)
  |
  | interfaces / repository contracts
  v
Infrastructure (MongoDB Driver, document mapping, repositories)
  |
  v
DPV TOUR MongoDB database (approved main data model)
```

Quy tắc:
- Web không truy cập MongoDB và không giữ connection string.
- Controller không chứa business logic.
- Application không tham chiếu Infrastructure, API project hoặc MongoDB.Driver.
- Domain không tham chiếu project khác/MongoDB.Driver.
- Infrastructure triển khai interface của Application và ánh xạ MongoDB documents.
- Backend là nơi enforce authn/authz, ownership, state transition, validation và tính toán nghiệp vụ.

## 6. Backend — code gì, đặt ở đâu?

Solution chuẩn: `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`. Không tạo solution/project mới.

| Layer | Vị trí | Trách nhiệm |
|---|---|---|
| Domain | `DPV.Domain/Entities`, `Enums`, `ValueObjects`, `Exceptions` | Entity/invariant/domain concepts; không phụ thuộc DB |
| Application | `DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators}` | Use case, handler, validation, DTO |
| Application shared | `DPV.Application/Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}` | Repository/service interfaces, shared behavior |
| Infrastructure | `DPV.Infrastructure/Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}` | Mongo client/context, BSON documents, mapper, repository |
| API | `DPV_BACKEND/Controllers` | HTTP endpoint mỏng |
| API contracts | `DPV_BACKEND/Contracts/<Module>/{Requests,Responses}` | Request/response HTTP, không đưa vào Application |
| API shared | `DPV_BACKEND/Common`, `Middleware`, `Configuration`, `Extensions` | Error/response convention, middleware, config, DI |

Không tạo class/interface trùng chức năng. Trước khi thêm file, tìm file tương đương và kiểm tra project references thực tế.

### Quy trình xử lý một request

1. Controller bind HTTP request và lấy authenticated principal nếu cần.
2. Controller chuyển request sang Command/Query của Application.
3. Validator kiểm tra shape/range/business preconditions cơ bản.
4. Handler thực hiện use case, lấy current user từ abstraction thay vì tin user ID do client gửi.
5. Handler gọi interface trong Application.
6. Infrastructure repository map Domain ↔ MongoDB Document và thực hiện query/write.
7. Handler trả Application DTO/result.
8. Controller map result sang HTTP response contract.
9. Middleware chuẩn hóa exception thành error response theo convention đã được duyệt.

### Authentication implementation slice

- Xác định domain/account/role entities theo data model đã duyệt.
- Repository interfaces cho account và role/permission lookup theo use case thực tế.
- Infrastructure MongoDB documents + mappings + repositories theo field names/BSON types chính thức.
- Password hasher service trong Infrastructure, interface ở Application.
- JWT token service và options/config; secret chỉ từ environment/secret store, không commit.
- Authentication/Authorization registration trong DI/Program theo ASP.NET Core.
- Register/Login/Me use cases, validators, DTOs.
- AuthController + Request/Response contracts.
- Unit tests cho validator/handler/password/token policy; integration tests cho HTTP pipeline và repository mapping bằng test database/container chỉ khi task/test environment được phê duyệt.
- Không tự cài package trước khi kiểm tra package hiện có và xin duyệt nếu repo rule yêu cầu.

## 7. Frontend — code gì, đặt ở đâu?

Project root: `03_SOURCE_CODE/DPV.Web/` (Next.js App Router + React + TypeScript).

| Vị trí | Trách nhiệm |
|---|---|
| `app/` | Route/page/layout; giữ page mỏng |
| `features/<feature>/components/` | Component UI theo nghiệp vụ |
| `features/<feature>/hooks/` | Hook/state orchestration của feature |
| `features/<feature>/services/` | Hàm gọi API của feature |
| `features/<feature>/types/` | TypeScript types tương ứng API contract |
| `lib/api/` | Base API client, base URL, headers, auth handling, error normalization |
| `components/{ui,layout,common}/` | UI dùng chung |
| `tests/` | Component/unit/E2E tests theo runner đã được xác nhận |

Không tạo cấu trúc thứ hai hoặc sửa UI ngoài task. Trước khi code phải đọc Next.js agent guide trong `node_modules/next/dist/docs/` theo `03_SOURCE_CODE/DPV.Web/AGENTS.md`.

### Luồng gọi API từ Web

1. Page/Component gọi feature hook hoặc feature service.
2. Feature service gọi shared API client.
3. API client gửi request tới ASP.NET Core base URL từ environment không-secret.
4. Với endpoint protected, gửi access token theo cơ chế lưu trữ đã được duyệt; không tự chọn localStorage/cookie nếu chưa có security decision.
5. API client parse response/error theo API contract.
6. UI hiển thị loading, empty, success và validation/error states.
7. UI không tự quyết định quyền cuối; route guard/ẩn nút chỉ là UX, Backend vẫn enforce.

### API integration mapping

Mỗi Function SPEC phải có bảng mapping:

| UI element/action | Frontend file | Service method | HTTP method/path | Request type | Response type | Backend endpoint/use case |
|---|---|---|---|---|---|---|
| TBD | đường dẫn thật | TBD | chỉ sau khi duyệt API contract | TBD | TBD | controller + handler |

Không tự viết route hoặc field JSON trong FE trước khi API contract được thống nhất.

## 8. Database — dùng dữ liệu dự án chính

- Không tạo database Mini Web/DPV_MongoDB_Demo.
- Không dùng collections của POC trong `15_MONGODB_DEMO/scripts/01_init_demo.js`.
- Không chạy script schema 56 collections nếu trạng thái nguồn chuẩn vẫn là candidate/chưa approved.
- Không tự tạo collection/field/index/validator hoặc tự sửa schema.
- Khi DB design được duyệt, mỗi Function SPEC phải ghi: collection chính thức, field dùng, BSON type, references, indexes/query, validator constraints và write/read pattern.
- Nếu chưa có schema đã duyệt cho use case: đánh dấu `BLOCKED: DB DESIGN DECISION REQUIRED`; chỉ đề xuất thay đổi dưới dạng tài liệu chờ owner.
- Không seed dữ liệu giả vào database dự án. Dữ liệu phục vụ test phải nằm trong test fixture/test database riêng được owner phê duyệt, không phải database runtime của Mini Web.

## 9. API Contract — bắt buộc cho từng chức năng

Không bắt đầu tích hợp FE/BE khi contract còn TBD.

Mỗi endpoint phải mô tả:
- API ID, method, path, version.
- Actor, authentication, permission, ownership/department scope.
- Request headers, path/query params, JSON schema.
- Validation rules và business rules.
- Response JSON, HTTP status codes, stable error codes.
- Pagination/filter/sort nếu có.
- Idempotency/concurrency nếu có write.
- Audit event nếu cần.
- Collection/query/write pattern (sau khi DB model được duyệt).
- Frontend service/type/component mapping.
- Unit/integration/negative test cases.

Dùng `05_API/API_MASTER_CONTRACT.md` và `05_API/ERROR_RESPONSE_CONVENTION.md`; không tạo envelope mới tùy tiện.

## 10. Triển khai theo vertical slice

Thứ tự đề xuất (phải đối chiếu dependency và phê duyệt task):
1. Discovery và xác nhận scope/roles/business rules.
2. DB design + API contract cho Auth; approval gate.
3. Auth backend (Domain/Application/Infrastructure/API) + tests.
4. Auth Web integration (types/service/client/forms/state) + tests.
5. Tour/departure read-only public slice (DB/API/BE/FE).
6. Manager department/tour/departure write slice.
7. Customer profile and booking slice.
8. Admin account/role/audit slice.
9. E2E, security negative tests, MongoDB evidence and demo rehearsal.

Không code tất cả layer/module cùng lúc nếu contract/data dependency chưa rõ. Mỗi vertical slice cần build/test và review trước khi sang slice kế tiếp.

## 11. Git và quyền thực hiện

- Trước khi sửa: kiểm tra branch, `git status`, diff và file scope.
- Không ghi đè/xóa thay đổi người dùng.
- Chỉ sửa file được giao; không chạy database scripts/migration/seed.
- Build/test thật; không báo PASS nếu chưa chạy.
- Mỗi phần độc lập có commit Conventional Commit riêng sau khi test pass.
- Không merge vào main/develop.
- Không push nếu chưa được chủ dự án cho phép.
- Khi task chỉ yêu cầu phân tích/tài liệu, không tự triển khai code.

## 12. Definition of Ready / Done

**Ready:** scope + actor + business rules + role/permission + DB mapping + API contract + FE mapping + acceptance criteria đã đủ và được duyệt.

**Done:** Backend và Web tích hợp thật qua HTTP; dữ liệu đi vào mô hình MongoDB chính đã duyệt; authz/ownership được enforce ở Backend; unit/integration/E2E tests chạy; negative tests pass; build/lint pass; không có mock response trong luồng được tuyên bố hoàn thành; báo cáo file/test/commit rõ ràng.

## 13. Các điểm cần xác nhận trước khi triển khai

1. Trạng thái phê duyệt của schema MongoDB chính và database target.
2. Role IDs/permission matrix thực tế cho Mini Web.
3. API error/response envelope cuối cùng.
4. Access token storage/transport policy và CORS/CSRF policy.
5. Phạm vi chính xác của từng ADM/MGR/CUS Function.
6. Test database/container được phép dùng cho Integration Tests.

Không suy đoán các quyết định này. Ghi TBD và chờ owner/reviewer.
