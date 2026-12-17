# API Master Contract — Draft Register

**Status:** DRAFT — đăng ký từng phần theo vertical slice đã triển khai; toàn bộ API Master Contract chưa được freeze/phê duyệt tổng thể. Các module ngoài phạm vi đã đăng ký bên dưới vẫn giữ trạng thái `DRAFT` / `TBD`.

| API ID | Method | Endpoint | Purpose | Auth | Permission | Input DTO | Output DTO | Errors | Idempotency | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| API-ADM01-01 | `GET` | `/api/v1/admin/accounts` | Danh sách tài khoản phân trang, tìm kiếm (`search`) và lọc (`role`, `status`) | JWT Bearer | Policy `RequireAdmin` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active role `ADMIN`) | Query: `search`, `role`, `status`, `page`, `pageSize` | `PagedAccountsResponse` (`AdminAccountSummaryResponse[]`, không chứa `password_hash`) | `400 VALIDATION_ERROR`, `401`, `403` | Idempotent (Read-only) | IMPLEMENTED (ADM-01 / REVIEW) |
| API-ADM01-02 | `GET` | `/api/v1/admin/accounts/{accountId}` | Chi tiết tài khoản, vai trò hiệu lực và tóm tắt hồ sơ liên kết (`HO_SO_NHAN_SU` / `KHACH_HANG`) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId` | `AdminAccountDetailResponse` (không chứa `password_hash`) | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (ADM-01 / REVIEW) |
| API-ADM01-03 | `PATCH` | `/api/v1/admin/accounts/{accountId}/status` | Khóa / mở khóa hành chính tài khoản (`HOAT_DONG` ↔ `DA_KHOA`) kèm ghi `NHAT_KY_HE_THONG` trong MongoDB transaction | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId`; Body: `UpdateAccountStatusRequest` (`status`, `reason?`) | `UpdateAccountStatusResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND`, `409 CANNOT_LOCK_SELF`, `409 CANNOT_LOCK_LAST_ADMIN`, `409 ACCOUNT_STATUS_UNCHANGED`, `409 INVALID_ACCOUNT_STATUS_TRANSITION` | Non-idempotent state transition (trùng trạng thái trả `409 ACCOUNT_STATUS_UNCHANGED`) | IMPLEMENTED (ADM-01 / REVIEW) |
| API-TB-01 | `GET` | `/api/v1/department-head/dashboard` | Tổng quan phòng ban được phân công (`TRUONG_BAN`): số lượng tour theo trạng thái, tối đa 5 tour chờ duyệt, tối đa 5 đợt sắp khởi hành, tổng chỗ đặt/sức chứa | JWT Bearer | Policy `RequireTruongBan` (live `TRUONG_BAN` + active `PHAN_CONG_BAN`) | — | `DepartmentHeadDashboardResponse` | `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED` | Idempotent (Read-only) | REGISTERED (TB-01 / IN_PROGRESS) |
| API-TB-02 | `GET` | `/api/v1/department-head/tours/review-queue` | Hàng chờ duyệt tour (`trang_thai = CHO_DUYET`) trong phạm vi phòng ban của `TRUONG_BAN` | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` | Query: `search?`, `departmentId?`, `page`, `pageSize` | `PagedTourReviewQueueResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `403 DEPARTMENT_SCOPE_FORBIDDEN` | Idempotent (Read-only) | REGISTERED (TB-02 / IN_PROGRESS) |
| API-TB-03 | `GET` | `/api/v1/department-head/tours/{tourId}` | Chi tiết sản phẩm tour phục vụ duyệt (thông tin Schema V2, điểm đến, tóm tắt đợt, lần duyệt cuối và lịch sử duyệt từ `NHAT_KY_HE_THONG`) | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` + `tour.ban_id ∈ scope` | Route: `tourId` | `TourReviewDetailResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND` | Idempotent (Read-only) | REGISTERED (TB-03 / IN_PROGRESS) |
| API-TB-04a | `POST` | `/api/v1/department-head/tours/{tourId}/approve` | Duyệt tour trong phạm vi (`CHO_DUYET → DA_DUYET`) và ghi `NHAT_KY_HE_THONG` trong MongoDB transaction | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` + `tour.ban_id ∈ scope` | Route: `tourId` | `TourReviewActionResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND`, `409 INVALID_TOUR_STATUS_TRANSITION`, `409 SELF_APPROVAL_NOT_ALLOWED` | Non-idempotent state transition | REGISTERED (TB-04 / IN_PROGRESS) |
| API-TB-04b | `POST` | `/api/v1/department-head/tours/{tourId}/request-changes` | Yêu cầu chỉnh sửa tour (`CHO_DUYET → TU_CHOI`) kèm `ly_do_tu_choi` bắt buộc và ghi `NHAT_KY_HE_THONG` trong transaction | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` + `tour.ban_id ∈ scope` | Route: `tourId`; Body: `RequestTourChangesRequest` (`reason`) | `TourReviewActionResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND`, `409 INVALID_TOUR_STATUS_TRANSITION`, `409 SELF_APPROVAL_NOT_ALLOWED` | Non-idempotent state transition | REGISTERED (TB-04 / IN_PROGRESS) |
| API-TB-05 | `GET` | `/api/v1/department-head/tours` | Danh sách tour thuộc phòng ban được phân công (ẩn `NHAP` mặc định; lọc `status`, `search`, `departmentId`) | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` | Query: `status?`, `search?`, `departmentId?`, `page`, `pageSize` | `PagedDepartmentToursResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `403 DEPARTMENT_SCOPE_FORBIDDEN` | Idempotent (Read-only) | REGISTERED (TB-05 / IN_PROGRESS) |
| API-TB-06 | `GET` | `/api/v1/department-head/departures` | Tổng quan đợt khởi hành và tổng booking/số khách (aggregate, không PII/tiền) của các tour trong phạm vi | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` | Query: `fromDate?`, `toDate?`, `status?`, `tourId?`, `page`, `pageSize` | `PagedDepartmentDeparturesResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND` | Idempotent (Read-only) | REGISTERED (TB-06 / IN_PROGRESS) |
| API-TBD-001 | TBD | TBD | Các endpoint của module khác (ADM-02..05, Manager, Customer, HDV) | TBD | TBD | TBD | TBD | TBD | TBD | DRAFT |

