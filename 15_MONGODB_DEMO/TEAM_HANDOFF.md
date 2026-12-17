# DPV TOUR Mini Web — Team Handoff (5 Vai trò & Làm việc song song)

> Tài liệu bàn giao thống nhất cho toàn bộ thành viên và AI Agent tham gia phát triển song song 5 phân hệ của DPV TOUR Mini Web.

---

## 1. Mục tiêu dự án

Mini Web là một **vertical slice thu gọn của dự án DPV TOUR gốc** (bán tour và hỗ trợ vận hành tour cơ bản trên MongoDB Schema V2). Không phải ứng dụng demo độc lập, không tạo database hay backend riêng cho từng vai trò.

---

## 2. Kiến trúc & Stack thống nhất

- **Web Frontend:** Next.js 16 (App Router) + React + TypeScript tại `03_SOURCE_CODE/DPV.Web/`.
- **Backend API:** ASP.NET Core .NET 10 Modular Monolith tại `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`.
- **Database:** MongoDB **Schema V2 duy nhất (57 collections)** tại `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js`, target database `dpv_tour_dulich` (Replica Set `rs0` cho Transaction). Bộ seed chuẩn tại `04_DATABASE/seed/` (`01_seed_reference_data.js`, `02_seed_default_accounts.js` — 4 tài khoản nội bộ `demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv`; khách hàng tự đăng ký qua Email OTP).
- **Luồng duy nhất:** `Browser (Next.js) → HTTP JSON + Bearer JWT → ASP.NET Core API → Application → Infrastructure → MongoDB`. Frontend tuyệt đối không kết nối trực tiếp MongoDB.
- **Nền tảng hiện tại:** Ưu tiên **Web + Backend + MongoDB**. WPF Desktop tích hợp giai đoạn sau (dùng chung Backend API). Flutter Mobile nằm ngoài phạm vi Mini Web.

---

## 3. Phân công 5 vai trò & Hiện trạng code thực tế

| Vai trò (`ma_vai_tro`) | Phụ trách | Function IDs | Hiện trạng xác minh trong repo | Route Web đích (`OFFICIAL_ROLE_ROUTES`) |
|---|---|---|---|---|
| `ADMIN` | ADMIN Agent | `ADM-01`..`ADM-05` | **Đã tích hợp** trên `feature/admin-management` (`b6d6b9e`; chưa merge `develop`/`main`) | `/role/admin/*` |
| `QUAN_LY_TONG` | Thành viên Manager | `MGR-01`..`MGR-03` | **Đang phát triển riêng** (trên nhánh chính/develop chưa có Backend API & Web thật; `/role/quan-ly-tong` mới là placeholder) | `/role/quan-ly-tong/*` *(đề xuất đồng bộ)* |
| `TRUONG_BAN` | TRUONG_BAN Agent | `TB-01`..`TB-06` *(hoãn `TB-07`)* | **Đã tích hợp** trên `feature/admin-management` (`7138bf5` từ `feature/truong-ban-module` @ `6c281ab`) | `/role/truong-ban/*` |
| `HDV` | HDV Agent | `HDV-01`..`HDV-03` *(hoãn `HDV-04`..`HDV-06`)* | **Đã tích hợp** trên `feature/admin-management` (`f62c24b` từ `feature/hdv-module` @ `9cc8a37`) | `/role/hdv/*` |
| `KHACH_HANG` | Thành viên Customer | `CUS-01`..`CUS-05` | **`CUS-01`/`CUS-02` (Auth Email OTP, Login, `/me`) đã có code thật** trên `origin/main` & `origin/develop`. **`CUS-03`..`CUS-05` đang phát triển riêng** (`/customer/*` mới là UI mock) | `/role/khach-hang/*` *(và trang public tour nếu chốt)* |

> **Cảnh báo chống nhầm lẫn prototype:** Các thư mục `app/customer/*`, `app/department-head/*`, `app/guide/*` sử dụng `*.mock.ts` là **UI template cũ**, không phải chức năng đã hoàn thiện. Không xóa khi chưa được duyệt, và không gọi dữ liệu mock là tính năng đã xong.

---

## 4. Hợp đồng Auth & Dữ liệu liên thông giữa 5 phân hệ (QUAN TRỌNG cho Manager & Customer)

