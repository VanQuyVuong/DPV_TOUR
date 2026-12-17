# CUSTOMER (`KHACH_HANG`) — Mini Web Role Guide

> **Thông điệp đồng bộ quan trọng dành cho thành viên phụ trách `KHACH_HANG`:**
> Toàn bộ phạm vi `CUS-01`..`CUS-05` của `KHACH_HANG` được **giữ nguyên**, đồng thời phần nền tảng xác thực **`CUS-01` (Đăng ký Email OTP)** và **`CUS-02` (Đăng nhập Username+Password, đăng xuất client, `/me`) ĐÃ ĐƯỢC TRIỂN KHAI THẬT** trên `origin/main` và `origin/develop`. Thành viên `KHACH_HANG` **tái sử dụng nguyên trạng Auth đã có** (không viết lại đăng ký/đăng nhập) và tập trung triển khai `CUS-03`, `CUS-04`, `CUS-05` theo đúng hợp đồng dữ liệu Schema V2 để đồng bộ với `QUAN_LY_TONG`, `TRUONG_BAN` và `HDV`.

---

## 1. Mục tiêu phân hệ
Cho phép khách hàng tự đăng ký tài khoản công khai qua Email OTP, đăng nhập an toàn, duyệt tour & đợt khởi hành công khai, lưu tour yêu thích (`TOUR_YEU_THICH`), gom tour vào giỏ hàng tạm phía Web *(1A)*, quản lý hồ sơ cá nhân, đặt tour (`BOOKING` + `HANH_KHACH`), thanh toán mô phỏng (`THANH_TOAN` — *3A*) và xem/in Hóa đơn + mã QR xác nhận *(2A)* — toàn bộ chỉ trong phạm vi sở hữu của chính mình.

## 2. Actor / Role code chính xác
- **Role code (`VAI_TRO.ma_vai_tro`):** `KHACH_HANG` (và khách vãng lai/Public read-only cho `CUS-03` xem tour/đợt công khai)
- **ASP.NET Core Policy:** `RequireKhachHang` (đã có sẵn trong `AuthServiceCollectionExtensions.cs`, kiểm tra sống `TAI_KHOAN` + `TAI_KHOAN_VAI_TRO` qua `ActiveRoleAuthorizationHandler`)
- **Workspace Guard Endpoint:** `GET /api/v1/workspaces/khach-hang` (đã có sẵn trong `RoleWorkspacesController.cs`)
- **Web Route chuẩn:** `/auth/{register,verify-email,login}` (đã chạy thật) và `/role/khach-hang/*` (khớp `OFFICIAL_ROLE_ROUTES.KHACH_HANG` trong `lib/api/auth-client.ts`; việc liên kết với trang xem tour công khai cần thống nhất ở bước chốt contract).

## 3. Danh sách chức năng & Trạng thái xác minh thực tế

| Function ID | Chức năng | Trạng thái xác minh từ code / Git | Bằng chứng / Ghi chú thực tế |
|---|---|---|---|
| `CUS-01` | Đăng ký công khai tài khoản `KHACH_HANG` qua Email OTP (server tự gán role `KHACH_HANG`) | **Đã hoàn thành trên `origin/main`, `origin/develop` & `feature/admin-management`** | `AuthController.cs` (`POST /api/v1/auth/register/{request-otp,verify-otp,resend-otp}`), `app/auth/{register,verify-email}`, `lib/api/auth-client.ts`. **Tái sử dụng, KHÔNG code lại.** *(Lưu ý: `CUS-01_MINI_WEB_SPEC.md` bản cũ ghi chưa có OTP — đã được thay bằng AUTH-03 thực tế.)* |
| `CUS-02` | Đăng nhập (`ten_dang_nhap` + `password`), đăng xuất client & xem `/me` | **Đã hoàn thành trên `origin/main`, `origin/develop` & `feature/admin-management`** | `AuthController.cs` (`POST /api/v1/auth/login`, `GET /api/v1/auth/me`), `app/auth/login`, `features/auth/*`. **Tái sử dụng, KHÔNG code lại.** *(Lưu ý: đăng nhập bằng `ten_dang_nhap`, không phải email.)* |
| `CUS-03` | Xem danh sách & chi tiết tour công khai + đợt khởi hành khả dụng; thêm/xóa tour yêu thích (`TOUR_YEU_THICH`) và giỏ hàng tạm phía Web *(1A)* | **Đang phát triển riêng / Chưa có Backend API thật trên nhánh hiện tại** | `DPV.Application/Features/Tours` rỗng; `app/customer/tours/*` dùng `customer.mock.ts` chỉ là UI template cũ. `TOUR_YEU_THICH` đã có sẵn trong Schema V2 (unique `{ khach_hang_id, tour_id }`). |
| `CUS-04` | Xem và cập nhật hồ sơ cá nhân (`KHACH_HANG`) của chính mình | **Đang phát triển riêng / Chưa có Backend API thật trên nhánh hiện tại** | Đăng ký không tự tạo `KHACH_HANG`; hồ sơ gắn `tai_khoan_id` với mã tuần tự `KH-000001` từ `COUNTERS`. |
| `CUS-05` | Tạo & xem booking (`BOOKING`, `HANH_KHACH`), thực hiện **thanh toán mô phỏng** lưu thật vào `THANH_TOAN` *(3A)* và xem/in **Hóa đơn + mã QR** từ snapshot `BOOKING` + `HANH_KHACH` + `THANH_TOAN` *(2A)* | **Đang phát triển riêng / Chưa có Backend API thật trên nhánh hiện tại** | `DPV.Application/Features/{Bookings,Payments}` rỗng; `app/customer/{booking,payment,booking-result,my-bookings}/*` dùng `customer.mock.ts` chỉ là UI template cũ — phải nối API thật, không giữ dữ liệu mock. |

