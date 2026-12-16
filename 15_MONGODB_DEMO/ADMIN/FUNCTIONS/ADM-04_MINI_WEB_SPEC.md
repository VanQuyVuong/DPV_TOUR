# ADM-04 — Hồ sơ quản trị và tài khoản đặc quyền (Mini Web)

**Actor:** ADMIN  
**Status:** SPECIFICATION BASELINE — REVIEW_REQUIRED; implementation is blocked where decisions below remain unapproved.

## 1. Mục tiêu và phạm vi

Xem hồ sơ của chính ADMIN và ghi nhận quy trình cấp tài khoản đặc quyền ngoài đăng ký công khai.

Chức năng này là một lát cắt của DPV TOUR gốc. Không được thay thế model hoặc business flow của dự án chính bằng POC.

## 2. Preconditions và luồng nghiệp vụ dự kiến

- Actor đã được xác thực nếu use case yêu cầu đăng nhập.
- Backend xác định actor, role, ownership và department scope từ identity/authorization context đáng tin cậy; không tin role/user ID do client tự gửi.
- Kiểm tra resource tồn tại, trạng thái hiện tại và điều kiện nghiệp vụ trước khi đọc/ghi.
- Thực hiện use case qua Application; Infrastructure chịu trách nhiệm persistence.
- Trả response theo API contract được phê duyệt; chuẩn hóa lỗi theo convention hiện hành.

**Luồng chi tiết:** Xem hồ sơ của chính ADMIN và ghi nhận quy trình cấp tài khoản đặc quyền ngoài đăng ký công khai.  
**Ngoại lệ bắt buộc cần đặc tả khi PO duyệt:** chưa đăng nhập/không đủ quyền; resource không tồn tại; dữ liệu đầu vào không hợp lệ; trạng thái không cho phép thao tác; xung đột đồng thời; lỗi persistence; dữ liệu thuộc người/phòng ban khác.

## 3. Quy tắc nghiệp vụ, quyền và bảo mật

- Không nhận account ID tùy ý từ client; không public signup đặc quyền; bootstrap BLOCKED nếu chưa có quy trình được duyệt.
- Role/permission matrix hiện hành là DRAFT. Không suy luận permission chỉ từ tên role hoặc việc ẩn nút UI.
- Kiểm tra ownership và department scope tại Backend cho mọi truy vấn theo ID.
- Không trả password hash, token, secret hoặc dữ liệu cá nhân không cần thiết.
- Ghi audit chỉ khi audit model/event được owner duyệt; không tự tạo collection audit.

## 4. Data mapping — DPV TOUR gốc

**Collections/entity liên quan để discovery:** TAI_KHOAN; HO_SO_NHAN_SU hoặc collection profile chính thức sau khi xác minh; TAI_KHOAN_VAI_TRO.

Schema candidate không có admin_profiles. Không tạo collection này. Bootstrap ADMIN/QUAN_LY_TONG phải theo quy trình vận hành được duyệt.

Các collection/field ở schema 56 collections chỉ là candidate. AI phải mở schema và data dictionary hiện hành, xác minh BSON type, required fields, references, unique/index, validator và quyết định DB trước khi coi là contract. Không tự tạo collection/field hoặc đổi tên tiếng Anh/Việt.

## 5. API contract

**Định hướng endpoint:** GET current profile; update TBD; privileged bootstrap API không thuộc public API.

| Contract item | Trạng thái |
|---|---|
| API ID / method / path | TBD — chưa có endpoint được freeze |
| Authentication / permission | Theo Decision Log và role matrix được duyệt |
| Request / response DTO | TBD — không tự tạo contract |
| Validation / error codes | Theo API master/error convention sau approval |
| Pagination/filter/sort | Chỉ áp dụng nếu use case được duyệt |
| Concurrency/idempotency | Phải quyết định nếu use case ghi dữ liệu hoặc giữ chỗ |

