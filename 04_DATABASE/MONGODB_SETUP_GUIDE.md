# MongoDB Setup Guide (Windows)

Có hai cách chạy local. Ưu tiên Docker Compose vì dễ tái tạo môi trường và bật replica set cho kiểm thử transaction. Native Windows chỉ dùng khi nhóm muốn cài MongoDB như Windows Service.

## Option A — Docker Desktop (recommended for team consistency)

1. Cài Docker Desktop và bật Linux containers.
2. Mở PowerShell tại repository root.
3. Chạy:

```powershell
cd 04_DATABASE/local-dev
Copy-Item .env.example .env
docker compose up -d
docker ps
```

4. Khởi tạo replica set một lần:

```powershell
docker exec -it dpv-mongodb mongosh --quiet --eval "rs.initiate({_id:'rs0',members:[{_id:0,host:'localhost:27017'}]})"
```

5. Kiểm tra:

```powershell
docker exec -it dpv-mongodb mongosh --quiet --eval "db.adminCommand({ping:1})"
docker exec -it dpv-mongodb mongosh --quiet --eval "rs.status().ok"
```

6. Compass connection string:

```text
mongodb://localhost:27017/?replicaSet=rs0
```

## Option B — Native Windows Service

1. Tải MongoDB Community Server bản Windows MSI từ trang chính thức MongoDB và cài như Windows Service.
2. Cài MongoDB Shell (`mongosh`) riêng nếu bộ cài không kèm.
3. Mở PowerShell và kiểm tra service:

```powershell
Get-Service MongoDB
Start-Service MongoDB
Get-Service MongoDB
mongosh "mongodb://localhost:27017" --eval "db.adminCommand({ping:1})"
```

4. Nếu cần transaction testing, MongoDB standalone chưa đủ. Cần cấu hình replica set trong file `mongod.cfg`, restart service và chạy `rs.initiate()` theo tài liệu MongoDB chính thức. Không chỉnh config service máy đang dùng chung nếu chưa backup file cấu hình và được phép.
5. Không mở bind address ra mạng. Giữ `bindIp` localhost cho máy dev cá nhân.

## Chọn database name

Local database dự kiến: `dpv_tour_dulich_dev`. Đây chỉ là tên môi trường local; tên staging/production cần quyết định riêng.

## Troubleshooting nhanh

- Port 27017 đang được dùng: `Get-NetTCPConnection -LocalPort 27017 -State Listen`; xác định process/service trước khi dừng, không kill tùy tiện.
- Docker daemon chưa chạy: mở Docker Desktop, đợi Engine ready rồi thử lại.
- `mongosh` không nhận lệnh: cài MongoDB Shell hoặc dùng `docker exec ... mongosh`.
- Replica set chưa initialized: chạy `rs.initiate()` đúng một lần; kiểm tra `rs.status()` nếu báo đã khởi tạo.
- Không kết nối được: kiểm tra service/container, port binding, firewall và URI.

## Safety

Local setup không phải production configuration. Không dùng no-auth local container trên server, không expose port 27017 công khai, không nhập dữ liệu khách hàng thật. Không chạy script legacy/candidate trong `99_ARCHIVE/`.
