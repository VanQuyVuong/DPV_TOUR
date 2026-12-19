# AUTH-01 FINAL DESIGN REVIEW — DPV TOUR (KIẾN TRÚC GỐC)

> **Trạng thái:** `ANALYSIS & DESIGN REVIEW — CHƯA TRIỂN KHAI AUTH-02`  
> **Ngày lập:** 2026-12-16  
> **Nhánh Git đã kiểm tra:** `feature/Vuong_backend_auth` (`ahead 3` so với `origin/feature/Vuong_backend_auth`; working tree sạch trước khi tạo báo cáo này — không sửa, không ghi đè thay đổi của thành viên khác; chưa commit/push).  
> **Nguyên tắc tuân thủ:** Chỉ căn cứ trên kiến trúc, source code, database schema và tài liệu của **DPV TOUR gốc**. Không sử dụng database POC (`DPV_MongoDB_Demo`), collection `accounts` hay tài liệu POC cũ làm nền tảng thiết kế.

---

## 1. Các nguồn đã kiểm tra và đường dẫn chính xác

| Nhóm | Đường dẫn chính xác (từ Repository Root) | Ghi chú xác minh |
|---|---|---|
| Quy tắc & Quản trị dự án | `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md`, `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md`, `10_AI_WORKFLOW/rules/BACKEND_RULES.md` | Đang hiệu lực |
| Quyết định kiến trúc | `13_DECISIONS/DECISION_LOG.md`, `13_DECISIONS/adr/ADR-008__application-layer-feature-structure.md`, `13_DECISIONS/adr/ADR-010__backend-contracts-and-common-folders.md` | `ADR-007..010`, `DEC-009` = `APPROVED`; `ADR-005` = `PROPOSED`; `ADR-006` = `DRAFT` |
| Database gốc & Local Dev | `04_DATABASE/README.md`, `04_DATABASE/DATABASE_DECISIONS_REGISTER.md`, `04_DATABASE/MONGODB_LOCAL_DEVELOPMENT.md`, `04_DATABASE/MONGODB_SETUP_GUIDE.md`, `04_DATABASE/local-dev/compose.yaml`, `04_DATABASE/local-dev/.env.example`, `04_DATABASE/scripts/verify-local.js` | Cấu hình local replica set `rs0` (`mongo:8.0`) |
| Schema ứng viên V2 (56 collections / 56 bảng) | `04_DATABASE/Mongodb/README.md`, `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js`, `04_DATABASE/Mysql/README.md`, `04_DATABASE/Mysql/schema/DPV_TourDuLich_FINAL_V2.sql` | Định nghĩa `TAI_KHOAN`, `VAI_TRO`, `TAI_KHOAN_VAI_TRO`, `QUYEN`, `VAI_TRO_QUYEN`, `KHACH_HANG`, `HO_SO_NHAN_SU`, `NHAT_KY_HE_THONG` |
| Nghiệp vụ, API & Bảo mật | `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`, `02_BUSINESS/STATE_TRANSITION_CATALOG.md`, `05_API/API_GOVERNANCE.md`, `05_API/API_MASTER_CONTRACT.md`, `05_API/API_SECURITY_CHECKLIST.md`, `05_API/ERROR_RESPONSE_CONVENTION.md`, `06_SECURITY/SECURITY_BASELINE.md`, `06_SECURITY/ROLE_PERMISSION_MATRIX.md` | Checklist / `DRAFT` / `PROPOSAL` |
| Backend Solution thực tế | `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`, 7 file `.csproj`, `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/Program.cs`, `03_SOURCE_CODE/DPV.Backend/tests/DPV.ArchitectureTests/LayerDependencyTests.cs` | `.NET 10`, Build PASS (0 Warning, 0 Error), 5/5 ArchitectureTests PASS |
| Frontend & Desktop tham chiếu | `03_SOURCE_CODE/DPV.Web/features/auth/{components/RegisterScreen.tsx,components/LoginScreen.tsx,types/auth.types.ts,services/auth.validation.ts}`, `03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP/{Models/AdminDemoModels.cs,Services/AdminDemoDataService.cs}` | UI Template (Mock Data), không phải chuẩn API Backend |

---

## 2. Phân loại trạng thái quyết định hiện tại