Không tích hợp FE/BE bằng route hoặc JSON tự suy diễn. Cập nhật `05_API/API_MASTER_CONTRACT.md` chỉ qua quy trình approval.

## 6. Backend flow và file mapping

| Layer | Vị trí cần khảo sát / quy ước |
|---|---|
| API Controller | `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/Controllers/` |
| HTTP contracts | `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/` |
| Application | `03_SOURCE_CODE/DPV.Backend/DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators}/` |
| Domain | `03_SOURCE_CODE/DPV.Backend/DPV.Domain/` |
| Persistence | `03_SOURCE_CODE/DPV.Backend/DPV.Infrastructure/Persistence/MongoDB/{Documents,Mappings,Repositories}/` |
| Tests | `03_SOURCE_CODE/DPV.Backend/tests/{DPV.UnitTests,DPV.IntegrationTests,DPV.ArchitectureTests}/` |

Các đường dẫn trên là convention/scaffold, không khẳng định class/file nghiệp vụ đã tồn tại. AI phải ghi danh sách REUSE/MODIFY/CREATE/BLOCKED dựa trên file thật trước khi code.

## 7. Frontend flow và file mapping

| Layer | Vị trí cần khảo sát / quy ước |
|---|---|
| Route/page | `03_SOURCE_CODE/DPV.Web/app/` |
| Feature components | `03_SOURCE_CODE/DPV.Web/features/<feature>/components/` |
| Hooks | `03_SOURCE_CODE/DPV.Web/features/<feature>/hooks/` |
| Services | `03_SOURCE_CODE/DPV.Web/features/<feature>/services/` |
| Types | `03_SOURCE_CODE/DPV.Web/features/<feature>/types/` |
| Shared API client | `03_SOURCE_CODE/DPV.Web/lib/api/` |

Tên route, component và service cụ thể phải lấy từ source hiện có và UX được duyệt; không tự tạo UI mới hoặc refactor ngoài scope.

## 8. FE / API / BE / DB integration

| UI action | FE service | HTTP contract | Backend use case | MongoDB read/write |
|---|---|---|---|---|
| Hồ sơ quản trị và tài khoản đặc quyền | TBD after source inspection | TBD pending approval | TBD after module mapping | TAI_KHOAN; HO_SO_NHAN_SU hoặc collection profile chính thức sau khi xác minh; TAI_KHOAN_VAI_TRO — candidate only |

## 9. Acceptance criteria và test design

- Actor hợp lệ thực hiện đúng use case sau khi contract/business decisions được duyệt.
- Actor không hợp lệ nhận 401/403 theo API convention được duyệt.
- Không thể truy cập resource của người khác hoặc ngoài department scope (BOLA/IDOR).
- Input invalid được từ chối; không làm thay đổi dữ liệu.
- State không hợp lệ bị từ chối; không bypass lifecycle.
- Response không lộ secret/hash/PII ngoài mục đích.
- Unit tests cho validators/handlers/domain rules; integration tests cho HTTP pipeline và repository mapping; E2E cho luồng FE→API; negative security tests.
- Với chức năng cập nhật đồng thời/sức chứa: kiểm thử race condition và tính nhất quán sau khi business rule được duyệt.

## 10. Out of scope

Không thêm chức năng ngoài mục tiêu ở mục 1; không thanh toán/doanh thu/refund; không thêm role; không tạo database/collection POC; không thay đổi mobile/desktop; không sửa các module khác nếu không có task riêng.

## 11. Definition of Ready

Chỉ chuyển sang implementation khi owner duyệt actor/permission, business rules/state, DB mapping, API contract, UI mapping và acceptance criteria. Nếu chưa đủ, trạng thái chức năng là BLOCKED cho phần phụ thuộc, không được tự lấp bằng giả định.

## Trạng thái và nguồn chuẩn