---

## Registered Endpoint Specifications

### API-ADM01-01 — Danh sách tài khoản quản trị (ADM-01)

- **API ID / Feature ID:** `API-ADM01-01` / `ADM-01`
- **Method + path:** `GET /api/v1/admin/accounts`
- **Description:** Lấy danh sách tài khoản trong `TAI_KHOAN` có phân trang, tìm kiếm không phân biệt hoa/thường theo `ten_dang_nhap` hoặc `email`, lọc theo `role` (vai trò còn hiệu lực tại thời điểm truy vấn) và `status` (`HOAT_DONG` | `DA_KHOA`). Sắp xếp giảm dần theo `ngay_tao`, `_id`.
- **Actor:** `ADMIN`
- **Authentication:** `Authorization: Bearer <accessToken>`
- **Permission / ownership / scope:** ASP.NET Core Policy `RequireAdmin` (kiểm tra JWT role claim `ADMIN`, tài khoản gọi API còn `HOAT_DONG` và có `TAI_KHOAN_VAI_TRO` hiệu lực cho `ADMIN` trong MongoDB).
- **Request headers:** `Authorization: Bearer <JWT>`, `Accept: application/json`
- **Path/query parameters:**
  - `search` (optional, string, max 100 ký tự)
  - `role` (optional, string: `ADMIN` | `QUAN_LY_TONG` | `TRUONG_BAN` | `HDV` | `KHACH_HANG`)
  - `status` (optional, string: `HOAT_DONG` | `DA_KHOA`)
  - `page` (optional, int, mặc định `1`, tối thiểu `1`)
  - `pageSize` (optional, int, mặc định `20`, trong khoảng `1..100`)