### 2.1. Những quyết định ĐÃ được phê duyệt (`APPROVED`)
1. **Stack & Tên project (`ADR-007`):** Backend ASP.NET Core `.NET 10`, Web Next.js, Mobile Flutter, Desktop WPF `.NET 10`; giữ nguyên tên `DPV_BACKEND`, `DPV.Application`, `DPV.Domain`, `DPV.Infrastructure`, `tests/*`.
2. **Cấu trúc tầng Application (`ADR-008`, `ADR-009`, `DEC-009`):** Feature-first tại `DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators}/` (16 module chuẩn hóa gồm `Identity`, `Users`, `RolesAndPermissions`); thành phần dùng chung ở `DPV.Application/Common/{Interfaces,Behaviors,Exceptions,Models,Mappings}/` và `DependencyInjection/`.
3. **Tách biệt HTTP Contracts (`ADR-010`):** Request/Response HTTP đặt tại `DPV_BACKEND/Contracts/<Module>/{Requests,Responses}/` (không được `DPV.Application` tham chiếu); `ApiResponse`/`ApiError` đặt tại `DPV_BACKEND/Common/`.
4. **Ranh giới Dependency 4 tầng (`AGENTS.md` mục 3 + `LayerDependencyTests.cs`):** `DPV.Domain` không tham chiếu project nào và không tham chiếu `MongoDB.*`; `DPV.Application` chỉ tham chiếu `DPV.Domain`, cấm `MongoDB.Driver` và `DPV_BACKEND`; `DPV.Infrastructure` tham chiếu `DPV.Application` và `DPV.Domain`.
5. **Thư mục cấm đụng tới (`BE-001` mục 6):** `DPV_BACKEND/DPV.Application/`, `DPV_BACKEND/DPV.Infrastructure/`, `DPV_BACKEND/tests/`.
6. **Phạm vi nghiệp vụ Auth Giai đoạn 1 đã thống nhất với chủ dự án:** Đăng ký & Đăng nhập bằng Email + Password; Public Registration chỉ tạo `KHACH_HANG`; có JWT & `/me`; chưa triển khai OTP, Refresh Token, Quên/Đặt lại mật khẩu; không giả lập xác minh email thành công; cho phép đăng nhập khi `email_da_xac_thuc = false` theo đúng schema chính thức.

### 2.2. Những quyết định CÓ căn cứ nhưng CHƯA được phê duyệt (`CANDIDATE` / `PROPOSED` / `DRAFT`)
- `ADR-005` (Backend Modular Monolith): `PROPOSED (active baseline)`.
- `ADR-006` (MongoDB deployment/topology) & `DB-ADR-001..008` (`DATABASE_DECISIONS_REGISTER.md`): `DRAFT` / `TBD`.
- Schema MongoDB 56 collections (`04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js`): được gọi là **MongoDB candidate** trong `04_DATABASE/Mongodb/README.md`, trong khi `04_DATABASE/README.md` vẫn ghi `NO APPROVED BUSINESS SCHEMA`.
- `05_API/ERROR_RESPONSE_CONVENTION.md` (RFC 9457 Problem Details): `PROPOSAL`.
- `05_API/API_GOVERNANCE.md` (`/api/v1` versioning): chỉ áp dụng sau khi được duyệt.
- `05_API/API_MASTER_CONTRACT.md`, `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`, `06_SECURITY/ROLE_PERMISSION_MATRIX.md`, `02_BUSINESS/STATE_TRANSITION_CATALOG.md`: `DRAFT` / `REVIEW_REQUIRED`.

### 2.3. Những điểm còn mâu thuẫn đã xác minh
1. **Tên MongoDB Database (3 giá trị khác nhau):**
   - `04_DATABASE/local-dev/.env.example` (dòng 4), `MONGODB_LOCAL_DEVELOPMENT.md` (dòng 43), `MONGODB_SETUP_GUIDE.md` (dòng 55): **`dpv_tour_dulich_dev`** (dự kiến cho local dev).
   - `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (dòng 5, 25, 45): **`dpv_tour_dulich`**.
   - `04_DATABASE/Mongodb/README.md` (dòng 5): **`DPV_TourDuLich_V2`** (trùng với database đích của MySQL trong `04_DATABASE/Mysql/README.md` và `DPV_TourDuLich_FINAL_V2.sql`, có khả năng bị ghi nhầm khi sao chép README).
   - **Kết luận:** Chưa có tên database nào được ghi `APPROVED` trong `DECISION_LOG.md`.
2. **`TAI_KHOAN.ten_dang_nhap` bắt buộc vs Đăng ký bằng Email + Password:**
   - Schema `TAI_KHOAN` bắt buộc `ten_dang_nhap` (`required`, `VARCHAR(100)` trong SQL, unique index `uq_tai_khoan_ten_dang_nhap`), trong khi luồng đăng ký Giai đoạn 1 dùng Email + Password (chưa thống nhất có yêu cầu user nhập username riêng hay gán từ email).
3. **Giá trị `TAI_KHOAN.trang_thai` chưa có danh mục chuẩn duyệt:**
   - `DPV_TourDuLich_FINAL_V2.sql` (dòng 25) chỉ xác nhận giá trị mặc định `'HOAT_DONG'`.
   - `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (dòng 116) chỉ ràng buộc `trang_thai: string` (không có `enum`).
   - `AdminDemoModels.cs` / `AdminDemoDataService.cs` (UI Template) dùng `"HOAT_DONG"` và `"DA_KHOA"`.
   - `02_BUSINESS/STATE_TRANSITION_CATALOG.md` đang `DRAFT` và chưa có bảng chuyển trạng thái của `TAI_KHOAN`.
