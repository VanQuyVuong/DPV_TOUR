# Hướng dẫn kiểm thử AUTH-03 (Email OTP + JWT + Phân quyền 5 vai trò) bằng Scalar, Mailpit / Gmail & MongoDB Replica Set

Tài liệu này hướng dẫn cấu hình môi trường local an toàn (không lưu secret trong Git) và kiểm thử toàn bộ luồng xác thực AUTH-03 của DPV TOUR trên **Scalar UI**, **Mailpit / Gmail SMTP**, **MongoDB Replica Set `rs0`** và **Next.js (`DPV.Web`)**.

---

## 1. Khởi chạy MongoDB Replica Set `rs0` & Mailpit (Không xóa dữ liệu)

AUTH-03 sử dụng MongoDB Multi-Document Transaction để tạo đồng thời `TAI_KHOAN`, `TAI_KHOAN_VAI_TRO` và xóa `DANG_KY_CHO_XAC_MINH`. MongoDB **bắt buộc chạy ở chế độ Replica Set (`rs0`)** để hỗ trợ transaction.

### Cách A — Dùng Docker Compose (Khuyến nghị)

> Nếu máy Windows đang có dịch vụ `MongoDB` standalone chiếm cổng `27017`, hãy tạm dừng dịch vụ đó (KHÔNG xóa dữ liệu) trước khi chạy Docker Compose, rồi bật Docker Desktop.

```powershell
docker compose -f 04_DATABASE/local-dev/compose.yaml up -d
```

Compose giữ nguyên volume `dpv_mongodb_local_data`, tự động chạy service `mongodb-rs-init` (idempotent — chỉ gọi `rs.initiate()` khi chưa khởi tạo) và mở thêm **Mailpit**:
- MongoDB Replica Set `rs0`: `127.0.0.1:27017`
- Mailpit SMTP: `127.0.0.1:1025`
- Mailpit Web UI (xem email OTP local): `http://127.0.0.1:8025`

### Xác minh Replica Set `rs0`

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --quiet --eval "JSON.stringify({ ok: db.adminCommand({ping:1}).ok, setName: db.hello().setName, isWritablePrimary: db.hello().isWritablePrimary })"
```

Kết quả đạt chuẩn:
```json
{"ok":1,"setName":"rs0","isWritablePrimary":true}
```

### Khởi tạo / cập nhật Schema V2 (57 Collections) & Mandatory Seed — Idempotent, không xóa dữ liệu

```powershell
# Bước 1: Schema thuần cấu trúc (57 collections, validators, 101 indexes + TTL)
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\Mongodb\schema\DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js"

# Bước 2: Mandatory Reference Seed (5 VAI_TRO + 6 LOAI_TOUR, UTF-8 chuẩn)
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\01_seed_reference_data.js"

# Bước 3: Default Internal Account Seed (4 tài khoản nội bộ mặc định dùng chung)
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_default_accounts.js"
```

### (Tùy chọn) Bootstrap ADMIN riêng bằng Backend CLI (`--seed-admin`)

Khi đã chạy Bước 3 (`02_seed_default_accounts.js`), bạn có sẵn 4 tài khoản nội bộ (`demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv`) để kiểm thử ngay mà không bắt buộc chạy `--seed-admin` / `--seed-demo-users`. Khách hàng (`KHACH_HANG`) tự đăng ký bằng quy trình Email OTP ở Mục 3 bên dưới (cần cấu hình SMTP Mailpit hoặc Gmail ở Mục 2). Nếu muốn tạo thêm tài khoản ADMIN riêng với mật khẩu tự chọn:

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
dotnet user-secrets set "Seed:Admin:Username" "admin_dpv"
dotnet user-secrets set "Seed:Admin:Email" "admin@dpv-tour.local"
dotnet user-secrets set "Seed:Admin:Password" "<MatKhauManhTuChon123>"
dotnet run -- --seed-admin
```

*(Chi tiết thêm về cấu hình Windows MongoDB Replica Set `rs0` và Optional Demo Catalog Seed `03_seed_demo_catalog.js` xem tại `04_DATABASE/MONGODB_SETUP_GUIDE.md` và `04_DATABASE/seed/README.md`.)*