- Repository snapshot: nhánh `update3`; tài liệu này là đặc tả Mini Web theo scope nhóm, **không thay thế phê duyệt nghiệp vụ của dự án gốc**.
- `00_PROJECT_CONTROL/PROJECT_STATUS.md` (2026-11-28) ghi rõ MongoDB chưa khởi chạy, schema chưa chốt, business requirements chưa revalidated, API Master Contract chưa freeze và business features chưa implement.
- `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`, `02_BUSINESS/USER_FUNCTION_SPEC.md`, `01_PROJECT_DOCUMENTATION/FEATURE_CATALOG.md`, `05_API/API_MASTER_CONTRACT.md` hiện là DRAFT/REVIEW_REQUIRED.
- Schema `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` là CANDIDATE, không phải schema được phép tự chạy hoặc tự sửa.
- Quyết định Mini Web chỉ gồm `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG` là scope giới hạn theo yêu cầu Mini Web; ánh xạ sang role ID/permission chính thức vẫn cần phê duyệt.
- Nguồn chuẩn: `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md`, `13_DECISIONS/DECISION_LOG.md`, `AGENTS.md`, ADR và source code hiện hành. File trong `99_ARCHIVE/` chỉ tham khảo, không tự coi là chuẩn.

## Ranh giới Mini Web

- Nền tảng: Next.js Web + ASP.NET Core .NET 10 Backend + MongoDB của DPV TOUR sau khi schema được duyệt.
- Không tạo app/solution/backend/database/schema/collection POC riêng.
- Không dùng `15_MONGODB_DEMO/scripts`, `15_MONGODB_DEMO/data`, collection POC `accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions` hoặc `audit_logs` làm nguồn triển khai.
- Không triển khai thanh toán, doanh thu, refund, mobile, desktop hay các role ngoài scope Mini Web.
- Frontend chỉ gọi Backend HTTP API; tuyệt đối không kết nối MongoDB.
- Không tự bịa route, DTO, field, enum, state, permission hoặc UI route.

## Kiến trúc code bắt buộc

- Backend solution: `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`.
- Backend API: `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/Controllers/` và `Contracts/<Module>/{Requests,Responses}/`.
- Application: `03_SOURCE_CODE/DPV.Backend/DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators}/`; shared abstractions trong `Common/`.
- Domain: `03_SOURCE_CODE/DPV.Backend/DPV.Domain/{Entities,ValueObjects,Enums,...}/`.
- Infrastructure: `03_SOURCE_CODE/DPV.Backend/DPV.Infrastructure/Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/`.
- Web: `03_SOURCE_CODE/DPV.Web/app/`, `features/<feature>/{components,hooks,services,types}/`, `lib/api/`.
- Đây là vị trí theo quy ước scaffold; trước khi code phải kiểm tra cây thư mục/file thật. Không tạo file trùng hoặc folder song song.
- Controller mỏng; business logic trong Application/Domain; MongoDB implementation trong Infrastructure; Backend enforce authentication, authorization, ownership, department scope và state transitions.

## Approval gates

1. Không triển khai business behavior khi requirements/role/state/API/DB tương ứng còn DRAFT, CANDIDATE, TBD hoặc REVIEW_REQUIRED.
2. Với mỗi quyết định thiếu, ghi `BLOCKED`, nêu chính xác câu hỏi, tác động và người cần phê duyệt; vẫn có thể hoàn thành discovery, mapping và test design.
3. Không chạy MongoDB, mongosh, Docker/Compose, schema script, seed, migration hoặc thao tác dữ liệu thật.
4. Không cài package, thay framework, sửa schema/API contract, thay role/permission hoặc deploy khi chưa có task và approval.
5. Không ghi nhận build/test PASS nếu chưa chạy; không commit/push/merge nếu chưa được yêu cầu rõ.

## Test expectations

Thiết kế unit, integration, authorization-negative, ownership/BOLA, validation, state-transition, concurrency (nếu có), và E2E test. Dùng test doubles/fixtures không kết nối DB thật; integration với MongoDB chỉ sau khi test environment được owner phê duyệt.
