# MANAGER (`QUAN_LY_TONG`) — Mini Web Role Guide

> **Thông điệp đồng bộ quan trọng dành cho thành viên phụ trách `QUAN_LY_TONG`:**
> Toàn bộ phạm vi chức năng `MGR-01`, `MGR-02`, `MGR-03` của `QUAN_LY_TONG` **được giữ nguyên hoàn toàn** — KHÔNG tự động chuyển giao chức năng của `QUAN_LY_TONG` sang `TRUONG_BAN`. Việc bổ sung `TRUONG_BAN` và `HDV` chỉ bổ sung lớp duyệt tour theo phòng ban và lớp xem lịch dẫn tour, đòi hỏi `QUAN_LY_TONG` tuân thủ đúng **hợp đồng dữ liệu Schema V2** ở Mục 5 để cả 5 phân hệ chạy khớp nhau.

---

## 1. Mục tiêu phân hệ
Quản lý danh mục phòng ban (`BAN`) và phân công tổ chức, tạo và bảo trì sản phẩm tour (`TOUR`), quản lý đợt khởi hành (`DOT_KHOI_HANH`) bao gồm lịch trình, giá bán, sức chứa và điều phối liên quan trong phạm vi được duyệt của Mini Web.

## 2. Actor / Role code chính xác
- **Role code (`VAI_TRO.ma_vai_tro`):** `QUAN_LY_TONG`
- **ASP.NET Core Policy:** `RequireQuanLyTong` (đã có sẵn trong `AuthServiceCollectionExtensions.cs`, kiểm tra sống `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO` qua `ActiveRoleAuthorizationHandler`)
- **Workspace Guard Endpoint:** `GET /api/v1/workspaces/quan-ly-tong` (đã có sẵn trong `RoleWorkspacesController.cs`)
- **Web Route chuẩn đề xuất:** `/role/quan-ly-tong/*` (khớp sẵn `OFFICIAL_ROLE_ROUTES.QUAN_LY_TONG` trong `03_SOURCE_CODE/DPV.Web/lib/api/auth-client.ts`, không cần sửa `auth-client.ts`)

## 3. Danh sách chức năng & Trạng thái xác minh thực tế

| Function ID | Chức năng | Trạng thái xác minh từ code / Git | Ghi chú đối chiếu |
|---|---|---|---|
| `MGR-01` | Quản lý phòng ban (`BAN`, `PHAN_CONG_BAN` theo phạm vi được duyệt) | **Đang phát triển riêng / Chưa có Backend API & Web thật trên nhánh hiện tại** | `DPV.Application/Features/Departments/` trên nhánh hiện tại chưa có code Manager; `app/role/quan-ly-tong/page.tsx` mới là `RolePlaceholderView`. |
| `MGR-02` | Quản lý sản phẩm tour (`TOUR`, `LOAI_TOUR`, `TOUR_DIA_DIEM`, lifecycle gửi duyệt/sửa/công khai) | **Đang phát triển riêng / Chưa có Backend API & Web thật trên nhánh hiện tại** | `DPV.Application/Features/Tours/` chưa có code Manager; nhánh `feature/Vuong_fe_manager` chỉ có UI template WPF Desktop cũ. |
| `MGR-03` | Quản lý đợt khởi hành (`DOT_KHOI_HANH`, lịch/giá/sức chứa, `LICH_TRINH`, phân công `PHAN_CONG_HDV` nếu thuộc phạm vi duyệt) | **Đang phát triển riêng / Chưa có Backend API & Web thật trên nhánh hiện tại** | `DPV.Application/Features/Departures/` chưa có code Manager. |

> **Lưu ý về tài liệu cũ:** Không nhầm UI template Desktop ở `feature/Vuong_fe_manager` hay danh sách rút gọn cũ trong các bản nháp trước là code đã hoàn thành. Luôn bám đúng 3 mã chuẩn `MGR-01`, `MGR-02`, `MGR-03` trong [FUNCTIONS/README.md](FUNCTIONS/README.md).

### Ngoài phạm vi / Đã cắt giảm (KHÔNG tự triển khai)
- Không quản lý tài khoản, khóa/mở khóa tài khoản hay gán/thu hồi vai trò hệ thống (thuộc `ADMIN` — `ADM-01`, `ADM-02`).
- Không thay thế `TRUONG_BAN` thực hiện hành động duyệt tour của ban (`TB-04`).
- Không làm cổng thanh toán tiền thật, đối soát kế toán, hoàn tiền tự động (`DOI_SOAT_GIAO_DICH`, `HOAN_TIEN`). *(Luồng thanh toán mô phỏng `THANH_TOAN` và hóa đơn/QR thuộc phạm vi mua tour của `KHACH_HANG`.)*
- Không làm báo cáo doanh thu/BI phức tạp, bảng lương, chấm công, hợp đồng nhân sự, hoa hồng, chi phí nội bộ.
- Không làm quản lý nhà cung cấp (khách sạn/nhà hàng/vận chuyển), CRM, chat, marketing, loyalty, GPS hay Mobile app.
- Không tạo POC collections (`departments`, `tours`, `departures`) hoặc database riêng.

