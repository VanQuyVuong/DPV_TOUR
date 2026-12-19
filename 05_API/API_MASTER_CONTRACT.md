# API Master Contract — Draft Register

**Status:** DRAFT — đăng ký từng phần theo vertical slice đã triển khai; toàn bộ API Master Contract chưa được freeze/phê duyệt tổng thể. Các module ngoài phạm vi đã đăng ký bên dưới vẫn giữ trạng thái `DRAFT` / `TBD`.

| API ID | Method | Endpoint | Purpose | Auth | Permission | Input DTO | Output DTO | Errors | Idempotency | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| API-ADM01-01 | `GET` | `/api/v1/admin/accounts` | Danh sách tài khoản phân trang, tìm kiếm (`search`) và lọc (`role`, `status`) | JWT Bearer | Policy `RequireAdmin` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active role `ADMIN`) | Query: `search`, `role`, `status`, `page`, `pageSize` | `PagedAccountsResponse` (`AdminAccountSummaryResponse[]`, không chứa `password_hash`) | `400 VALIDATION_ERROR`, `401`, `403` | Idempotent (Read-only) | IMPLEMENTED (ADM-01 / INTEGRATED) |
| API-ADM01-02 | `GET` | `/api/v1/admin/accounts/{accountId}` | Chi tiết tài khoản, vai trò hiệu lực và tóm tắt hồ sơ liên kết (`HO_SO_NHAN_SU` / `KHACH_HANG`) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId` | `AdminAccountDetailResponse` (không chứa `password_hash`) | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (ADM-01 / INTEGRATED) |
| API-ADM01-03 | `PATCH` | `/api/v1/admin/accounts/{accountId}/status` | Khóa / mở khóa hành chính tài khoản (`HOAT_DONG` ↔ `DA_KHOA`) kèm ghi `NHAT_KY_HE_THONG` trong MongoDB transaction | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId`; Body: `UpdateAccountStatusRequest` (`status`, `reason?`) | `UpdateAccountStatusResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND`, `409 CANNOT_LOCK_SELF`, `409 CANNOT_LOCK_LAST_ADMIN`, `409 ACCOUNT_STATUS_UNCHANGED`, `409 INVALID_ACCOUNT_STATUS_TRANSITION` | Non-idempotent state transition (trùng trạng thái trả `409 ACCOUNT_STATUS_UNCHANGED`) | IMPLEMENTED (ADM-01 / INTEGRATED) |
| API-ADM02-01 | `GET` | `/api/v1/admin/roles` | Danh mục 5 vai trò chính thức (`VAI_TRO`), số lượng tài khoản gán hiệu lực và quyền liên kết hiện có (`QUYEN`, `VAI_TRO_QUYEN`) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Query: `includePermissions?` (default `true`) | `AdminRoleCatalogResponse` | `401`, `403` | Idempotent (Read-only) | IMPLEMENTED (ADM-02 / INTEGRATED) |
| API-ADM02-02 | `GET` | `/api/v1/admin/accounts/{accountId}/roles` | Xem danh sách vai trò hiệu lực (`TAI_KHOAN_VAI_TRO`) và lịch sử gán/thu hồi (`LICH_SU_VAI_TRO`) của một tài khoản | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId`; Query: `historyLimit?` | `AccountRoleAssignmentsResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (ADM-02 / INTEGRATED) |
| API-ADM02-03 | `POST` | `/api/v1/admin/accounts/{accountId}/roles` | Gán mới hoặc kích hoạt lại vai trò cho tài khoản đang hoạt động + ghi `LICH_SU_VAI_TRO` & `NHAT_KY_HE_THONG` trong MongoDB transaction | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId`; Body: `AssignAccountRoleRequest` (`roleCode`, `reason?`, `endsAtUtc?`) | `AssignAccountRoleResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND`, `404 ROLE_NOT_FOUND`, `409 ACCOUNT_NOT_ACTIVE`, `409 ROLE_ALREADY_ASSIGNED` | Non-idempotent (gán trùng vai trò hiệu lực trả `409 ROLE_ALREADY_ASSIGNED`) | IMPLEMENTED (ADM-02 / INTEGRATED) |
| API-ADM02-04 | `POST` | `/api/v1/admin/accounts/{accountId}/roles/{roleCode}/revoke` | Thu hồi vai trò (`ngay_ket_thuc = utcNow`) + ghi `LICH_SU_VAI_TRO` & `NHAT_KY_HE_THONG` trong transaction (chặn tự thu hồi `ADMIN`, thu hồi `ADMIN` cuối, thu hồi vai trò cuối) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `accountId`, `roleCode`; Body: `RevokeAccountRoleRequest?` (`reason?`) | `RevokeAccountRoleResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND`, `404 ROLE_NOT_FOUND`, `409 CANNOT_REVOKE_OWN_ADMIN_ROLE`, `409 CANNOT_REVOKE_LAST_ADMIN_ROLE`, `409 CANNOT_REVOKE_LAST_ROLE`, `409 ROLE_NOT_ASSIGNED` | Non-idempotent state transition | IMPLEMENTED (ADM-02 / INTEGRATED) |
| API-ADM03-01 | `GET` | `/api/v1/admin/audit-logs` | Tra cứu phân trang và lọc đa tiêu chí nhật ký hệ thống (`NHAT_KY_HE_THONG`, append-only chỉ đọc, lọc dữ liệu nhạy cảm) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Query: `action`, `resourceType`, `tableName`, `actorAccountId`, `resourceId`, `result`, `fromUtc`, `toUtc`, `search`, `page`, `pageSize` | `PagedAuditLogsResponse` | `400 VALIDATION_ERROR`, `401`, `403` | Idempotent (Read-only) | IMPLEMENTED (ADM-03 / INTEGRATED) |
| API-ADM03-02 | `GET` | `/api/v1/admin/audit-logs/{auditLogId}` | Xem chi tiết chỉ đọc một bản ghi `NHAT_KY_HE_THONG` kèm `du_lieu_cu` / `du_lieu_moi` đã sanitize | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `auditLogId` | `AdminAuditLogDetailResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 AUDIT_LOG_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (ADM-03 / INTEGRATED) |
| API-ADM04-01 | `GET` | `/api/v1/admin/profile/me` | Xem hồ sơ bản thân ADMIN (danh tính 100% từ JWT `ICurrentUserService`), hồ sơ nhân sự liên kết (nếu có) và chính sách cấp tài khoản đặc quyền (`--seed-admin`) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | — | `AdminSelfProfileResponse` | `401`, `403`, `403 ACCOUNT_NOT_ACTIVE`, `404 ACCOUNT_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (ADM-04 / INTEGRATED) |
| API-ADM04-02 | `PATCH` | `/api/v1/admin/profile/me` | Cập nhật các trường liên hệ an toàn của chính ADMIN (`TAI_KHOAN.so_dien_thoai` và trường an toàn trên `HO_SO_NHAN_SU` nếu có) + ghi `NHAT_KY_HE_THONG` trong transaction | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Body: `UpdateAdminSelfProfileRequest` (`phoneNumber?`, `fullName?`, `birthDateUtc?`, `clearBirthDate`, `gender?`, `address?`, `note?`) | `UpdateAdminSelfProfileResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `404 ACCOUNT_NOT_FOUND`, `409 STAFF_PROFILE_NOT_FOUND` | Idempotent for identical payload | IMPLEMENTED (ADM-04 / INTEGRATED) |
| API-ADM05-01 | `GET` | `/api/v1/admin/dashboard` | Tổng quan Dashboard quản trị số liệu thật từ MongoDB (tài khoản theo trạng thái/vai trò, tổ chức/danh mục, tour/đợt/booking theo trạng thái, nhật ký gần đây; không gồm doanh thu/tiền) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Query: `recentAuditLimit?` | `AdminDashboardSummaryResponse` | `400 VALIDATION_ERROR`, `401`, `403` | Idempotent (Read-only) | IMPLEMENTED (ADM-05 / INTEGRATED) |
| API-ADM05-02 | `GET` | `/api/v1/admin/catalogs/{catalogType}` | Tra cứu phân trang chỉ đọc 6 danh mục nền tảng (`departments`, `tour-types`, `countries`, `provinces`, `places`, `languages`) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route: `catalogType`; Query: `search?`, `status?`, `page`, `pageSize` | `PagedAdminCatalogResponse` | `400 VALIDATION_ERROR`, `401`, `403` | Idempotent (Read-only) | IMPLEMENTED (ADM-05 / INTEGRATED) |
| API-TB-01 | `GET` | `/api/v1/department-head/dashboard` | Tổng quan phòng ban được phân công (`TRUONG_BAN`): số lượng tour theo trạng thái, tối đa 5 tour chờ duyệt, tối đa 5 đợt sắp khởi hành, tổng chỗ đặt/sức chứa | JWT Bearer | Policy `RequireTruongBan` (live `TRUONG_BAN` + active `PHAN_CONG_BAN`) | — | `DepartmentHeadDashboardResponse` | `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED` | Idempotent (Read-only) | IMPLEMENTED (TB-01 / INTEGRATED) |
| API-TB-02 | `GET` | `/api/v1/department-head/tours/review-queue` | Hàng chờ duyệt tour (`trang_thai = CHO_DUYET`) trong phạm vi phòng ban của `TRUONG_BAN` | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` | Query: `search?`, `departmentId?`, `page`, `pageSize` | `PagedTourReviewQueueResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `403 DEPARTMENT_SCOPE_FORBIDDEN` | Idempotent (Read-only) | IMPLEMENTED (TB-02 / INTEGRATED) |
| API-TB-03 | `GET` | `/api/v1/department-head/tours/{tourId}` | Chi tiết sản phẩm tour phục vụ duyệt (thông tin Schema V2, điểm đến, tóm tắt đợt, lần duyệt cuối và lịch sử duyệt từ `NHAT_KY_HE_THONG`) | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` + `tour.ban_id ∈ scope` | Route: `tourId` | `TourReviewDetailResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (TB-03 / INTEGRATED) |
| API-TB-04a | `POST` | `/api/v1/department-head/tours/{tourId}/approve` | Duyệt tour trong phạm vi (`CHO_DUYET → DA_DUYET`) và ghi `NHAT_KY_HE_THONG` trong MongoDB transaction | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` + `tour.ban_id ∈ scope` | Route: `tourId` | `TourReviewActionResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND`, `409 INVALID_TOUR_STATUS_TRANSITION`, `409 SELF_APPROVAL_NOT_ALLOWED` | Non-idempotent state transition | IMPLEMENTED (TB-04 / INTEGRATED) |
| API-TB-04b | `POST` | `/api/v1/department-head/tours/{tourId}/request-changes` | Yêu cầu chỉnh sửa tour (`CHO_DUYET → TU_CHOI`) kèm `ly_do_tu_choi` bắt buộc và ghi `NHAT_KY_HE_THONG` trong transaction | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` + `tour.ban_id ∈ scope` | Route: `tourId`; Body: `RequestTourChangesRequest` (`reason`) | `TourReviewActionResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND`, `409 INVALID_TOUR_STATUS_TRANSITION`, `409 SELF_APPROVAL_NOT_ALLOWED` | Non-idempotent state transition | IMPLEMENTED (TB-04 / INTEGRATED) |
| API-TB-05 | `GET` | `/api/v1/department-head/tours` | Danh sách tour thuộc phòng ban được phân công (ẩn `NHAP` mặc định; lọc `status`, `search`, `departmentId`) | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` | Query: `status?`, `search?`, `departmentId?`, `page`, `pageSize` | `PagedDepartmentToursResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `403 DEPARTMENT_SCOPE_FORBIDDEN` | Idempotent (Read-only) | IMPLEMENTED (TB-05 / INTEGRATED) |
| API-TB-06 | `GET` | `/api/v1/department-head/departures` | Tổng quan đợt khởi hành và tổng booking/số khách (aggregate, không PII/tiền) của các tour trong phạm vi | JWT Bearer | Policy `RequireTruongBan` + active `PHAN_CONG_BAN` | Query: `fromDate?`, `toDate?`, `status?`, `tourId?`, `page`, `pageSize` | `PagedDepartmentDeparturesResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`, `404 TOUR_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (TB-06 / INTEGRATED) |
| API-HDV01-01 | `GET` | `/api/v1/guides/me/departures` | Lịch các đợt khởi hành được phân công cho chính HDV đăng nhập (`PHAN_CONG_HDV` hiệu lực, lọc `scope`, `departureStatus`, `guideRole`, `search`, khoảng ngày, phân trang) | JWT Bearer | Policy `RequireHdv` (live `HDV` + `JWT sub → HO_SO_NHAN_SU → PHAN_CONG_HDV`) | Query: `GetGuideDeparturesRequest` (`scope?`, `departureStatus?`, `guideRole?`, `search?`, `fromDateUtc?`, `toDateUtc?`, `page`, `pageSize`) | `PagedGuideDeparturesResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 ACCOUNT_NOT_ACTIVE`, `403 GUIDE_ROLE_REQUIRED` | Idempotent (Read-only) | IMPLEMENTED (HDV-01 / INTEGRATED) |
| API-HDV02-01 | `GET` | `/api/v1/departures/{departureId}/guide-detail` | Chi tiết vận hành đợt khởi hành được phân công (lịch trình `LICH_TRINH`, điểm đến `TOUR_DIA_DIEM`, đồng nghiệp `PHAN_CONG_HDV`, liên hệ ban, ghi chú `TIEN_TRINH_TOUR` chỉ đọc; ẩn toàn bộ dữ liệu giá/tiền) | JWT Bearer | Policy `RequireHdv` + active `PHAN_CONG_HDV` cho `departureId` | Route: `departureId` | `GuideDepartureDetailResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 GUIDE_ROLE_REQUIRED`, `403 GUIDE_DEPARTURE_ACCESS_DENIED`, `404 DEPARTURE_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (HDV-02 / INTEGRATED) |
| API-HDV03-01 | `GET` | `/api/v1/departures/{departureId}/passengers` | Danh sách hành khách tối thiểu (`HANH_KHACH`) thuộc các booking hợp lệ (`DA_XAC_NHAN \| DA_THANH_TOAN \| HOAN_THANH`) của đợt được phân công (chỉ hiện SĐT người liên hệ, che `so_giay_to` dạng `****XXXX`, không trả tiền/email/địa chỉ) | JWT Bearer | Policy `RequireHdv` + active `PHAN_CONG_HDV` cho `departureId` | Route: `departureId`; Query: `GetGuidePassengersRequest` (`search?`, `passengerType?`, `page`, `pageSize`) | `PagedGuidePassengersResponse` | `400 VALIDATION_ERROR`, `401`, `403`, `403 GUIDE_ROLE_REQUIRED`, `403 GUIDE_DEPARTURE_ACCESS_DENIED`, `404 DEPARTURE_NOT_FOUND` | Idempotent (Read-only) | IMPLEMENTED (HDV-03 / INTEGRATED) |
| API-ADM06-01..04 | `GET` / `POST` / `PUT` / `DELETE` | `/api/v1/admin/tours` & `/api/v1/admin/tours/{tourId}` | Quản lý toàn bộ danh sách, chi tiết, tạo, cập nhật (kèm ảnh bìa + gallery nhiều slot) và xóa tour (chặn xóa khi đã có đợt/booking) | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Query/Body `CreateOrUpdateAdminTourRequest` | `PagedAdminToursResponse`, `AdminTourDetailResponse` | `400`, `401`, `403`, `404`, `409` | Read idempotent; CRUD có kiểm tra trùng mã & ràng buộc | IMPLEMENTED (ADM-06 / INTEGRATED) |
| API-ADM06-05..08 | `POST` | `/api/v1/admin/tours/{tourId}/{approve\|reject\|publish\|discontinue}` | Duyệt (`CHO_DUYET→DA_DUYET`), từ chối (`CHO_DUYET→TU_CHOI`), công khai mở bán (`DA_DUYET→CONG_KHAI`) và ngừng bán (`DA_DUYET\|CONG_KHAI→NGUNG_BAN`) kèm `NHAT_KY_HE_THONG` trong transaction | JWT Bearer | Policy `RequireAdmin` (live `ADMIN`) | Route `tourId`; Body `reason` (khi `reject`) | `AdminTourActionResponse` | `400`, `401`, `403`, `404`, `409 INVALID_TOUR_STATUS_TRANSITION` | Non-idempotent state transition (optimistic concurrency) | IMPLEMENTED (ADM-06 / INTEGRATED) |
| API-MGR01-01..09 | `GET` / `POST` / `PUT` / `PATCH` | `/api/v1/manager/{dashboard\|lookups\|departments*}` | Tổng quan vận hành, tra cứu danh mục, CRUD phòng ban (`BAN`), đổi trạng thái và phân công / kết thúc phân công nhân sự (`PHAN_CONG_BAN`) | JWT Bearer | Policy `RequireQuanLyTong` (live `QUAN_LY_TONG`) | Query/Body `ManagerDepartment*Request` | `ManagerDashboardResponse`, `ManagerLookupsResponse`, `ManagerDepartment*Response` | `400`, `401`, `403`, `404`, `409` | Read idempotent; write dùng MongoDB transaction + audit | IMPLEMENTED (MGR-01 / INTEGRATED) |
| API-MGR02-01..08 | `GET` / `POST` / `PUT` | `/api/v1/manager/tours*` (`submit`, `publish`, `discontinue`, `return-to-draft`) | CRUD sản phẩm tour (`TOUR`, `TOUR_DIA_DIEM`, `anh_bia_url`, `hinh_anh[]`) và chuyển trạng thái (`NHAP→CHO_DUYET`, `DA_DUYET→CONG_KHAI`, `CONG_KHAI→NGUNG_BAN`, `TU_CHOI→NHAP`) | JWT Bearer | Policy `RequireQuanLyTong` (live `QUAN_LY_TONG`) | Query/Body `CreateOrUpdateManagerTourRequest` | `PagedManagerToursResponse`, `ManagerTourDetailResponse` | `400`, `401`, `403`, `404`, `409` | Read idempotent; state transitions ghi `NHAT_KY_HE_THONG` | IMPLEMENTED (MGR-02 / INTEGRATED) |
| API-MGR03-01..08 | `GET` / `POST` / `PUT` / `PATCH` | `/api/v1/manager/departures*` (`status`, `itinerary`, `guides`, `guides/{assignmentId}/cancel`) | CRUD đợt khởi hành (`DOT_KHOI_HANH`), đổi trạng thái đợt, cập nhật lịch trình ngày (`LICH_TRINH`), phân công & hủy phân công HDV (`PHAN_CONG_HDV`) | JWT Bearer | Policy `RequireQuanLyTong` (live `QUAN_LY_TONG`) | Query/Body `ManagerDeparture*Request` | `PagedManagerDeparturesResponse`, `ManagerDepartureDetailResponse` | `400`, `401`, `403`, `404`, `409` | Read idempotent; kiểm tra trùng lịch HDV & transaction | IMPLEMENTED (MGR-03 / INTEGRATED) |
| API-MEDIA-01 | `POST` | `/api/v1/media/tours` | Upload trực tiếp ảnh tour (`.jpg`, `.jpeg`, `.png`, `.webp`, ≤ 5MB) lưu tại `/uploads/tours/...` trả về URL tương đối | JWT Bearer | Policy `RequireAdminOrQuanLyTong` | `multipart/form-data` (`file`) | `UploadTourImageResponse` (`url`, `fileName`, `contentType`, `sizeBytes`) | `400`, `401`, `403` | Non-idempotent (tạo tên file GUID mới) | IMPLEMENTED (MEDIA / INTEGRATED) |
| API-PUB-DEP-01..02 | `GET` | `/api/v1/departures/public` & `/api/v1/departures/public/{departureId}` | Danh sách & chi tiết công khai từng đợt khởi hành đang mở bán (`MO_BAN`, `SAP_DAY`) theo mô hình mỗi đợt là 1 thẻ hành trình độc lập | Anonymous / Optional JWT | Public | Query: `search`, `tourType`, `fromDate`, `toDate`, `page`, `pageSize` | `PagedPublicDeparturesResponse`, `PublicDepartureDetailResponse` | `400`, `404` | Idempotent (Read-only) | IMPLEMENTED (CUS-PUBLIC / INTEGRATED) |
| API-CUS-01..11 | `GET` / `POST` / `PUT` / `DELETE` | `/api/v1/tours*`, `/api/v1/customer/profile`, `/api/v1/customer/wishlist/{tourId}`, `/api/v1/bookings*` (`payments/simulate`, `invoice`) | Xem tour & đợt, quản lý hồ sơ khách hàng (`KHACH_HANG` + `COUNTERS`), yêu thích (`TOUR_YEU_THICH`), tạo booking (`BOOKING` + `HANH_KHACH`), thanh toán mô phỏng (`THANH_TOAN`) và xem hóa đơn + QR | Public (`/tours*`) / JWT `RequireKhachHang` | Live `KHACH_HANG` + ownership check theo `tai_khoan_id` | Request tương ứng từng endpoint | Response tương ứng từng endpoint | `400`, `401`, `403`, `404`, `409` | Read idempotent; Booking/Payment dùng MongoDB transaction | IMPLEMENTED (CUS-01..05 / INTEGRATED) |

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
- **Compatibility/deprecation:** Phiên bản `/api/v1` hiện hành (dùng chung cho Web ADMIN và WPF Desktop ADMIN về sau)