4. **Quy tắc sinh `KHACH_HANG.ma_khach_hang` chưa tồn tại:**
   - Schema `KHACH_HANG` bắt buộc `ma_khach_hang` (`VARCHAR(50)`, unique index `uq_khach_hang_ma`), nhưng toàn bộ repo chưa có tài liệu nào quy định format sinh mã.
5. **API Contract & Frontend Template:**
   - `auth.types.ts` (Web template) tham chiếu `/api/auth/login`, `/api/auth/register` với field tiếng Việt (`hoTen`, `soDienThoai`, `matKhau`), trong khi `API_GOVERNANCE.md` đề xuất `/api/v1/...` (chờ duyệt) và `API_MASTER_CONTRACT.md` vẫn là bảng mẫu `TBD`.

---

## 3. Phân tích & Bảng so sánh phương án cho 5 vấn đề chờ xác nhận

### 3.1. Tên MongoDB Database (`MongoDb:DatabaseName`)

| Phương án | Tên Database | Căn cứ trong repo | Ưu điểm | Nhược điểm / Rủi ro |
|---|---|---|---|---|
| **A** | `dpv_tour_dulich` | `DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` dòng 45 | Khớp trực tiếp script khởi tạo 56 collections hiện có | Lệch với `.env.example` (`dpv_tour_dulich_dev`) và `Mongodb/README.md` |
| **B** | `dpv_tour_dulich_dev` | `.env.example`, `MONGODB_LOCAL_DEVELOPMENT.md`, `MONGODB_SETUP_GUIDE.md` | Rõ ràng là môi trường local dev, không trùng staging/prod | Phải tham số hóa hoặc sửa biến `DATABASE_NAME` khi chạy script V2 |
| **C** | `DPV_TourDuLich_V2` | `04_DATABASE/Mongodb/README.md` dòng 5 | Đồng nhất tên với MySQL V2 | Trái với dòng 45 ngay trong file JS mà README đó dẫn tới |

> **Thiết kế kỹ thuật độc lập tên DB:** Backend luôn đọc `MongoDb:DatabaseName` từ Configuration / Environment / User Secrets (không hard-code), nhưng cần chủ dự án chốt 1 tên chuẩn để đồng bộ giữa script khởi tạo và `appsettings.Development.json`.

### 3.2. Đánh giá phương án `ten_dang_nhap = email` (đã chuẩn hóa lowercase + trim)

- **Ảnh hưởng tới Unique Index:** `TAI_KHOAN` có 2 unique index độc lập: `uq_tai_khoan_ten_dang_nhap` và `uq_tai_khoan_email`.
  - Nếu mặc định `ten_dang_nhap = email.Trim().ToLowerInvariant()`, mỗi email duy nhất cũng tự động tạo `ten_dang_nhap` duy nhất.
  - **Rủi ro cần lưu ý:** (1) SQL V2 giới hạn `ten_dang_nhap VARCHAR(100)` trong khi `email VARCHAR(255)` — cần validate độ dài `email <= 100` (hoặc xác nhận giới hạn trên MongoDB); (2) Nếu về sau tài khoản nội bộ (`ADMIN`, `QUAN_LY_TONG`) đăng nhập bằng username ngắn kiểu `hoangkhoa.admin` hoặc khách hàng đổi email mà không đồng bộ `ten_dang_nhap`, cần quy định rõ có cập nhật `ten_dang_nhap` hay tách riêng.
- **Ảnh hưởng tới các module khác:** Hiện chưa có module Backend nào đọc `ten_dang_nhap` (đã grep toàn bộ `03_SOURCE_CODE/DPV.Backend`).

