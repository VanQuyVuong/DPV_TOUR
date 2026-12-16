# MongoDB Setup Guide (Windows) — Replica Set `rs0` & `dpv_tour_dulich`

Hệ thống DPV TOUR sử dụng **MongoDB Replica Set `rs0`** (bắt buộc để hỗ trợ MongoDB Multi-Document Transaction trong AUTH-03 và nghiệp vụ Booking) và duy nhất database chính thức **`dpv_tour_dulich`**.

---

## Phương án A — Native Windows MongoDB Service (Giữ nguyên 100% dữ liệu hiện có)

Áp dụng khi máy Windows đã cài sẵn MongoDB Community Server dưới dạng Windows Service (`MongoDB`).

### Bước 1 — Kiểm tra service và đường dẫn cấu hình trước khi sửa

```powershell
Get-CimInstance Win32_Service | Where-Object { $_.Name -match 'mongo' } | Select-Object Name, State, PathName
```

Ví dụ trên MongoDB Server 8.3:
- File cấu hình: `C:\Program Files\MongoDB\Server\8.3\bin\mongod.cfg`
- Thư mục dữ liệu (bảo toàn 100%): `C:\Program Files\MongoDB\Server\8.3\data`

### Bước 2 — Bật Replica Set `rs0` an toàn (mở PowerShell với quyền Administrator)

```powershell
# 1. Sao lưu file cấu hình gốc trước khi chỉnh sửa
Copy-Item "C:\Program Files\MongoDB\Server\8.3\bin\mongod.cfg" "C:\Program Files\MongoDB\Server\8.3\bin\mongod.cfg.bak"

# 2. Mở mongod.cfg và bỏ comment phần replication:
# replication:
#   replSetName: rs0
# (Giữ nguyên storage.dbPath, net.port: 27017 và net.bindIp: 127.0.0.1)

# 3. Khởi động lại Windows Service MongoDB (KHÔNG xóa dữ liệu trong folder data)
Restart-Service MongoDB
Get-Service MongoDB
```

### Bước 3 — Khởi tạo Replica Set `rs0` một lần duy nhất & kiểm tra

```powershell
mongosh "mongodb://127.0.0.1:27017" --eval 'rs.initiate({ _id: "rs0", members: [{ _id: 0, host: "127.0.0.1:27017" }] })'
```

Chờ vài giây rồi xác minh `setName: "rs0"` và `isWritablePrimary: true`:

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --quiet --eval "JSON.stringify({ ok: db.adminCommand({ping:1}).ok, setName: db.hello().setName, isWritablePrimary: db.hello().isWritablePrimary })"
```

---

## Phương án B — Docker Desktop + Compose (Khuyến nghị đồng bộ cho thành viên mới)

Nếu chưa cài MongoDB trên Windows (hoặc đã tạm dừng dịch vụ `MongoDB` standalone đang giữ cổng 27017):

```powershell
docker compose -f 04_DATABASE/local-dev/compose.yaml up -d
```

Compose tự khởi chạy MongoDB 8.0 Replica Set `rs0` (`dpv_mongodb_local_data`), tự chạy `mongodb-rs-init` an toàn và mở thêm Mailpit (`http://127.0.0.1:8025`).

---

## Khởi tạo Database chính thức `dpv_tour_dulich` (Cho mọi thành viên)

Connection string chuẩn (Backend & Compass):

```text
mongodb://127.0.0.1:27017/?replicaSet=rs0
```

Chạy đúng thứ tự 3 bước sau từ thư mục gốc repository:

1. **Schema thuần cấu trúc (57 collections, 101 indexes, TTL index):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\Mongodb\schema\DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js"
   ```
2. **Mandatory Reference Seed (5 `VAI_TRO` + 6 `LOAI_TOUR`, UTF-8 chuẩn):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\01_seed_reference_data.js"
   ```
3. **Default Internal Account Seed (4 tài khoản nội bộ mặc định cho team; khách hàng tự đăng ký Email OTP sau khi cấu hình SMTP):**
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_default_accounts.js"
   ```
   *(Chi tiết danh sách 4 tài khoản, danh mục mẫu tùy chọn `03_seed_demo_catalog.js` và CLI `--seed-admin` xem tại `04_DATABASE/seed/README.md`.)*

## Lưu ý an toàn

- Không dùng cấu hình no-auth local cho staging/production; giữ `bindIp: 127.0.0.1`.
- Không chạy các script legacy/archive trong `99_ARCHIVE/` hay POC demo trong `15_MONGODB_DEMO/scripts/`.
- Tuyệt đối không xóa dữ liệu/database cũ của cá nhân khi không có yêu cầu.