---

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

### Nhóm API-ADM02..ADM05 — Phân hệ ADMIN mở rộng (`ADM-02`..`ADM-05`)

- **Actor & Auth:** `ADMIN`, JWT Bearer + Policy `RequireAdmin` (`ActiveRoleAuthorizationHandler` kiểm tra live `TAI_KHOAN.trang_thai == HOAT_DONG` và `TAI_KHOAN_VAI_TRO` hiệu lực cho `ADMIN`).
- **ADM-02 (`AdminRolesController`, `API-ADM02-01..04`):** Quản lý danh mục 5 vai trò (`VAI_TRO`), xem vai trò & lịch sử của tài khoản (`TAI_KHOAN_VAI_TRO`, `LICH_SU_VAI_TRO`), gán mới/kích hoạt lại (tương thích unique index `uq_tai_khoan_vai_tro`) và thu hồi (`ngay_ket_thuc = utcNow`) trong cùng `ITransactionUnitOfWork` + ghi `LICH_SU_VAI_TRO` & `NHAT_KY_HE_THONG` (`ASSIGN_ROLE` / `REVOKE_ROLE`). Chặn tự thu hồi `ADMIN`, thu hồi `ADMIN` cuối cùng, thu hồi vai trò cuối cùng, gán vai trò cho tài khoản không `HOAT_DONG`.
- **ADM-03 (`AdminAuditLogsController`, `API-ADM03-01..02`):** Tra cứu phân trang & chi tiết chỉ đọc trên `NHAT_KY_HE_THONG` (append-only; không mở `POST`/`PUT`/`PATCH`/`DELETE`), tích hợp sanitizer lọc bỏ các key nhạy cảm (`password*`, `token*`, `otp*`, `secret*`, `credential*`, `api_key*`, `private_key*`) ở cả tầng Infrastructure và Application.
- **ADM-04 (`AdminProfileController`, `API-ADM04-01..02`):** Đọc/cập nhật hồ sơ bản thân ADMIN lấy danh tính 100% từ `ICurrentUserService` (không nhận `accountId` từ client); cập nhật chỉ các trường liên hệ an toàn trên `TAI_KHOAN`/`HO_SO_NHAN_SU` kèm ghi `NHAT_KY_HE_THONG` trong transaction; trả kèm thông tin chính sách tạo tài khoản đặc quyền (`--seed-admin`, tắt public signup nội bộ).
- **ADM-05 (`AdminDashboardController`, `API-ADM05-01..02`):** Dashboard số liệu thật từ MongoDB (không gồm doanh thu/tiền) và tra cứu chỉ đọc 6 danh mục nền tảng (`departments`, `tour-types`, `countries`, `provinces`, `places`, `languages`).
- **Tests:** `AdminRolesHandlersTests`, `AdminAuditLogsHandlersTests`, `AdminProfileHandlersTests`, `AdminDashboardHandlersTests`, `AdminModuleEndpointsTests`, `AdminModuleMongoRepositoryTests`.