| Phương án | Mô tả | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **A** | Mặc định `ten_dang_nhap = email` (chuẩn hóa lowercase) khi đăng ký công khai | UX đăng ký đơn giản (chỉ cần Email + Password), thỏa `required` + `uq_tai_khoan_ten_dang_nhap` | Email > 100 ký tự lệch giới hạn SQL V2 (`VARCHAR(100)`); cần quy định khi đổi email |
| **B** | Cho phép nhập `username` tùy chọn; nếu trống mới gán `= email` | Linh hoạt cho cả tài khoản nội bộ lẫn khách hàng | Phải thêm validation & xử lý xung đột 2 trường unique riêng biệt |

### 3.3. Giá trị `TAI_KHOAN.trang_thai` (không tự tạo enum mới)

- **Giá trị có căn cứ trong schema gốc:** Chỉ duy nhất **`HOAT_DONG`** được xác nhận là `DEFAULT 'HOAT_DONG'` trong `DPV_TourDuLich_FINAL_V2.sql` (dòng 25).
- **Giá trị xuất hiện ở UI Template (chưa duyệt chính thức):** **`DA_KHOA`** trong `AdminDemoDataService.cs` (dòng 102) và `DepartmentHeadDemoModels.cs` (dòng 29).
- **Nguyên tắc ở Giai đoạn 1:** Không tự phát minh enum mới khi `STATE_TRANSITION_CATALOG.md` chưa chốt; dùng tập hằng số `string` khớp chính xác giá trị chủ dự án xác nhận.

| Phương án | Tập giá trị `trang_thai` | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **A** | Chỉ kiểm tra `trang_thai == "HOAT_DONG"` để cho phép đăng nhập (mọi giá trị khác đều bị từ chối `403`, không tự định nghĩa thêm enum mới ngoài `HOAT_DONG` và `DA_KHOA` tham khảo từ UI Admin) | Không tự bịa state machine; an toàn mặc định (fail-closed) | Chưa phân biệt mã lỗi chi tiết giữa tài khoản bị khóa vĩnh viễn và tạm ngừng |
| **B** | Chủ dự án phê duyệt tường minh tập giá trị chính thức (ví dụ `HOAT_DONG`, `DA_KHOA`, `NGUNG_HOAT_DONG`) vào `STATE_TRANSITION_CATALOG.md` | Rõ ràng cho cả Backend, Admin UI và kiểm thử | Cần duyệt tài liệu trước khi code |

### 3.4. Quy tắc sinh `KHACH_HANG.ma_khach_hang`

Toàn bộ repository **chưa có quy tắc sinh `ma_khach_hang`** (chỉ có ràng buộc `required`, `VARCHAR(50)`, `uq_khach_hang_ma`).

| Phương án | Format đề xuất | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **A (Random suffix)** | `KH-<yyyyMMdd>-<6 hex/alnum>` (vd `KH-20261216-A7F3C2`) | Không cần collection counter phụ, không tạo nút cổ chai concurrency, dễ đọc, độ dài 18 ≤ 50 | Không tăng tuần tự 1, 2, 3; có xác suất trùng cực nhỏ (cần retry khi gặp `DuplicateKey 11000`) |
| **B (MongoDB Counter)** | `KH-000001`, `KH-000002` dùng `findOneAndUpdate($inc)` trên collection `COUNTERS` | Mã ngắn, tuần tự đẹp | **Phải thêm collection mới ngoài 56 collections gốc** (vi phạm nguyên tắc không tự tạo collection mới) |
| **C (ObjectId-based)** | `KH-<8 ký tự cuối ObjectId viết hoa>` | Không cần thêm collection, gắn trực tiếp với `_id`, gần như không trùng | Kém thân thiện về mặt ngày tạo so với Phương án A |

### 3.5. NuGet Packages (.NET 10) & Đối chiếu API Governance / Error Convention

- **Package đã có trong `.csproj` (đã xác minh):** `MongoDB.Driver 3.14.1` (`DPV.Infrastructure`), `Microsoft.AspNetCore.OpenApi 10.0.11` (`DPV_BACKEND`), `xunit 2.9.3` + `Microsoft.NET.Test.Sdk 17.14.1` (3 test projects).
- **Package đề xuất bổ sung (tương thích `.NET 10`, chờ phê duyệt trước khi sửa `.csproj`):**

