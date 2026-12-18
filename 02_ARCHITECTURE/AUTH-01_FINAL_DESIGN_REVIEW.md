# AUTH-01 — FINAL DESIGN REVIEW (Bổ Sung Phân Tích & Hoàn Thiện Thiết Kế Authentication)

- **Task ID:** `AUTH-01` (Giai đoạn phân tích & hoàn thiện thiết kế — **CHƯA triển khai `AUTH-02`**)
- **Trạng thái tài liệu:** `PROPOSED / REVIEW_REQUIRED` — chờ Chủ dự án phê duyệt các quyết định mở trước khi mở khóa `AUTH-02`
- **Branch kiểm tra:** `feature/Vuong_backend_auth` (working tree sạch trước khi tạo báo cáo; chưa commit/push)
- **Ngày lập báo cáo:** 2026-12-16
- **Phạm vi thiết kế:** Nền tảng xác thực DPV TOUR gốc (`ASP.NET Core .NET 10 Modular Monolith` + `MongoDB`) phục vụ lát cắt đầu tiên `Register`, `Login`, `Me` (Email + Password) cho 3 vai trò trong phạm vi Mini Web (`ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG`) mà **không làm thu hẹp mô hình 5 vai trò của hệ thống đầy đủ** (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`).
- **Ranh giới loại trừ bắt buộc:** **KHÔNG** sử dụng database POC `DPV_MongoDB_Demo`, **KHÔNG** dùng collection POC `accounts` / `customer_profiles` / `email_otp_challenges` / `refresh_sessions` / `audit_logs` và các script/tài liệu POC cũ làm cơ sở thiết kế.

---

## 1. Các nguồn đã kiểm tra và đường dẫn chính xác

### 1.1. Quản lý dự án, Quy tắc & Quyết định kiến trúc
| Đường dẫn thực tế | Trạng thái hiện tại | Nội dung cốt lõi đã đối chiếu |
|---|---|---|
| `AGENTS.md` | `APPROVED` (Active rule) | Cấu trúc repo chính thức, bảng project references được phép, vị trí đặt class theo layer, lệnh build/test, ranh giới quyền hạn. |
| `00_PROJECT_CONTROL/PROJECT_STATUS.md` | `ACTIVE` (cập nhật 2026-11-28) | Xác nhận 4 solution đã build-verified ở giai đoạn scaffold; MongoDB chưa chạy, business schema & API Master Contract chưa duyệt. |
| `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md` | `DRAFT` | Ngữ cảnh đa nền tảng và một Backend/API tập trung. |
| `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md` | `ACTIVE` | Thứ tự nguồn chuẩn và quy tắc giải quyết mâu thuẫn (không coi file có chữ `FINAL`, script candidate hoặc AI draft là đã duyệt). |
| `00_PROJECT_CONTROL/REPOSITORY_POLICY.md` | `ACTIVE` | Chính sách đặt tài liệu active đúng thư mục, cấm commit secret/build output. |
| `10_AI_WORKFLOW/AI_CONTEXT_MAP.md` | `ACTIVE` | Bản đồ tài liệu bắt buộc đọc cho tác vụ Login/Auth, Role/Permission, MongoDB, API. |
| `10_AI_WORKFLOW/rules/BACKEND_RULES.md` | `ACTIVE` | Ranh giới 4 tầng Backend (`DPV.Domain`, `DPV.Application`, `DPV.Infrastructure`, `DPV_BACKEND`) và 16 module chuẩn. |
| `13_DECISIONS/DECISION_LOG.md` | `ACTIVE` | `ADR-003` (`APPROVED` direction), `ADR-005` (`PROPOSED`), `ADR-006` (`DRAFT`), `ADR-007`–`ADR-010` & `DEC-009` (`APPROVED`). |
| `09_TEAM_MANAGEMENT/TASKS/READY/BE-001__backend-foundation-ready-to-start.md` | `READY FOR ASSIGNMENT` | Phạm vi Backend Foundation; khẳng định `ERROR_RESPONSE_CONVENTION.md` vẫn là `Proposal`. |
| `09_TEAM_MANAGEMENT/TASKS/CATALOG/API-002__authentication-and-authorization-api-contract.md` | `BACKLOG DRAFT` | Yêu cầu hợp đồng Auth gồm lockout, rate limit, permission check, audit. |
| `09_TEAM_MANAGEMENT/TASKS/CATALOG/BE-002__identity-and-account-lifecycle.md` | `BACKLOG DRAFT` | Yêu cầu triển khai hashing, lockout/rate limit, token lifecycle, audit, unit/integration test. |

### 1.2. Kiến trúc, Nghiệp vụ, Bảo mật & API
| Đường dẫn thực tế | Trạng thái hiện tại | Nội dung cốt lõi đã đối chiếu |
|---|---|---|
| `02_ARCHITECTURE/BACKEND_MODULAR_MONOLITH.md` | `PROPOSED` | Tách 4 tầng, transaction chỉ bao quanh nghiệp vụ cần atomicity, controller mỏng. |
| `02_ARCHITECTURE/SECURITY_ARCHITECTURE.md` | `PROPOSED` | HTTPS, secrets qua secret manager, RBAC + permission + ownership + scope, rate limit (`429`/`Retry-After`), audit. |
| `02_BUSINESS/USER_FUNCTION_SPEC.md` | `DRAFT` | Mẫu chuẩn hóa chức năng; chỉ dẫn bản cũ nằm ở `99_ARCHIVE/`. |
| `02_BUSINESS/ROLE_PERMISSION_MATRIX.md` | `REVIEW_REQUIRED / DRAFT` | Phân biệt Role, Permission, Ownership, Department Scope, Resource State. |
| `02_BUSINESS/STATE_TRANSITION_CATALOG.md` | `DRAFT` | Chưa có state machine được phê duyệt (bao gồm cả `TAI_KHOAN`). |
| `02_BUSINESS/BUSINESS_RULES_REGISTER.md` | `DRAFT` | Chưa có rule ID duyệt chính thức (chưa có rule cho `ma_khach_hang`, lockout, password policy). |
| `05_API/API_MASTER_CONTRACT.md` | `DRAFT` | Bảng trống (`API-TBD-001`); chưa có endpoint Auth nào được freeze. |
| `05_API/ERROR_RESPONSE_CONVENTION.md` | `PROPOSAL` | Đề xuất RFC 9457 Problem Details mở rộng (`code`, `traceId`, `errors`); chưa chọn qua ADR. |
| `05_API/API_GOVERNANCE.md` | `ACTIVE` | Contract-first; `/api/v1` chỉ dùng sau khi được duyệt; tách Request/Response DTO khỏi persistence document. |
| `05_API/API_SECURITY_CHECKLIST.md` | `ACTIVE` | Checklist 11 tiêu chí bảo mật API bắt buộc. |
| `06_SECURITY/SECURITY_BASELINE.md` | `BASELINE` | Adaptive password hashing, lockout, rate limit, least privilege, chống BOLA/IDOR, không log credential/token. |
| `06_SECURITY/ROLE_PERMISSION_MATRIX.md` | `UNAPPROVED` | Quy định permission keys ổn định, tách biệt role với ownership/department scope. |
| `14_TRAINING_GUIDES/AUTHENTICATION_AUTHORIZATION.md` | `GUIDE` | Phân biệt Authentication vs Authorization. |

### 1.3. Cơ sở dữ liệu & Cấu hình MongoDB
| Đường dẫn thực tế | Trạng thái hiện tại | Nội dung cốt lõi đã đối chiếu |
|---|---|---|
| `04_DATABASE/README.md` | `REDESIGN REQUIRED` | Khẳng định chưa có business schema được phê duyệt. |
| `04_DATABASE/DATABASE_DECISIONS_REGISTER.md` | `TBD / DRAFT` | `DB-ADR-001`..`DB-ADR-008` (topology, ID, Decimal128, UTC, transaction, naming, soft-delete, audit) đều chưa duyệt. |
| `04_DATABASE/local-dev/compose.yaml` | `LOCAL DEV ONLY` | Image `mongo:8.0`, lệnh `mongod --replSet rs0 --bind_ip_all`, port `127.0.0.1:27017`. |
| `04_DATABASE/local-dev/.env.example` | `LOCAL DEV ONLY` | `DPV_MONGODB_URI=mongodb://localhost:27017/?replicaSet=rs0`, `DPV_MONGODB_DATABASE=dpv_tour_dulich_dev`. |
| `04_DATABASE/MONGODB_LOCAL_DEVELOPMENT.md` | `GUIDE` | Hướng dẫn `rs.initiate({_id:'rs0',...})`; ghi tên DB local dự kiến `dpv_tour_dulich_dev`. |
| `04_DATABASE/MONGODB_SETUP_GUIDE.md` | `GUIDE` | Option A (Docker replica set hỗ trợ transaction) vs Option B (Native Windows standalone chưa có transaction); DB local `dpv_tour_dulich_dev`. |
| `04_DATABASE/Mongodb/README.md` | `CANDIDATE` | Ghi `Database target: DPV_TourDuLich_V2`, trỏ tới script 56 collections. |
| `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` | `CANDIDATE` | Hardcode `DATABASE_NAME = 'dpv_tour_dulich'`; định nghĩa `TAI_KHOAN`, `VAI_TRO`, `QUYEN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO_QUYEN`, `KHACH_HANG`, `NHAT_KY_HE_THONG`, `PHIEN_DANG_NHAP`, `DAT_LAI_MAT_KHAU`, `LICH_SU_VAI_TRO` và 98 indexes. |
| `04_DATABASE/Mysql/schema/DPV_TourDuLich_FINAL_V2.sql` | `CANDIDATE / SQL BASELINE` | Database `DPV_TourDuLich_V2`; `TAI_KHOAN.trang_thai DEFAULT 'HOAT_DONG'`, `KHACH_HANG.ma_khach_hang VARCHAR(50) NOT NULL UNIQUE`. |

### 1.4. Mã nguồn thực tế & Tài liệu phạm vi Mini Web / Legacy tham khảo
| Đường dẫn thực tế | Trạng thái hiện tại | Nội dung cốt lõi đã đối chiếu |
|---|---|---|
| `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx` và 7 file `.csproj` | `BUILD-VERIFIED SCAFFOLD` | Target `net10.0`; `DPV.Infrastructure` đã cài `MongoDB.Driver 3.14.1`; `DPV_BACKEND` có `Microsoft.AspNetCore.OpenApi 10.0.11`; `Domain`/`Application` không có NuGet package. |
| `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/Program.cs`, `appsettings.json`, `appsettings.Development.json`, `Properties/launchSettings.json` | `SCAFFOLD` | Chưa cấu hình MongoDB, JWT, CORS, Middleware lỗi hay Controller nghiệp vụ. |
| `03_SOURCE_CODE/DPV.Backend/tests/DPV.ArchitectureTests/LayerDependencyTests.cs` | `ACTIVE TEST` | Kiểm tra tự động ranh giới project reference & cấm `MongoDB.*` trong `Domain`/`Application`. |
| `03_SOURCE_CODE/DPV.Backend/README.md` & `DPV.Infrastructure/Persistence/MongoDB/README.md` | `OUTDATED DOC` | Ghi "chưa cài `MongoDB.Driver`" (lệch với `DPV.Infrastructure.csproj` thực tế). |
| `03_SOURCE_CODE/DPV.Web/features/auth/{types/auth.types.ts, services/auth.validation.ts, components/RegisterScreen.tsx, components/LoginScreen.tsx}` | `UI TEMPLATE (MOCK)` | Form Web đăng ký thu thập `fullName`, `email`, `phone`, `password` (không có `username`); interface tham chiếu ghi `hoTen`/`matKhau`/`soDienThoai` và route `/api/auth/*`. |
| `03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP/{Models/Auth/DesktopAuthModels.cs, Services/AdminDemoDataService.cs, Models/AdminDemoModels.cs}` | `UI TEMPLATE (MOCK)` | Admin Desktop dùng mock `Username` riêng và `StatusCode = HOAT_DONG / DA_KHOA`; Auth Desktop chặn `KHACH_HANG`/`HDV`. |
| `07_UI_UX/SHARED_AUTH_AND_COMPONENTS.md` | `TEMPLATE / NEEDS_REVIEW` | Ghi nhận phân luồng nền tảng Web vs Desktop và danh sách API tham chiếu `/api/auth/*`. |
| `15_MONGODB_DEMO/00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md`, `COMMON/02_AUTH_AND_SECURITY.md`, `COMMON/03_ROLE_PERMISSION_MATRIX.md`, `CUSTOMER/FUNCTIONS/CUS-01_MINI_WEB_SPEC.md`, `CUS-02_MINI_WEB_SPEC.md` | `WORKING BLUEPRINT / REVIEW_REQUIRED` | Chỉ dùng để đối chiếu phạm vi Mini Web Phase 1 (Email + Password, không OTP/refresh/reset ở Phase 1, bám dự án chính, **không** dùng POC cũ). |
| `99_ARCHIVE/legacy-source-docs/{04_DPV_TourDuLich_USER_FUNCTION_SPEC_FINAL.md, 05_DPV_TourDuLich_FLOW_STATE_SPEC_FINAL.md, 06_DPV_TourDuLich_QA_PERMISSION_API_CONTRACT_FINAL.md}` | `LEGACY / UNAPPROVED` | Tham khảo lịch sử: Register transaction (`TAI_KHOAN` + `KHACH_HANG` + `TAI_KHOAN_VAI_TRO`), chuỗi authorization 10 bước, bảng route `/api/auth/*`. |

---

## 2. Những quyết định ĐÃ ĐƯỢC PHÊ DUYỆT (`APPROVED`)

1. **Nền tảng công nghệ & tên project (`ADR-007`, `ADR-009`):** Backend là ASP.NET Core `.NET 10` tại `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`, giữ nguyên tên `DPV_BACKEND`, `DPV.Application`, `DPV.Domain`, `DPV.Infrastructure`, `tests/DPV.{UnitTests,IntegrationTests,ArchitectureTests}`.
2. **Định hướng Database (`ADR-003`):** Dùng MongoDB, thiết kế từ nghiệp vụ đã duyệt; không tự động coi schema cũ 44 collections là mặc định; client (Web/Desktop/Mobile) tuyệt đối không kết nối trực tiếp MongoDB.
3. **Cấu trúc phân tầng & vị trí file (`ADR-008`, `ADR-009`, `ADR-010`, `DEC-009`):**
   - `DPV.Domain`: không tham chiếu project nào khác và không tham chiếu `MongoDB.*`.
   - `DPV.Application`: chỉ tham chiếu `DPV.Domain`, không tham chiếu `DPV.Infrastructure`, `DPV_BACKEND` hay `MongoDB.Driver`. Đặt `Commands/`, `Queries/`, `DTOs/`, `Validators/` trong `Features/<Module>/` (giữ nguyên tên module `Identity`, `Users`, `RolesAndPermissions`). Thành phần dùng chung đặt tại `Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/`.
   - `DPV.Infrastructure`: tham chiếu `DPV.Application` và `DPV.Domain`; đặt MongoDB tại `Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}/`.
   - `DPV_BACKEND`: đặt HTTP Request/Response tại `Contracts/<Module>/{Requests,Responses}/` (tách biệt hoàn toàn khỏi `DPV.Application`), dùng chung tại `Common/`, `Middleware/`, `Configuration/`, `Extensions/`.
4. **Ranh giới bảo mật chung (`AGENTS.md`, `06_SECURITY/SECURITY_BASELINE.md`):** Không lưu/log plaintext password, secret, token; không commit secret/connection string thật vào Git; không tin role/account ID do client gửi.

---

## 3. Những quyết định CÓ CĂN CỨ nhưng CHƯA ĐƯỢC PHÊ DUYỆT (`CANDIDATE / DRAFT / PROPOSED`)

1. **Kiến trúc Backend Modular Monolith (`ADR-005`):** Đang là `PROPOSED (active baseline)` trong `DECISION_LOG.md`, đã có scaffold và `LayerDependencyTests`, chưa ký duyệt chính thức.
2. **MongoDB Deployment & Topology (`ADR-006`, `DB-ADR-001`):** `compose.yaml` local chạy `mongo:8.0` single-node replica set `rs0`, nhưng topology dev/staging/production chính thức còn `DRAFT / TBD`.
3. **Schema 56 Collections MongoDB (`04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js`):** Là `CANDIDATE` map 1-1 từ SQL V2 (gồm `TAI_KHOAN`, `VAI_TRO`, `QUYEN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO_QUYEN`, `KHACH_HANG`, `NHAT_KY_HE_THONG`, `PHIEN_DANG_NHAP`, `DAT_LAI_MAT_KHAU`, `LICH_SU_VAI_TRO`), chưa được đánh dấu `APPROVED` tại `04_DATABASE/README.md` hay `DECISION_LOG.md`.
4. **Tài liệu phạm vi Mini Web Phase 1 (`15_MONGODB_DEMO/00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md`, `CUS-01/CUS-02_MINI_WEB_SPEC.md`):** Working blueprint (`REVIEW_REQUIRED`) xác định Phase 1 dùng Email + Password, public register chỉ gán `KHACH_HANG`, chưa triển khai OTP/refresh/forgot-reset, không giả lập `email_da_xac_thuc = true`, cho phép đăng nhập khi `email_da_xac_thuc = false`.
5. **Định dạng Error Response (`05_API/ERROR_RESPONSE_CONVENTION.md`):** `PROPOSAL` theo RFC 9457 Problem Details mở rộng (`type`, `title`, `status`, `code`, `traceId`, `errors`); `BE-001` nhấn mạnh chưa được chốt thành ADR.
6. **Các quy ước dữ liệu trong `04_DATABASE/DATABASE_DECISIONS_REGISTER.md`:** `DB-ADR-002` (ObjectId vs UUID — `TBD`), `DB-ADR-003` (`Decimal128` — `DRAFT`), `DB-ADR-004` (UTC Date — `DRAFT`), `DB-ADR-005` (Transaction boundary — `DRAFT`), `DB-ADR-006` (Naming `snake_case` vs `camelCase` — `TBD`), `DB-ADR-008` (Audit — `TBD`).
7. **Package `MongoDB.Driver 3.14.1`:** Đã tồn tại thực tế trong `DPV.Infrastructure.csproj`, nhưng chưa có ADR/bản ghi duyệt package chính thức và tài liệu README chưa cập nhật đồng bộ.

---

## 4. Những điểm CÒN MÂU THUẪN (`CONFLICTS`)

| Mã mâu thuẫn | Nguồn A | Nguồn B | Tác động tới `AUTH-02` |
|---|---|---|---|
| **CF-01: Tên MongoDB Database** | `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (line 45): `dpv_tour_dulich` | `04_DATABASE/Mongodb/README.md` (line 5): `DPV_TourDuLich_V2`; `04_DATABASE/local-dev/.env.example` (line 4) & `MONGODB_LOCAL_DEVELOPMENT.md`: `dpv_tour_dulich_dev`; `DPV_BACKEND/appsettings*.json`: chưa có | Không thể cấu hình `MongoDbSettings:DatabaseName` chính thức nếu chưa chốt tên DB đích cho môi trường dev và quy ước theo môi trường. |
| **CF-02: Trạng thái cài đặt `MongoDB.Driver`** | `03_SOURCE_CODE/DPV.Backend/DPV.Infrastructure/DPV.Infrastructure.csproj`: đã cài `MongoDB.Driver 3.14.1` | `03_SOURCE_CODE/DPV.Backend/README.md` (line 57) & `DPV.Infrastructure/Persistence/MongoDB/README.md` (line 3): ghi "chưa cài `MongoDB.Driver`" | Gây hiểu nhầm cho thành viên mới về việc đã có driver hay chưa. |
| **CF-03: Field khóa tài khoản giữa SQL V2 và MongoDB V2** | `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (lines 118–119): `TAI_KHOAN` có thêm `email_da_xac_thuc`, `so_dien_thoai`, `so_lan_dang_nhap_that_bai`, `khoa_den` | `DPV_TourDuLich_FINAL_V2.sql` (lines 20–31): bảng `TAI_KHOAN` **không có** 4 cột trên | Cần chốt schema MongoDB V2 là nguồn chuẩn cho 4 field này trước khi thiết kế `TaiKhoanDocument` và cơ chế lockout. |
| **CF-04: Tên field & Route Auth giữa FE Web Template và API Governance** | `DPV.Web/features/auth/types/auth.types.ts`: route `/api/auth/*`, payload tham chiếu tiếng Việt (`hoTen`, `matKhau`, `soDienThoai`); `RegisterScreen.tsx` state tiếng Anh (`fullName`, `password`, `phone`) | `05_API/API_GOVERNANCE.md`: đề xuất `/api/v1` sau khi duyệt; `05_API/API_MASTER_CONTRACT.md`: đang trống (`TBD`) | Nếu không chốt trước quy ước route và naming JSON (English camelCase vs Vietnamese camelCase), FE và BE sẽ lệch contract. |
| **CF-05: Luồng OTP khi Đăng ký giữa Web UI Template và Mini Web Phase 1** | `RegisterScreen.tsx` & `07_UI_UX/SHARED_AUTH_AND_COMPONENTS.md`: sau khi đăng ký sẽ chuyển sang `/auth/verify-email` (nhập Email OTP) | `15_MONGODB_DEMO/00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md` (line 73–75) & `CUS-01_MINI_WEB_SPEC.md`: Phase 1 **không triển khai OTP**, lưu `email_da_xac_thuc = false` và cho phép đăng nhập ngay | Cần xác nhận luồng UX sau khi `POST .../register` thành công ở Phase 1 (chuyển thẳng sang đăng nhập hay trả access token). |
| **CF-06: Nền tảng đăng nhập của `ADMIN` & `QUAN_LY_TONG`** | `07_UI_UX/SHARED_AUTH_AND_COMPONENTS.md` & `LoginScreen.tsx`: Web chặn `ADMIN` và `QUAN_LY_TONG` (hướng dẫn mở WPF Desktop) | `15_MONGODB_DEMO/00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md`: phạm vi Mini Web gồm 3 role `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG` trên Next.js Web | Cần xác nhận `POST .../login` Backend cấp JWT bình thường cho cả 3 role (không chặn theo client Web) và điều chỉnh hành vi Web UI trong phạm vi Mini Web khi tích hợp FE. |
| **CF-07: Giá trị `TAI_KHOAN.trang_thai` giữa Schema và Desktop Mock** | SQL V2: chỉ có `DEFAULT 'HOAT_DONG'`; MongoDB V2: `trang_thai: string` (không có enum validator) | Desktop Admin Mock (`AdminDemoModels.cs`, `CommonConverters.cs`): dùng `HOAT_DONG`, `DA_KHOA` (còn có `ACTIVE`/`LOCKED`) | Chưa có tập giá trị trạng thái tài khoản được phê duyệt (`HOAT_DONG`, `BI_KHOA` hay `DA_KHOA`, `NGUNG_HOAT_DONG`/`VO_HIEU_HOA`). |
| **CF-08: Nguồn `QUYEN` và `VAI_TRO_QUYEN`** | `06_SECURITY/ROLE_PERMISSION_MATRIX.md` & `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`: yêu cầu phân quyền chi tiết theo permission | `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (lines 543–544): chủ đích **không seed** `QUYEN` và `VAI_TRO_QUYEN` | Ở `AUTH-02`, `QUYEN` trong DB sẽ rỗng cho đến khi ma trận quyền được phê duyệt; cần thiết kế cấu trúc sẵn sàng đọc `permissions[]` nhưng chưa hard-code permission key chưa duyệt. |

---

## 5. Phân tích chi tiết 5 vấn đề chờ xác nhận & 4 nội dung bổ sung (kèm bảng so sánh phương án)

### 5.1. Tên MongoDB Database (Mục 2.1)

**Hiện trạng kiểm chứng:** Chưa có tên database nào được ghi nhận `APPROVED` trong `13_DECISIONS/DECISION_LOG.md`. Trong `DPV_BACKEND/appsettings.json` và `appsettings.Development.json` hoàn toàn chưa có cấu hình MongoDB.

| Phương án | Tên Database | Nguồn xuất hiện trong repo | Ưu điểm | Nhược điểm / Rủi ro |
|---|---|---|---|---|
| **DB-Opt 1** | `dpv_tour_dulich` (dev/chuẩn) — hoặc tách theo biến môi trường (`dpv_tour_dulich_dev` / `dpv_tour_dulich_test`) | `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (line 45) | Khớp trực tiếp với script khởi tạo 56 collections hiện có; nhất quán `snake_case` chữ thường (tránh lỗi phân biệt hoa-thường giữa Linux/Windows MongoDB). | Lệch với `04_DATABASE/Mongodb/README.md` (`DPV_TourDuLich_V2`) và `.env.example` (`dpv_tour_dulich_dev`); nếu không tách hậu tố `_test` dễ ghi đè dữ liệu dev khi chạy Integration Test. |
| **DB-Opt 2** | `dpv_tour_dulich_dev` cho Local Dev, `dpv_tour_dulich_test` cho Integration Test, `dpv_tour_dulich` cho Staging/Prod (đọc từ cấu hình môi trường) | `04_DATABASE/local-dev/.env.example`, `MONGODB_LOCAL_DEVELOPMENT.md`, `MONGODB_SETUP_GUIDE.md` | An toàn nhất về tách biệt môi trường; tuân thủ hướng dẫn local dev hiện có; Integration Test không đụng dữ liệu dev. | Cần chủ dự án xác nhận có đồng bộ lại `DATABASE_NAME` trong script 56 collections (hoặc truyền biến môi trường vào script) ở bước DB sau này. |
| **DB-Opt 3** | `DPV_TourDuLich_V2` | `04_DATABASE/Mongodb/README.md` (line 5), `DPV_TourDuLich_FINAL_V2.sql` (line 9) | Khớp tên ghi trong README MongoDB và file SQL V2. | Mang hậu tố phiên bản `_V2` (dễ lỗi thời khi nâng cấp); chữ hoa/thường dễ gây lỗi gõ nhầm trên MongoDB (MongoDB phân biệt hoa-thường tên DB); lệch với chính script `.js` đang hardcode `dpv_tour_dulich`. |

> **Trạng thái:** **CHỜ CHỦ DỰ ÁN CHỌN** (`DEC-AUTH-01`). Không tự chọn mặc định trong code.

---

### 5.2. Username — Đánh giá phương án `ten_dang_nhap = email` đã chuẩn hóa (Mục 2.2)

**Bối cảnh kỹ thuật:**
- Trong `TAI_KHOAN` (cả MongoDB V2 và SQL V2), `ten_dang_nhap` là trường **bắt buộc** và có unique index riêng `uq_tai_khoan_ten_dang_nhap`, đồng thời `email` là trường **bắt buộc** và có unique index riêng `uq_tai_khoan_email`.
- Giao diện Web `RegisterScreen.tsx` và `LoginScreen.tsx` **không có trường `ten_dang_nhap`**, người dùng chỉ nhập `email`.
- Giao diện Admin Desktop (`AdminDemoDataService.cs`) minh họa tài khoản nội bộ có `Username` riêng kiểu handle (`hoangkhoa.admin`, `lelan.manager`).

**Phân tích tác động của phương án `ten_dang_nhap = normalizedEmail` (`email.Trim().ToLowerInvariant()`):**
1. **Unique Index (`uq_tai_khoan_ten_dang_nhap` & `uq_tai_khoan_email`):**
   - Với đăng ký công khai (`KHACH_HANG`), khi gán đồng bộ `email = normalizedEmail` và `ten_dang_nhap = normalizedEmail`, hai unique index luôn thống nhất và không tự xung đột.
   - **Rủi ro Case-Sensitivity:** Script 56 collections hiện tại định nghĩa `{ email: 1 }` và `{ ten_dang_nhap: 1 }` **không có collation case-insensitive**. Do đó, Backend **BẮT BUỘC** chuẩn hóa `Trim().ToLowerInvariant()` cho cả `email` và `ten_dang_nhap` ở mọi thao tác ghi và truy vấn (Register, Login, Admin Create Account).
   - **Rủi ro khi đổi Email về sau:** Nếu khách hàng được phép đổi email trong tương lai, phải có chính sách rõ ràng: hoặc cập nhật đồng thời `ten_dang_nhap = newNormalizedEmail` trong cùng một lệnh cập nhật (giữ đồng bộ), hoặc khóa `ten_dang_nhap` (nhưng sẽ chặn người khác đăng ký lại bằng email cũ).
   - **Rủi ro va chạm không gian tên với tài khoản nội bộ:** Nếu `ADMIN` tạo tài khoản nội bộ bằng `ten_dang_nhap` tùy chỉnh, cần quy tắc validation cấm ký tự `@` trong username nội bộ dạng handle (hoặc cũng chuẩn hóa theo email) để đảm bảo handle nội bộ không bao giờ trùng với email của khách hàng.
2. **Ảnh hưởng tới các module khác:**
   - `Identity`: Login hỗ trợ tìm theo `email` chuẩn hóa (nếu sau này cho login bằng `ten_dang_nhap` cho nội bộ thì có thể mở rộng trường `identifier` mà không vỡ DB).
   - `Users` / `Admin`: Hiển thị cột `ten_dang_nhap` trong danh sách tài khoản bình thường; với `KHACH_HANG` sẽ hiển thị chính email đã chuẩn hóa.
   - `NHAT_KY_HE_THONG`: Ghi theo `tai_khoan_id` (ObjectId), không phụ thuộc vào `ten_dang_nhap`, nên không bị ảnh hưởng khi đổi email.

| Phương án | Mô tả | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **USR-Opt 1** | **Mặc định `ten_dang_nhap = normalizedEmail`** cho public registration `KHACH_HANG` (tài khoản nội bộ do Admin cấp vẫn có thể dùng handle không chứa `@` hoặc email) | Khớp 100% UI `RegisterScreen.tsx` hiện có (không phải sửa form thêm ô username); thỏa mãn ngay validator `required: ['ten_dang_nhap']` & unique index của `TAI_KHOAN`; UX đăng ký gọn nhẹ. | Phải có quy ước đồng bộ khi triển khai tính năng đổi email sau này; cần chuẩn hóa lowercase nhất quán ở Backend. |
| **USR-Opt 2** | Yêu cầu khách hàng tự nhập thêm trường `ten_dang_nhap` riêng khi đăng ký | Tách biệt hoàn toàn định danh đăng nhập và email; đổi email không ảnh hưởng `ten_dang_nhap`. | Phải sửa UI `RegisterScreen.tsx`, validation Web/Mobile và thêm friction cho khách hàng du lịch. |
| **USR-Opt 3** | Tự sinh mã kỹ thuật cho `ten_dang_nhap` (VD: `u_<random>`) | Không cần sửa UI; đổi email không đụng `ten_dang_nhap`. | Khó hiểu khi hiển thị trên màn hình Admin quản lý tài khoản; người dùng không thể nhớ để đăng nhập bằng username. |

---

### 5.3. Account Status — `TAI_KHOAN.trang_thai` (Mục 2.3)

**Tổng hợp toàn bộ giá trị `trang_thai` tìm thấy trong dự án (loại trừ POC cũ `15_MONGODB_DEMO/scripts/01_init_demo.js`):**

| Giá trị | Nguồn tìm thấy | Phân loại trạng thái nguồn | Ý nghĩa thực tế |
|---|---|---|---|
| `HOAT_DONG` | `04_DATABASE/Mysql/schema/DPV_TourDuLich_FINAL_V2.sql` (line 25, `DEFAULT 'HOAT_DONG'`); Desktop UI Template (`AdminDemoModels.cs`, `AdminDemoDataService.cs`, `CommonConverters.cs`) | **Có căn cứ trong SQL baseline (CANDIDATE)** — **CHƯA APPROVED** trong `STATE_TRANSITION_CATALOG.md` | Tài khoản hoạt động bình thường, được phép đăng nhập. |
| `DA_KHOA` | Desktop UI Template (`AdminDemoDataService.cs`, `CommonConverters.cs`, `DepartmentHeadDemoModels.cs`) | **Chỉ là UI Mock Template** — không có trong SQL/MongoDB schema | Tài khoản bị khóa hành chính bởi Admin. |
| `BI_KHOA` / `TAM_KHOA` / `NGUNG_HOAT_DONG` / `VO_HIEU_HOA` / `CHO_XAC_THUC` | **Không tồn tại** trong bất kỳ file schema, business spec hay backend code gốc nào | **Chưa từng được định nghĩa** | Chỉ là các ứng viên ngôn ngữ tiếng Việt thường dùng, cần chủ dự án xác nhận tên mã chính thức. |
| `ACTIVE` / `LOCKED` | `CommonConverters.cs` (alias màu hiển thị), không phải chuẩn `TAI_KHOAN` trong SQL V2 | **Alias UI hiển thị** | Không đồng bộ ngôn ngữ với toàn bộ enum tiếng Việt không dấu của schema 56 collections (`TOUR`, `DOT_KHOI_HANH`, `BOOKING` đều dùng tiếng Việt không dấu `UPPER_SNAKE_CASE`). |

> **Phát hiện quan trọng:** Trong `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (lines 115–116), `TAI_KHOAN.trang_thai` hiện chỉ khai báo `T.s` (string bất kỳ, chưa có `enum`). Ngoài ra, `TAI_KHOAN` đã có riêng trường `email_da_xac_thuc: bool | null` và `khoa_den: Date | null`.

| Phương án | Tập giá trị đề xuất để Chủ dự án duyệt | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **ST-Opt 1** | `HOAT_DONG`, `DA_KHOA`, `NGUNG_HOAT_DONG` *(kết hợp trường `email_da_xac_thuc` cho xác minh email và `khoa_den` cho khóa tạm tự động)* | Khớp 100% quy ước `UPPER_SNAKE_CASE` tiếng Việt của toàn bộ schema 56 collections (`HOAT_DONG` từ SQL V2, `DA_KHOA` khớp Desktop Admin UI); tách sạch 3 khái niệm: trạng thái vòng đời (`trang_thai`), khóa tạm brute-force (`khoa_den`), và xác minh email (`email_da_xac_thuc`). | Khi sang Phase 2 có OTP đăng ký, phải kiểm tra thêm điều kiện `email_da_xac_thuc == true` nếu yêu cầu chặn đăng nhập trước khi verify. |
| **ST-Opt 2** | `CHO_XAC_THUC`, `HOAT_DONG`, `DA_KHOA`, `NGUNG_HOAT_DONG` | Thể hiện rõ tài khoản chưa xác minh email ngay trên cột `trang_thai`. | **Mâu thuẫn với Phase 1 Mini Web** nếu Phase 1 cho phép đăng nhập khi `email_da_xac_thuc = false` (vì khi đó `CHO_XAC_THUC` lại phải cho login, gây nhầm lẫn ngữ nghĩa). |
| **ST-Opt 3** | `HOAT_DONG`, `BI_KHOA`, `VO_HIEU_HOA` | Ngữ nghĩa tiếng Việt tự nhiên. | Khác với `DA_KHOA` đang dùng trong Desktop Admin/DepartmentHead UI Templates (sẽ phải cập nhật lại FE sau). |

> **Trạng thái:** **KHÔNG tự tạo enum mới**; chờ chủ dự án phê duyệt bộ giá trị chính thức (`DEC-AUTH-03`).

---

### 5.4. Customer Code — `KHACH_HANG.ma_khach_hang` (Mục 2.4)

**Kết quả rà soát toàn bộ dự án:**
- `KHACH_HANG.ma_khach_hang` xuất hiện trong `DPV_TourDuLich_FINAL_V2.sql` (`VARCHAR(50) NOT NULL`, `UNIQUE uq_kh_ma`) và `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (`required`, `T.s`, unique index `uq_khach_hang_ma`).
- **Chưa có bất kỳ tài liệu nghiệp vụ, ADR hay source code nào quy định định dạng hoặc thuật toán sinh `ma_khach_hang`.**

| Phương án | Mẫu định dạng minh họa | Độ dài (≤ 50) | Cần collection mới? | An toàn đồng thời (Concurrency) | Chống đoán quy mô khách (Anti-enumeration) | Ưu / Nhược điểm |
|---|---|---|---|---|---|---|
| **CUST-Opt 1: Prefix + Ngày UTC + Random Crockford Base32/Hex** | `KH-20261216-7K9M2P4X` | 20 ký tự | Không | Rất cao (40-bit random/ngày + retry tối đa 3 lần nếu trúng unique index) | Tốt (không lộ tổng số khách hàng) | **Ưu:** Gọn, dễ đọc qua điện thoại/hỗ trợ CSKH, không cần collection phụ, không nghẽn ghi.<br>**Nhược:** Không tăng tuần tự 1, 2, 3. |
| **CUST-Opt 2: Prefix + ULID / Guid chuẩn hóa** | `KH-01JF8X2M9Q4R7T1V8W3Y5Z6B` | 29 ký tự | Không | Tuyệt đối (~0% đụng độ, không cần DB round-trip) | Rất tốt | **Ưu:** Sắp xếp được theo thời gian tạo, không cần retry.<br>**Nhược:** Hơi dài nếu khách đọc qua điện thoại. |
| **CUST-Opt 3: Sequence tăng dần (`KH-000001` hoặc `KH-2026-000001`)** | `KH-000001` | 9–14 ký tự | **CÓ** (cần thêm collection `COUNTERS` hoặc tương đương) | Tốt nếu dùng `findOneAndUpdate($inc)` ngoài transaction (nếu đặt trong transaction sẽ khóa tài liệu counter gây nghẽn!) | Kém (lộ tổng số khách đăng ký cho đối thủ) | **Ưu:** Quen thuộc với doanh nghiệp truyền thống.<br>**Nhược:** Phải duyệt bổ sung collection mới vào schema; tạo điểm nghẽn tranh chấp ghi nếu đặt trong transaction; có thể bị hổng số thứ tự nếu rollback. |
| **CUST-Opt 4: Dẫn xuất từ `KHACH_HANG._id` (ObjectId hex)** | `KH-675f1a2b3c4d5e6f7a8b9c0d` | 27 ký tự | Không | Tuyệt đối (100% unique do ObjectId đã unique) | Trung bình (lộ 4-byte timestamp giây tạo record) | **Ưu:** 0 chi phí sinh mã, luôn khớp `_id`.<br>**Nhược:** Chuỗi hex 24 ký tự kém thân thiện với người dùng cuối. |

> **Trạng thái:** **CHỜ CHỦ DỰ ÁN CHỌN** (`DEC-AUTH-04`). Không tự chọn thuật toán sinh mã.

---

### 5.5. Packages và API Contract (Mục 2.5)

#### A. Hiện trạng Dependencies thực tế (`.NET 10` — `net10.0`, máy local cài SDK `11.0.100`)
| Project | TargetFramework | Project References hiện có | NuGet Packages hiện có | Ghi chú tuân thủ `LayerDependencyTests` |
|---|---|---|---|---|
| `DPV.Domain` | `net10.0` | *(Không)* | *(Không)* | Bắt buộc giữ 0 package MongoDB/ASP.NET. |
| `DPV.Application` | `net10.0` | `DPV.Domain` | *(Không)* | Cấm `MongoDB.Driver`, cấm tham chiếu Infrastructure/API. |
| `DPV.Infrastructure` | `net10.0` | `DPV.Application`, `DPV.Domain` | `MongoDB.Driver` `3.14.1` | Cấm tham chiếu `DPV_BACKEND`. |
| `DPV_BACKEND` | `net10.0` | `DPV.Application`, `DPV.Infrastructure` | `Microsoft.AspNetCore.OpenApi` `10.0.11` | Điểm composition root & HTTP pipeline. |
| `tests/DPV.UnitTests` | `net10.0` | `DPV.Domain`, `DPV.Application` | `xunit 2.9.3`, `xunit.runner.visualstudio 3.1.4`, `Microsoft.NET.Test.Sdk 17.14.1`, `coverlet.collector 6.0.4` | Không tham chiếu Infrastructure/API. |
| `tests/DPV.IntegrationTests` | `net10.0` | `DPV_BACKEND`, `DPV.Application`, `DPV.Infrastructure`, `DPV.Domain` | *(Giống UnitTests)* | Chưa có `Microsoft.AspNetCore.Mvc.Testing`. |
| `tests/DPV.ArchitectureTests` | `net10.0` | *(Cả 4 project chính)* | *(Giống UnitTests)* | 5/5 test hiện đang bảo vệ ranh giới kiến trúc. |

#### B. Đánh giá Packages đề xuất bổ sung cho `AUTH-02` (Chưa cài — cần duyệt theo `AGENTS.md` mục 6)
| Hạng mục | Package đề xuất (tương thích `.NET 10`) | Project đích | Lý do kỹ thuật | Phương án thay thế |
|---|---|---|---|---|
| **1. Xác thực JWT Bearer (bắt buộc)** | `Microsoft.AspNetCore.Authentication.JwtBearer` (`10.0.x`, đồng bộ patch `10.0.11` với `OpenApi`) | `DPV_BACKEND` | Bắt buộc để ASP.NET Core xác thực chữ ký, `iss`, `aud`, `exp`, thuật toán JWT và tạo `ClaimsPrincipal` cho `[Authorize]`. | Không nên tự viết middleware parse JWT thủ công (rủi ro bảo mật nghiêm trọng). |
| **2. Phát hành JWT ở tầng Infrastructure (bắt buộc)** | `System.IdentityModel.Tokens.Jwt` (`8.x`) hoặc `Microsoft.IdentityModel.JsonWebTokens` (`8.x`) | `DPV.Infrastructure` | `DPV.Infrastructure` triển khai `IJwtTokenGenerator` mà **không** được tham chiếu `DPV_BACKEND` (bị cấm bởi `LayerDependencyTests`). | Khớp hoàn toàn phiên bản `Microsoft.IdentityModel.*` mà `JwtBearer 10.0.x` kéo theo để tránh xung đột assembly. |
| **3. Adaptive Password Hashing (bắt buộc — chọn 1)** | **Opt P1:** `Microsoft.Extensions.Identity.Core` (`10.0.x` — `PasswordHasher<T>` dùng PBKDF2-HMAC-SHA512, 100k+ vòng lặp)<br>**Opt P2:** `BCrypt.Net-Next` (`4.x`)<br>**Opt P3:** `Konscious.Security.Cryptography.Argon2` (Argon2id) | `DPV.Infrastructure` | Đáp ứng yêu cầu adaptive hashing của `SECURITY_BASELINE.md` và tách biệt qua `IPasswordHasher` ở `DPV.Application`. | **Opt P1** ít rủi ro phụ thuộc nhất (chính chủ Microsoft, hỗ trợ `.NET 10` ngay lập tức, không giới hạn 72-byte như BCrypt); **Opt P2** khớp từ khóa BCrypt trong legacy doc nhưng phải giới hạn độ dài hoặc bật `EnhancedHashPassword`; **Opt P3** mạnh nhất theo OWASP nhưng là package bên thứ ba cần review bảo trì. |
| **4. Options/Config Binding ở Infrastructure (bắt buộc nếu dùng `IOptions<T>`)** | `Microsoft.Extensions.Options.ConfigurationExtensions` (`10.0.x`) + `Microsoft.Extensions.Options.DataAnnotations` (`10.0.x`) | `DPV.Infrastructure` | Cho phép `DependencyInjection/InfrastructureServiceRegistration.cs` bind & `ValidateOnStart()` cho `MongoDbOptions`, `JwtOptions`, `LockoutOptions` mà không phụ thuộc `Microsoft.AspNetCore.App`. | Hoặc chỉ bind Options ở `DPV_BACKEND` và truyền POCO settings vào extension Infrastructure (giảm thêm 1 package). |
| **5. Request/Command Validation (tùy chọn — chọn 1)** | **Opt V1:** Dùng thuần C# / `System.ComponentModel.DataAnnotations` (0 package mới)<br>**Opt V2:** `FluentValidation` (`11.x`/`12.x`) | `DPV.Application` | `DPV.Application/Features/Identity/Validators/` cần thực thi validation input độc lập tầng HTTP. | **Opt V1** không tăng dependency; **Opt V2** sạch hơn khi mở rộng 16 module và test validator tách biệt dễ dàng. |
| **6. HTTP Integration Testing (khuyến nghị)** | `Microsoft.AspNetCore.Mvc.Testing` (`10.0.x`) | `tests/DPV.IntegrationTests` | Cho phép viết Integration Test end-to-end `WebApplicationFactory<Program>` kiểm thử HTTP status, JWT middleware, `401`/`403`, error envelope. | Không có thì chỉ test được ở mức Unit Test Handler, thiếu bằng chứng HTTP pipeline. |

#### C. Đối chiếu API Master Contract & Error Response Convention
- `05_API/API_MASTER_CONTRACT.md` hiện trống (`DRAFT`), chưa có endpoint nào được freeze.
- `05_API/ERROR_RESPONSE_CONVENTION.md` hiện là `PROPOSAL` (RFC 9457 Problem Details + `code`, `traceId`, `errors`).
- Bảng so sánh 3 quyết định chuẩn hóa API cần chốt trước `AUTH-02`:

| Vấn đề API | Phương án 1 | Phương án 2 | Nhận xét |
|---|---|---|---|
| **Route prefix** | `/api/v1/auth/{register,login,me}` | `/api/auth/{register,login,me}` | Opt 1 theo `API_GOVERNANCE.md` (dễ versioning không breaking); Opt 2 khớp nguyên trạng `auth.types.ts` & `SHARED_AUTH_AND_COMPONENTS.md`. |
| **JSON property naming** | English `camelCase` (`fullName`, `email`, `phone`, `password`, `accessToken`) | Vietnamese `camelCase` (`hoTen`, `email`, `soDienThoai`, `matKhau`) | Opt 1 đồng nhất với `RegisterScreen.tsx` state, chuẩn OpenAPI/ASP.NET Core quốc tế và `ERROR_RESPONSE_CONVENTION.md`; Opt 2 khớp `RegisterApiRequestRef` mock cũ nhưng dễ gây lẫn lộn với `accessToken`/`expiresAt`/`traceId` tiếng Anh. |
| **Response envelope** | Thành công trả DTO trực tiếp (hoặc `ApiResponse<T>` có `{ data, traceId, timestamp }`) + Lỗi chuẩn **RFC 9457 Problem Details** mở rộng (`code`, `traceId`, `errors`) | Bọc mọi response thành công và lỗi chung vào `{ success, data, error }` | `DPV_BACKEND/Common/` (ADR-010) được tạo sẵn cho `ApiResponse`/`ApiError`, còn `ERROR_RESPONSE_CONVENTION.md` gợi ý RFC 9457. Cần 1 ADR duy nhất chọn 1 kiểu nhất quán toàn API (không trộn lẫn giữa các controller). |

---

### 5.6. Bổ sung 1 — MongoDB Transaction & Tính nhất quán khi đăng ký (Mục 3.1)

#### Xác minh khả năng hỗ trợ Transaction của deployment hiện tại
1. **Docker Local Dev (`04_DATABASE/local-dev/compose.yaml`):**
   - Dùng `mongo:8.0` với `command: ["mongod", "--replSet", "rs0", "--bind_ip_all"]`.
   - **Kết luận:** **CÓ hỗ trợ Multi-Document ACID Transaction** *sau khi* đã chạy lệnh khởi tạo replica set `rs.initiate({_id:'rs0', members:[{_id:0, host:'localhost:27017'}]})` (theo `04_DATABASE/MONGODB_LOCAL_DEVELOPMENT.md`) và ứng dụng kết nối với `?replicaSet=rs0`.
2. **Native Windows Service (`04_DATABASE/MONGODB_SETUP_GUIDE.md` — Option B):**
   - Mặc định chạy **standalone** → **KHÔNG hỗ trợ multi-document transaction** (`Transaction numbers are only allowed on a replica set member or mongos`), trừ khi người dùng cấu hình `replication.replSetName` trong `mongod.cfg` và chạy `rs.initiate()`.
3. **Staging / Production (`ADR-006`, `DB-ADR-001`):**
   - Chưa chốt topology chính thức (Atlas / self-hosted replica set) — nhưng MongoDB Atlas và mọi production cluster chuẩn đều là Replica Set (hỗ trợ transaction).

#### Yêu cầu nhất quán khi thực hiện `Register`
Khi đăng ký khách hàng công khai, hệ thống phải tạo/liên kết đồng thời 3 bản ghi trên 3 collection (kèm đọc `VAI_TRO`):
1. Đọc `VAI_TRO` với `ma_vai_tro = "KHACH_HANG"` (lấy `vai_tro_id`).
2. Ghi `TAI_KHOAN` (unique `email`, unique `ten_dang_nhap`).
3. Ghi `TAI_KHOAN_VAI_TRO` (`tai_khoan_id`, `vai_tro_id`, `ngay_gan`, `ngay_ket_thuc = null`).
4. Ghi `KHACH_HANG` (`tai_khoan_id` unique, `ma_khach_hang` unique, `ho_ten`, `so_dien_thoai`, `ngay_tao`).
*(Tùy chọn: ghi `NHAT_KY_HE_THONG` sự kiện `AUTH_REGISTER_SUCCESS`.)*

| Phương án đảm bảo nhất quán | Cách vận hành | Rủi ro & Điều kiện tiên quyết |
|---|---|---|
| **TXN-Opt 1: Multi-Document ACID Transaction (Khuyến nghị)** | Dùng abstraction `IUnitOfWork` / `ITransactionManager` trong `DPV.Application/Common/Interfaces/`. `DPV.Infrastructure` dùng `IMongoClient.StartSessionAsync()` + `session.WithTransactionAsync(...)` với `ReadConcern.Majority`, `WriteConcern.WMajority` (hoặc `W1` trên 1-node local `rs0`). Nếu lỗi ở bất kỳ bước nào (VD: duplicate key 11000 hoặc lỗi ghi `KHACH_HANG`), MongoDB tự rollback toàn bộ. | **Điều kiện bắt buộc:** (1) Mọi môi trường chạy BE (kể cả local dev và CI integration test) đều phải dùng Replica Set (`rs0` trở lên); (2) Toàn bộ 4 collections và unique index phải được khởi tạo sẵn **trước** khi chạy transaction; (3) Không giữ external I/O (như gửi email) bên trong transaction. |
| **TXN-Opt 2: Compensating Actions (Saga cục bộ không dùng transaction)** | Insert tuần tự `TAI_KHOAN` → `TAI_KHOAN_VAI_TRO` → `KHACH_HANG`; bắt exception để `DeleteOne` bù các bản ghi trước. | **Rủi ro cao:** Nếu process crash hoặc rớt mạng giữa bước 2 và 3, để lại tài khoản mồ côi không có `KHACH_HANG` hoặc không có `VAI_TRO` (vi phạm ràng buộc nghiệp vụ). Chỉ dùng nếu bất khả kháng buộc chạy standalone không replica set. |
| **TXN-Opt 3: Tái thiết kế gộp Aggregate (`ADR-003`)** | Nhúng role codes và customer profile vào cùng 1 document `TAI_KHOAN` để có single-document atomicity. | Phá vỡ tương thích 1-1 với schema 56 collections hiện có và ảnh hưởng trực tiếp tới `BOOKING.khach_hang_id`, `YEU_CAU_TOUR_RIENG.khach_hang_id`, `TAI_KHOAN_VAI_TRO`. Chỉ xét nếu chủ dự án duyệt thiết kế lại schema hoàn toàn. |

---

### 5.7. Bổ sung 2 — Account Lockout Policy (Mục 3.2)

#### Quy định & thành phần ĐÃ CÓ
1. **Dữ liệu nền (trong MongoDB Schema V2 candidate):** `TAI_KHOAN` có 2 trường nullable:
   - `so_lan_dang_nhap_that_bai: int/long | null`
   - `khoa_den: Date (UTC) | null`
2. **Yêu cầu chính sách (`SECURITY_BASELINE.md`, `SECURITY_ARCHITECTURE.md`, `API-002`, `BE-002`, `COMMON/02_AUTH_AND_SECURITY.md`):**
   - Bắt buộc có chính sách khóa tài khoản khi nhập sai mật khẩu nhiều lần + rate limit theo endpoint/IP/identity.
   - Bắt buộc trả thông điệp lỗi xác thực chung chung để giảm rủi ro dò tìm tài khoản (account enumeration).
   - Không ghi mật khẩu/token vào log.

#### Thông số CÒN THIẾU (KHÔNG tự đặt ngưỡng — cần Owner/Security phê duyệt trong `DEC-AUTH-06`)
| Thông số cấu hình (qua `IOptions<LockoutOptions>`) | Ý nghĩa | Cần quyết định điều gì? |
|---|---|---|
| `MaxFailedAccessAttempts` | Số lần sai mật khẩu liên tiếp để kích hoạt khóa tạm | Ngưỡng chính xác là bao nhiêu lần? (Phải đọc từ config, không hard-code.) |
| `LockoutDuration` | Thời lượng đặt cho `khoa_den = UtcNow + LockoutDuration` | Cố định hay tăng lũy tiến sau mỗi lần tái phạm? |
| `ResetCounterPolicy` | Khi nào đặt lại `so_lan_dang_nhap_that_bai = 0` | Reset khi đăng nhập đúng / khi hết thời gian `khoa_den` / hay theo khung thời gian trượt? |
| `AdminLockVsAutoLock` | Phân biệt khóa tạm tự động vs khóa hành chính | Khóa tạm tự động **chỉ dùng `khoa_den > UtcNow`** (giữ nguyên `trang_thai = HOAT_DONG` để tự mở khi hết hạn) hay đổi cả `trang_thai`? Khóa hành chính bởi ADMIN dùng `trang_thai = DA_KHOA` (hoặc giá trị đã duyệt) và không tự mở. |
| `LockoutHttpResponse` | Phản hồi HTTP khi tài khoản đang bị khóa tạm | **Opt L1:** Trả `401 Unauthorized` cùng thông điệp chung (`AUTH_INVALID_CREDENTIALS`) để chống enumeration tối đa.<br>**Opt L2:** Trả `423 Locked` (hoặc `429`) với `AUTH_ACCOUNT_LOCKED` (+ tùy chọn `Retry-After`) để người dùng biết cần đợi, chấp nhận đánh đổi lộ tài khoản tồn tại. |
| `ConcurrencySafety` | Cập nhật bộ đếm an toàn khi tấn công song song | Dùng cập nhật nguyên tử MongoDB (`FindOneAndUpdate` với `$inc: { so_lan_dang_nhap_that_bai: 1 }`) thay vì read-then-write để tránh vượt ngưỡng do race condition. |
| `TimingSideChannel` | Chống dò email qua thời gian phản hồi | Khi email không tồn tại, thực hiện dummy hash verification cùng thuật toán để thời gian phản hồi tương đương email tồn tại nhưng sai mật khẩu. |

---

### 5.8. Bổ sung 3 — Authorization: Phân biệt 3 tầng & Phạm vi 3 Role Mini Web (Mục 3.3)

#### A. Phân biệt rõ 3 cơ chế bảo mật
| Lớp kiểm soát | Câu hỏi trả lời | Nguồn dữ liệu trong DPV TOUR | HTTP lỗi khi thất bại | Áp dụng tại `AUTH-02` |
|---|---|---|---|---|
| **1. Authentication (Xác thực)** | *"Người gửi request là ai? Token có thật và còn hiệu lực không?"* | Header `Authorization: Bearer <JWT>` → xác minh chữ ký, `iss`, `aud`, `exp`, thuật toán → trích `sub` (`tai_khoan_id`). Sau đó kiểm tra `TAI_KHOAN` tồn tại và `trang_thai` hợp lệ (chưa bị khóa/vô hiệu hóa). | `401 Unauthorized` | **Bắt buộc ở `AUTH-02`** cho `GET .../auth/me` và mọi endpoint protected về sau. |
| **2. Role-based Authorization (RBAC)** | *"Tài khoản có thuộc nhóm vai trò nào?"* | Truy vấn `TAI_KHOAN_VAI_TRO` (lọc bản ghi còn hiệu lực: `ngay_ket_thuc == null || ngay_ket_thuc > UtcNow`) nối `VAI_TRO.ma_vai_tro` (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`). | `403 Forbidden` | **Sẵn sàng ở `AUTH-02`**: đọc từ DB khi `Login` và `Me`, nhúng claim `role` vào JWT (và luôn đọc lại DB tại `Me` để phản ánh thay đổi quyền tức thì). |
| **3. Permission-based Authorization (PBAC) + Resource Scope** | *"Tài khoản có quyền hành động cụ thể trên đúng tài nguyên/phòng ban/trạng thái này không?"* | Truy vấn `VAI_TRO_QUYEN` nối `QUYEN.ma_quyen` **kết hợp** kiểm tra: (a) **Ownership** (chống BOLA/IDOR, VD `KHACH_HANG.tai_khoan_id == currentUserId`), (b) **Department Scope** (`PHAN_CONG_BAN` / `ban_id`), (c) **Resource State**. | `403 Forbidden` (hoặc `404 Not Found` khi chống lộ sự tồn tại tài nguyên chéo owner) | **Kiến trúc mở sẵn ở `AUTH-02`**: xây interface `IAuthorizationDataReader` đọc `QUYEN.ma_quyen` qua `VAI_TRO_QUYEN` (hiện trả `[]` vì chưa seed `QUYEN`) + tạo `ICurrentUserService`. Các permission policy cụ thể sẽ bật ngay khi `06_SECURITY/ROLE_PERMISSION_MATRIX.md` được phê duyệt. |

> **Nguyên tắc sống còn:**
> - **Không tin** `role`, `account_id`, `khach_hang_id` gửi từ client body/query/header tùy chỉnh.
> - Kiểm tra quyền phải thực thi ở **Backend** theo đúng thứ tự: `Authentication → Account Status → Role → Permission → Ownership → Department Scope → Resource State → Business Rule`.
> - Ẩn nút/chặn route ở Next.js/WPF chỉ là UX, **tuyệt đối không phải lớp bảo mật**.

#### B. Phạm vi 3 Role Mini Web trên nền mô hình 5 Role gốc
- Hệ thống DPV TOUR đầy đủ giữ nguyên **5 vai trò** trong `VAI_TRO`: `ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`.
- Lát cắt **Mini Web Phase 1** giới hạn phạm vi tính năng trên 3 vai trò (không xóa `TRUONG_BAN` và `HDV` khỏi `VAI_TRO`):

| Vai trò trong scope Mini Web | Nguồn tạo tài khoản | Phạm vi dự kiến ở Mini Web | Quy tắc Ownership / Scope bắt buộc |
|---|---|---|---|
| `KHACH_HANG` | Tự đăng ký công khai (`POST .../auth/register` — server tự gán cố định `KHACH_HANG`, từ chối hoặc bỏ qua mọi `role` từ client) | `CUS-01..CUS-05`: Auth, xem tour/đợt công khai, quản lý hồ sơ của chính mình, tạo & xem booking của chính mình. | **Ownership tuyệt đối:** chỉ đọc/sửa `KHACH_HANG` và `BOOKING` gắn với `tai_khoan_id` lấy từ JWT principal. |
| `QUAN_LY_TONG` | **KHÔNG** qua đăng ký công khai; tạo qua quy trình bootstrap/Admin nội bộ được duyệt (`ADM-04`) | `MGR-01..MGR-03`: Quản lý phòng ban, sản phẩm tour, đợt khởi hành (theo quyền được duyệt trong ma trận chính thức). | **Role + Permission + Scope** theo ma trận phân quyền sau khi chốt; không được gọi endpoint quản trị tài khoản/role/audit của `ADMIN`. |
| `ADMIN` | **KHÔNG** qua đăng ký công khai; tạo qua quy trình bootstrap có kiểm soát (`ADM-04`, không lưu mật khẩu thật trong Git) | `ADM-01..ADM-05`: Quản lý tài khoản, gán vai trò, tra cứu nhật ký hệ thống, hồ sơ quản trị, tổng quan/danh mục trong scope. | **Global administrative scope** kèm ghi audit bắt buộc vào `NHAT_KY_HE_THONG` cho thao tác nhạy cảm; cấm tự tước quyền `ADMIN` cuối cùng (chờ chốt rule). |

---

### 5.9. Bổ sung 4 — API Contract đề xuất cho `Register`, `Login`, `Me` (Mục 3.4)

> **Lưu ý:** Toàn bộ hợp đồng dưới đây là **ĐỀ XUẤT (`PROPOSED`)** để Chủ dự án rà soát và freeze vào `05_API/API_MASTER_CONTRACT.md` trước khi triển khai `AUTH-02`. Đường dẫn minh họa dùng `/api/v1/auth/*` (có thể rút thành `/api/auth/*` nếu Chủ dự án chọn phương án đó tại `DEC-AUTH-07`).

#### Quy ước chung cho cả 3 endpoint
- **Content-Type:** `application/json; charset=utf-8`.
- **Transport:** Bắt buộc `HTTPS` (môi trường thật); cấu hình CORS theo allowlist môi trường, không dùng `AllowAnyOrigin` kèm credentials.
- **Correlation:** Middleware gán `X-Correlation-Id` / `traceId` vào mọi response và structured log.
- **Error Response (Đề xuất theo `05_API/ERROR_RESPONSE_CONVENTION.md` — RFC 9457 mở rộng):**
  ```json
  {
    "type": "about:blank",
    "title": "Validation failed",
    "status": 400,
    "code": "VALIDATION_ERROR",
    "detail": "Dữ liệu đầu vào không hợp lệ.",
    "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
    "timestamp": "2026-12-16T00:00:00Z",
    "errors": {
      "email": ["Địa chỉ email không đúng định dạng."]
    }
  }
  ```
- **Tuyệt đối KHÔNG trả về trong bất kỳ response/log nào:** `password`, `password_hash`, JWT signing secret, stack trace, chi tiết lỗi MongoDB driver, số lần đăng nhập thất bại nội bộ (`so_lan_dang_nhap_that_bai`).

---

#### Endpoint 1 — `API-AUTH-001`: Đăng ký khách hàng (`POST /api/v1/auth/register`)
- **Actor / Auth:** Công khai (`AllowAnonymous`) — chỉ tạo tài khoản vai trò `KHACH_HANG` (server-side hard-assigned).
- **Rate limit:** Áp dụng rate limit theo IP (ngưỡng cấu hình từ Options, vượt ngưỡng trả `429 Too Many Requests` + `Retry-After`).
- **Collections đọc/ghi:** Đọc `VAI_TRO` (`ma_vai_tro = "KHACH_HANG"`); Ghi trong **1 MongoDB Transaction**: `TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `KHACH_HANG` (+ ghi `NHAT_KY_HE_THONG` sự kiện `AUTH_REGISTER_SUCCESS`).
- **Request Body (JSON — đề xuất English camelCase):**
  ```json
  {
    "fullName": "Nguyễn Văn An",
    "email": "an.nguyen@example.com",
    "phone": "0912345678",
    "password": "StrongPassword123"
  }
  ```
- **Validation Rules:**
  - `fullName`: bắt buộc, sau `Trim()` độ dài `2..150` ký tự.
  - `email`: bắt buộc, định dạng email hợp lệ, độ dài tối đa `255`, chuẩn hóa `Trim().ToLowerInvariant()`.
  - `phone`: bắt buộc (hoặc tùy chọn theo quyết định UX — `RegisterScreen.tsx` hiện bắt buộc), định dạng số điện thoại hợp lệ (`9..20` ký tự sau chuẩn hóa).
  - `password`: bắt buộc, đáp ứng chính sách mật khẩu đã duyệt (tối thiểu `8` ký tự, gồm chữ hoa, chữ thường, chữ số — khớp `auth.validation.ts`; giới hạn độ dài tối đa ví dụ `128` ký tự để chống DoS khi hash).
  - **Bảo mật payload:** Bỏ qua hoặc từ chối (`400`) bất kỳ trường nhạy cảm ngoài schema (`role`, `roleCodes`, `trangThai`, `emailVerified`).
- **Response `201 Created`:**
  ```json
  {
    "accountId": "675f1a2b3c4d5e6f7a8b9c01",
    "customerId": "675f1a2b3c4d5e6f7a8b9c02",
    "customerCode": "KH-20261216-7K9M2P4X",
    "username": "an.nguyen@example.com",
    "email": "an.nguyen@example.com",
    "fullName": "Nguyễn Văn An",
    "phone": "0912345678",
    "status": "HOAT_DONG",
    "emailVerified": false,
    "roles": ["KHACH_HANG"],
    "createdAt": "2026-12-16T00:00:00Z"
  }
  ```
  *(Chú ý: Không tự động set `emailVerified: true`; giá trị `status` và định dạng `customerCode` lấy theo kết quả phê duyệt `DEC-AUTH-03` & `DEC-AUTH-04`. Không tự cấp JWT ở `Register` hoặc có cấp hay không tùy chốt luồng UX ở `CF-05` — mặc định đề xuất `201 Created` rồi điều hướng sang Đăng nhập để giữ tách biệt trách nhiệm.)*
- **HTTP Status & Error Codes:**
  - `201 Created`: Tạo thành công.
  - `400 Bad Request` — `VALIDATION_ERROR`: Lỗi định dạng/ràng buộc đầu vào.
  - `409 Conflict` — `AUTH_EMAIL_ALREADY_EXISTS`: Email hoặc `ten_dang_nhap` đã tồn tại *(lưu ý bảo mật: Chủ dự án xác nhận giữa `409` rõ ràng cho UX đăng ký vs phản hồi ẩn danh nếu ưu tiên chống enumeration tuyệt đối)*.
  - `429 Too Many Requests` — `RATE_LIMIT_EXCEEDED`: Vượt giới hạn tần suất gọi API.
  - `500 Internal Server Error` — `INTERNAL_SERVER_ERROR`: Lỗi hệ thống / thiếu seed `VAI_TRO = KHACH_HANG` (rollback toàn bộ transaction, không lộ chi tiết nội bộ).

---

#### Endpoint 2 — `API-AUTH-002`: Đăng nhập (`POST /api/v1/auth/login`)
- **Actor / Auth:** Công khai (`AllowAnonymous`) — hỗ trợ mọi tài khoản hợp lệ trong `TAI_KHOAN` (trong phạm vi Mini Web gồm `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG`).
- **Rate limit:** Áp dụng theo IP và theo `normalizedEmail` (`429 Too Many Requests` + `Retry-After`).
- **Collections đọc/ghi:** Đọc `TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO`, `VAI_TRO_QUYEN`, `QUYEN`, `KHACH_HANG` (nếu là khách) hoặc `HO_SO_NHAN_SU` (nếu là nội bộ); Cập nhật `TAI_KHOAN` (`lan_dang_nhap_cuoi`, reset hoặc `$inc` `so_lan_dang_nhap_that_bai`, đặt `khoa_den` khi vượt ngưỡng); Ghi `NHAT_KY_HE_THONG` (`AUTH_LOGIN_SUCCESS` / `AUTH_LOGIN_FAILED` / `AUTH_ACCOUNT_LOCKED`).
- **Request Body (JSON):**
  ```json
  {
    "email": "an.nguyen@example.com",
    "password": "StrongPassword123"
  }
  ```
- **Luồng xử lý & Bảo mật bắt buộc:**
  1. Chuẩn hóa `normalizedEmail = email.Trim().ToLowerInvariant()`.
  2. Tìm `TAI_KHOAN` theo `email == normalizedEmail`. Nếu không tìm thấy → chạy dummy password verify (chống timing attack) → trả `401` (`AUTH_INVALID_CREDENTIALS`).
  3. Kiểm tra trạng thái khóa hành chính (`trang_thai != <ACTIVE_STATUS>`) → trả `403` (`AUTH_ACCOUNT_DISABLED` / `AUTH_ACCOUNT_LOCKED`) hoặc `401` chung theo chính sách bảo mật duyệt.
  4. Kiểm tra khóa tạm (`khoa_den != null && khoa_den > UtcNow`) → từ chối theo `DEC-AUTH-06` (không cho verify mật khẩu khi đang bị khóa tạm).
  5. Verify mật khẩu bằng `IPasswordHasher.Verify(password, account.PasswordHash)`.
     - Nếu sai: tăng nguyên tử `so_lan_dang_nhap_that_bai` (`$inc`); nếu đạt `MaxFailedAccessAttempts`, đặt `khoa_den = UtcNow + LockoutDuration`; ghi audit `AUTH_LOGIN_FAILED`; trả `401` (`AUTH_INVALID_CREDENTIALS` — không tiết lộ "sai mật khẩu" hay "không có email").
     - Nếu đúng: cập nhật `so_lan_dang_nhap_that_bai = 0`, `khoa_den = null`, `lan_dang_nhap_cuoi = UtcNow`.
  6. Nạp `roles[]` còn hiệu lực (`TAI_KHOAN_VAI_TRO` có `ngay_ket_thuc == null || ngay_ket_thuc > UtcNow` → `VAI_TRO.ma_vai_tro`) và `permissions[]` (`VAI_TRO_QUYEN → QUYEN.ma_quyen`). Nếu tài khoản không có vai trò hoạt động nào → từ chối `403` (`AUTH_NO_ACTIVE_ROLE`).
  7. Ký Access JWT ngắn hạn (`alg: HS256` hoặc `RS256` theo config, signing key từ Environment/Secret Manager, **tuyệt đối không dùng `none`**, có `sub`, `email`, `jti`, `iat`, `exp`, `iss`, `aud`, `role` claims; không nhét dữ liệu nhạy cảm hay quá nhiều PII vào JWT).
  8. Ghi audit `AUTH_LOGIN_SUCCESS` (chỉ `tai_khoan_id`, `dia_chi_ip`, `correlation_id`, không ghi mật khẩu/token).
- **Response `200 OK`:**
  ```json
  {
    "accessToken": "<short-lived-jwt>",
    "tokenType": "Bearer",
    "expiresAt": "2026-12-16T00:30:00Z",
    "user": {
      "accountId": "675f1a2b3c4d5e6f7a8b9c01",
      "username": "an.nguyen@example.com",
      "email": "an.nguyen@example.com",
      "fullName": "Nguyễn Văn An",
      "status": "HOAT_DONG",
      "emailVerified": false,
      "roles": ["KHACH_HANG"],
      "permissions": []
    }
  }
  ```
- **HTTP Status & Error Codes:**
  - `200 OK`: Đăng nhập thành công.
  - `400 Bad Request` — `VALIDATION_ERROR`: Thiếu hoặc sai định dạng `email`/`password`.
  - `401 Unauthorized` — `AUTH_INVALID_CREDENTIALS`: Email không tồn tại hoặc sai mật khẩu (thông điệp chung).
  - `403 Forbidden` — `AUTH_ACCOUNT_LOCKED` / `AUTH_ACCOUNT_DISABLED` / `AUTH_NO_ACTIVE_ROLE`: Tài khoản bị khóa hành chính, vô hiệu hóa hoặc chưa được gán vai trò.
  - `423 Locked` (hoặc `401`/`429` theo `DEC-AUTH-06`) — `AUTH_ACCOUNT_TEMPORARILY_LOCKED`: Đang trong thời gian khóa tạm do nhập sai nhiều lần.
  - `429 Too Many Requests` — `RATE_LIMIT_EXCEEDED`: Vượt rate limit đăng nhập.

---

#### Endpoint 3 — `API-AUTH-003`: Lấy thông tin tài khoản hiện tại (`GET /api/v1/auth/me`)
- **Actor / Auth:** Bắt buộc xác thực (`[Authorize]` — Bearer Access JWT hợp lệ).
- **Ownership Rule:** Danh tính `tai_khoan_id` **CHỈ lấy từ claim `sub` trong `ClaimsPrincipal` đã xác thực**; không nhận `accountId` từ query/path/header.
- **Collections đọc:** Đọc trực tiếp từ MongoDB: `TAI_KHOAN` (kiểm tra còn tồn tại và `trang_thai` vẫn đang hoạt động — đảm bảo tài khoản vừa bị ADMIN khóa sẽ bị từ chối ngay kể cả khi access token chưa hết hạn!), `TAI_KHOAN_VAI_TRO`, `VAI_TRO`, `VAI_TRO_QUYEN`, `QUYEN`, và hồ sơ liên kết (`KHACH_HANG` nếu là khách; `HO_SO_NHAN_SU` nếu là nội bộ).
- **Request Headers:** `Authorization: Bearer <accessToken>`
- **Response `200 OK`:**
  ```json
  {
    "accountId": "675f1a2b3c4d5e6f7a8b9c01",
    "username": "an.nguyen@example.com",
    "email": "an.nguyen@example.com",
    "fullName": "Nguyễn Văn An",
    "phone": "0912345678",
    "status": "HOAT_DONG",
    "emailVerified": false,
    "roles": ["KHACH_HANG"],
    "permissions": [],
    "customerProfile": {
      "customerId": "675f1a2b3c4d5e6f7a8b9c02",
      "customerCode": "KH-20261216-7K9M2P4X"
    },
    "staffProfile": null,
    "lastLoginAt": "2026-12-16T00:00:00Z"
  }
  ```
- **HTTP Status & Error Codes:**
  - `200 OK`: Trả đầy đủ hồ sơ an toàn của người dùng hiện tại.
  - `401 Unauthorized` — `AUTH_UNAUTHORIZED` / `AUTH_TOKEN_EXPIRED` / `AUTH_TOKEN_INVALID`: Không có token, token sai chữ ký, sai `iss`/`aud`, hoặc đã hết hạn.
  - `403 Forbidden` — `AUTH_ACCOUNT_LOCKED` / `AUTH_ACCOUNT_DISABLED`: Token còn hạn nhưng tài khoản đã bị khóa hoặc ngừng hoạt động trong DB.
  - `404 Not Found` — `AUTH_ACCOUNT_NOT_FOUND` *(hoặc `401`)*: `sub` trong token không còn tồn tại trong `TAI_KHOAN`.

> **Ghi chú về `POST /api/v1/auth/logout` ở Phase 1:** Theo `15_MONGODB_DEMO/COMMON/02_AUTH_AND_SECURITY.md`, Phase 1 chưa triển khai Refresh Token / `PHIEN_DANG_NHAP`. Nếu cần endpoint `POST /api/v1/auth/logout` trong Phase 1 cho `CUS-02`, cần xác nhận rõ cơ chế: (a) Stateless logout (FE xóa token + BE ghi audit `AUTH_LOGOUT` với access token ngắn hạn), hay (b) Lưu denylist `jti` (cần cơ chế cache/store) — không được giả vờ đã thu hồi token phía server nếu chỉ làm stateless logout.

---

## 6. Thiết kế Auth cuối cùng được đề xuất cho `AUTH-02` (Tuân thủ Clean Architecture & `AGENTS.md`)

### 6.1. Luồng xử lý End-to-End
```text
Client (Next.js Web / WPF Desktop)
  │ HTTPS + JSON (+ Authorization: Bearer <JWT> với /me)
  ▼
DPV_BACKEND (API Layer)
  ├── Middleware/ExceptionHandlingMiddleware (chuẩn hóa lỗi + traceId, không lộ stack trace)
  ├── ASP.NET Core Authentication (JwtBearer) + Authorization + RateLimiter
  ├── Controllers/AuthController.cs (mỏng: bind HTTP Request → gọi Command/Query Handler → map HTTP Response)
  └── Contracts/Identity/{Requests,Responses}/ (RegisterRequest, LoginRequest, AuthUserResponse, LoginResponse...)
  │
  ▼
DPV.Application (Application Layer — chỉ tham chiếu DPV.Domain)
  ├── Features/Identity/
  │   ├── Commands/ (RegisterCustomerCommand + Handler, LoginCommand + Handler)
  │   ├── Queries/  (GetCurrentUserQuery + Handler)
  │   ├── DTOs/     (RegisterResultDto, LoginResultDto, CurrentUserDto)
  │   └── Validators/ (RegisterCustomerValidator, LoginValidator)
  └── Common/Interfaces/
      ├── IAccountRepository, IRoleRepository, ICustomerRepository, IStaffProfileRepository, IAuditLogRepository
      ├── ITransactionExecutor (hoặc IUnitOfWork)
      ├── IPasswordHasher, IJwtTokenGenerator, ICurrentUserService, IDateTimeProvider, ICustomerCodeGenerator
  │
  ▼
DPV.Domain (Domain Layer — 0 dependency ngoài .NET BCL)
  ├── Entities/ (Account, Role, Permission, AccountRoleAssignment, CustomerProfile)
  ├── Enums/    (AccountStatus — chỉ tạo sau khi duyệt DEC-AUTH-03)
  ├── ValueObjects/ (NormalizedEmail)
  └── Exceptions/ (DomainException, ConflictException, UnauthorizedDomainException, AccountLockedException)
  │
  ▼
DPV.Infrastructure (Infrastructure Layer — tham chiếu Application + Domain)
  ├── Persistence/MongoDB/
  │   ├── Configuration/ (MongoDbOptions, MongoDbContext, MongoDbConventions, MongoTransactionExecutor)
  │   ├── Documents/     (TaiKhoanDocument, VaiTroDocument, QuyenDocument, TaiKhoanVaiTroDocument, VaiTroQuyenDocument, KhachHangDocument, HoSoNhanSuDocument, NhatKyHeThongDocument)
  │   ├── Mappings/      (BSON snake_case mapping, ObjectId, UTC DateTime, Decimal128)
  │   └── Repositories/  (MongoAccountRepository, MongoRoleRepository, MongoCustomerRepository, MongoAuditLogRepository)
  ├── Security/ (hoặc thư mục được reviewer duyệt)
  │   ├── PasswordHasherService, JwtOptions, JwtTokenGenerator, LockoutOptions
  └── DependencyInjection/InfrastructureServiceRegistration.cs
```

### 6.2. Quy tắc ánh xạ BSON bắt buộc (MongoDB Driver `3.14.1`)
- Mọi tên field trong Document mapping phải khớp **chính xác từng ký tự `snake_case`** với `TAI_KHOAN`, `VAI_TRO`, `QUYEN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO_QUYEN`, `KHACH_HANG`, `NHAT_KY_HE_THONG` sau khi schema được duyệt.
- Mọi timestamp (`ngay_tao`, `ngay_cap_nhat`, `lan_dang_nhap_cuoi`, `khoa_den`, `ngay_gan`, `ngay_ket_thuc`) bắt buộc lưu dạng **BSON Date UTC** (`DateTimeKind.Utc`).
- Toàn bộ khóa chính/khóa ngoại dùng `ObjectId` trong `DPV.Infrastructure`, chuyển sang `string` (24-char hex) tại ranh giới `DPV.Domain` / `DPV.Application` để `DPV.Domain` và `DPV.Application` **tuyệt đối không phụ thuộc `MongoDB.Bson`** (giữ xanh 5/5 `LayerDependencyTests`).
- `DPV.Infrastructure` xử lý rõ ngoại lệ trùng khóa MongoDB (`MongoWriteException` có `WriteError.Category == ServerErrorCategory.DuplicateKey` / code `11000`) và ánh xạ sang `ConflictException` của tầng Application/Domain (không để rò lỗi driver ra API).

### 6.3. Ma trận kiểm thử bắt buộc cho `AUTH-02`
1. **Architecture Tests (`DPV.ArchitectureTests`):** 5/5 test hiện có tiếp tục PASS (không vi phạm tham chiếu tầng).
2. **Unit Tests (`DPV.UnitTests`):**
   - Validation Register/Login (email sai định dạng, chuẩn hóa khoảng trắng/chữ hoa, mật khẩu yếu, thiếu họ tên/SĐT).
   - Register luôn gán `KHACH_HANG`, không nhận role từ input, `email_da_xac_thuc = false`, rollback khi lỗi ghi `KHACH_HANG` hoặc thiếu role seed.
   - Login sai mật khẩu tăng `so_lan_dang_nhap_that_bai`, vượt ngưỡng đặt `khoa_den`, đang bị khóa tạm từ chối, tài khoản bị khóa hành chính bị `403`, đăng nhập đúng reset bộ đếm và trả JWT hợp lệ.
   - `GetCurrentUserQuery` lấy identity từ `ICurrentUserService`, từ chối khi tài khoản vừa bị khóa trong DB.
3. **Integration Tests (`DPV.IntegrationTests` — chỉ chạy trên test DB riêng được duyệt):**
   - HTTP `POST register` → `201`, trùng email → `409`, payload không hợp lệ → `400` đúng Error Envelope.
   - HTTP `POST login` → `200` nhận JWT, sai mật khẩu → `401` thông điệp chung, không lộ `password_hash`.
   - HTTP `GET me` không token / token giả / token hết hạn → `401`; token hợp lệ → `200` đúng user; tài khoản bị khóa sau khi phát token → `403`.
   - Transaction atomicity test: giả lập lỗi khi tạo `KHACH_HANG` xác minh không còn `TAI_KHOAN` hay `TAI_KHOAN_VAI_TRO` mồ côi trong MongoDB test.

---

## 7. Danh sách quyết định CẦN CHỦ DỰ ÁN XÁC NHẬN trước khi làm `AUTH-02`

| Decision ID | Vấn đề cần chốt | Các phương án | Đề xuất kỹ thuật (chờ duyệt) |
|---|---|---|---|
| **DEC-AUTH-01** | **Tên MongoDB Database & phê duyệt Schema nền cho Auth** | (A) `dpv_tour_dulich_dev` (local) / `dpv_tour_dulich_test` (test) / `dpv_tour_dulich` (chính) qua cấu hình môi trường; (B) Thống nhất `dpv_tour_dulich` theo script `.js`; (C) `DPV_TourDuLich_V2`. Đồng thời xác nhận dùng 7 collections Auth từ `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (bao gồm 4 field bổ sung trên `TAI_KHOAN`). | Đề xuất **(A)** + xác nhận bộ collections Auth từ schema 56 collections làm chuẩn chính thức (và cập nhật `DECISION_LOG.md`). |
| **DEC-AUTH-02** | **Quy ước `TAI_KHOAN.ten_dang_nhap`** | (A) Mặc định `ten_dang_nhap = normalizedEmail` cho khách tự đăng ký (nội bộ dùng handle không chứa `@` hoặc email); (B) Thêm ô `ten_dang_nhap` vào form Register; (C) Sinh mã tự động. | Đề xuất **(A)** vì khớp 100% UI Web hiện có và thỏa unique index `TAI_KHOAN`. |
| **DEC-AUTH-03** | **Tập giá trị chính thức của `TAI_KHOAN.trang_thai`** | (A) `HOAT_DONG`, `DA_KHOA`, `NGUNG_HOAT_DONG` (tách riêng `email_da_xac_thuc` và `khoa_den`); (B) Thêm `CHO_XAC_THUC`; (C) `HOAT_DONG`, `BI_KHOA`, `VO_HIEU_HOA`. | Đề xuất **(A)** để đồng bộ SQL V2 (`HOAT_DONG`), Desktop Admin UI (`DA_KHOA`) và cho phép login khi `email_da_xac_thuc = false` ở Phase 1. |
| **DEC-AUTH-04** | **Quy tắc sinh `KHACH_HANG.ma_khach_hang`** | (A) `KH-yyyyMMdd-<8 random Base32/Hex>`; (B) `KH-<ULID>`; (C) Sequence `KH-000001` (phải duyệt thêm collection `COUNTERS`); (D) `KH-<ObjectId>`. | Đề xuất **(A)** hoặc **(B)** (không cần thêm collection mới, an toàn đồng thời, chống đoán số lượng khách). |
| **DEC-AUTH-05** | **Phê duyệt bổ sung NuGet Packages & thuật toán Password Hash** | Phê duyệt cài: `JwtBearer 10.0.x` (`DPV_BACKEND`), `System.IdentityModel.Tokens.Jwt` (`DPV.Infrastructure`), `Options` (`DPV.Infrastructure`), `Mvc.Testing 10.0.x` (`IntegrationTests`), chọn Hasher (`PasswordHasher<T>` PBKDF2-SHA512 vs `BCrypt.Net-Next` vs `Argon2id`) và Validation (`DataAnnotations` vs `FluentValidation`). | Đề xuất `Microsoft.Extensions.Identity.Core` (`PasswordHasher<T>`) hoặc `BCrypt.Net-Next` (nếu muốn giữ chuẩn BCrypt từ legacy spec) + `JwtBearer 10.0.x` + `Mvc.Testing 10.0.x`. |
| **DEC-AUTH-06** | **Chính sách Account Lockout & Rate Limit** | Chốt: (1) Số lần sai tối đa (`MaxFailedAccessAttempts`), (2) Thời gian khóa tạm (`LockoutDuration`), (3) Quy tắc reset bộ đếm, (4) HTTP status khi đang bị khóa tạm (`401` chung vs `423`/`429`), (5) Ngưỡng Rate Limit login/register. | Cấu hình 100% qua `IOptions<LockoutOptions>` và `RateLimiter`, không hard-code; khuyến nghị khóa tạm chỉ dùng `khoa_den` và trả lỗi an toàn theo lựa chọn bảo mật. |
| **DEC-AUTH-07** | **API Contract: Route Prefix, JSON Naming, Error Envelope & Token Transport** | Chốt: (1) `/api/v1/auth/*` vs `/api/auth/*`; (2) JSON English `camelCase` vs Vietnamese `camelCase`; (3) Lỗi chuẩn RFC 9457 (`ERROR_RESPONSE_CONVENTION.md`) + Success DTO trực tiếp hay `ApiResponse<T>`; (4) Access JWT TTL (VD 15–60 phút) và cơ chế lưu token trên Next.js Web (`HttpOnly` cookie vs in-memory/Bearer) + CORS origins; (5) Cơ chế `logout` ở Phase 1. | Đề xuất `/api/v1/auth/*` (hoặc `/api/auth/*` nếu muốn khớp ngay mock FE), English `camelCase`, lỗi chuẩn RFC 9457 mở rộng, Access JWT ngắn hạn và thống nhất rõ cơ chế lưu token trước khi tích hợp Web. |
| **DEC-AUTH-08** | **Chính sách Transaction & Môi trường MongoDB Replica Set** | Xác nhận bắt buộc chạy MongoDB Replica Set (`rs0`) cho mọi máy dev/CI để dùng Multi-Document Transaction (`TXN-Opt 1`), đồng thời chốt test database riêng cho Integration Test. | Đề xuất **bắt buộc Replica Set (`rs0`)** theo `compose.yaml` đã có sẵn để đảm bảo atomicity tuyệt đối cho `TAI_KHOAN + TAI_KHOAN_VAI_TRO + KHACH_HANG`. |
| **DEC-AUTH-09** | **Phạm vi Đăng nhập đa nền tảng (Mini Web vs Full System)** | Xác nhận `POST .../auth/login` cho phép cả `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG` đăng nhập trên Mini Web (khác với màn hình mock Web hiện tại vốn chặn `ADMIN`/`QUAN_LY_TONG`), và xác nhận sau `Register` ở Phase 1 bỏ qua bước OTP (`/auth/verify-email`). | Đề xuất Backend không khóa cứng role theo client ở `/login`; điều hướng theo role do cấu hình từng ứng dụng client quyết định và Backend luôn enforce phân quyền trên từng endpoint nghiệp vụ. |
| **DEC-AUTH-10** | **Thư mục `Security/` trong `DPV.Infrastructure`** | Theo `AGENTS.md` mục 4 ("Khi thiếu folder... phải báo reviewer trước khi tự tạo mới"): `DPV.Infrastructure` hiện có `Persistence/MongoDB/`, `Caching/`, `Storage/`, `Payments/`, `Email/`, `Notifications/`, `DependencyInjection/`, **chưa có** folder `Security/` (hoặc `Authentication/`). | Xin duyệt tạo `DPV.Infrastructure/Security/` để đặt `PasswordHasherService` và `JwtTokenGenerator`. |

---

## 8. Điều kiện để bắt đầu `AUTH-02` (Definition of Ready / Gate Checklist)

Chỉ được chuyển sang triển khai mã nguồn `AUTH-02` khi **TẤT CẢ** các điều kiện sau đã hoàn tất:

- [ ] Chủ dự án xác nhận rõ ràng 10 quyết định `DEC-AUTH-01` đến `DEC-AUTH-10` và ghi nhận kết quả phê duyệt vào `13_DECISIONS/DECISION_LOG.md` (hoặc ADR tương ứng).
- [ ] Khớp được phụ thuộc với `BE-001` (Backend Foundation): đã có (hoặc thống nhất gộp phần tối thiểu) `ExceptionHandlingMiddleware`, `CorrelationId`, `CORS`, `Options validation`, `DI registration` để không tạo code trùng lặp.
- [ ] Contract của 3 endpoint `Register`, `Login`, `Me` (và quyết định về `Logout`) được freeze vào `05_API/API_MASTER_CONTRACT.md` và định dạng lỗi được chốt cho `05_API/ERROR_RESPONSE_CONVENTION.md`.
- [ ] Môi trường MongoDB local/test (Replica Set `rs0`) và danh sách collections/indexes/seed `VAI_TRO` đã được xác nhận sẵn sàng cho Integration Test (không đụng DB production).
- [ ] Danh sách NuGet packages bổ sung (`JwtBearer`, Password Hasher, `Mvc.Testing`, v.v.) và folder mới `DPV.Infrastructure/Security/` được reviewer phê duyệt trước khi chỉnh sửa `.csproj`.
- [ ] Có Task ID `AUTH-02` với `Allowed Files/Paths` rõ ràng trên nhánh feature riêng và tiêu chí nghiệm thu gồm: `dotnet build DPV_BACKEND.slnx` (0 warning/0 error), `dotnet test DPV_BACKEND.slnx` (ArchitectureTests + UnitTests + IntegrationTests đều PASS có bằng chứng lệnh thực tế).