> **Cảnh báo chống nhầm lẫn prototype:** Toàn bộ thư mục `03_SOURCE_CODE/DPV.Web/app/customer/*` và `features/customer/services/customer.mock.ts` là **UI template mock cũ** (có thể tham khảo bố cục giao diện cho tour, giỏ hàng, đặt tour, thanh toán mô phỏng và hóa đơn, nhưng tuyệt đối không coi là chức năng đã hoàn thành khi chưa nối Backend API + MongoDB thật; không xóa file cũ khi chưa được duyệt).

### Ngoài phạm vi / Đã cắt giảm (KHÔNG tự triển khai)
- **Không** tích hợp cổng thanh toán tiền thật và **tuyệt đối không** lưu số tài khoản ngân hàng cá nhân thật, khóa bí mật ngân hàng hay chứng chỉ thanh toán vào Git/code *(chỉ dùng thanh toán mô phỏng lưu thật vào `THANH_TOAN` theo chốt 3A)*.
- **Không** tạo thêm collection mới ngoài Schema V2 57 collections (không tạo `GIO_HANG`, `HOA_DON` — dùng 1A giỏ hàng Web và 2A hóa đơn tổng hợp từ `BOOKING` + `HANH_KHACH` + `THANH_TOAN`).
- **Không** triển khai quy trình hoàn tiền tự động (`HOAN_TIEN`), đối soát kế toán (`DOI_SOAT_GIAO_DICH`), quên/đặt lại mật khẩu hay Refresh Token nếu chưa được phê duyệt riêng.
- **Không** triển khai chat hỗ trợ, loyalty, voucher/khuyến mãi phức tạp, tour thiết kế riêng (`CustomTours`) hay ứng dụng Mobile Flutter.
- **Không** dùng POC collections (`accounts`, `customer_profiles`, `bookings`) và không seed sẵn `demo_khachhang` trong `02_seed_default_accounts.js`.

## 4. Giới hạn quyền truy cập dữ liệu (Ownership bắt buộc ở Backend)
- **Đăng ký công khai:** Không bao giờ nhận role từ client; server luôn gán duy nhất `KHACH_HANG` sau khi xác minh Email OTP.
- **Bảo vệ Ownership (chống BOLA/IDOR):** Mọi thao tác đọc/cập nhật `KHACH_HANG` (`CUS-04`), `TOUR_YEU_THICH` (`CUS-03`), và tạo/xem `BOOKING` + `HANH_KHACH` + `THANH_TOAN` + Hóa đơn (`CUS-05`) phải suy `tai_khoan_id` từ JWT `sub` (`ICurrentUserService`) và lọc bắt buộc theo `khach_hang_id` của chính người đang đăng nhập. Khách hàng A tuyệt đối không thể đọc/sửa/thanh toán hoặc xem hóa đơn của Khách hàng B dù đổi ID trên URL/body.
- **Chỉ xem dữ liệu công khai ở `CUS-03`:** Không để lộ tour `NHAP`, `CHO_DUYET`, `TU_CHOI`, `NGUNG_BAN`, `ly_do_tu_choi`, hay thông tin nội bộ phòng ban/HDV/hành khách đoàn khác.
- **Chặn tuyệt đối truy cập nội bộ:** Tài khoản `KHACH_HANG` bị từ chối `403` trên toàn bộ endpoint của `ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`.

