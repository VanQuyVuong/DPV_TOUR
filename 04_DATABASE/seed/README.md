# DPV TOUR — MongoDB Seed Guide (`dpv_tour_dulich`)

Thư mục này chứa toàn bộ quy trình seed chính thức đã được tách biệt hoàn toàn khỏi Schema Initialization (`04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js`).

> **Nguyên tắc bảo mật & an toàn dữ liệu:**
> - Toàn bộ script nhắm duy nhất database chính thức `dpv_tour_dulich` (hỗ trợ override qua biến môi trường `DPV_MONGODB_DATABASE` khi chạy kiểm thử trên DB riêng).
> - Tất cả script đều **idempotent**, có thể chạy lại an toàn mà không tạo trùng lặp, không ghi đè mật khẩu, trạng thái hay vai trò đã chỉnh sửa.
> - **Tuyệt đối không** lưu mật khẩu plaintext, secret hay App Password vào Git.

---

## Quy trình chuẩn cho thành viên mới (7 bước sau khi Clone)

1. **Clone Repository** và chuyển sang nhánh làm việc.
2. **Khởi chạy MongoDB Replica Set `rs0`** (xem `04_DATABASE/MONGODB_SETUP_GUIDE.md` hoặc `04_DATABASE/MONGODB_LOCAL_DEVELOPMENT.md`).
3. **Chạy Schema V2 thuần cấu trúc (57 collections, 101 indexes, TTL index):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\Mongodb\schema\DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js"
   ```
4. **Chạy Mandatory Reference Seed (5 `VAI_TRO` + 6 `LOAI_TOUR`, UTF-8 chuẩn):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\01_seed_reference_data.js"
   ```
5. **Chạy Default Internal Account Seed (4 tài khoản nội bộ mặc định dùng chung):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_default_accounts.js"
   ```
6. **Cấu hình & khởi động Backend (`DPV_BACKEND`) và Frontend (`DPV.Web`):**
   - Nạp `MongoDb:ConnectionString`, `Jwt:SecretKey`, `Otp:SecretKey` qua `dotnet user-secrets` (xem `03_SOURCE_CODE/DPV.Backend/AUTH_SCALAR_TESTING_GUIDE.md`).
   - Nếu muốn dùng chức năng đăng ký Khách hàng qua Email OTP, cấu hình thêm SMTP (Mailpit local tại `127.0.0.1:1025` hoặc Gmail App Password qua `dotnet user-secrets`).
7. **Đăng nhập ngay** bằng 1 trong 4 tài khoản nội bộ mặc định dưới đây *(nhận mật khẩu dev dùng chung qua kênh nội bộ của nhóm — không lưu mật khẩu plaintext trong Git)*.

*(Khi đã chạy thành công `02_seed_default_accounts.js`, thành viên **không bắt buộc** phải chạy `--seed-admin` hay `--seed-demo-users` trong quy trình khởi tạo thông thường nữa.)*

---

## Danh sách 4 tài khoản nội bộ mặc định (Development / Testing Only)

| Tên đăng nhập (`ten_dang_nhap`) | Email | Vai trò (`VAI_TRO`) | Route Web sau đăng nhập |
|---|---|---|---|
| `demo_admin` | `demo.admin@dpv-tour.local` | `ADMIN` | `/role/admin` |
| `demo_quanly` | `demo.quanly@dpv-tour.local` | `QUAN_LY_TONG` | `/role/quan-ly-tong` |
| `demo_truongban` | `demo.truongban@dpv-tour.local` | `TRUONG_BAN` | `/role/truong-ban` |
| `demo_hdv` | `demo.hdv@dpv-tour.local` | `HDV` | `/role/hdv` |

- **Khách hàng (`KHACH_HANG`) không tạo sẵn trong Seed:** Khách hàng tự đăng ký qua quy trình **Email OTP** công khai (`/auth/register` → `request-otp` → `verify-otp`) rồi đăng nhập để vào `/role/khach-hang`.
- Toàn bộ 4 `password_hash` trong `02_seed_default_accounts.js` được sinh trực tiếp bằng `MicrosoftPasswordHasher` (ASP.NET Core Identity PBKDF2-HMAC-SHA512 V3) của Backend, mỗi tài khoản có salt ngẫu nhiên riêng.
- **Bảo vệ môi trường Production:** Script tự động từ chối chạy nếu phát hiện biến môi trường `NODE_ENV=production`, `ASPNETCORE_ENVIRONMENT=Production`, `DPV_ENV=production` hoặc tên DB chứa `prod`.
- **Bảo toàn dữ liệu & chống lệch cấu trúc:**
  - Nếu cả `ten_dang_nhap` và `email` khớp đúng tài khoản đã tồn tại → bỏ qua an toàn (**không** ghi đè mật khẩu, trạng thái hay vai trò).
  - Nếu `ten_dang_nhap` hoặc `email` đã tồn tại nhưng dữ liệu không khớp → báo lỗi `[CONFLICT]` rõ ràng, tuyệt đối không tự ý sửa tài khoản.
- **Không** tạo `HO_SO_NHAN_SU`, `KHACH_HANG`, `TOUR` hay `BOOKING`.

---

## Các Script & CLI Bổ sung (Tùy chọn)

### 1. Sửa lỗi UTF-8 tại chỗ cho DB khởi tạo từ bản schema cũ (`00_repair_utf8_reference_data.js`)

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\00_repair_utf8_reference_data.js"
```

### 2. Optional Demo Catalog Seed (`03_seed_demo_catalog.js`)

Tạo danh mục mẫu tùy chọn (`BAN`, `QUOC_GIA`, `TINH_THANH`, `DIA_DIEM`, `NGON_NGU`) đúng quan hệ `ObjectId`, không chạy tự động và không tạo `TOUR`/`BOOKING`/`HO_SO_NHAN_SU`:

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\03_seed_demo_catalog.js"
```

### 3. Optional Demo Operational Seed (`04_seed_demo_operations.js` — Chỉ dùng Dev/Testing)

Tạo dữ liệu vận hành mẫu tùy chọn chuẩn Schema V2 (`HO_SO_NHAN_SU`, `PHAN_CONG_BAN`, `TOUR` gồm 2 tour `CHO_DUYET` + 1 tour `CONG_KHAI`, `TOUR_DIA_DIEM`, `DOT_KHOI_HANH`, `PHAN_CONG_HDV`, `LICH_TRINH`, `TIEN_TRINH_TOUR`, `KHACH_HANG`, `BOOKING`, `HANH_KHACH`) gắn với `demo_quanly`, `demo_truongban`, `demo_hdv` để kiểm thử đầy đủ Web & WPF Desktop cho `ADMIN`, `TRUONG_BAN` và `HDV` (tự từ chối chạy trên môi trường Production, idempotent):

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\04_seed_demo_operations.js"
```

### 4. Backend CLI `--seed-admin` (Tùy chọn cho Staging/Production hoặc tạo ADMIN riêng)

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
dotnet user-secrets set "Seed:Admin:Username" "admin_dpv"
dotnet user-secrets set "Seed:Admin:Email" "admin@dpv-tour.local"
dotnet user-secrets set "Seed:Admin:Password" "<MatKhauManhTuChon123>"
dotnet run -- --seed-admin
```