### 4.1. Authentication thực tế đã triển khai (AUTH-03 — Tái sử dụng, KHÔNG viết lại)
- Đăng ký công khai (`KHACH_HANG` duy nhất, do server gán): `POST /api/v1/auth/register/request-otp` → `POST /api/v1/auth/register/verify-otp` (lưu tạm ở `DANG_KY_CHO_XAC_MINH`, tạo `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO` trong MongoDB Transaction sau khi OTP hợp lệ; có `POST /api/v1/auth/register/resend-otp`). **Không còn** endpoint đăng ký trực tiếp `POST /api/v1/auth/register`.
- Đăng nhập: `POST /api/v1/auth/login` bằng **`ten_dang_nhap` (username) + `password`** (không dùng email để đăng nhập; có khóa tạm 15 phút sau 5 lần sai; trả Access JWT ngắn hạn, chưa có refresh token / quên mật khẩu).
- Phiên hiện tại & kiểm tra quyền workspace sống: `GET /api/v1/auth/me` và `GET /api/v1/workspaces/{admin,quan-ly-tong,truong-ban,hdv,khach-hang}` (kiểm tra live `TAI_KHOAN.trang_thai == HOAT_DONG` và `TAI_KHOAN_VAI_TRO` còn hiệu lực).

### 4.2. Điểm đồng bộ dữ liệu giữa `QUAN_LY_TONG` ↔ `TRUONG_BAN` ↔ `HDV` ↔ `KHACH_HANG`
Để 5 phân hệ chạy khớp nhau trên cùng 1 MongoDB `dpv_tour_dulich`, **các thành viên `QUAN_LY_TONG` và `KHACH_HANG` cần đặc biệt chú ý các khớp nối đã được cài đặt ở `TRUONG_BAN` và `HDV`:**
1. **`TOUR` (`QUAN_LY_TONG` ↔ `TRUONG_BAN` ↔ `KHACH_HANG`):**
   - `TOUR.ban_id` phải trỏ `BAN._id` hợp lệ; `TOUR.nguoi_tao_id` và `TOUR.nguoi_duyet_id` tham chiếu **`HO_SO_NHAN_SU._id`** (theo SQL V2/Schema V2, không phải `TAI_KHOAN._id`); các trường giá dùng **`Decimal128`**.
   - Vòng đời `TOUR.trang_thai` (6 trạng thái Schema V2): `NHAP`, `CHO_DUYET`, `DA_DUYET`, `TU_CHOI`, `CONG_KHAI`, `NGUNG_BAN`.
     - Trong triển khai đã tích hợp của `TRUONG_BAN` (`feature/admin-management` @ `7138bf5`): `TRUONG_BAN` xử lý `CHO_DUYET → DA_DUYET` (duyệt) và `CHO_DUYET → TU_CHOI` (yêu cầu chỉnh sửa kèm `ly_do_tu_choi`). Quyền sửa `TU_CHOI → CHO_DUYET` và công khai `DA_DUYET → CONG_KHAI` thuộc phạm vi `QUAN_LY_TONG` *(vẫn cần xác nhận cuối ở `02_BUSINESS/STATE_TRANSITION_CATALOG.md`)*.
     - Khách hàng (`CUS-03`) chỉ được xem tour ở trạng thái công khai (`CONG_KHAI`) theo business rule được duyệt.
2. **`DOT_KHOI_HANH` & `PHAN_CONG_HDV` (`QUAN_LY_TONG` ↔ `HDV` ↔ `TRUONG_BAN`):**
   - `DOT_KHOI_HANH.trang_thai` (8 trạng thái Schema V2): `MOI_TAO`, `MO_DANG_KY`, `DA_DAY`, `DONG_DANG_KY`, `DA_KHOI_HANH`, `DANG_DI`, `DA_HOAN_THANH`, `DA_HUY`. Phân hệ `HDV` lọc mặc định các đợt `MO_DANG_KY | DA_DAY | DONG_DANG_KY | DA_KHOI_HANH | DANG_DI` và tab `DA_HOAN_THANH` (ẩn `MOI_TAO`, `DA_HUY`).
   - `PHAN_CONG_HDV`: `nhan_su_id` trỏ `HO_SO_NHAN_SU._id`; trạng thái active mà phân hệ `HDV` chấp nhận là `DA_PHAN_CONG | DA_XAC_NHAN | DANG_THAM_GIA` (loại trừ `DA_HUY | TU_CHOI`).