- **Request schema + validation:** `AdminAccountValidators.ValidateListQuery`
- **Response schema (`200 OK`):** `PagedAccountsResponse` gồm `items` (`accountId`, `username`, `email`, `status`, `emailVerified`, `phoneNumber`, `roles`, `isTemporarilyLocked`, `lockedUntilUtc`, `lastLoginAtUtc`, `createdAtUtc`, `updatedAtUtc`), `totalCount`, `page`, `pageSize`, `totalPages`. **Tuyệt đối không trả `password_hash`.**
- **HTTP status codes:** `200`, `400`, `401`, `403`, `500`
- **Error codes:** `VALIDATION_ERROR` (`400`), chuẩn hóa theo `ApiError` (`application/problem+json`)
- **Pagination/filter/sort:** Có (`page`, `pageSize`, `search`, `role`, `status`; sort `ngay_tao DESC, _id DESC`)
- **Idempotency/concurrency:** Read-only idempotent
- **Rate limit:** Không áp dụng giới hạn OTP
- **Audit/logging:** Không ghi audit đọc danh sách; log ứng dụng không chứa token/mật khẩu
- **Data read/write:** Read `TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO`
- **State transitions:** Không có
- **Tests:** `AdminAccountHandlersTests`, `AdminAccountsEndpointsTests`, `AdminAccountMongoRepositoryTests`
- **Compatibility/deprecation:** Phiên bản `/api/v1` hiện hành

---

### Nhóm API-TB — Phân hệ TRUONG_BAN (TB-01..TB-06)

- **Actor & Auth:** `TRUONG_BAN`, JWT Bearer + Policy `RequireTruongBan` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active `TAI_KHOAN_VAI_TRO` + `HO_SO_NHAN_SU.trang_thai == HOAT_DONG` + active `PHAN_CONG_BAN` với `vi_tri_trong_ban = TRUONG_BAN`, `trang_thai = DANG_THAM_GIA`).
- **Department Scope & IDOR protection:** Mọi truy vấn `TOUR`/`DOT_KHOI_HANH` đều lọc `ban_id ∈ scope` ngay trong tầng MongoDB. Truy vấn theo `tourId` ngoài scope trả `404 TOUR_NOT_FOUND` (không lộ ID tồn tại); filter `departmentId` ngoài scope trả `403 DEPARTMENT_SCOPE_FORBIDDEN`; tài khoản chưa được gán phòng ban hiệu lực trả `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`.
- **State transitions (TB-04):** Chỉ cho phép từ `CHO_DUYET → DA_DUYET` (`APPROVE_TOUR`, xóa `ly_do_tu_choi`) hoặc `CHO_DUYET → TU_CHOI` (`REQUEST_TOUR_CHANGES`, bắt buộc `reason` 10–1000 ký tự). Không cho phép tự duyệt tour do chính mình tạo (`nguoi_tao_id == actorStaffProfileId` → `409 SELF_APPROVAL_NOT_ALLOWED`). Ghi `TOUR` + insert `NHAT_KY_HE_THONG` trong cùng `ITransactionUnitOfWork`.
- **Data minimization (TB-06):** `BOOKING` chỉ aggregate `count` và `sum(tong_so_nguoi)` loại trừ `DA_HUY`, `HET_HAN`; không trả PII khách hàng và không trả doanh thu/tiền (`TB-07` hoãn).
- **Tests:** `TourReviewHandlersTests`, `DepartmentHeadScopeTests`, `DepartmentHeadEndpointsTests`, `TourReviewMongoRepositoryTests`. (dùng chung cho Web ADMIN và WPF Desktop ADMIN về sau)

### API-ADM01-02 — Chi tiết tài khoản quản trị (ADM-01)

