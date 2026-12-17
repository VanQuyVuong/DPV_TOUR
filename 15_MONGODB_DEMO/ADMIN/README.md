# ADMIN — Mini Web Role Guide

## 1. Mục tiêu phân hệ
Cung cấp các chức năng quản trị hệ thống cốt lõi trong phạm vi thu gọn của Mini Web: quản lý trạng thái tài khoản, danh mục và gán/thu hồi 5 vai trò chính thức, tra cứu nhật ký hệ thống append-only, hồ sơ quản trị viên và tổng quan/danh mục chỉ đọc trên MongoDB Schema V2.

## 2. Actor / Role code chính xác
- **Role code (`VAI_TRO.ma_vai_tro`):** `ADMIN`
- **ASP.NET Core Policy:** `RequireAdmin` (kiểm tra sống `TAI_KHOAN.trang_thai == "HOAT_DONG"` và `TAI_KHOAN_VAI_TRO` còn hiệu lực qua `ActiveRoleAuthorizationHandler`)
- **Workspace Guard Endpoint:** `GET /api/v1/workspaces/admin`
- **Web Route chuẩn:** `/role/admin/*`

## 3. Danh sách chức năng & Trạng thái xác minh thực tế

| Function ID | Chức năng | Trạng thái xác minh từ code / Git | Bằng chứng thực tế |
|---|---|---|---|
| `ADM-01` | Quản lý tài khoản (danh sách, chi tiết, khóa/mở khóa + audit) | **Đã hoàn thành trên nhánh tích hợp** (`feature/admin-management` @ `b6d6b9e`; chưa merge `develop`/`main`) | `AdminAccountsController.cs`, `DPV.Application/Features/Users/*`, `app/role/admin/accounts`, đã đăng ký trong `05_API/API_MASTER_CONTRACT.md` |
| `ADM-02` | Danh mục vai trò & gán/thu hồi vai trò (`VAI_TRO`, `TAI_KHOAN_VAI_TRO`, `LICH_SU_VAI_TRO`, `NHAT_KY_HE_THONG`) | **Đã có code & test trên `feature/admin-management`** (`b6d6b9e`, đã gộp từ `feature/admin-module` @ `cd65568`; chưa merge `develop`/`main`) | `AdminRolesController.cs`, `Features/RolesAndPermissions/*`, `app/role/admin/roles` |
| `ADM-03` | Tra cứu nhật ký hệ thống (`NHAT_KY_HE_THONG`, chỉ đọc, append-only) | **Đã có code & test trên `feature/admin-management`** (`b6d6b9e`) | `AdminAuditLogsController.cs`, `Features/Reports/*`, `app/role/admin/audit-logs` |
| `ADM-04` | Hồ sơ ADMIN (`/profile/me`) và thông tin chính sách tài khoản đặc quyền (`--seed-admin`) | **Đã có code & test trên `feature/admin-management`** (`b6d6b9e`) | `AdminProfileController.cs`, `Features/Users/*`, `app/role/admin/profile` |
| `ADM-05` | Tổng quan Dashboard số liệu thật & 6 danh mục Read-only (`LOAI_TOUR`, `BAN`, `QUOC_GIA`, `TINH_THANH`, `DIA_DIEM`, `NGON_NGU`) | **Đã có code & test trên `feature/admin-management`** (`b6d6b9e`) | `AdminDashboardController.cs`, `Features/Reports/*`, `app/role/admin` & `/role/admin/catalogs` |

### Ngoài phạm vi / Đã cắt giảm (KHÔNG tự mở rộng)
- Không mở API tạo tài khoản đặc quyền trên Web (`POST /api/v1/admin/accounts/privileged` đang giữ **BLOCKED**; cấp phát nội bộ dùng `02_seed_default_accounts.js` cho Dev/Test hoặc CLI `--seed-admin`).
- Không hiển thị hoặc tính toán doanh thu, đối soát giao dịch (`DOI_SOAT_GIAO_DICH`), hoàn tiền (`HOAN_TIEN`) hay KPI tài chính giả trên Dashboard `ADM-05` *(luồng thanh toán mô phỏng `THANH_TOAN` chỉ phục vụ quy trình mua tour của `KHACH_HANG`)*.
- Không sửa/xóa bản ghi `NHAT_KY_HE_THONG` (append-only tuyệt đối).
- Không ghi/CRUD các danh mục quản trị (`BAN` thuộc phạm vi quản trị nghiệp vụ của `QUAN_LY_TONG` — `ADM-05` chỉ đọc).
- Không tạo collection riêng kiểu POC (`accounts`, `roles`, `audit_logs`, `admin_profiles`).