---

### Nhóm API-TB — Phân hệ TRUONG_BAN (TB-01..TB-06)

- **Actor & Auth:** `TRUONG_BAN`, JWT Bearer + Policy `RequireTruongBan` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active `TAI_KHOAN_VAI_TRO` + `HO_SO_NHAN_SU.trang_thai == HOAT_DONG` + active `PHAN_CONG_BAN` với `vi_tri_trong_ban = TRUONG_BAN`, `trang_thai = DANG_THAM_GIA`).
- **Department Scope & IDOR protection:** Mọi truy vấn `TOUR`/`DOT_KHOI_HANH` đều lọc `ban_id ∈ scope` ngay trong tầng MongoDB. Truy vấn theo `tourId` ngoài scope trả `404 TOUR_NOT_FOUND` (không lộ ID tồn tại); filter `departmentId` ngoài scope trả `403 DEPARTMENT_SCOPE_FORBIDDEN`; tài khoản chưa được gán phòng ban hiệu lực trả `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`.
- **State transitions (TB-04):** Chỉ cho phép từ `CHO_DUYET → DA_DUYET` (`APPROVE_TOUR`, xóa `ly_do_tu_choi`) hoặc `CHO_DUYET → TU_CHOI` (`REQUEST_TOUR_CHANGES`, bắt buộc `reason` 10–1000 ký tự). Không cho phép tự duyệt tour do chính mình tạo (`nguoi_tao_id == actorStaffProfileId` → `409 SELF_APPROVAL_NOT_ALLOWED`). Ghi `TOUR` + insert `NHAT_KY_HE_THONG` trong cùng `ITransactionUnitOfWork`.
- **Data minimization (TB-06):** `BOOKING` chỉ aggregate `count` và `sum(tong_so_nguoi)` loại trừ `DA_HUY`, `HET_HAN`; không trả PII khách hàng và không trả doanh thu/tiền (`TB-07` hoãn).
- **Tests:** `TourReviewHandlersTests`, `DepartmentHeadEndpointsTests`, `TourReviewMongoRepositoryTests`.