Kiểm tra nhanh collection `DANG_KY_CHO_XAC_MINH` và 5 vai trò trong `VAI_TRO`:

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --quiet --eval "const d = db.getSiblingDB('dpv_tour_dulich'); printjson({ roles: d.VAI_TRO.find({}, { ma_vai_tro: 1, _id: 0 }).toArray(), pendingIndexes: d.DANG_KY_CHO_XAC_MINH.getIndexes().map(i => i.name) });"
```

---

## 2. Cấu hình Secret Local cho `DPV_BACKEND` (Tuyệt đối không commit)

Chạy từ thư mục `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND`:

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
dotnet user-secrets init
dotnet user-secrets set "MongoDb:ConnectionString" "mongodb://127.0.0.1:27017/?replicaSet=rs0"
dotnet user-secrets set "Jwt:SecretKey" "thay-bang-chuoi-bi-mat-jwt-toi-thieu-32-ky-tu!"
dotnet user-secrets set "Otp:SecretKey" "thay-bang-chuoi-bi-mat-otp-toi-thieu-32-ky-tu!"
```

### Chế độ gửi Email 1: Mailpit Local (Mặc định trong `appsettings.Development.json`)

Không cần thêm secret SMTP — `appsettings.Development.json` đã cấu hình `Smtp:Host = "127.0.0.1"`, `Smtp:Port = 1025`, `UseSsl = false`, `UseStartTls = false`. Xem email OTP tại `http://127.0.0.1:8025`.

### Chế độ gửi Email 2: Gmail SMTP thật (Chuyển đổi chỉ bằng cấu hình, không sửa code)

1. Bật **2-Step Verification** cho tài khoản Google và tạo **App Password** (16 ký tự).
2. Nạp cấu hình qua `dotnet user-secrets` (hoặc biến môi trường `Smtp__*`):

```powershell
dotnet user-secrets set "Smtp:Host" "smtp.gmail.com"
dotnet user-secrets set "Smtp:Port" "587"
dotnet user-secrets set "Smtp:UseSsl" "false"
dotnet user-secrets set "Smtp:UseStartTls" "true"
dotnet user-secrets set "Smtp:Username" "your-account@gmail.com"
dotnet user-secrets set "Smtp:Password" "xxxx xxxx xxxx xxxx"
dotnet user-secrets set "Smtp:FromAddress" "your-account@gmail.com"
dotnet user-secrets set "Smtp:FromName" "DPV TOUR"
```

> **Lưu ý bảo mật:** Không bao giờ dán App Password hoặc Secret Key vào `appsettings.json`, `appsettings.Development.json` hay Git commit.

---

## 3. Khởi chạy Backend & Kiểm thử từng bước trên Scalar UI

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
dotnet run --launch-profile http
```

Mở trình duyệt tại:
- **Scalar UI:** `http://localhost:5078/scalar/v1`
- **OpenAPI JSON:** `http://localhost:5078/openapi/v1.json`

### Kịch bản kiểm thử đầy đủ trong Scalar UI

1. **Xác nhận endpoint cũ đã bị loại bỏ (D5):**
   - Gọi `POST /api/v1/auth/register` → nhận **`404 Not Found`**.

2. **Bước 1 — Yêu cầu gửi OTP đăng ký:**
   - Endpoint: `POST /api/v1/auth/register/request-otp`
   - Body:
     ```json
     {
       "username": "khachdemo01",
       "email": "khachdemo01@example.com",
       "password": "Password123"
     }
     ```
   - Kỳ vọng: **`202 Accepted`** (không trả OTP hay password hash).
   - Mở **Mailpit** (`http://127.0.0.1:8025`) hoặc hộp thư Gmail để lấy mã OTP 6 chữ số.
   - Kiểm tra MongoDB: `DANG_KY_CHO_XAC_MINH` có 1 bản ghi (`trang_thai_gui_otp = "DA_GUI"`), `TAI_KHOAN` và `TAI_KHOAN_VAI_TRO` **chưa** có bản ghi nào.

