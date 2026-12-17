# DPV TOUR Mini Web — Implementation Blueprint (5 Vai trò)

**Purpose:** hướng dẫn kiến trúc và phạm vi thống nhất để 5 phân hệ (và các AI Agent) phân tích, thiết kế, vibe coding và tích hợp đồng bộ trên nền repository DPV TOUR gốc.  
**Status:** Working blueprint — phản ánh phạm vi 5 vai trò hiện hành và code thực tế; mọi quyết định nghiệp vụ/API/DB/permission vẫn còn `DRAFT` / `REVIEW_REQUIRED` / `TBD` trong tài liệu kiểm soát gốc (`00_PROJECT_CONTROL/`, `02_BUSINESS/`, `05_API/`, `06_SECURITY/`, `13_DECISIONS/`) **vẫn phải qua chủ dự án/reviewer xác nhận**, không tự coi là đã `APPROVED`.  
**Platforms in scope:** Next.js Web + ASP.NET Core .NET 10 Backend + MongoDB Schema V2 (`dpv_tour_dulich`, 57 collections).  
**Deferred / Out of scope in current Web phase:** WPF Desktop *(tích hợp ở giai đoạn sau, dùng chung Backend API & MongoDB — không nhân bản business logic)*; Flutter Mobile *(ngoài phạm vi)*; production deployment; full tourism ERP ecosystem.

---

## 1. Nguyên tắc cốt lõi

Mini Web là một **vertical slice thu gọn của DPV TOUR**, không phải ứng dụng demo độc lập.

- Thu gọn phạm vi chức năng được triển khai; giữ nguyên 100% nền tảng kiến trúc.
- Giữ nguyên repository, solution, project, 16 thư mục module (`DEC-009`), naming convention, dependency boundaries (`AGENTS.md` §3) và Git workflow.
- Dùng duy nhất **MongoDB Schema V2 chính thức (57 collections)** tại `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js` và database `dpv_tour_dulich`.
- Không tạo database, schema hoặc bộ collection riêng cho Mini Web hay cho từng vai trò.
- Không dùng `15_MONGODB_DEMO/scripts/` hoặc `15_MONGODB_DEMO/data/` để khởi tạo dữ liệu.
- Không giả định tài liệu có chữ `FINAL`, `DRAFT`, `REVIEW_REQUIRED` hay UI prototype mock là quyết định/chức năng đã hoàn thành.
- Không tự suy diễn nghiệp vụ, field, enum, permission key hoặc state transition còn thiếu; phải đánh dấu `TBD`/`BLOCKED` và hỏi chủ dự án.

---

## 2. Nguồn chuẩn và xử lý mâu thuẫn

| Nội dung | Nguồn cần kiểm tra | Lưu ý trạng thái hiện tại |
|---|---|---|
| Quy tắc nền tảng & cấu trúc repo | `AGENTS.md`, `10_AI_WORKFLOW/rules/{BACKEND,WEB}_RULES.md`, `ADR-007..010`, `DEC-009` | **APPROVED** |
| Phạm vi Mini Web (5 vai trò) | `15_MONGODB_DEMO/README.md`, `01_DESIGN/DEMO_SCOPE.md`, `01_DESIGN/ROLE_PERMISSION.md`, README từng vai trò | Working baseline (các chi tiết còn mở đánh dấu `REVIEW_REQUIRED`/`TBD`) |
| Yêu cầu nghiệp vụ & State | `02_BUSINESS/USER_FUNCTION_SPEC.md`, `02_BUSINESS/STATE_TRANSITION_CATALOG.md`, `*_MINI_WEB_SPEC.md` | Còn nhiều mục `DRAFT`/`REVIEW_REQUIRED` |
| Role / Permission Matrix | `06_SECURITY/ROLE_PERMISSION_MATRIX.md`, `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`, `13_DECISIONS/DECISION_LOG.md` | Matrix chi tiết vẫn `DRAFT`/`REVIEW_REQUIRED` (bảng `QUYEN`/`VAI_TRO_QUYEN` chưa seed) |
| MongoDB Schema & Seed | `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js`, `04_DATABASE/seed/README.md` | Schema V2.1.0 (57 collections) đang dùng thực tế trên nhánh phát triển; `PROJECT_STATUS.md` (2026-11-28) chưa cập nhật theo tiến độ mới |
| API Contract & Error | `05_API/API_MASTER_CONTRACT.md`, `05_API/ERROR_RESPONSE_CONVENTION.md` | `DRAFT` tổng thể; `ADM-01..05`, `TB-01..06` và `HDV-01..03` đã đăng ký đầy đủ; code dùng RFC 9457 `ApiError` |
| Code thực tế | Source code, test và commit trên nhánh/worktree hiện tại | Nguồn đối chiếu bắt buộc để tránh trùng lặp hoặc mâu thuẫn |