## 5. Thành phần dùng chung phụ thuộc & Hợp đồng đồng bộ với 4 phân hệ còn lại

### 5.1. Hợp đồng dữ liệu Schema V2 BẮT BUỘC (Chốt 1A / 2A / 3A — 57 Collections)
1. **Hồ sơ `KHACH_HANG` & sinh mã `ma_khach_hang`:**
   - Đăng ký tài khoản **không** tự tạo `KHACH_HANG`. Khi khách hàng thêm yêu thích, đặt tour lần đầu (`CUS-05`) hoặc cập nhật hồ sơ (`CUS-04`), nếu chưa có bản ghi `KHACH_HANG` gắn `tai_khoan_id` thì tạo mới với `ma_khach_hang` dạng `KH-000001` tăng tuần tự nguyên tử qua collection `COUNTERS`. Những lần sau tái sử dụng hồ sơ này.
2. **Yêu thích (`TOUR_YEU_THICH`) & Giỏ hàng tạm phía Web (1A):**
   - Yêu thích lưu thật vào `TOUR_YEU_THICH` (`khach_hang_id`, `tour_id`, `ngay_tao`, tận dụng unique index `uq_tour_yeu_thich_customer_tour` để chống trùng lặp).
   - Giỏ hàng *(1A)* lưu tạm phía Web (state/sessionStorage) để khách chọn/so sánh tour và đợt khởi hành; khi bấm đặt tour sẽ gửi lên Backend tạo `BOOKING` thật trên MongoDB.
3. **Đặt tour (`BOOKING` + `HANH_KHACH`) & Thanh toán mô phỏng (`THANH_TOAN` — 3A) & Hóa đơn (2A):**
   - **Tạo Booking:** Chỉ cho đặt tour `CONG_KHAI` và đợt `MO_DANG_KY`; tăng `DOT_KHOI_HANH.so_cho_da_dat` nguyên tử (hoặc trong MongoDB Transaction cùng insert `BOOKING` + `HANH_KHACH`), khởi tạo `BOOKING.trang_thai = "CHO_THANH_TOAN"`, `payment_status = "CHO_THANH_TOAN"`, `price_snapshot_at = utcNow`, tính toàn bộ giá & `tong_tien` ở Backend bằng **`Decimal128`** (không tin giá từ client).
   - **Thanh toán mô phỏng (3A):** Gọi API thanh toán mô phỏng với `idempotency_key`; trong cùng **MongoDB Transaction**, Backend tạo bản ghi giao dịch thật vào **`THANH_TOAN`** (`booking_id`, `ma_giao_dich`, `so_tien` `Decimal128`, `phuong_thuc` mô phỏng/QR giả lập, `loai_thanh_toan`, `trang_thai = "THANH_CONG" | "THAT_BAI"`, `thoi_gian_thanh_toan`, `idempotency_key`) và nếu `THANH_CONG` thì cập nhật **`BOOKING.trang_thai = "DA_THANH_TOAN"`** & **`BOOKING.payment_status = "THANH_CONG"`** (chống thanh toán trùng với `409 Conflict`).
   - **Hóa đơn / Phiếu xác nhận + QR (2A):** Endpoint lấy hóa đơn của booking (kiểm tra ownership `khach_hang_id`) trả dữ liệu tổng hợp từ `BOOKING` + `HANH_KHACH` + `THANH_TOAN` (`ma_booking`, `ma_giao_dich`, chi tiết giá snapshot, tổng tiền, thời gian thanh toán, mã QR xác nhận) để Web hiển thị và hỗ trợ in/tải.
4. **Đồng bộ với `TRUONG_BAN` (`TB-06`) và `HDV` (`HDV-03`):**
   - Khi khách thanh toán mô phỏng thành công (`BOOKING.trang_thai = "DA_THANH_TOAN"`), booking sẽ **tự động xuất hiện** trong danh sách hành khách tối thiểu của `HDV-03` (lọc `DA_XAC_NHAN | DA_THANH_TOAN | HOAN_THANH`) và được tính vào tổng đặt chỗ của `TB-06` (loại trừ `DA_HUY`, `HET_HAN`), trong khi cả `HDV` lẫn `TRUONG_BAN` đều **không** thấy dữ liệu thanh toán hay tiền.
   - Mỗi bản ghi `HANH_KHACH` phải điền đúng `booking_id`, `ho_ten`, `loai_hanh_khach` (`NGUOI_LON`/`TRE_EM`/`EM_BE`), `la_nguoi_lien_he` (`true` cho người đại diện liên hệ để `HDV-03` hiển thị đúng SĐT liên hệ), `so_dien_thoai`, `so_giay_to`, `ghi_chu`.