---

### Nhóm API-HDV — Phân hệ HDV (HDV-01..HDV-03)

- **Actor & Auth:** `HDV`, JWT Bearer + Policy `RequireHdv` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active `TAI_KHOAN_VAI_TRO` cho `HDV`). Danh tính HDV và phạm vi đợt được phân công luôn suy ra phía server theo chuỗi `JWT sub → HO_SO_NHAN_SU → PHAN_CONG_HDV` (trạng thái hiệu lực `DA_PHAN_CONG | DA_XAC_NHAN | DANG_THAM_GIA`), không tin tham số từ client.
- **Assignment Scope & IDOR protection:** Truy cập `departureId` không thuộc phân công hiệu lực của HDV gọi API trả `403 GUIDE_DEPARTURE_ACCESS_DENIED`; `departureId` không tồn tại trả `404 DEPARTURE_NOT_FOUND`; tài khoản HDV chưa có `HO_SO_NHAN_SU` ở `HDV-01` trả trạng thái rỗng an toàn (`hasStaffProfile: false`, `items: []`).
- **Data minimization & privacy (`HDV-02`, `HDV-03`):** Ẩn toàn bộ dữ liệu giá tour/đợt, tổng tiền booking, thông tin thanh toán (`THANH_TOAN`), email và địa chỉ khách hàng. `HDV-03` chỉ đọc `HANH_KHACH` từ các `BOOKING` có trạng thái `DA_XAC_NHAN | DA_THANH_TOAN | HOAN_THANH`, chỉ hiển thị SĐT khi `la_nguoi_lien_he == true`, và che `so_giay_to` dạng `****XXXX`.
- **Read-only scope:** `HDV-04`..`HDV-06` (điểm danh, đổi trạng thái đợt, ghi nhận sự cố mới) bị hoãn/`BLOCKED` — chỉ đọc ghi chú `TIEN_TRINH_TOUR` có sẵn trong `HDV-02`.
- **Tests:** `GuideScheduleHandlersTests`, `GuidesEndpointsTests`, `GuideScheduleMongoRepositoryTests`.