## 4. Phân biệt rõ với `TRUONG_BAN` & Giới hạn quyền truy cập dữ liệu

| Tiêu chí | `QUAN_LY_TONG` (`MGR-01`..`MGR-03`) | `TRUONG_BAN` (`TB-01`..`TB-06`) |
|---|---|---|
| Trách nhiệm chính | Tạo/cập nhật phòng ban, tạo/sửa/gửi duyệt/công khai sản phẩm tour, quản lý đợt khởi hành & sức chứa | Chỉ xem tổng quan, duyệt (`DA_DUYET`) hoặc yêu cầu chỉnh sửa (`TU_CHOI`) tour, và theo dõi tour/đợt trong ban được phân công |
| Phạm vi dữ liệu | Theo phạm vi tổ chức được phê duyệt *(không mặc định toàn quyền không giới hạn trên mọi dữ liệu HR/tài chính/PII khách nếu tài liệu chưa xác nhận)* | Bị khóa cứng chỉ trong `ban_id` thuộc `PHAN_CONG_BAN` hiệu lực của chính mình |
| Quyền tạo/sửa `TOUR` & `DOT_KHOI_HANH` | Có (chủ sở hữu sản phẩm/đợt trong phạm vi Mini Web) | **KHÔNG** (chỉ đọc + duyệt/trả về sửa) |

- Backend **bắt buộc** enforce policy `RequireQuanLyTong`, kiểm tra dữ liệu tồn tại, state transition hợp lệ và không tin ID người thao tác do client gửi (lấy từ `ICurrentUserService` → `HO_SO_NHAN_SU`).
- Không trả `password_hash`, token, secret hoặc PII khách hàng không cần thiết.

## 5. Thành phần dùng chung phụ thuộc & Hợp đồng đồng bộ với 4 phân hệ còn lại

### 5.1. Hợp đồng dữ liệu Schema V2 BẮT BUỘC để chạy khớp với `TRUONG_BAN`, `HDV` và `KHACH_HANG`
1. **Liên kết `HO_SO_NHAN_SU._id`:**
   - `TOUR.nguoi_tao_id`, `PHAN_CONG_BAN.nhan_su_id`, `PHAN_CONG_HDV.nhan_su_id` phải lưu **`HO_SO_NHAN_SU._id`** (ánh xạ từ `TAI_KHOAN._id` qua `HO_SO_NHAN_SU.tai_khoan_id`), **KHÔNG** lưu `TAI_KHOAN._id`.
   - `TOUR.ban_id` phải trỏ đúng `BAN._id` hợp lệ để `TRUONG_BAN` lọc được tour thuộc ban của mình.
2. **Kiểu dữ liệu tiền tệ:** Các trường `gia_nguoi_lon`, `gia_tre_em`, `gia_em_be` trong `TOUR` và `DOT_KHOI_HANH` phải lưu đúng BSON **`Decimal128`** theo validator Schema V2.
3. **Đồng bộ vòng đời trạng thái `TOUR.trang_thai` (6 giá trị Schema V2):**
   - `NHAP` → `CHO_DUYET` (Manager gửi duyệt)
   - `CHO_DUYET` → `DA_DUYET` hoặc `TU_CHOI` + `ly_do_tu_choi` (`TRUONG_BAN` thực hiện tại `TB-04`)
   - `TU_CHOI` → `NHAP` / `CHO_DUYET` (Manager chỉnh sửa và gửi duyệt lại)
   - `DA_DUYET` → `CONG_KHAI` (Manager công khai để `KHACH_HANG` xem ở `CUS-03`) và `CONG_KHAI` → `NGUNG_BAN`
   *(Lưu ý: State machine chi tiết vẫn cần phê duyệt chính thức tại `02_BUSINESS/STATE_TRANSITION_CATALOG.md`.)*
4. **Đồng bộ `DOT_KHOI_HANH` & `PHAN_CONG_HDV` cho `HDV` (`HDV-01`..`HDV-03`):**
   - `DOT_KHOI_HANH.trang_thai` dùng đúng 8 enum Schema V2 (`MOI_TAO`, `MO_DANG_KY`, `DA_DAY`, `DONG_DANG_KY`, `DA_KHOI_HANH`, `DANG_DI`, `DA_HOAN_THANH`, `DA_HUY`); số chỗ `so_cho_da_dat` do Backend quản lý nguyên tử.
   - Nếu phân công HDV trong `PHAN_CONG_HDV`, `trang_thai` active phải dùng một trong `DA_PHAN_CONG | DA_XAC_NHAN | DANG_THAM_GIA` (khi hủy gán dùng `DA_HUY | TU_CHOI`) để khớp logic truy vấn của phân hệ `HDV`.
   - Nếu phân công Trưởng ban trong `PHAN_CONG_BAN`, dùng `vi_tri_trong_ban = "TRUONG_BAN"` và `trang_thai = "DANG_THAM_GIA"` để khớp logic suy phạm vi phòng ban của phân hệ `TRUONG_BAN`.