3. **`BOOKING`, `HANH_KHACH`, `THANH_TOAN` & `TOUR_YEU_THICH` (`KHACH_HANG` ↔ `TRUONG_BAN` ↔ `HDV`):**
   - `BOOKING.trang_thai` (6 trạng thái Schema V2): `CHO_THANH_TOAN`, `DA_XAC_NHAN`, `DA_THANH_TOAN`, `DA_HUY`, `HOAN_THANH`, `HET_HAN`; đi kèm `BOOKING.payment_status` (`CHO_THANH_TOAN`, `DANG_XU_LY`, `THANH_CONG`, `THAT_BAI`).
   - **Luồng mua tour & thanh toán mô phỏng đã chốt (1A / 2A / 3A — giữ nguyên 57 collections Schema V2):**
     - Yêu thích tour lưu thật vào `TOUR_YEU_THICH`; Giỏ hàng lưu tạm phía Web (1A).
     - Đặt tour tạo `BOOKING` (`trang_thai = "CHO_THANH_TOAN"`, `payment_status = "CHO_THANH_TOAN"`) + `HANH_KHACH` và giữ chỗ nguyên tử trên `DOT_KHOI_HANH.so_cho_da_dat`.
     - Thanh toán mô phỏng (3A) tạo giao dịch thật trong `THANH_TOAN` (có `idempotency_key`, hỗ trợ `THANH_CONG` / `THAT_BAI`, màn QR mô phỏng; không đưa số tài khoản ngân hàng thật lên Git) và cập nhật `BOOKING` sang `DA_THANH_TOAN` / `payment_status = "THANH_CONG"` trong cùng MongoDB Transaction.
     - Hóa đơn / Phiếu xác nhận + mã QR (2A) tổng hợp trực tiếp từ snapshot `BOOKING` + `HANH_KHACH` + `THANH_TOAN` (không tạo collection `HOA_DON`).
   - `TRUONG_BAN` (`TB-06`) đếm tổng booking/số khách loại trừ `DA_HUY`, `HET_HAN` (không trả PII/tiền).
   - `HDV` (`HDV-03`) chỉ lấy manifest `HANH_KHACH` từ booking thuộc `DA_XAC_NHAN | DA_THANH_TOAN | HOAN_THANH` (nên booking sau khi thanh toán mô phỏng thành công sẽ xuất hiện tự động trên manifest HDV!), chỉ hiển thị SĐT khi `la_nguoi_lien_he == true`, che `so_giay_to` dạng `****XXXX` và **không** trả tiền/thanh toán.
   - Hồ sơ khách hàng (`KHACH_HANG`): đăng ký tài khoản **không** tự tạo `KHACH_HANG`; hồ sơ được tạo khi đặt tour lần đầu (hoặc qua `CUS-04`) với mã tuần tự `KH-000001` sinh từ `COUNTERS` (theo thiết kế Auth đã chốt).

---

## 5. Tài liệu bắt buộc đọc & Quy tắc chống xung đột Git/Worktree

### Tài liệu bắt buộc đọc
1. [README.md](README.md) và [00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md)
2. Toàn bộ [01_DESIGN/](01_DESIGN/DEMO_SCOPE.md) và [COMMON/](COMMON/README.md)
3. README của đúng phân hệ được giao (`ADMIN/`, `MANAGER/`, `TRUONG_BAN/`, `HDV/`, `CUSTOMER/`)
4. Root [AGENTS.md](../AGENTS.md), [PROJECT_STATUS.md](../00_PROJECT_CONTROL/PROJECT_STATUS.md), [SOURCE_OF_TRUTH.md](../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md), [DECISION_LOG.md](../13_DECISIONS/DECISION_LOG.md), và [API_MASTER_CONTRACT.md](../05_API/API_MASTER_CONTRACT.md)

### Quy tắc làm việc song song & Hành động bị cấm khi chưa duyệt
- Các Git Worktree/nhánh làm việc độc lập **không tự động nhận commit của nhau**; mọi thay đổi phải được tích hợp, giải quyết xung đột và review qua Git workflow.
- **Không** sửa đồng thời các file dùng chung (`Auth*`, `RoleWorkspacesController.cs`, `GlobalExceptionMiddleware.cs`, `ApiError.cs`, `Program.cs`, `InfrastructureServiceCollectionExtensions.cs`, `MongoCollectionNames.cs`, `MongoDbContext.cs`, `API_MASTER_CONTRACT.md`, `DPV.Web/lib/api/auth-client.ts`, `features/auth/*`, `app/layout.tsx`, `package.json`) khi chưa có Change Request & điều phối.
- **Cấm không có ngoại lệ khi chưa phê duyệt:** tạo DB/schema/collection riêng, chạy script POC `15_MONGODB_DEMO/scripts/*`, sửa Schema V2 tự phát, cài package mới, kết nối DB production, lưu số tài khoản ngân hàng thật / bí mật thanh toán lên Git, khôi phục chức năng đã cắt (hoàn tiền tự động/đối soát kế toán/doanh thu BI/HR/CRM/GPS/Mobile), hoặc tự ý merge/push/rebase/force-push.