- **API ID / Feature ID:** `API-ADM01-02` / `ADM-01`
- **Method + path:** `GET /api/v1/admin/accounts/{accountId}`
- **Description:** Lấy thông tin chi tiết một tài khoản từ `TAI_KHOAN`, danh sách vai trò hiệu lực (`TAI_KHOAN_VAI_TRO` + `VAI_TRO`), thông tin khóa tạm (`failedLoginCount`, `isTemporarilyLocked`, `lockedUntilUtc`) và tóm tắt hồ sơ liên kết (`HO_SO_NHAN_SU`, `KHACH_HANG` nếu có).
- **Actor:** `ADMIN`
- **Authentication:** `Authorization: Bearer <accessToken>`
- **Permission / ownership / scope:** Policy `RequireAdmin` (live `ADMIN`)
- **Request headers:** `Authorization: Bearer <JWT>`, `Accept: application/json`
- **Path/query parameters:** `accountId` (required, string, max 64 ký tự; MongoDB ObjectId 24 hex)
- **Request schema + validation:** `AdminAccountValidators.ValidateAccountId`
- **Response schema (`200 OK`):** `AdminAccountDetailResponse` (`accountId`, `username`, `email`, `status`, `emailVerified`, `phoneNumber`, `failedLoginCount`, `isTemporarilyLocked`, `lockedUntilUtc`, `lastLoginAtUtc`, `createdAtUtc`, `updatedAtUtc`, `activeRoles[]`, `staffProfile?`, `customerProfile?`). **Tuyệt đối không trả `password_hash`.**
- **HTTP status codes:** `200`, `400`, `401`, `403`, `404`, `500`
- **Error codes:** `VALIDATION_ERROR` (`400`), `ACCOUNT_NOT_FOUND` (`404`)
- **Pagination/filter/sort:** Không áp dụng
- **Idempotency/concurrency:** Read-only idempotent
- **Rate limit:** Không áp dụng giới hạn OTP
- **Audit/logging:** Không ghi audit đọc chi tiết
- **Data read/write:** Read `TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO`, `HO_SO_NHAN_SU`, `KHACH_HANG`
- **State transitions:** Không có
- **Tests:** `AdminAccountHandlersTests`, `AdminAccountsEndpointsTests`, `AdminAccountMongoRepositoryTests`
- **Compatibility/deprecation:** Phiên bản `/api/v1` hiện hành

---

### Nhóm API-TB — Phân hệ TRUONG_BAN (TB-01..TB-06)

- **Actor & Auth:** `TRUONG_BAN`, JWT Bearer + Policy `RequireTruongBan` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active `TAI_KHOAN_VAI_TRO` + `HO_SO_NHAN_SU.trang_thai == HOAT_DONG` + active `PHAN_CONG_BAN` với `vi_tri_trong_ban = TRUONG_BAN`, `trang_thai = DANG_THAM_GIA`).
- **Department Scope & IDOR protection:** Mọi truy vấn `TOUR`/`DOT_KHOI_HANH` đều lọc `ban_id ∈ scope` ngay trong tầng MongoDB. Truy vấn theo `tourId` ngoài scope trả `404 TOUR_NOT_FOUND` (không lộ ID tồn tại); filter `departmentId` ngoài scope trả `403 DEPARTMENT_SCOPE_FORBIDDEN`; tài khoản chưa được gán phòng ban hiệu lực trả `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`.
- **State transitions (TB-04):** Chỉ cho phép từ `CHO_DUYET → DA_DUYET` (`APPROVE_TOUR`, xóa `ly_do_tu_choi`) hoặc `CHO_DUYET → TU_CHOI` (`REQUEST_TOUR_CHANGES`, bắt buộc `reason` 10–1000 ký tự). Không cho phép tự duyệt tour do chính mình tạo (`nguoi_tao_id == actorStaffProfileId` → `409 SELF_APPROVAL_NOT_ALLOWED`). Ghi `TOUR` + insert `NHAT_KY_HE_THONG` trong cùng `ITransactionUnitOfWork`.
- **Data minimization (TB-06):** `BOOKING` chỉ aggregate `count` và `sum(tong_so_nguoi)` loại trừ `DA_HUY`, `HET_HAN`; không trả PII khách hàng và không trả doanh thu/tiền (`TB-07` hoãn).
- **Tests:** `TourReviewHandlersTests`, `DepartmentHeadScopeTests`, `DepartmentHeadEndpointsTests`, `TourReviewMongoRepositoryTests`.