Nếu hai nguồn mâu thuẫn: ghi rõ cả hai phía, ảnh hưởng tới FE/BE/DB/QA và phương án lựa chọn; dừng phần phụ thuộc chờ chủ dự án quyết định.

---

## 3. Phạm vi Mini Web — 5 Vai trò chính thức

Hệ thống giữ đủ **5 vai trò chuẩn trong `VAI_TRO`**:

1. `ADMIN` — Quản trị tài khoản, vai trò, nhật ký kiểm toán, hồ sơ quản trị và tổng quan/danh mục trong giới hạn Mini Web.
2. `QUAN_LY_TONG` — Quản lý phòng ban, sản phẩm tour và đợt khởi hành trong phạm vi được duyệt. *(Không tự động chuyển chức năng sang `TRUONG_BAN`.)*
3. `TRUONG_BAN` — Xem tổng quan, duyệt/yêu cầu chỉnh sửa tour và theo dõi tour/đợt khởi hành **chỉ trong phạm vi phòng ban (`BAN`) được phân công**.
4. `HDV` — Xem lịch phân công, chi tiết đợt khởi hành và danh sách hành khách tối thiểu **chỉ cho các đợt được phân công cho chính HDV đó**.
5. `KHACH_HANG` — Đăng ký/đăng nhập, xem tour & đợt khởi hành công khai, quản lý hồ sơ cá nhân và tạo/xem booking **của chính mình**.

### Ma trận Function ID & Trạng thái thực tế

