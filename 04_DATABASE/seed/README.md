# DPV TOUR — MongoDB Seed Guide (`dpv_tour_dulich`)

Thư mục này chứa toàn bộ quy trình seed chính thức đã được tách biệt hoàn toàn khỏi Schema Initialization (`04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js`).

> **Nguyên tắc bảo mật & an toàn dữ liệu:**
> - Toàn bộ script nhắm duy nhất database chính thức `dpv_tour_dulich`.
> - Tất cả script đều **idempotent** (`$setOnInsert` / kiểm tra trùng trước khi tạo), có thể chạy lại an toàn mà không tạo trùng lặp hay ghi đè dữ liệu hiện có.
> - **Tuyệt đối không** lưu mật khẩu plaintext, hash cố định hay secret vào Git.

---

## Cấp 1 — Mandatory Reference Seed (Bắt buộc sau khi chạy Schema)

File: `04_DATABASE/seed/01_seed_reference_data.js`

Khởi tạo UTF-8 chuẩn cho:
- `VAI_TRO`: 5 vai trò chính thức (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`)
- `LOAI_TOUR`: 6 loại tour chính thức (`THAM_QUAN`, `NGHI_DUONG`, `KHAI_PHA`, `VAN_HOA`, `MAO_HIEM`, `TOUR_RIENG`)

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\01_seed_reference_data.js"
```

*(Nếu database trước đó được khởi tạo từ bản schema cũ bị lỗi mã hóa tiếng Việt `Quáº£n trá»‹ viÃªn`, chạy thêm script sửa tại chỗ không xóa bản ghi `00_repair_utf8_reference_data.js`:)*

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\00_repair_utf8_reference_data.js"
```

---

## Cấp 2 — Bootstrap tài khoản `ADMIN` đầu tiên (Bắt buộc, chạy qua Backend CLI)

Backend sử dụng `MicrosoftPasswordHasher` (ASP.NET Core Identity PBKDF2-HMAC-SHA512) và MongoDB Transaction (`rs0`) để tạo đồng thời `TAI_KHOAN` và `TAI_KHOAN_VAI_TRO` (`ADMIN`). Không tạo `HO_SO_NHAN_SU` ở bước này.

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND

# 1. Nạp cấu hình bắt buộc qua dotnet user-secrets (chỉ lưu local, không vào Git)
dotnet user-secrets init
dotnet user-secrets set "MongoDb:ConnectionString" "mongodb://127.0.0.1:27017/?replicaSet=rs0"
dotnet user-secrets set "Jwt:SecretKey" "<chuoi-bi-mat-jwt-toi-thieu-32-ky-tu>"
dotnet user-secrets set "Otp:SecretKey" "<chuoi-bi-mat-otp-toi-thieu-32-ky-tu>"
dotnet user-secrets set "Seed:Admin:Username" "admin_dpv"
dotnet user-secrets set "Seed:Admin:Email" "admin@dpv-tour.local"
dotnet user-secrets set "Seed:Admin:Password" "<MatKhauManhTuChon123>"

# 2. Chạy CLI bootstrap (idempotent — chạy lại sẽ bỏ qua nếu đã tồn tại)
dotnet run -- --seed-admin
```

---

## Cấp 3 — Optional Demo Seed (Tùy chọn, chỉ cho môi trường local/demo)

Không chạy tự động khi khởi tạo database.

### 3A. Tạo 5 tài khoản demo cho đủ 5 vai trò (kiểm thử `/role/*`)

Tạo tách biệt với tài khoản ADMIN thật (`demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv`, `demo_khachhang`) bằng `MicrosoftPasswordHasher` trong MongoDB Transaction; bị chặn tự động trong môi trường `Production`.

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
dotnet user-secrets set "Seed:DemoUsers:DefaultPassword" "<MatKhauDemoTuChon123>"
dotnet run -- --seed-demo-users
```

*(Có thể ghi đè từng tài khoản qua `Seed:DemoUsers:Accounts:0:Username`, `Email`, `Password`, `Roles:0` trong `user-secrets` hoặc biến môi trường.)*

### 3B. Danh mục mẫu tùy chọn (`BAN`, `QUOC_GIA`, `TINH_THANH`, `DIA_DIEM`, `NGON_NGU`)

File: `04_DATABASE/seed/02_seed_demo_catalog.js` *(chưa tạo dữ liệu giả `TOUR`, `BOOKING` hay `HO_SO_NHAN_SU`)*:

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_demo_catalog.js"
```