### 5.2. Chống xung đột file & API route khi code song song
- **Tái sử dụng (KHÔNG sửa):** `AuthController`, `RoleWorkspacesController`, `AuthServiceCollectionExtensions`, `ActiveRoleAuthorizationHandler`, `GlobalExceptionMiddleware`, `ApiError`, `IAuthPersistence`, `InfrastructureServiceCollectionExtensions.cs`, `DPV.Web/lib/api/auth-client.ts`, `features/auth/*`.
- **Tránh trùng API route đã có:** Không đụng `/api/v1/admin/*`, `/api/v1/department-head/*`, `/api/v1/guides/me/*`, `/api/v1/departures/{id}/guide-detail`, `/api/v1/departures/{id}/passengers`. Đề xuất dùng prefix rõ ràng (ví dụ `/api/v1/manager/*` hoặc chốt trong `05_API/API_MASTER_CONTRACT.md` trước khi tích hợp FE/BE).
- **Tránh trùng class & file Backend:** Đặt tên Controller, DI extension (`ManagerInfrastructureServiceCollectionExtensions.cs`, `ManagerServiceCollectionExtensions.cs`) và BSON documents (`ManagerDocuments.cs` hoặc tiền tố `Manager*`) tách biệt với `Admin*`, `DepartmentHead*`/`TourReview*`, `Guide*`. Mọi thay đổi trên `Program.cs`, `MongoCollectionNames.cs`, `05_API/API_MASTER_CONTRACT.md` phải báo Điều phối viên trước khi merge.
- **Web Sidebar:** Xây `ManagerShell.tsx` riêng trong `features/manager/components/` theo cùng chuẩn viewport cố định như `AdminShell.tsx` (`h-screen`/`h-dvh`, header & footer `shrink-0`, menu giữa `flex-1 min-h-0 overflow-y-auto`), guard qua `GET /api/v1/workspaces/quan-ly-tong`.

## 6. Tài liệu bắt buộc đọc trước khi code
1. [../../AGENTS.md](../../AGENTS.md), [../../00_PROJECT_CONTROL/PROJECT_STATUS.md](../../00_PROJECT_CONTROL/PROJECT_STATUS.md), [../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md](../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md).
2. [../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) và [../TEAM_HANDOFF.md](../TEAM_HANDOFF.md).
3. Toàn bộ [../01_DESIGN/](../01_DESIGN/DEMO_SCOPE.md) và [../COMMON/](../COMMON/README.md).
4. [FUNCTIONS/README.md](FUNCTIONS/README.md) và 3 cặp `MGR-01`..`MGR-03_MINI_WEB_SPEC.md` + `*_MINI_WEB_AI_TASK.md`.
5. [../TRUONG_BAN/README.md](../TRUONG_BAN/README.md) và [../HDV/README.md](../HDV/README.md) (để đối chiếu điểm khớp nối dữ liệu).

## 7. Các vấn đề còn `TBD` / `BLOCKED` / `REVIEW_REQUIRED`
- **API Contract (`MGR-01`..`MGR-03`):** Chưa đăng ký trong `05_API/API_MASTER_CONTRACT.md` (cần chốt prefix route & JSON schema trước khi tích hợp FE/BE).
- **Tour & Departure State Transitions:** `02_BUSINESS/STATE_TRANSITION_CATALOG.md` còn `DRAFT` (cần chủ dự án xác nhận chính thức luồng `NHAP → CHO_DUYET`, `TU_CHOI → CHO_DUYET`, `DA_DUYET → CONG_KHAI` và quy tắc đóng/hủy đợt khi đã có booking).
- **Phạm vi dữ liệu `QUAN_LY_TONG`:** Ma trận quyền `06_SECURITY/ROLE_PERMISSION_MATRIX.md` còn `REVIEW_REQUIRED`; cần xác nhận rõ `QUAN_LY_TONG` quản lý toàn bộ các `BAN` hay giới hạn theo đơn vị, và `MGR-01`/`MGR-03` có bao gồm thao tác tạo `PHAN_CONG_BAN`/`PHAN_CONG_HDV` không.
- **Tài khoản mẫu `demo_quanly`:** Chưa có sẵn `HO_SO_NHAN_SU` trong `02_seed_default_accounts.js` → cần xác nhận cách liên kết `HO_SO_NHAN_SU` khi tạo tour mới (`TOUR.nguoi_tao_id`).