| Vai trò | Function ID | Mục tiêu nghiệp vụ | Trạng thái xác minh thực tế |
|---|---|---|---|
| `ADMIN` | `ADM-01` | Quản lý tài khoản (danh sách, chi tiết, khóa/mở khóa + audit) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADMIN` | `ADM-02` | Danh mục vai trò & gán/thu hồi vai trò (`TAI_KHOAN_VAI_TRO`, `LICH_SU_VAI_TRO`, audit) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADMIN` | `ADM-03` | Tra cứu nhật ký hệ thống (`NHAT_KY_HE_THONG`, chỉ đọc, append-only) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADMIN` | `ADM-04` | Hồ sơ ADMIN (`/profile/me`) và thông tin chính sách tài khoản đặc quyền (`--seed-admin`) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADMIN` | `ADM-05` | Tổng quan Dashboard số liệu thật & 6 danh mục Read-only | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `QUAN_LY_TONG` | `MGR-01` | Quản lý phòng ban (`BAN`, phân công phòng ban theo phạm vi duyệt) | **Đang phát triển riêng** (chưa có Backend/Web thật trên nhánh hiện tại) |
| `QUAN_LY_TONG` | `MGR-02` | Quản lý sản phẩm tour (`TOUR`, lifecycle theo quy trình duyệt) | **Đang phát triển riêng** (chưa có Backend/Web thật trên nhánh hiện tại) |
| `QUAN_LY_TONG` | `MGR-03` | Quản lý đợt khởi hành (`DOT_KHOI_HANH`, sức chứa/lịch/phân công liên quan) | **Đang phát triển riêng** (chưa có Backend/Web thật trên nhánh hiện tại) |
| `TRUONG_BAN` | `TB-01`..`TB-06` | Dashboard phòng ban, hàng chờ duyệt, chi tiết duyệt, duyệt/yêu cầu sửa tour, DS tour ban, tổng quan đợt khởi hành | **Đã tích hợp** trên `feature/admin-management` (`7138bf5` từ `feature/truong-ban-module` @ `6c281ab`) |
| `TRUONG_BAN` | `TB-07` | Tóm tắt doanh số | **Đã hoãn / cắt khỏi đợt hiện tại** (thiếu quy tắc tài chính) |
| `HDV` | `HDV-01`..`HDV-03` | Lịch phân công của tôi, chi tiết đợt khởi hành, manifest hành khách tối thiểu | **Đã tích hợp** trên `feature/admin-management` (`f62c24b` từ `feature/hdv-module` @ `9cc8a37`) |
| `HDV` | `HDV-04`..`HDV-06` | Điểm danh, đổi trạng thái vận hành, ghi chú/sự cố mới | **Đã hoãn / `BLOCKED` chờ duyệt** (`HDV-04` thiếu field Schema V2; `HDV-05` thiếu state machine; `HDV-06` chỉ đọc `TIEN_TRINH_TOUR` có sẵn) |
| `KHACH_HANG` | `CUS-01` | Đăng ký tài khoản khách hàng qua Email OTP (server tự gán `KHACH_HANG`) | **Đã có code thật & test** (`AuthController` trên `origin/main`, `origin/develop`, `feature/admin-management`) |
| `KHACH_HANG` | `CUS-02` | Đăng nhập (`username` + `password`), đăng xuất client và lấy `/me` | **Đã có code thật & test** (`AuthController` + `features/auth`) |
| `KHACH_HANG` | `CUS-03` | Xem tour & đợt khởi hành công khai; yêu thích tour (`TOUR_YEU_THICH`) và giỏ hàng tạm phía Web *(1A)* | **Đang phát triển riêng** (chưa có Backend API thật; `/customer/*` là UI mock) |
| `KHACH_HANG` | `CUS-04` | Xem/cập nhật hồ sơ cá nhân (`KHACH_HANG`) | **Đang phát triển riêng** (chưa có Backend API thật) |
| `KHACH_HANG` | `CUS-05` | Tạo & xem booking (`BOOKING`, `HANH_KHACH`), thanh toán mô phỏng lưu thật vào `THANH_TOAN` *(3A)* và xem/in hóa đơn + QR từ `BOOKING` + `THANH_TOAN` *(2A)* | **Đang phát triển riêng** (chưa có Backend API thật; `/customer/*` là UI mock) |

### Những chức năng đã bị cắt giảm — KHÔNG ĐƯỢC TỰ KHÔI PHỤC
- Cổng thanh toán tiền thật / lưu số tài khoản ngân hàng cá nhân thật trên Git; đối soát giao dịch kế toán (`DOI_SOAT_GIAO_DICH`); hoàn tiền (`HOAN_TIEN`, `HUY_BOOKING` hoàn tiền tự động).
- Báo cáo doanh thu, KPI tài chính giả lập, BI nâng cao (`TB-07` bị hoãn; `ADM-05` không hiển thị doanh thu).
- Quản lý nhân sự tổng thể, hợp đồng lao động, chấm công, tính lương, hoa hồng, chi phí nội bộ.
- Quản lý nhà cung cấp, khách sạn, nhà hàng, đội xe, đối tác vận chuyển.
- CRM, hộp thư hỗ trợ/chat nội bộ, chiến dịch marketing, loyalty, mã giảm giá phức tạp.
- Ứng dụng Mobile Flutter, theo dõi GPS thời gian thực.
- Điểm danh hành khách (`HDV-04`), tự ý đổi trạng thái đợt (`HDV-05`), tạo sự cố/upload ảnh chưa duyệt (`HDV-06`).