| Package đề xuất | Project đích | Phiên bản tương thích `.NET 10` | Lý do & So sánh |
|---|---|---|---|
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `DPV_BACKEND` | `10.0.x` | Middleware xác thực JWT chính hãng của ASP.NET Core 10 |
| `System.IdentityModel.Tokens.Jwt` *(hoặc `Microsoft.IdentityModel.JsonWebTokens`)* | `DPV.Infrastructure` | `8.x` | Ký & phát hành Access JWT tách khỏi API layer |
| **Password Hasher (chọn 1):**<br>1. `Microsoft.Extensions.Identity.Core` *(PBKDF2-HMAC-SHA512)*<br>2. `Konscious.Security.Cryptography.Argon2` *(Argon2id)* | `DPV.Infrastructure` | `10.0.x` (Identity.Core) hoặc `1.3.x` (Argon2) | (1) Chính hãng Microsoft, bảo trì dài hạn theo .NET 10, zero native dependency; (2) Kháng GPU tốt hơn nhưng là thư viện bên thứ ba ít cập nhật hơn |
| `Microsoft.AspNetCore.Mvc.Testing` | `DPV.IntegrationTests` | `10.0.x` | Dùng `WebApplicationFactory<Program>` kiểm thử HTTP pipeline & negative authz tests |

- **Đối chiếu API Governance & Error Convention:**
  - `05_API/API_GOVERNANCE.md`: yêu cầu contract-first; chỉ dùng prefix `/api/v1` sau khi được duyệt; tách Request/Response DTO khỏi persistence document.
  - `05_API/ERROR_RESPONSE_CONVENTION.md`: là `PROPOSAL` đề xuất cấu trúc tương thích RFC 9457 (`type`, `title`, `status`, `code`, `traceId`, `errors`) và nhấn mạnh *"Choose RFC 9457 Problem Details or a compatible project-specific convention through ADR; do not mix formats per controller"*.

---

## 4. Bổ sung 4 nội dung kỹ thuật cốt lõi

### 4.1. MongoDB Transaction & Tính nhất quán khi đăng ký (3 collections)
- **Xác minh deployment hiện tại:** `04_DATABASE/local-dev/compose.yaml` chạy `mongo:8.0` với `command: ["mongod", "--replSet", "rs0", "--bind_ip_all"]` và `MONGODB_LOCAL_DEVELOPMENT.md` hướng dẫn `rs.initiate(...)`.
  - **Kết luận:** Môi trường Docker Compose chuẩn của dự án **CÓ hỗ trợ Multi-document ACID Transaction** (sau khi đã `rs.initiate()`). Tuy nhiên, `ADR-006` và `DB-ADR-005` vẫn đang `DRAFT`, và nếu máy dev chạy MongoDB standalone (không bật `--replSet`) thì `StartSession()` + `StartTransaction()` sẽ ném lỗi.
- **So sánh phương án bảo đảm tính nhất quán khi tạo `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO` + `KHACH_HANG`:**

