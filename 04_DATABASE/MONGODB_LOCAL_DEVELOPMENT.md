# MongoDB Local Development (Replica Set `rs0` + Mailpit)

Tài liệu này hướng dẫn chạy môi trường phát triển local bằng Docker Compose (MongoDB 8.0 Replica Set `rs0` + Mailpit SMTP local) trên database chính thức **`dpv_tour_dulich`**.

## Yêu cầu

- Docker Desktop đang chạy (Linux containers).
- Docker Compose v2 (`docker compose`).
- PowerShell hoặc Terminal.

## Khởi chạy (Giữ nguyên volume hiện có)

```powershell
cd 04_DATABASE/local-dev
Copy-Item .env.example .env
docker compose up -d
```

File `compose.yaml` giữ nguyên volume `dpv_mongodb_local_data`, tự động chạy service `mongodb-rs-init` (idempotent — chỉ gọi `rs.initiate()` khi chưa khởi tạo `rs0`) và khởi chạy Mailpit:
- MongoDB Replica Set `rs0`: `mongodb://127.0.0.1:27017/?replicaSet=rs0`
- Mailpit SMTP: `127.0.0.1:1025`
- Mailpit Web UI: `http://127.0.0.1:8025`

## Kiểm tra trạng thái Replica Set `rs0`

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --quiet --eval "JSON.stringify({ ok: db.adminCommand({ping:1}).ok, setName: db.hello().setName, isWritablePrimary: db.hello().isWritablePrimary })"
```

Kết quả đạt chuẩn:
```json
{"ok":1,"setName":"rs0","isWritablePrimary":true}
```

## Khởi tạo Schema & Seed vào `dpv_tour_dulich`

1. Schema thuần cấu trúc (57 collections):
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\Mongodb\schema\DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js"
   ```
2. Mandatory Reference Seed (5 `VAI_TRO` + 6 `LOAI_TOUR`):
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\01_seed_reference_data.js"
   ```
3. Default Internal Account Seed (4 tài khoản nội bộ mặc định `demo_admin`, `demo_quanly`, `demo_truongban`, `demo_hdv` — không cần chạy `--seed-admin` ở môi trường dev; khách hàng tự đăng ký Email OTP sau khi cấu hình SMTP):
   ```powershell
   mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_default_accounts.js"
   ```
   *(Tùy chọn danh mục mẫu `03_seed_demo_catalog.js` và CLI `--seed-admin` xem tại `04_DATABASE/seed/README.md`.)*

## Dừng dịch vụ an toàn

```powershell
docker compose stop
# Xóa container nhưng GIỮ NGUYÊN volume dữ liệu:
docker compose down
```

> **Cảnh báo bảo mật:** Cấu hình compose local không bật authentication và chỉ bind `127.0.0.1`. Tuyệt đối không mở ra mạng LAN/Internet hoặc dùng cho staging/production.