### API-ADM01-03 — Khóa / mở khóa hành chính tài khoản (ADM-01)

- **API ID / Feature ID:** `API-ADM01-03` / `ADM-01`
- **Method + path:** `PATCH /api/v1/admin/accounts/{accountId}/status`
- **Description:** Chuyển đổi trạng thái hành chính giữa `HOAT_DONG` và `DA_KHOA` cho một tài khoản, đồng thời ghi nhật ký vào `NHAT_KY_HE_THONG` trong cùng MongoDB Replica Set transaction.
- **Actor:** `ADMIN`
- **Authentication:** `Authorization: Bearer <accessToken>`
- **Permission / ownership / scope:** Policy `RequireAdmin` (live `ADMIN`). Danh tính người thao tác luôn lấy từ JWT đã xác thực (`ICurrentUserService`), không nhận từ body.
- **Request headers:** `Authorization: Bearer <JWT>`, `Content-Type: application/json`, `Accept: application/json`
- **Path/query parameters:** `accountId` (required, string, max 64 ký tự)
- **Request schema + validation:** `UpdateAccountStatusRequest`:
  - `status` (required, string: `"HOAT_DONG"` | `"DA_KHOA"`)
  - `reason` (optional, string, max 500 ký tự; trim khoảng trắng)
- **Response schema (`200 OK`):** `UpdateAccountStatusResponse` (`accountId`, `username`, `previousStatus`, `status`, `failedLoginCount`, `lockedUntilUtc`, `updatedAtUtc`, `auditLogId`, `message`).
- **HTTP status codes:** `200`, `400`, `401`, `403`, `404`, `409`, `500`
- **Error codes:**
  - `VALIDATION_ERROR` (`400`) — `accountId`, `status` hoặc `reason` không hợp lệ
  - `ACCOUNT_NOT_FOUND` (`404`) — không tìm thấy tài khoản
  - `CANNOT_LOCK_SELF` (`409`) — ADMIN tự khóa tài khoản đang đăng nhập
  - `CANNOT_LOCK_LAST_ADMIN` (`409`) — khóa tài khoản `ADMIN` đang hoạt động cuối cùng của hệ thống
  - `ACCOUNT_STATUS_UNCHANGED` (`409`) — trạng thái đích trùng trạng thái hiện tại
  - `INVALID_ACCOUNT_STATUS_TRANSITION` (`409`) — trạng thái nguồn hiện tại trong DB không nằm trong `{HOAT_DONG, DA_KHOA}`