| Phương án | Cơ chế | Ưu điểm | Nhược điểm |
|---|---|---|---|
| **T1 (Khuyên dùng khi chạy Replica Set `rs0`)** | Dùng `IClientSessionHandle` + `WithTransactionAsync` gói 3 thao tác insert (`TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `KHACH_HANG`) trong 1 ACID transaction | Nguyên tử tuyệt đối (all-or-nothing), rất thuyết phục khi trình diễn chuẩn MongoDB | Bắt buộc MongoDB chạy Replica Set (`rs0` đã initiate) |
| **T2 (Compensating Rollback)** | Chạy tuần tự 3 lệnh insert; nếu bước 2 hoặc 3 lỗi thì xóa bù document đã tạo ở bước trước | Chạy được cả trên MongoDB standalone | Không nguyên tử tuyệt đối nếu ứng dụng crash giữa chừng trước khi kịp xóa bù |
| **T3 (Configurable Transaction)** | Mặc định dùng Transaction (`T1`) khi `MongoDb:UseTransactions = true`, có cảnh báo rõ nếu server không phải replica set (không âm thầm bỏ qua trên Production) | Vừa đảm bảo ACID chuẩn, vừa chủ động kiểm soát theo cấu hình | Cần chốt rõ ở `DB-ADR-005` |

### 4.2. Account Lockout (không tự đặt ngưỡng)
- **Những gì ĐÃ có:**
  - Schema `TAI_KHOAN` (`DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` dòng 118–119) đã có sẵn 2 trường: `so_lan_dang_nhap_that_bai` (`int|long|null`) và `khoa_den` (`date|null`).
  - `06_SECURITY/SECURITY_BASELINE.md` (dòng 8, 23) yêu cầu định nghĩa chính sách lockout và rate limit login.
- **Những thông số CÒN THIẾU (chưa có trong bất kỳ tài liệu nào — KHÔNG tự hard-code):**
  1. `MaxFailedLoginAttempts` (số lần nhập sai mật khẩu liên tiếp trước khi khóa tạm, ví dụ 5 lần?).
  2. `LockoutDurationMinutes` (thời gian khóa tạm, ví dụ 15 phút?).
  3. Cơ chế mở khóa: tự hết hạn khi `UtcNow >= khoa_den` hay cần `ADMIN` mở khóa?
  4. Có áp dụng cho cả `ADMIN` / `QUAN_LY_TONG` hay có chính sách riêng?
- **Thiết kế:** Đưa toàn bộ tham số vào `AuthLockoutOptions` (Options Pattern) và chỉ kích hoạt giá trị chính thức sau khi chủ dự án duyệt.

### 4.3. Authorization — Phân tách 3 lớp & Phạm vi 3 Role Mini Web
1. **Authentication (Xác thực danh tính — "Bạn là ai?"):**
   - Giai đoạn 1: xác thực Bearer Access JWT (`JwtBearer`) → dựng `ClaimsPrincipal` (`sub`, `email`, `role`, `email_verified`) → kiểm tra tài khoản còn `HOAT_DONG` khi cần.
2. **Role-based Authorization (Phân quyền theo vai trò — "Bạn thuộc nhóm chức danh nào?"):**
   - Nguồn dữ liệu: đọc từ `TAI_KHOAN_VAI_TRO` (chỉ bản ghi còn hiệu lực: `ngay_ket_thuc == null || ngay_ket_thuc > UtcNow`) liên kết `VAI_TRO.ma_vai_tro`.
   - Schema gốc `VAI_TRO` có 5 vai trò (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`).
   - **Phạm vi Mini Web sử dụng 3 vai trò:**
     - `ADMIN`: quản trị tài khoản, gán vai trò, dữ liệu danh mục.
     - `QUAN_LY_TONG`: quản lý phòng ban (`BAN`), tour (`TOUR`), đợt khởi hành (`DOT_KHOI_HANH`).
     - `KHACH_HANG`: xem tour công khai, quản lý hồ sơ & booking của chính mình (bắt buộc kiểm tra **Resource Ownership** `booking.khach_hang_id == currentCustomerId` ở Backend chống IDOR/BOLA).
   - 2 vai trò còn lại (`TRUONG_BAN`, `HDV`) vẫn tồn tại trong seed `VAI_TRO` của schema gốc nhưng chưa mở chức năng trong Mini Web.
3. **Permission-based Authorization (Phân quyền theo khóa hành động — "Bạn được làm hành động cụ thể gì?"):**
   - Schema gốc đã có sẵn `QUYEN` và `VAI_TRO_QUYEN`, nhưng `06_SECURITY/ROLE_PERMISSION_MATRIX.md` và script V2 (dòng 543–544) ghi rõ **chưa duyệt & chưa seed `QUYEN`**.
   - **Định hướng:** Giai đoạn 1 dùng Role-based Policy (`RequireAdmin`, `RequireManagerOrAdmin`, `RequireCustomer`) + Ownership check; thiết kế `IAuthorizationHandler` mở rộng được sang Permission keys (`QUYEN`/`VAI_TRO_QUYEN`) khi bảng phân quyền được duyệt mà không phải viết lại `AuthController` hay JWT pipeline.

### 4.4. API Contract đề xuất hoàn chỉnh cho Giai đoạn 1 *(Chờ phê duyệt `API-002`)*

> Prefix đề xuất: `/api/v1/auth` (hoặc `/api/auth` tùy quyết định `API_GOVERNANCE.md`). Định dạng lỗi tuân theo proposal RFC 9457 (`type`, `title`, `status`, `code`, `traceId`, `errors`).

#### Endpoint 1: `POST /api/v1/auth/register` (Public — chỉ tạo `KHACH_HANG`)
- **Request JSON:**
  ```json
  {
    "fullName": "Nguyen Hoang Nam",
    "email": "hoangnam@example.com",
    "phone": "0918889922",
    "password": "Password123"
  }
  ```
- **Response `201 Created`:**
  ```json
  {
    "accountId": "6760a1b2c3d4e5f60708090a",
    "customerCode": "KH-20261216-A7F3C2",
    "username": "hoangnam@example.com",
    "email": "hoangnam@example.com",
    "fullName": "Nguyen Hoang Nam",
    "roles": ["KHACH_HANG"],
    "status": "HOAT_DONG",
    "emailVerified": false
  }
  ```