## 4. Giới hạn quyền truy cập dữ liệu
- **Chống tự khóa / mất quản trị:** Cấm tự khóa tài khoản đang đăng nhập (`CANNOT_LOCK_SELF`), cấm tự thu hồi role `ADMIN` của chính mình (`CANNOT_REVOKE_OWN_ADMIN_ROLE`), cấm khóa hoặc thu hồi `ADMIN` hoạt động cuối cùng (`CANNOT_LOCK_LAST_ADMIN` / `CANNOT_REVOKE_LAST_ADMIN_ROLE`), cấm thu hồi vai trò cuối cùng (`CANNOT_REVOKE_LAST_ROLE`).
- **Bảo mật dữ liệu:** Tuyệt đối không trả `password_hash`, OTP, JWT secret; sanitizer lọc ẩn mọi key nhạy cảm trong `NHAT_KY_HE_THONG.{du_lieu_cu,du_lieu_moi}`.
- **Unique index `uq_tai_khoan_vai_tro`:** Gán lại vai trò từng thu hồi phải reactivate bản ghi hiện có + ghi append-only `LICH_SU_VAI_TRO` + `NHAT_KY_HE_THONG` trong cùng MongoDB Transaction.

## 5. Thành phần dùng chung phụ thuộc & Quy tắc phối hợp
- **Tái sử dụng (không tự ý sửa):** `AuthController`, `RoleWorkspacesController`, `ActiveRoleAuthorizationHandler`, `ICurrentUserService`, `ITransactionUnitOfWork`, `GlobalExceptionMiddleware`, `ApiError`, `DPV.Web/lib/api/auth-client.ts`, `features/auth/*`.
- **File dùng chung cần điều phối trước khi sửa thêm:** `MongoCollectionNames.cs`, `MongoDbContext.cs`, `HoSoNhanSuDocument.cs`, `05_API/API_MASTER_CONTRACT.md`, `AdminShell.tsx` (giữ riêng cho ADMIN, chưa tách thành shared shell toàn app).

## 6. Tài liệu bắt buộc đọc trước khi code
1. [../../AGENTS.md](../../AGENTS.md), [../../00_PROJECT_CONTROL/PROJECT_STATUS.md](../../00_PROJECT_CONTROL/PROJECT_STATUS.md), [../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md](../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md).
2. [../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) và [../TEAM_HANDOFF.md](../TEAM_HANDOFF.md).
3. Toàn bộ [../01_DESIGN/](../01_DESIGN/DEMO_SCOPE.md) và [../COMMON/](../COMMON/README.md).
4. [FUNCTIONS/README.md](FUNCTIONS/README.md) và các cặp `ADM-01`..`ADM-05_MINI_WEB_SPEC.md` + `*_MINI_WEB_AI_TASK.md`.

## 7. Các vấn đề còn `TBD` / `BLOCKED` / `REVIEW_REQUIRED`
- Đăng ký chính thức bảng endpoint `API-ADM02-*`..`API-ADM05-*` vào `05_API/API_MASTER_CONTRACT.md` ở bước tích hợp chung.
- Bảng `QUYEN` và `VAI_TRO_QUYEN` (`06_SECURITY/ROLE_PERMISSION_MATRIX.md`) hiện vẫn `DRAFT` / chưa seed → `ADM-02` đọc nguyên trạng (`permissions: []` khi rỗng).
- Chức năng cấp phát tài khoản nhân viên trực tiếp qua Web ADMIN (`POST /api/v1/admin/accounts/privileged`) đang để ngoài phạm vi hiện tại, chờ phê duyệt riêng.
- Cần tích hợp nhánh `feature/admin-management` cùng `TRUONG_BAN` và `HDV` rồi kiểm thử E2E trên trình duyệt trước khi merge `develop`/`main`.