---

### Nhóm API-ADM06 — Quản lý & Duyệt Tour cho ADMIN (`AdminToursController`)

- **Actor & Auth:** `ADMIN`, JWT Bearer + Policy `RequireAdmin`.
- **Phạm vi:** Quản lý toàn bộ `TOUR` trên hệ thống (`GET /api/v1/admin/tours`, `GET/PUT/DELETE /api/v1/admin/tours/{tourId}`, `POST /api/v1/admin/tours`), kèm ảnh bìa (`anh_bia_url`) và danh sách ảnh đa vị trí (`hinh_anh[]` với `GALLERY | GIOI_THIEU | DIEM_DEN | LICH_TRINH`).
- **Chuyển trạng thái (`POST /api/v1/admin/tours/{tourId}/{approve|reject|publish|discontinue}`):** Hỗ trợ đầy đủ `CHO_DUYET → DA_DUYET`, `CHO_DUYET → TU_CHOI`, `DA_DUYET → CONG_KHAI`, `DA_DUYET | CONG_KHAI → NGUNG_BAN` với optimistic concurrency và ghi `NHAT_KY_HE_THONG` trong cùng `ITransactionUnitOfWork`.
- **Tests:** `AdminTourDecisionCommandHandlerTests`, `AdminToursEndpointsTests`.