- **HTTP Status & Error Codes:** `400 VALIDATION_ERROR` (thiếu/sai định dạng email, mật khẩu yếu, `fullName` < 2 ký tự), `409 EMAIL_ALREADY_EXISTS` / `USERNAME_ALREADY_EXISTS`, `429 RATE_LIMIT_EXCEEDED`, `500 INTERNAL_SERVER_ERROR`.
- **Bảo mật:** Bỏ qua mọi `role` client cố gửi; không trả `password`/`password_hash`; không ghi password vào log; `email_da_xac_thuc = false`.

#### Endpoint 2: `POST /api/v1/auth/login` (Public — cho `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG`)
- **Request JSON:**
  ```json
  {
    "email": "hoangnam@example.com",
    "password": "Password123"
  }
  ```
- **Response `200 OK`:**
  ```json
  {
    "accessToken": "<short-lived-jwt>",
    "tokenType": "Bearer",
    "expiresInSeconds": 900,
    "user": {
      "accountId": "6760a1b2c3d4e5f60708090a",
      "username": "hoangnam@example.com",
      "email": "hoangnam@example.com",
      "displayName": "Nguyen Hoang Nam",
      "roles": ["KHACH_HANG"],
      "status": "HOAT_DONG",
      "emailVerified": false
    }
  }
  ```
- **HTTP Status & Error Codes:** `400 VALIDATION_ERROR`, `401 INVALID_CREDENTIALS` (dùng chung cho sai email hoặc sai mật khẩu để giảm account enumeration), `403 ACCOUNT_NOT_ACTIVE`, `423 ACCOUNT_LOCKED` (kèm thời điểm mở khóa nếu được duyệt), `429 RATE_LIMIT_EXCEEDED`, `500 INTERNAL_SERVER_ERROR`.
- **Bảo mật:** Không lưu Access JWT vào DB; không log password/JWT; ghi `NHAT_KY_HE_THONG` cho cả thành công & thất bại.

#### Endpoint 3: `GET /api/v1/auth/me` (Authenticated — `Authorization: Bearer <jwt>`)
- **Response `200 OK`:**
  ```json
  {
    "accountId": "6760a1b2c3d4e5f60708090a",
    "username": "hoangnam@example.com",
    "email": "hoangnam@example.com",
    "displayName": "Nguyen Hoang Nam",
    "phone": "0918889922",
    "roles": ["KHACH_HANG"],
    "status": "HOAT_DONG",
    "emailVerified": false,
    "lastLoginAtUtc": "2026-12-16T00:15:00Z"
  }
  ```
- **HTTP Status & Error Codes:** `401 UNAUTHORIZED` (thiếu token, token hết hạn, sai chữ ký/issuer/audience), `403 ACCOUNT_NOT_ACTIVE` (tài khoản bị khóa sau khi đã cấp JWT), `404 ACCOUNT_NOT_FOUND`.
- **Bảo mật:** Luôn đọc trạng thái & vai trò mới nhất từ MongoDB (`TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO`, `KHACH_HANG`/`HO_SO_NHAN_SU`); không bao giờ tin dữ liệu hồ sơ từ client.

---

## 5. Thiết kế Auth cuối cùng được đề xuất (Tóm tắt kiến trúc)

- **MongoDB Persistence (`DPV.Infrastructure/Persistence/MongoDB/`):** Dùng trực tiếp các collection gốc `TAI_KHOAN`, `VAI_TRO`, `TAI_KHOAN_VAI_TRO`, `KHACH_HANG`, `HO_SO_NHAN_SU`, `NHAT_KY_HE_THONG` với `_id: ObjectId` và field `snake_case` tiếng Việt; tách BSON Document + `IdentityDocumentMapper` khỏi Domain Entity.
- **Domain (`DPV.Domain/`):** Các entity thuần `Account`, `Role`, `AccountRoleAssignment`, `CustomerProfile`, `SystemAuditLog` — không tham chiếu `MongoDB.*`.
- **Application (`DPV.Application/`):** Interfaces tại `Common/Interfaces/` (`IAccountRepository`, `IRoleRepository`, `ICustomerProfileRepository`, `IAuditLogRepository`, `IUnitOfWork` hoặc transaction runner, `IPasswordHasher`, `ITokenService`, `ICurrentUserService`, `IDateTimeProvider`); Use Cases tại `Features/Identity/{Commands,Queries,DTOs,Validators}/`.
- **API (`DPV_BACKEND/`):** `AuthController` mỏng, `Contracts/Identity/{Requests,Responses}/`, `Common/{ApiResponse,ApiError}.cs`, `Middleware/{CorrelationIdMiddleware,GlobalExceptionMiddleware}.cs`, cấu hình `JwtBearer` + Role Policies + Rate Limiting.
- **Khả năng mở rộng Giai đoạn 2 (không phải viết lại):** `TAI_KHOAN.email_da_xac_thuc` đã sẵn sàng cho Email OTP; `PHIEN_DANG_NHAP` sẵn sàng cho Refresh Token rotation; `DAT_LAI_MAT_KHAU` sẵn sàng cho Quên/Đặt lại mật khẩu; `QUYEN` + `VAI_TRO_QUYEN` sẵn sàng cho Permission-based Authorization.

