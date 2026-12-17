# Mini Product Scope — DPV TOUR (5 Vai trò)

**Status:** Working reduced product scope (đồng bộ 5 vai trò với tình trạng code và tài liệu thực tế). Các chi tiết nghiệp vụ, permission matrix chi tiết và state transition chưa được phê duyệt trong tài liệu kiểm soát gốc (`02_BUSINESS/`, `05_API/`, `06_SECURITY/`, `13_DECISIONS/`) vẫn ở trạng thái `DRAFT` / `REVIEW_REQUIRED` / `TBD`.

---

## 1. Product definition

DPV TOUR Mini Web là lát cắt chức năng thu gọn của hệ thống **bán tour và hỗ trợ vận hành tour cơ bản** trên cùng nền tảng DPV TOUR gốc, không phải hệ sinh thái ERP du lịch đầy đủ và không phải dự án demo tách biệt.

Hệ thống hỗ trợ: quản trị tài khoản/vai trò/nhật ký, quản lý phòng ban/tour/đợt khởi hành, duyệt tour theo phạm vi phòng ban, tra cứu tour & đặt chỗ của khách hàng, và xem lịch phân công + danh sách hành khách tối thiểu cho hướng dẫn viên.

---

## 2. Platforms and shared architecture

- **Web (ưu tiên đợt hiện tại):** Next.js 16 / React / TypeScript (`03_SOURCE_CODE/DPV.Web/`) phục vụ xác thực và giao diện cho cả 5 vai trò theo bộ route chuẩn `/role/{admin,quan-ly-tong,truong-ban,hdv,khach-hang}` (cùng trang tour công khai của khách hàng nếu thống nhất).
- **Backend (duy nhất):** ASP.NET Core .NET 10 Modular Monolith (`03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`, chuẩn `/api/v1`).
- **Database (duy nhất):** MongoDB `dpv_tour_dulich` dùng **Schema V2 chính thức (57 collections)** tại `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js` (Replica Set `rs0` cho transaction).
- **Desktop (WPF .NET 10):** Tích hợp ở giai đoạn sau, dùng chung Backend API và MongoDB — không tạo database riêng hay nhân bản business logic.
- **Mobile (Flutter):** Không thuộc phạm vi đợt Mini Web này.
- **Nhất quán tuyệt đối:** Frontend chỉ gọi Backend API qua HTTP; tuyệt đối không kết nối trực tiếp MongoDB.

---

## 3. Năm vai trò chính thức của hệ thống

Hệ thống giữ nguyên đầy đủ **5 vai trò chuẩn trong `VAI_TRO`**:

1. `ADMIN` — Quản trị hệ thống trong giới hạn Mini Web.
2. `QUAN_LY_TONG` — Quản lý phòng ban, sản phẩm tour và đợt khởi hành (giữ nguyên toàn bộ chức năng đã phân cho thành viên Manager; **không** tự động chuyển chức năng sang `TRUONG_BAN`).
3. `TRUONG_BAN` — Duyệt tour và theo dõi tour/đợt khởi hành **chỉ trong phạm vi phòng ban (`BAN`) được phân công**.
4. `HDV` — Xem lịch phân công, chi tiết đợt khởi hành và manifest hành khách tối thiểu **chỉ cho các đợt được phân công cho chính mình**.
5. `KHACH_HANG` — Đăng ký/đăng nhập, xem tour công khai, quản lý hồ sơ cá nhân và tạo/xem booking **của chính mình**.

---

## 4. Ma trận Function ID chuẩn (Thống nhất giữa các tài liệu)

> **Ghi chú đồng bộ mã Function ID:** Bản nháp trước đây từng rút gọn đánh số trong bảng này (`ADM-01..03`, `MGR-01..03` bị lệch thứ tự, `TB-01..03`, `CUS-01..04`), gây mâu thuẫn với bộ tài liệu chi tiết từng vai trò. Bảng dưới đây chuẩn hóa theo **đúng mã Function ID đang dùng trong các thư mục vai trò và mã nguồn thực tế** (không tạo thêm Function ID mới).

