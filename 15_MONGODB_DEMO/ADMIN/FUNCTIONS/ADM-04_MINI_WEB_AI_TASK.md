# AI TASK — ADM-04: Hồ sơ quản trị và tài khoản đặc quyền (DPV TOUR Mini Web)

**Task type:** Discovery → implementation plan → implementation only after approval.  
**Feature owner/actor:** ADMIN.  
**Scope:** chỉ ADM-04; không mở rộng sang feature khác.

## A. Đọc bắt buộc trước khi làm

1. `AGENTS.md`.
2. `00_PROJECT_CONTROL/START_HERE.md`, `PROJECT_STATUS.md`, `SOURCE_OF_TRUTH.md`, `REPOSITORY_POLICY.md`.
3. `10_AI_WORKFLOW/AI_CONTEXT_MAP.md` và rule Backend/Web liên quan.
4. `13_DECISIONS/DECISION_LOG.md` và ADR liên quan.
5. SPEC cùng ID này và `15_MONGODB_DEMO/00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md`.
6. Business, security, API, database docs được liệt kê trong SPEC.
7. Source code thực tế: Web feature liên quan; Backend module liên quan; Domain; Infrastructure MongoDB; tests.
8. `03_SOURCE_CODE/DPV.Web/AGENTS.md` và Backend AGENTS/rules nếu tồn tại.

Không dùng tài liệu POC/legacy trong `15_MONGODB_DEMO/scripts`, `15_MONGODB_DEMO/data`, `99_ARCHIVE/` làm implementation contract.

## B. Git và workspace safety — bắt buộc

- Chạy `git branch --show-current`, `git status --short`, `git diff` trước khi sửa.
- Không reset, clean, stash, checkout nhánh khác, overwrite hoặc xóa thay đổi người dùng.
- Nếu branch không đúng hoặc workspace dirty có file liên quan, dừng và báo owner.
- Không commit, push, merge hoặc rebase khi chưa được yêu cầu rõ.
- Không sửa ngoài Allowed Paths; không cài package, chạy DB, migration, seed, deploy hoặc thay schema/API/role nếu chưa duyệt.

## C. Discovery — chưa sửa code

1. Xác nhận chức năng ADM-04 trong Mini Web và actor ADMIN.
2. Đọc source-of-truth/Decision Log; ghi quyết định APPROVED và quyết định còn DRAFT.
3. Tìm UI hiện có, route, component, hook, service, API client, contract, controller, Application handler, Domain entity, MongoDB document/mapping/repository.
4. Truy dấu data flow từ UI đến API, Application, Infrastructure và collection chính.
5. Xác minh chính xác collection/field/BSON type/index/validator từ nguồn đã approved. Candidate schema không đủ để triển khai.
6. Đối chiếu role/permission/ownership/department scope/state transition.
7. Tạo bảng file với nhãn REUSE / MODIFY / CREATE / BLOCKED / NOT_NEEDED và lý do. Không giả định file scaffold là code nghiệp vụ đã tồn tại.

## D. Kế hoạch phải trình bày trước khi code

Báo cáo bằng tiếng Việt:
- Mục tiêu, actor, preconditions, main/alternate/error flows.
- Quyết định đã approved; các câu hỏi còn thiếu và người cần duyệt.
- FE → HTTP → Controller → Application → Domain/Repository → MongoDB flow.
- Data mapping và API contract đã xác nhận (nếu chưa có, ghi BLOCKED, không tự đặt).
- Danh sách file REUSE/MODIFY/CREATE/BLOCKED.
- Unit, integration, authorization-negative, ownership/BOLA và E2E tests.
- Rủi ro và phạm vi không làm.

**Approval gate:** Chỉ bắt đầu sửa code khi owner/reviewer xác nhận kế hoạch và các business/API/DB/security decisions phụ thuộc đã được duyệt. Nếu chưa, hoàn thành discovery + plan rồi dừng.

## E. Implementation sau approval

Khi đã có phê duyệt:
1. Chỉ triển khai phần ADM-04; tuân thủ layer boundaries trong `AGENTS.md`.
2. Tái sử dụng source và convention hiện hữu; không tạo hệ thống song song.
3. Controller chỉ bind HTTP; use case/validation ở Application; invariant ở Domain; MongoDB driver/documents/mapping/repository ở Infrastructure.
4. Web gọi API qua shared client; không truy cập DB trực tiếp.
5. Enforce authentication, permission, ownership, department scope và state ở Backend.
6. Không thêm fields/collections/routes/enums/statuses ngoài contract được duyệt.
7. Viết tests tương ứng; không dùng production database hoặc dữ liệu thật.

## F. Validation và báo cáo

- Backend: từ `03_SOURCE_CODE/DPV.Backend`, chạy `dotnet build DPV_BACKEND.slnx --nologo` và `dotnet test DPV_BACKEND.slnx --nologo` khi backend files thay đổi.
- Web: từ `03_SOURCE_CODE/DPV.Web`, chạy `npm run lint` và `npm run build` khi Web files thay đổi.
- Chạy test liên quan; ghi nguyên văn lệnh, exit code và kết quả. Chưa chạy ghi NOT RUN.
- Báo cáo Task ID, branch/status trước-sau, tài liệu/source đã đọc, files REUSE/MODIFY/CREATE, API/data contracts, tests, build, blockers và approvals cần thiết.
- Nếu build/test fail, không commit; nêu lỗi và chờ hướng dẫn.

## G. Git commit rules sau khi hoàn tất và được phép

- Mỗi feature/stage độc lập một commit Conventional Commit, ví dụ `feat(<module>): implement adm-04` hoặc `test(<module>): cover adm-04`.
- Trước commit kiểm tra `git diff --check`, diff và test.
- Báo commit hash, message, changed files, build/test evidence.
- Không push/merge nếu chưa có explicit approval.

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