---

### Nhóm API-MGR — Phân hệ QUAN_LY_TONG (`ManagerController`, `MGR-01`..`MGR-03`)

- **Actor & Auth:** `QUAN_LY_TONG`, JWT Bearer + Policy `RequireQuanLyTong` (live `TAI_KHOAN.trang_thai == HOAT_DONG` + active `TAI_KHOAN_VAI_TRO` cho `QUAN_LY_TONG`).
- **MGR-01 (Phòng ban & Phân công):** `GET /api/v1/manager/dashboard`, `GET /api/v1/manager/lookups`, `GET/POST/PUT /api/v1/manager/departments*`, `PATCH /api/v1/manager/departments/{departmentId}/status`, `POST /api/v1/manager/departments/{departmentId}/assignments`, `POST .../assignments/{assignmentId}/end`.
- **MGR-02 (Sản phẩm Tour):** `GET/POST /api/v1/manager/tours`, `GET/PUT /api/v1/manager/tours/{tourId}` (hỗ trợ `anh_bia_url` và `hinh_anh[]` kết hợp `POST /api/v1/media/tours`), cùng các lệnh chuyển trạng thái `submit`, `publish`, `discontinue`, `return-to-draft`.
- **MGR-03 (Đợt khởi hành, Lịch trình & Phân công HDV):** `GET/POST/PUT /api/v1/manager/departures*`, `PATCH .../status`, `PUT .../itinerary`, `POST .../guides`, `POST .../guides/{assignmentId}/cancel`.
- **Tests:** `ManagerHandlersTests`, `ManagerEndpointsTests`.

---

### Nhóm API-MEDIA, API-PUB-DEP & API-CUS — Media, Đợt công khai & Khách hàng

- **Media (`MediaController`):** `POST /api/v1/media/tours` (`RequireAdminOrQuanLyTong`) nhận `multipart/form-data` ảnh `.jpg/.jpeg/.png/.webp` (≤ 5MB), lưu tĩnh dưới `/uploads/tours/`.
- **Đợt khởi hành công khai (`PublicDeparturesController`):** `GET /api/v1/departures/public` và `GET /api/v1/departures/public/{departureId}` hiển thị mỗi đợt khởi hành là một hành trình mở bán độc lập (`MO_BAN`, `SAP_DAY`).
- **Khách hàng (`ToursController`, `CustomerProfileController`, `CustomerWishlistController`, `BookingsController`):** Xem tour/đợt công khai, quản lý hồ sơ `KHACH_HANG` (tự sinh mã `KH-000001` từ `COUNTERS`), yêu thích (`TOUR_YEU_THICH`), tạo booking (`BOOKING` + `HANH_KHACH` trong transaction), thanh toán mô phỏng (`THANH_TOAN`) và hóa đơn + QR tổng hợp.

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