- **Pagination/filter/sort:** Không áp dụng
- **Idempotency/concurrency:** Đọc lại bản ghi và đếm số `ADMIN` đang hoạt động bên trong MongoDB transaction (`ITransactionUnitOfWork`); thao tác lặp lại cùng trạng thái bị từ chối `409 ACCOUNT_STATUS_UNCHANGED`.
- **Rate limit:** Không áp dụng giới hạn OTP
- **Audit/logging:** Ghi 1 bản ghi vào `NHAT_KY_HE_THONG` (Schema V2 nguyên vẹn): `tai_khoan_id` (actor), `hanh_dong` (`LOCK_ACCOUNT` | `UNLOCK_ACCOUNT`), `ten_bang = "TAI_KHOAN"`, `id_ban_ghi`, `du_lieu_cu = { trang_thai }`, `du_lieu_moi = { trang_thai, ly_do? }`, `dia_chi_ip`, `ngay_tao`, `resource_type = "TAI_KHOAN"`, `resource_id`, `ket_qua = "THANH_CONG"`, `correlation_id`. Không lưu `password_hash`/token.
- **Data read/write:** Read `TAI_KHOAN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO`; Write `TAI_KHOAN` (`trang_thai`, `so_lan_dang_nhap_that_bai`, `khoa_den`, `ngay_cap_nhat`) + Insert `NHAT_KY_HE_THONG`.
- **State transitions:**
  - `HOAT_DONG → DA_KHOA`: khóa hành chính; giữ nguyên `so_lan_dang_nhap_that_bai` & `khoa_den`; thu hồi hiệu lực đăng nhập mới và JWT cũ ngay lập tức.
  - `DA_KHOA → HOAT_DONG`: mở khóa hành chính; reset `so_lan_dang_nhap_that_bai = 0` và `khoa_den = null` để tài khoản đăng nhập lại ngay.
  - Mọi trạng thái nguồn khác `{HOAT_DONG, DA_KHOA}` bị từ chối (`409 INVALID_ACCOUNT_STATUS_TRANSITION`) và không thay đổi dữ liệu.
- **Tests:** `AdminAccountHandlersTests`, `AdminAccountsEndpointsTests`, `AdminAccountMongoRepositoryTests`
- **Compatibility/deprecation:** Phiên bản `/api/v1` hiện hành

---

### Nhóm API-TB — Phân hệ TRUONG_BAN (TB-01..TB-06)

- **Actor & Auth:** `TRUONG_BAN`, JWT Bearer + Policy `RequireTruongBan` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active `TAI_KHOAN_VAI_TRO` + `HO_SO_NHAN_SU.trang_thai == HOAT_DONG` + active `PHAN_CONG_BAN` với `vi_tri_trong_ban = TRUONG_BAN`, `trang_thai = DANG_THAM_GIA`).
- **Department Scope & IDOR protection:** Mọi truy vấn `TOUR`/`DOT_KHOI_HANH` đều lọc `ban_id ∈ scope` ngay trong tầng MongoDB. Truy vấn theo `tourId` ngoài scope trả `404 TOUR_NOT_FOUND` (không lộ ID tồn tại); filter `departmentId` ngoài scope trả `403 DEPARTMENT_SCOPE_FORBIDDEN`; tài khoản chưa được gán phòng ban hiệu lực trả `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`.
- **State transitions (TB-04):** Chỉ cho phép từ `CHO_DUYET → DA_DUYET` (`APPROVE_TOUR`, xóa `ly_do_tu_choi`) hoặc `CHO_DUYET → TU_CHOI` (`REQUEST_TOUR_CHANGES`, bắt buộc `reason` 10–1000 ký tự). Không cho phép tự duyệt tour do chính mình tạo (`nguoi_tao_id == actorStaffProfileId` → `409 SELF_APPROVAL_NOT_ALLOWED`). Ghi `TOUR` + insert `NHAT_KY_HE_THONG` trong cùng `ITransactionUnitOfWork`.
- **Data minimization (TB-06):** `BOOKING` chỉ aggregate `count` và `sum(tong_so_nguoi)` loại trừ `DA_HUY`, `HET_HAN`; không trả PII khách hàng và không trả doanh thu/tiền (`TB-07` hoãn).
- **Tests:** `TourReviewHandlersTests`, `DepartmentHeadScopeTests`, `DepartmentHeadEndpointsTests`, `TourReviewMongoRepositoryTests`.

---

## Endpoint specification template (dành cho các module DRAFT/TBD tiếp theo)

- API ID / Feature ID:
- Method + path:
- Description:
- Actor:
- Authentication:
- Permission / ownership / scope:
- Request headers:
- Path/query parameters:
- Request schema + validation:
- Response schema:
- HTTP status codes:
- Error codes:
- Pagination/filter/sort:
- Idempotency/concurrency:
- Rate limit:
- Audit/logging:
- Data read/write:
- State transitions:
- Tests:
- Compatibility/deprecation:
