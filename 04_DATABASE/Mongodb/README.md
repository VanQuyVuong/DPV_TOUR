# MongoDB Schema V2 Chính thức (57 Collections — Thuần Cấu Trúc)

- **File schema duy nhất chính thức:** `schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js` (56 collections V2 gốc + `DANG_KY_CHO_XAC_MINH` cho AUTH-03)
- **Database chính thức:** `dpv_tour_dulich`
- **Công cụ:** MongoDB Shell (`mongosh`) + Replica Set `rs0` (bắt buộc cho MongoDB Transaction)
- **Nguyên tắc tách biệt:** File Schema chỉ tạo collections, JSON Schema validators và 101 indexes (gồm TTL index). **Không** chứa dữ liệu seed hay tài khoản.

## Quy trình khởi tạo chuẩn cho thành viên mới (3 bước nhanh)

### Bước 1 — Khởi tạo cấu trúc Schema (57 Collections)

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\Mongodb\schema\DPV_TourDuLich_MONGODB_SCHEMA_V2_57_COLLECTIONS.js"
```

### Bước 2 — Chạy Mandatory Reference Seed (5 `VAI_TRO` + 6 `LOAI_TOUR`)

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\01_seed_reference_data.js"
```

### Bước 3 — Chạy Default Internal Account Seed (4 tài khoản nội bộ mặc định)

```powershell
mongosh "mongodb://127.0.0.1:27017/?replicaSet=rs0" --file ".\04_DATABASE\seed\02_seed_default_accounts.js"
```

*(Khách hàng tự đăng ký qua Email OTP; thành viên cần cấu hình SMTP theo `AUTH_SCALAR_TESTING_GUIDE.md` nếu dùng luồng gửi OTP. Chi tiết danh sách 4 tài khoản, `03_seed_demo_catalog.js` và CLI `--seed-admin` xem tại `04_DATABASE/seed/README.md`.)*

> **Ghi chú an toàn:** Tất cả script đều idempotent (`createCollection` bỏ qua nếu đã tồn tại, `updateOne` + `$setOnInsert` không ghi đè dữ liệu hiện có, không bao giờ drop database hay xóa dữ liệu). File backup V2 cũ đã được lưu trữ tại `99_ARCHIVE/legacy-database/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js.bak`.