> **Chốt phạm vi thương mại cốt lõi của `KHACH_HANG` (đã xác nhận 1A / 2A / 3A — giữ nguyên Schema V2 57 collections):**
> - **Yêu thích:** Lưu trực tiếp vào collection `TOUR_YEU_THICH` có sẵn trong Schema V2.
> - **Giỏ hàng (1A):** Lưu tạm ở Web client state/session (không tạo collection `GIO_HANG`); khi đặt tour sẽ tạo `BOOKING` (`CHO_THANH_TOAN`) + `HANH_KHACH` trên MongoDB.
> - **Thanh toán mô phỏng (3A):** Tạo bản ghi giao dịch thật vào collection `THANH_TOAN` (`idempotency_key`, hỗ trợ mô phỏng `THANH_CONG` / `THAT_BAI` và màn QR mô phỏng) và cập nhật `BOOKING` (`CHO_THANH_TOAN → DA_THANH_TOAN`, `payment_status = "THANH_CONG"`) trong cùng MongoDB Transaction.
> - **Hóa đơn / Phiếu xác nhận + QR (2A):** Tổng hợp trực tiếp từ dữ liệu snapshot thật của `BOOKING` + `HANH_KHACH` + `THANH_TOAN` (không tạo collection `HOA_DON` mới).

---

## 4. Authentication & Authorization thực tế đã triển khai (AUTH-03)

Hệ thống Authentication dùng chung cho cả 5 vai trò đã được triển khai thực tế tại `AuthController.cs`, `RoleWorkspacesController.cs`, `AuthServiceCollectionExtensions.cs` và `ActiveRoleAuthorizationHandler.cs`:

- **Đăng ký công khai (`KHACH_HANG` duy nhất):** `POST /api/v1/auth/register/request-otp` → `POST /api/v1/auth/register/verify-otp` → `POST /api/v1/auth/register/resend-otp` (lưu tạm ở `DANG_KY_CHO_XAC_MINH` có TTL; OTP 6 số hash bằng HMAC, gửi qua MailKit/Mailpit/Gmail; chỉ tạo `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO` trong MongoDB Transaction sau khi OTP hợp lệ; **không** tự tạo `KHACH_HANG` lúc đăng ký; **không** tự cấp JWT sau đăng ký). Endpoint đăng ký trực tiếp `POST /api/v1/auth/register` đã bị loại bỏ.
- **Đăng nhập:** `POST /api/v1/auth/login` bằng **`ten_dang_nhap` (username) + `password`** (hash bằng `MicrosoftPasswordHasher` PBKDF2-HMAC-SHA512 V3; chỉ cho tài khoản `trang_thai = "HOAT_DONG"`; khóa tạm 15 phút sau 5 lần sai liên tiếp; cấp Access JWT ngắn hạn 15 phút; chưa có refresh token / quên mật khẩu).
- **Thông tin hiện tại & phân luồng vai trò:** `GET /api/v1/auth/me` và 5 endpoint kiểm tra quyền sống `GET /api/v1/workspaces/{admin,quan-ly-tong,truong-ban,hdv,khach-hang}`.
- **5 Authorization Policies dùng chung:** `RequireAdmin`, `RequireQuanLyTong`, `RequireTruongBan`, `RequireHdv`, `RequireKhachHang` — tất cả đều kiểm tra live `TAI_KHOAN.trang_thai == HOAT_DONG` và `TAI_KHOAN_VAI_TRO` còn hiệu lực trong MongoDB (thu hồi quyền/khóa tài khoản có hiệu lực ngay lập tức dù JWT chưa hết hạn).
- **Tài khoản nội bộ:** Không đăng ký công khai; môi trường Dev/Test dùng 4 tài khoản mặc định trong `04_DATABASE/seed/02_seed_default_accounts.js` (`demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv` — không seed `demo_khachhang`) hoặc CLI `--seed-admin`.

---

## 5. Kiến trúc runtime end-to-end

```text
Browser (Next.js Web — /role/{admin,quan-ly-tong,truong-ban,hdv,khach-hang} & /auth/*)
  |  HTTPS + JSON + Bearer Access JWT
  v
Next.js App Router / features/<feature>/{components,hooks,services,types} -> lib/api/auth-client.ts
  |
  v
ASP.NET Core Web API (.NET 10 — DPV_BACKEND/Controllers & Contracts/<Module>)
  |  GlobalExceptionMiddleware (RFC 9457 ApiError), JWT Auth, ActiveRoleAuthorizationHandler
  v
DPV.Application/Features/<Module>/{Commands,Queries,DTOs,Validators} + Common/Interfaces
  |
  v
DPV.Infrastructure/Persistence/MongoDB/{Configuration,Documents,Mappings,Repositories}
  |
  v
MongoDB Schema V2 (dpv_tour_dulich — 57 collections, Replica Set rs0)
```

