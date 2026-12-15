# AI TASK — CUS-02: Đăng nhập, đăng xuất và tài khoản hiện tại (DPV TOUR Mini Web)

**Actor:** KHACH_HANG. **Scope:** chỉ CUS-02; không mở rộng feature.

## A. Đọc trước
1. `AGENTS.md`; `00_PROJECT_CONTROL/START_HERE.md`, `PROJECT_STATUS.md`, `SOURCE_OF_TRUTH.md`, `REPOSITORY_POLICY.md`.
2. `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`, rules Backend/Web, ADR và `13_DECISIONS/DECISION_LOG.md`.
3. Blueprint Mini Web, COMMON docs, README role folder và SPEC `CUS-02_MINI_WEB_SPEC.md`.
4. Business/security/API/DB canonical docs được SPEC tham chiếu.
5. Source code thật: Web feature, API controller/contracts, Application module, Domain, Infrastructure MongoDB, tests; đọc AGENTS.md con nếu có.
Không dùng POC scripts/data hoặc archive làm contract.

## B. Git safety
- Trước khi sửa: `git branch --show-current`, `git status --short`, `git diff`.
- Không reset/clean/stash/checkout nhánh khác/overwrite/xóa thay đổi người dùng.
- Nếu branch sai hoặc có thay đổi liên quan, dừng và báo.
- Không commit/push/merge/rebase nếu chưa được yêu cầu. Không cài package, chạy DB/schema/seed/migration/deploy hoặc sửa schema/API/role chưa duyệt.

## C. Discovery (chưa sửa code)
1. Xác nhận mục tiêu Đăng nhập, đăng xuất và tài khoản hiện tại, actor KHACH_HANG và scope Mini Web.
2. Ghi approvals hiện hành; phân biệt APPROVED với DRAFT/CANDIDATE/TBD.
3. Trace UI → feature service → shared API client → HTTP → Controller → Application → Domain/Repository → MongoDB.
4. Xác minh collection/field/BSON/index/validator chỉ từ schema được duyệt. Điểm bắt đầu: TAI_KHOAN; VAI_TRO; TAI_KHOAN_VAI_TRO; QUYEN; VAI_TRO_QUYEN.
5. Xác minh role/permission, ownership/department scope và state transitions.
6. Ghi bảng file REUSE/MODIFY/CREATE/BLOCKED/NOT_NEEDED bằng path thật; không khẳng định scaffold đã có implementation.

## D. Plan + approval gate
Trình bày main/alternate/error flows; API/data contract đã freeze; authz/ownership; file map; test matrix; blockers và câu hỏi owner cần trả lời. JWT expiry/token storage/logout revocation/lockout cần security decision. Phase 1 không OTP, refresh token, forgot/reset theo thỏa thuận; kiểm tra Decision Log trước khi thực thi.
**Dừng trước code** nếu bất kỳ quyết định nghiệp vụ, security, API hoặc DB phụ thuộc còn chưa được duyệt. Có thể hoàn thành discovery/test design nhưng không tự quyết thay owner.

## E. Implement sau approval
- Chỉ sửa Allowed Paths được reviewer duyệt; tái sử dụng kiến trúc hiện tại.
- Controller mỏng; use case/validation ở Application; invariant ở Domain; MongoDB mapping/repository ở Infrastructure.
- Web chỉ gọi API qua shared client. Backend enforce authentication, authorization, ownership, department scope và state.
- Không thêm field/collection/endpoint/enum/status/role ngoài contract đã duyệt.
- Viết unit/integration/security-negative/E2E tests phù hợp; không kết nối DB thật.

## F. Verify và báo cáo
- Backend từ `03_SOURCE_CODE/DPV.Backend`: `dotnet build DPV_BACKEND.slnx --nologo`, `dotnet test DPV_BACKEND.slnx --nologo` khi backend thay đổi.
- Web từ `03_SOURCE_CODE/DPV.Web`: `npm run lint`, `npm run build` khi Web thay đổi.
- Ghi lệnh, exit code, test count; chưa chạy ghi NOT RUN.
- Báo cáo Task ID, branch/status, tài liệu/source đã đọc, file REUSE/MODIFY/CREATE, contract, test, build, blockers và approval cần thiết.
- Không commit khi build/test fail hoặc còn lỗi chưa giải quyết.

## G. Commit khi được phép
Mỗi stage độc lập một Conventional Commit; trước commit chạy `git diff --check`, review diff và test. Báo hash/message/files/test. Không push/merge nếu chưa có explicit approval.

# CUS-02 — Đăng nhập, đăng xuất và tài khoản hiện tại | DPV TOUR Mini Web

**Status:** REVIEW_REQUIRED. Tài liệu định hướng theo scope Mini Web, không thay thế quyết định nghiệp vụ/API/DB đã APPROVED.

## Nguồn chuẩn và hiện trạng
- Đọc `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md`, `SOURCE_OF_TRUTH.md`, `13_DECISIONS/DECISION_LOG.md`, ADR và source code thực tế.
- Project status 2026-11-28 ghi MongoDB chưa khởi chạy/chưa chốt schema; business requirements chưa revalidated; API Master Contract chưa freeze; business features chưa implement.
- `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`, `USER_FUNCTION_SPEC.md`, `01_PROJECT_DOCUMENTATION/FEATURE_CATALOG.md`, `05_API/API_MASTER_CONTRACT.md` đang DRAFT/REVIEW_REQUIRED.
- Schema `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` là CANDIDATE, tuyệt đối không tự chạy/sửa.
- Ba role ADMIN, QUAN_LY_TONG, KHACH_HANG là giới hạn scope Mini Web do owner yêu cầu; mapping sang role ID/permission chính thức vẫn phải được duyệt.

## Ranh giới triển khai
Mini Web là vertical slice trên DPV TOUR gốc: Next.js Web + ASP.NET Core .NET 10 + MongoDB chính sau approval. Không tạo app/solution/backend/database/schema/collection POC riêng. Không dùng scripts/data trong folder này, hoặc POC collections accounts/customer_profiles/email_otp_challenges/refresh_sessions/audit_logs. Không triển khai payment/revenue/refund/mobile/desktop hoặc role ngoài scope. FE chỉ gọi Backend API.

## Kiến trúc và vị trí code
- Backend solution: `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`.
- API: `DPV_BACKEND/Controllers/`, `DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/`.
- Application: `DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators}/`; shared abstractions trong Common.
- Domain: `DPV.Domain/{Entities,ValueObjects,Enums,...}/`.
- Infrastructure: `DPV.Infrastructure/Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/`.
- Web: `03_SOURCE_CODE/DPV.Web/app/`, `features/<feature>/{components,hooks,services,types}/`, `lib/api/`.
Các path là convention/scaffold; phải kiểm tra file thật trước khi tạo/sửa. Controller mỏng; business rules ở Application/Domain; MongoDB ở Infrastructure; Backend enforce authz/ownership/scope/state.

## Approval gates
Không code business behavior khi yêu cầu, role, state, API hoặc DB còn DRAFT/CANDIDATE/TBD. Ghi BLOCKED và câu hỏi cần owner duyệt. Không tự đặt endpoint, DTO, field, enum, state, index, permission hoặc route. Không chạy MongoDB/mongosh/compose/schema/seed/migration; không cài package hoặc deploy khi chưa duyệt.