3. **Bước 2 — Xác minh OTP & Tạo tài khoản (MongoDB Transaction):**
   - Endpoint: `POST /api/v1/auth/register/verify-otp`
   - Body:
     ```json
     {
       "email": "khachdemo01@example.com",
       "otp": "123456"
     }
     ```
   - Kỳ vọng: **`201 Created`** với `roles: ["KHACH_HANG"]`, `status: "HOAT_DONG"`, `emailVerified: true`, **không** trả `accessToken`.
   - Kiểm tra MongoDB:
     - `TAI_KHOAN` có bản ghi mới (`email_da_xac_thuc: true`, `trang_thai: "HOAT_DONG"`, `password_hash` đã băm).
     - `TAI_KHOAN_VAI_TRO` có bản ghi gán `KHACH_HANG`.
     - `DANG_KY_CHO_XAC_MINH` đã bị xóa sạch.
     - `KHACH_HANG` và `HO_SO_NHAN_SU` **không** bị tạo thêm.

4. **Bước 3 — Đăng nhập bằng `username` + `password`:**
   - Endpoint: `POST /api/v1/auth/login`
   - Body:
     ```json
     {
       "username": "khachdemo01",
       "password": "Password123"
     }
     ```
   - Kỳ vọng: **`200 OK`**, nhận `accessToken` (`Bearer`, 900 giây).
   - Thử đăng nhập bằng email thay vì username → **`401 INVALID_CREDENTIALS`**.

5. **Bước 4 — Xác thực Bearer JWT trên Scalar & kiểm tra phân quyền thật phía Backend:**
   - Trong Scalar UI, dán `accessToken` vào phần **Authentication → Bearer**.
   - Gọi `GET /api/v1/auth/me` → **`200 OK`** trả thông tin tài khoản và vai trò thực tế.
   - Gọi `GET /api/v1/workspaces/khach-hang` → **`200 OK`**.
   - Gọi `GET /api/v1/workspaces/admin` (hoặc `/quan-ly-tong`, `/truong-ban`, `/hdv`) → **`403 Forbidden`**.

6. **Bước 5 — Kiểm thử bảo mật biên:**
   - Gọi `POST /api/v1/auth/register/resend-otp` trong vòng 60 giây → **`429 OTP_COOLDOWN_ACTIVE`** kèm header `Retry-After`.
   - Nhập sai OTP 5 lần liên tiếp → lần 5 trả **`429 OTP_MAX_ATTEMPTS_EXCEEDED`** và vô hiệu OTP hiện tại.
   - Nhập sai mật khẩu 5 lần liên tiếp tại `/login` → lần 5 trả **`423 ACCOUNT_LOCKED`** (`khoa_den = now + 15 phút`, `trang_thai` vẫn giữ `"HOAT_DONG"`).

---

## 4. Chạy Live MongoDB Replica Set Integration Test

Khi MongoDB Replica Set `rs0` đã chạy và Schema V2 (57 collections) đã được khởi tạo trên `dpv_tour_dulich`:

```powershell
$env:DPV_TEST_MONGODB_URI = "mongodb://127.0.0.1:27017/?replicaSet=rs0"
dotnet test 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx --filter "FullyQualifiedName~MongoReplicaSetTransactionTests" --nologo --verbosity normal
Remove-Item Env:DPV_TEST_MONGODB_URI
```

---

## 5. Kiểm thử giao diện Web (`DPV.Web`) End-to-End

```powershell
cd 03_SOURCE_CODE/DPV.Web
npm run dev
```

*(Mặc định trỏ `NEXT_PUBLIC_API_BASE_URL=http://localhost:5078`; có thể đổi qua `.env.local` nếu cần.)*

1. Mở `http://localhost:3000/auth/register` → nhập `username`, `email`, `password` → gửi OTP.
2. Trang tự chuyển sang `/auth/verify-email` → nhập mã 6 chữ số từ Mailpit/Gmail → xác nhận → hiện thông báo thành công và nút chuyển sang `/auth/login` (không tự động đăng nhập).
3. Đăng nhập tại `/auth/login` bằng `username` + `password` → hệ thống gọi `/api/v1/auth/me` → điều hướng sang `/role/khach-hang` (nền trắng, hiển thị `KHACH_HANG`, username và nút `Đăng xuất`).
4. Thử sửa URL trình duyệt sang `/role/admin` → Backend trả `403` và trang hiển thị màn hình từ chối quyền truy cập (`HTTP 403`).
5. Với tài khoản có nhiều vai trò hợp lệ, hệ thống tự điều hướng đến `/role/select` để chọn vai trò.