Quy tắc kiến trúc bất biến:
- Web tuyệt đối không kết nối trực tiếp MongoDB.
- Controller mỏng, không chứa business logic.
- `DPV.Domain` không tham chiếu project nào hay `MongoDB.*`; `DPV.Application` chỉ tham chiếu `DPV.Domain`, không tham chiếu `Infrastructure`, `DPV_BACKEND` hay `MongoDB.Driver` (được kiểm soát bởi `DPV.ArchitectureTests`).
- Mọi kiểm tra phân quyền, ownership (`KHACH_HANG`), department scope (`TRUONG_BAN`), guide assignment (`HDV`) và state transition bắt buộc thực thi ở **Backend**.

---

## 6. Cấu trúc Backend & Frontend chuẩn (Chống xung đột khi 5 phân hệ làm song song)

### 6.1. Backend (`03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`)
- Tuân thủ 16 thư mục module đã phê duyệt (`DEC-009` / `ADR-008` / `ADR-010`): `Bookings`, `CustomTours`, `Departments`, `Departures`, `Guides`, `Identity`, `Media`, `Notifications`, `Payments`, `Refunds`, `Reports`, `Reviews`, `RolesAndPermissions`, `Staff`, `Tours`, `Users`.
- **Cô lập để chống xung đột song song:**
  - Mỗi phân hệ tạo file DI extension riêng (ví dụ `AdminInfrastructureServiceCollectionExtensions.cs`, `DepartmentHeadInfrastructureServiceCollectionExtensions.cs`, `GuideInfrastructureServiceCollectionExtensions.cs`, tương tự cho Manager & Customer), **không** dồn sửa trực tiếp vào `InfrastructureServiceCollectionExtensions.cs`.
  - Mỗi phân hệ tạo bộ BSON read-projection document cô lập riêng (ví dụ `DepartmentHeadReadDocuments.cs`, `GuideReadDocuments.cs`) hoặc thống nhất chủ sở hữu duy nhất trước khi sửa document dùng chung.
  - Không sửa `Auth*`, `RoleWorkspacesController.cs`, `GlobalExceptionMiddleware.cs`, `ApiError.cs`, `IAuthPersistence.cs`, `Program.cs`, `MongoCollectionNames.cs`, `MongoDbContext.cs` hay `API_MASTER_CONTRACT.md` đồng thời từ nhiều nhánh khi chưa có điều phối.

### 6.2. Frontend Web (`03_SOURCE_CODE/DPV.Web/`)
- Route chuẩn theo vai trò khớp `OFFICIAL_ROLE_ROUTES` trong `lib/api/auth-client.ts`:
  - `/role/admin/*` (`ADMIN`)
  - `/role/quan-ly-tong/*` (`QUAN_LY_TONG`)
  - `/role/truong-ban/*` (`TRUONG_BAN`)
  - `/role/hdv/*` (`HDV`)
  - `/role/khach-hang/*` (`KHACH_HANG`, kết hợp trang công khai tour nếu thống nhất)
- Mỗi phân hệ giữ shell/sidebar riêng theo cùng chuẩn bố cục viewport cố định (`h-screen`/`h-dvh`, header & footer tài khoản/đăng xuất cố định `shrink-0`, danh sách menu ở giữa cuộn độc lập `flex-1 min-h-0 overflow-y-auto`), không tự ý sửa `lib/api/auth-client.ts`, `features/auth/*`, `app/layout.tsx`, `package.json` hay shell của phân hệ khác.
- Trước khi viết route Next.js 16 (đang bật `cacheComponents: true`), bắt buộc đọc `03_SOURCE_CODE/DPV.Web/AGENTS.md` và `node_modules/next/dist/docs/`.

---

## 7. Database, API Contract & Hợp đồng phối hợp giữa 5 phân hệ