| Function ID | Role (`ma_vai_tro`) | Chức năng trong phạm vi | Trạng thái hiện tại (xác minh từ code/Git) |
|---|---|---|---|
| `ADM-01` | `ADMIN` | Quản lý tài khoản (danh sách, chi tiết, khóa/mở khóa + audit) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADM-02` | `ADMIN` | Danh mục vai trò & gán/thu hồi vai trò (`VAI_TRO`, `TAI_KHOAN_VAI_TRO`, `LICH_SU_VAI_TRO`, audit) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADM-03` | `ADMIN` | Tra cứu nhật ký kiểm toán (`NHAT_KY_HE_THONG`, chỉ đọc, append-only) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADM-04` | `ADMIN` | Hồ sơ ADMIN (`/profile/me`) & chính sách tài khoản đặc quyền (`--seed-admin`) | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `ADM-05` | `ADMIN` | Tổng quan Dashboard số liệu thật & 6 danh mục Read-only | **Đã có code & test** (`feature/admin-management` @ `b6d6b9e`) |
| `MGR-01` | `QUAN_LY_TONG` | Quản lý phòng ban (`BAN`, phân công phòng ban theo phạm vi duyệt) | **Đang phát triển riêng** (chưa có Backend/Web thật trên nhánh hiện tại) |
| `MGR-02` | `QUAN_LY_TONG` | Quản lý sản phẩm tour (`TOUR`, lifecycle theo quy trình duyệt) | **Đang phát triển riêng** (chưa có Backend/Web thật trên nhánh hiện tại) |
| `MGR-03` | `QUAN_LY_TONG` | Quản lý đợt khởi hành (`DOT_KHOI_HANH`, lịch/giá/sức chứa/phân công liên quan) | **Đang phát triển riêng** (chưa có Backend/Web thật trên nhánh hiện tại) |
| `TB-01`..`TB-06` | `TRUONG_BAN` | Dashboard ban (`TB-01`), hàng chờ duyệt (`TB-02`), chi tiết duyệt (`TB-03`), duyệt/yêu cầu sửa (`TB-04`), DS tour ban (`TB-05`), tổng quan đợt khởi hành (`TB-06`) | **Đã tích hợp** trên `feature/admin-management` (`7138bf5` từ `feature/truong-ban-module` @ `6c281ab`) |
| `TB-07` | `TRUONG_BAN` | Tóm tắt doanh số | **Hoãn / Cắt khỏi đợt hiện tại** (thiếu quy tắc tài chính) |
| `HDV-01`..`HDV-03` | `HDV` | Lịch phân công của tôi (`HDV-01`), chi tiết đợt được phân công (`HDV-02`), manifest hành khách tối thiểu (`HDV-03`) | **Đã tích hợp** trên `feature/admin-management` (`f62c24b` từ `feature/hdv-module` @ `9cc8a37`) |
| `HDV-04`..`HDV-06` | `HDV` | Điểm danh (`HDV-04`), đổi trạng thái tour (`HDV-05`), ghi mới ghi chú/sự cố (`HDV-06`) | **Hoãn / `BLOCKED` chờ duyệt** *(riêng `HDV-02` chỉ đọc ghi chú `TIEN_TRINH_TOUR` có sẵn)* |
| `CUS-01` | `KHACH_HANG` | Đăng ký tài khoản công khai qua Email OTP (server gán `KHACH_HANG`) | **Đã có code thật & test** (`AuthController` trên `origin/main` & `origin/develop`) |
| `CUS-02` | `KHACH_HANG` | Đăng nhập (`username` + `password`), đăng xuất client và lấy `/me` | **Đã có code thật & test** (`AuthController` + `features/auth`) |
| `CUS-03` | `KHACH_HANG` | Xem tour công khai & đợt khởi hành khả dụng; thêm/xóa tour yêu thích (`TOUR_YEU_THICH`) và giỏ hàng tạm phía Web *(1A)* | **Đang phát triển riêng** (chưa có Backend API thật; `/customer/*` là UI mock) |
| `CUS-04` | `KHACH_HANG` | Xem và cập nhật hồ sơ cá nhân của chính mình (`KHACH_HANG`) | **Đang phát triển riêng** (chưa có Backend API thật) |
| `CUS-05` | `KHACH_HANG` | Tạo & xem booking (`BOOKING`, `HANH_KHACH`), thanh toán mô phỏng lưu thật vào `THANH_TOAN` *(3A)* và xem/in hóa đơn + QR từ snapshot `BOOKING` + `THANH_TOAN` *(2A)* | **Đang phát triển riêng** (chưa có Backend API thật; `/customer/*` là UI mock) |

---

## 5. Luồng nghiệp vụ liên thông giữa 5 vai trò

1. `ADMIN` quản lý trạng thái tài khoản, gán/thu hồi 5 vai trò chính thức, tra cứu nhật ký hệ thống và theo dõi tổng quan/danh mục.
2. `QUAN_LY_TONG` quản lý phòng ban (`BAN`), tạo/cập nhật sản phẩm `TOUR` và quản lý `DOT_KHOI_HANH` (cùng phân công liên quan theo phạm vi được duyệt).
3. `TRUONG_BAN` xem hàng chờ duyệt các tour thuộc phòng ban được phân công (`PHAN_CONG_BAN`), duyệt (`CHO_DUYET → DA_DUYET`) hoặc yêu cầu chỉnh sửa (`CHO_DUYET → TU_CHOI` + lý do bắt buộc) và theo dõi đợt khởi hành của ban.
4. `KHACH_HANG` tự đăng ký qua Email OTP (`AuthController`), duyệt tour `CONG_KHAI` và đợt khởi hành mở bán, lưu tour yêu thích (`TOUR_YEU_THICH`), gom tour vào giỏ hàng tạm phía Web *(1A)*, tạo `BOOKING` (`CHO_THANH_TOAN`), thực hiện thanh toán mô phỏng lưu thật vào `THANH_TOAN` (`CHO_THANH_TOAN → DA_THANH_TOAN`) *(3A)* và nhận Hóa đơn / Phiếu xác nhận + mã QR tổng hợp từ `BOOKING` + `HANH_KHACH` + `THANH_TOAN` *(2A)*.
5. `HDV` xem các đợt khởi hành được phân công cho chính mình (`PHAN_CONG_HDV`), lịch trình chi tiết và danh sách hành khách tối thiểu từ các booking hợp lệ (`DA_XAC_NHAN | DA_THANH_TOAN | HOAN_THANH`), đã ẩn toàn bộ dữ liệu tài chính và PII dư thừa.

---

## 6. Authentication and authorization

- Dùng chung nền tảng AUTH-03 đã triển khai (`AuthController.cs`, `RoleWorkspacesController.cs`, `ActiveRoleAuthorizationHandler.cs`).
- Đăng ký công khai **chỉ** tạo `KHACH_HANG` do server gán sau khi xác minh Email OTP; không nhận role từ request công khai.
- Tài khoản nội bộ (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`) cấp qua quy trình kiểm soát (`02_seed_default_accounts.js` cho Dev/Test hoặc CLI `--seed-admin`).
- Backend enforce toàn bộ 6 lớp: Authentication, live Role/Permission Policy, Customer Ownership, Department Scope (`TRUONG_BAN`), Guide Assignment (`HDV`), và Resource State Transition.

---

## 7. Explicit exclusions (Các chức năng đã bị cắt — Cấm tự khôi phục)

- Hệ sinh thái du lịch mở rộng ngoài mục tiêu bán tour & vận hành cơ bản.
- Cổng thanh toán tiền thật / lưu thông tin tài khoản ngân hàng cá nhân thật trong repo; đối soát kế toán (`DOI_SOAT_GIAO_DICH`); quy trình hoàn tiền tự động (`HOAN_TIEN`).
- Collection riêng ngoài Schema V2 57 collections (không tạo `GIO_HANG`, `HOA_DON` mới — dùng 1A giỏ hàng Web và 2A hóa đơn tổng hợp từ `BOOKING` + `HANH_KHACH` + `THANH_TOAN`).
- Doanh thu, báo cáo tài chính / BI nâng cao (`TB-07` hoãn; `ADM-05` không hiển thị doanh thu).
- Quản lý nhà cung cấp, khách sạn, nhà hàng, đội xe vận chuyển.
- Nhân sự (HR), hợp đồng, chấm công, bảng lương, hoa hồng, chi phí nội bộ.
- CRM, hộp thư chat, marketing, loyalty, voucher/khuyến mãi phức tạp.
- Theo dõi GPS trực tiếp, geofencing, ứng dụng Flutter Mobile.
- Điểm danh hành khách (`HDV-04`), HDV tự đổi trạng thái đợt (`HDV-05`), tạo sự cố/upload chứng từ chưa duyệt (`HDV-06`).
- Database POC (`DPV_MongoDB_Demo`), collection song song (`accounts`, `tours`, `bookings`...) hoặc dữ liệu giả thay API thật.

---

## 8. Quy tắc thực thi & Git

Xem chi tiết tại [COMMON/04_VIBE_CODING_RULES.md](../COMMON/04_VIBE_CODING_RULES.md) và [COMMON/05_INTEGRATION_AND_TESTS.md](../COMMON/05_INTEGRATION_AND_TESTS.md).