---

## 6. Danh sách quyết định cần chủ dự án xác nhận trước khi bắt đầu `AUTH-02`

| ID | Hạng mục | Lựa chọn cần chủ dự án chốt |
|---:|---|---|
| **Q1** | **Tên MongoDB Database chính thức** | `dpv_tour_dulich` (khớp script 56 collections) / `dpv_tour_dulich_dev` (khớp `.env.example` local-dev) / `DPV_TourDuLich_V2` (khớp `Mongodb/README.md`)? |
| **Q2** | **Quy ước `TAI_KHOAN.ten_dang_nhap`** | Mặc định `ten_dang_nhap = email` (chuẩn hóa lowercase, giới hạn ≤ 100 ký tự) hay cho nhập `username` tùy chọn? |
| **Q3** | **Tập giá trị `TAI_KHOAN.trang_thai`** | Chỉ kiểm tra `HOAT_DONG` (fail-closed với giá trị khác) hay chốt danh sách cụ thể (vd `HOAT_DONG`, `DA_KHOA`, `NGUNG_HOAT_DONG`)? |
| **Q4** | **Quy tắc sinh `KHACH_HANG.ma_khach_hang`** | Phương án A (`KH-yyyyMMdd-<6 hex>`), Phương án B (counter — thêm collection mới), hay Phương án C (`KH-<8 ký tự ObjectId>`)? |
| **Q5** | **Chiến lược Transaction khi đăng ký** | Phương án T1 (ACID Transaction trên replica set `rs0` của `compose.yaml`) hay T2 (Compensating Rollback cho standalone)? |
| **Q6** | **Thông số Account Lockout** | Chốt `MaxFailedLoginAttempts` (vd `5`), `LockoutDurationMinutes` (vd `15`), và cơ chế mở khóa tự động theo `khoa_den`? |
| **Q7** | **NuGet Packages cần cài** | Duyệt cài: `Microsoft.AspNetCore.Authentication.JwtBearer` (`10.0.x`), `System.IdentityModel.Tokens.Jwt` (`8.x`), `Microsoft.AspNetCore.Mvc.Testing` (`10.0.x`), và chọn Password Hasher (**`Microsoft.Extensions.Identity.Core`** hay **`Konscious.Security.Cryptography.Argon2`**)? |
| **Q8** | **API Prefix, Error Format & JWT TTL** | Chốt `/api/v1/auth/*` (hay `/api/auth/*`), format lỗi RFC 9457 (`ApiError`), Access JWT TTL (vd `15` phút)? |

---

## 7. Điều kiện để bắt đầu `AUTH-02` (Entry Criteria)

Chỉ chuyển sang triển khai mã nguồn `AUTH-02` khi đáp ứng đủ các điều kiện sau:
1. Chủ dự án xác nhận rõ **8 quyết định `Q1`–`Q8`** ở Mục 6.
2. Môi trường MongoDB local (nếu chạy Integration Test thật) đã được xác nhận topology (`rs0` hay standalone) và trạng thái khởi tạo schema V2.
3. Không còn mâu thuẫn chưa giải quyết giữa `AGENTS.md`, `04_DATABASE/`, `05_API/`, `06_SECURITY/`.
4. Mọi bước triển khai từ `AUTH-02` trở đi tuân thủ `dpv-backend-implementation/SKILL.md`: hoàn thành từng phần nhỏ → `dotnet build DPV_BACKEND.slnx` → `dotnet test DPV_BACKEND.slnx` (gồm `DPV.ArchitectureTests` PASS) → commit riêng theo Conventional Commits (chỉ push khi chủ dự án cho phép).
