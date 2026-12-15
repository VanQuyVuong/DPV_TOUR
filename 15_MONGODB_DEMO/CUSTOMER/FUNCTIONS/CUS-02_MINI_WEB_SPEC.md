# CUS-02 — Đăng nhập, đăng xuất và tài khoản hiện tại (Mini Web)

**Actor:** KHACH_HANG. **Status:** REVIEW_REQUIRED; chỉ triển khai phần có quyết định được duyệt.

## 1. Mục tiêu
Login bằng Email + Password; lấy me; logout theo cơ chế được duyệt.

## 2. Preconditions và flow
- Actor được xác thực nếu endpoint yêu cầu; Backend lấy identity từ principal đáng tin cậy.
- Kiểm tra permission, ownership/department scope, resource existence, input và state trước khi xử lý.
- Controller bind HTTP → Application use case/validator → Domain rules → Infrastructure repository → MongoDB chính.
- Web gọi shared API client; không truy cập MongoDB.
- Alternate/error: 401/403, validation failure, not found, state conflict, concurrency conflict, persistence failure; mã lỗi phải theo convention được duyệt.

## 3. Business rule / security
JWT expiry/token storage/logout revocation/lockout cần security decision. Phase 1 không OTP, refresh token, forgot/reset theo thỏa thuận; kiểm tra Decision Log trước khi thực thi.
- Role matrix hiện DRAFT; không cấp quyền chỉ dựa tên role hoặc ẩn nút UI.
- Không tin user/account/role ID do client gửi; kiểm tra BOLA/IDOR và department scope tại Backend.
- Không trả password_hash, token, secret hoặc PII không cần thiết.

## 4. DPV TOUR data mapping
Collections/entity cần discovery: **TAI_KHOAN; VAI_TRO; TAI_KHOAN_VAI_TRO; QUYEN; VAI_TRO_QUYEN**.
Các collection/field nêu trên là điểm bắt đầu đối chiếu, không phải approval. Xác minh BSON type, required, references, unique/index, validator và lifecycle từ schema/data dictionary được duyệt. Không tạo collection/field mới. JWT expiry/token storage/logout revocation/lockout cần security decision. Phase 1 không OTP, refresh token, forgot/reset theo thỏa thuận; kiểm tra Decision Log trước khi thực thi.

## 5. API contract
Method/path, API ID, request/response, auth policy, permission, validation, HTTP/error codes, pagination, idempotency/concurrency đều **TBD** cho đến khi được freeze trong `05_API/API_MASTER_CONTRACT.md`. Không tích hợp FE/BE bằng route/JSON tự suy diễn.

## 6. File mapping
| Layer | Vị trí cần khảo sát |
|---|---|
| Web route | `03_SOURCE_CODE/DPV.Web/app/` |
| Web feature | `03_SOURCE_CODE/DPV.Web/features/<feature>/{components,hooks,services,types}/` |
| API | `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/Controllers/` và `Contracts/<Module>/` |
| Application | `03_SOURCE_CODE/DPV.Backend/DPV.Application/Features/<Module>/` |
| Domain | `03_SOURCE_CODE/DPV.Backend/DPV.Domain/` |
| MongoDB | `03_SOURCE_CODE/DPV.Backend/DPV.Infrastructure/Persistence/MongoDB/` |
| Tests | `03_SOURCE_CODE/DPV.Backend/tests/`, Web tests theo runner hiện có |

Các path là convention; tên file/class/route cụ thể phải tìm trong source hiện tại. Mỗi file được phân loại REUSE/MODIFY/CREATE/BLOCKED/NOT_NEEDED.

## 7. FE/API/BE/DB mapping
| UI action | FE service | HTTP | Backend use case | Data |
|---|---|---|---|---|
| Đăng nhập, đăng xuất và tài khoản hiện tại | TBD from source | TBD pending API approval | TBD from module source | TAI_KHOAN; VAI_TRO; TAI_KHOAN_VAI_TRO; QUYEN; VAI_TRO_QUYEN (candidate references only) |

## 8. Acceptance / tests
- Happy path chỉ sau khi scope và contracts được duyệt.
- Unauthorized/forbidden, ownership/BOLA, invalid input, resource not found, invalid state, concurrency (nếu có), no sensitive data leakage.
- Unit tests cho validator/handler/domain; integration tests HTTP + repository mapping; E2E FE→API.
- Không dùng production DB; Mongo integration chỉ trong test environment được duyệt.

## 9. Out of scope
Không mở rộng khỏi mục tiêu chức năng; không payment/revenue/refund; không thêm role; không POC database; không sửa module/platform khác.

## 10. Definition of Ready
Owner duyệt actor/permission, business flow/state, DB mapping, API contract, UX mapping và acceptance criteria. Nếu thiếu, ghi BLOCKED, không tự giả định.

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

