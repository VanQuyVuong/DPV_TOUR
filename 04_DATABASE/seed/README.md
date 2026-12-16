# DPV TOUR — MongoDB Seed Guide (`dpv_tour_dulich`)

Thư mục này chứa toàn bộ quy trình seed chính thức đã được tách biệt hoàn toàn khỏi Schema Initialization (`04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js`).

> **Nguyên tắc bảo mật & an toàn dữ liệu:**
> - Toàn bộ script nhắm duy nhất database chính thức `dpv_tour_dulich` (hỗ trợ override qua biến môi trường `DPV_MONGODB_DATABASE` khi chạy kiểm thử trên DB riêng).
> - Tất cả script đều **idempotent** (`$setOnInsert` / kiểm tra trùng trước khi tạo), có thể chạy lại an toàn mà không tạo trùng lặp, không ghi đè mật khẩu hay vai trò đã chỉnh sửa.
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
5. **Chạy Default Dev/Test Account Seed (5 tài khoản mặc định dùng chung cho cả 5 vai trò):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_default_accounts.js"
   ```
6. **Khởi động Backend (`DPV_BACKEND`) và Frontend (`DPV.Web`).**
7. **Đăng nhập ngay** bằng 1 trong 5 tài khoản mặc định dưới đây *(nhận mật khẩu dev dùng chung qua kênh nội bộ của nhóm — không lưu mật khẩu plaintext trong Git)*.

*(Khi đã chạy thành công `02_seed_default_accounts.js`, các thành viên **không bắt buộc** phải tự chạy `--seed-admin` hay `--seed-demo-users` trên từng máy nữa.)*

---

## Danh sách 5 tài khoản mặc định (Development / Testing Only)

| Tên đăng nhập (`ten_dang_nhap`) | Email | Vai trò (`VAI_TRO`) | Route Web sau đăng nhập |
|---|---|---|---|
| `demo_admin` | `demo.admin@dpv-tour.local` | `ADMIN` | `/role/admin` |
| `demo_quanly` | `demo.quanly@dpv-tour.local` | `QUAN_LY_TONG` | `/role/quan-ly-tong` |
| `demo_truongban` | `demo.truongban@dpv-tour.local` | `TRUONG_BAN` | `/role/truong-ban` |
| `demo_hdv` | `demo.hdv@dpv-tour.local` | `HDV` | `/role/hdv` |
| `demo_khachhang` | `demo.khachhang@dpv-tour.local` | `KHACH_HANG` | `/role/khach-hang` |

- Toàn bộ `password_hash` trong `02_seed_default_accounts.js` được sinh trực tiếp bằng `MicrosoftPasswordHasher` (ASP.NET Core Identity PBKDF2-HMAC-SHA512 V3) của Backend, mỗi tài khoản có salt ngẫu nhiên riêng.
- **Bảo vệ môi trường Production:** Script tự động từ chối chạy nếu phát hiện biến môi trường `NODE_ENV=production`, `ASPNETCORE_ENVIRONMENT=Production`, `DPV_ENV=production` hoặc tên DB chứa `prod`.
- **Bảo toàn chỉnh sửa:** Nếu tài khoản đã tồn tại (trùng `ten_dang_nhap` hoặc `email`), script bỏ qua hoàn toàn — **không** ghi đè mật khẩu và **không** tự ý cấp lại vai trò.
- **Không** tạo `HO_SO_NHAN_SU`, `KHACH_HANG`, `TOUR` hay `BOOKING`.

---

## Các Script & CLI Bổ sung (Tùy chọn)

### 1. Sửa lỗi UTF-8 tại chỗ cho DB khởi tạo từ bản schema cũ (`00_repair_utf8_reference_data.js`)

Chỉ cần chạy nếu DB trước đó bị lưu sai mã hóa tiếng Việt (`Quáº£n trá»‹ viÃªn`); cập nhật tại chỗ theo `ma_vai_tro`/`ma_loai_tour`, giữ nguyên 100% `_id`:

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\00_repair_utf8_reference_data.js"
```

### 2. Optional Demo Catalog Seed (`03_seed_demo_catalog.js`)

Tạo danh mục mẫu tùy chọn (`BAN`, `QUOC_GIA`, `TINH_THANH`, `DIA_DIEM`, `NGON_NGU`) đúng quan hệ `ObjectId`, không chạy tự động và không tạo `TOUR`/`BOOKING`/`HO_SO_NHAN_SU`:

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\03_seed_demo_catalog.js"
```

### 3. Backend CLI `--seed-admin` & `--seed-demo-users` (Dùng khi muốn tự bootstrap ADMIN với mật khẩu riêng)

Dành cho môi trường Staging/Production (tạo tài khoản ADMIN thật không dùng tài khoản dev mặc định) hoặc khi cần tùy biến tài khoản qua `dotnet user-secrets`:

```powershell
cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
dotnet user-secrets set "Seed:Admin:Username" "admin_dpv"
dotnet user-secrets set "Seed:Admin:Email" "admin@dpv-tour.local"
dotnet user-secrets set "Seed:Admin:Password" "<MatKhauManhTuChon123>"
dotnet run -- --seed-admin
```