- **Database duy nhất:** `dpv_tour_dulich` khởi tạo từ `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js` (57 collections, 101 indexes, strict validation). Xem bảng đối chiếu collection chi tiết tại [01_DESIGN/COLLECTION_MODEL.md](01_DESIGN/COLLECTION_MODEL.md) và quy tắc tại [COMMON/01_DEMO_DATA_CONTRACT.md](COMMON/01_DEMO_DATA_CONTRACT.md).
- **API Contract:** Chuẩn `/api/v1/...`, error envelope RFC 9457 (`ApiError`), đăng ký tập trung tại `05_API/API_MASTER_CONTRACT.md` (không tự ý sửa cùng lúc từ nhiều nhánh; gửi bảng contract trong báo cáo nghiệm thu để điều phối gộp).
- **Điểm khớp nối dữ liệu bắt buộc giữa 5 vai trò:** Xem [TEAM_HANDOFF.md](TEAM_HANDOFF.md) §4.2 (liên kết `HO_SO_NHAN_SU._id` trên `TOUR`/`PHAN_CONG_BAN`/`PHAN_CONG_HDV`, `Decimal128` cho giá tour/đợt, bộ trạng thái `TOUR`/`DOT_KHOI_HANH`/`PHAN_CONG_HDV`/`BOOKING`, dữ liệu `HANH_KHACH.la_nguoi_lien_he`).

---

## 8. Quy trình làm việc song song, Git & Definition of Done

- **Quy tắc Git & Worktree:** Xem [COMMON/04_VIBE_CODING_RULES.md](COMMON/04_VIBE_CODING_RULES.md) — các Worktree độc lập không tự nhận commit của nhau; luôn kiểm tra `git status` / `git branch` trước khi làm; commit theo vertical slice độc lập sau khi build & test PASS; không tự ý `reset`/`clean`/`rebase`/`force-push`/merge vào `main` hoặc `develop`.
- **Definition of Ready:** phạm vi + actor + quy tắc nghiệp vụ + phân quyền/phạm vi dữ liệu + ánh xạ Schema V2 + API contract + mapping FE + tiêu chí nghiệm thu đã thống nhất; mục còn thiếu phải ghi rõ `TBD`/`BLOCKED`.
- **Definition of Done:** Backend chạy thật với MongoDB Schema V2; Frontend gọi API thật qua `lib/api/auth-client.ts` (không mock); Backend enforce authn/authz/ownership/scope/state; đầy đủ trạng thái UI (`loading`, `empty`, `error`, `success`); unit/integration/negative security tests PASS; `dotnet build`/`dotnet test` và `npm run lint`/`npm run build` PASS thực tế.

---

## 9. Các điểm vẫn còn `DRAFT` / `TBD` cần chủ dự án xác nhận tiếp

1. Cập nhật đồng bộ trạng thái chính thức trong `00_PROJECT_CONTROL/PROJECT_STATUS.md` và `13_DECISIONS/DECISION_LOG.md` (cho Schema V2 57 collections, AUTH-03 và phạm vi 5 vai trò).
2. Chốt ma trận quyền chi tiết trong `06_SECURITY/ROLE_PERMISSION_MATRIX.md` và quyết định có seed `QUYEN`/`VAI_TRO_QUYEN` hay tiếp tục dùng live Role Policy ở giai đoạn Mini Web.
3. Chốt chính thức state transition của `TOUR` (`TU_CHOI → CHO_DUYET`, `DA_DUYET → CONG_KHAI`), `DOT_KHOI_HANH`, `BOOKING` trong `02_BUSINESS/STATE_TRANSITION_CATALOG.md`.
4. Chốt API contract chính thức của `QUAN_LY_TONG` (`MGR-01`..`MGR-03`) và `KHACH_HANG` (`CUS-03`..`CUS-05`), cũng như thứ tự tích hợp 2 phân hệ này cùng nhánh tích hợp hiện tại (`ADMIN` + `TRUONG_BAN` + `HDV` đã hợp nhất trên `feature/admin-management`) vào `develop`.
5. Chốt cơ chế đồng bộ dữ liệu dev fixture (`HO_SO_NHAN_SU`, `PHAN_CONG_BAN`, `PHAN_CONG_HDV`, `TOUR`, `DOT_KHOI_HANH`) cho kiểm thử liên phân hệ mà không làm bẩn database runtime.