### 5.2. Chống xung đột file & API route khi code song song
- **Tái sử dụng (KHÔNG sửa):** `AuthController`, `RoleWorkspacesController`, `AuthServiceCollectionExtensions`, `ActiveRoleAuthorizationHandler`, `GlobalExceptionMiddleware`, `ApiError`, `IAuthPersistence`, `InfrastructureServiceCollectionExtensions.cs`, `DPV.Web/lib/api/auth-client.ts`, `features/auth/*`.
- **Tránh trùng API route đã có:** Không đụng `/api/v1/auth/*`, `/api/v1/admin/*`, `/api/v1/department-head/*`, `/api/v1/guides/me/*`, `/api/v1/departures/{id}/guide-detail`, `/api/v1/departures/{id}/passengers`.
- **Tránh trùng class & file Backend:** Tạo DI extension riêng (`CustomerInfrastructureServiceCollectionExtensions.cs`, `CustomerServiceCollectionExtensions.cs`) và BSON documents cô lập (`CustomerDocuments.cs`), đặt code đúng các thư mục chuẩn `Features/{Tours,Users,Bookings,Payments}` theo `DEC-009`. Mọi sửa đổi trên `Program.cs`, `MongoCollectionNames.cs`, `05_API/API_MASTER_CONTRACT.md` phải báo Điều phối viên trước khi merge.

## 6. Tài liệu bắt buộc đọc trước khi code
1. [../../AGENTS.md](../../AGENTS.md), [../../00_PROJECT_CONTROL/PROJECT_STATUS.md](../../00_PROJECT_CONTROL/PROJECT_STATUS.md), [../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md](../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md).
2. [../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) và [../TEAM_HANDOFF.md](../TEAM_HANDOFF.md).
3. Toàn bộ [../01_DESIGN/](../01_DESIGN/DEMO_SCOPE.md) và [../COMMON/](../COMMON/README.md).
4. [FUNCTIONS/README.md](FUNCTIONS/README.md) và các cặp `CUS-01`..`CUS-05_MINI_WEB_SPEC.md` + `*_MINI_WEB_AI_TASK.md`.
5. [../HDV/README.md](../HDV/README.md) và [../TRUONG_BAN/README.md](../TRUONG_BAN/README.md) (để đối chiếu cấu trúc `BOOKING`/`HANH_KHACH`).

## 7. Các vấn đề còn `TBD` / `BLOCKED` / `REVIEW_REQUIRED`
- **API Contract (`CUS-03`, `CUS-04`, `CUS-05` + Yêu thích + Thanh toán mô phỏng + Hóa đơn):** Chưa đăng ký trong `05_API/API_MASTER_CONTRACT.md` (cần chốt route, enum `phuong_thuc`/`loai_thanh_toan` mô phỏng & JSON schema trước khi tích hợp FE/BE).
- **Cơ chế hết hạn giữ chỗ (`thoi_gian_het_han_giu_cho`) & hủy booking chưa thanh toán:** Cần chủ dự án chốt thời gian giữ chỗ (ví dụ 15 phút) và việc có cho khách tự hủy booking đang `CHO_THANH_TOAN` (trả lại chỗ trên `DOT_KHOI_HANH.so_cho_da_dat`) hay không.
- **Chuẩn route Web Customer:** Cần chốt thống nhất giữ toàn bộ dưới `/role/khach-hang/*` hay kết hợp đường dẫn xem tour công khai `/` / `/tours/*` mà không làm hỏng `OFFICIAL_ROLE_ROUTES.KHACH_HANG` và không trộn mock tại `/customer/*`.
- **Tách mã Function ID (tùy chọn):** Hiện luồng Yêu thích, Giỏ hàng Web (1A), Thanh toán mô phỏng (3A) và Hóa đơn + QR (2A) được gom trong `CUS-03` và `CUS-05` để không tự phát minh Function ID mới; nếu chủ dự án muốn cấp Function ID riêng (ví dụ cho Yêu thích/Thanh toán/Hóa đơn) thì xác nhận riêng.
- **Cấu hình SMTP cục bộ:** Thành viên cần cấu hình Mailpit hoặc Gmail App Password qua `dotnet user-secrets` (xem `03_SOURCE_CODE/DPV.Backend/AUTH_SCALAR_TESTING_GUIDE.md`) để chạy thử luồng đăng ký Email OTP (`CUS-01`).
