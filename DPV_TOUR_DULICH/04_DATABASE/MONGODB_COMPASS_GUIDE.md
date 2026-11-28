# MongoDB Compass — Quick Guide

1. Mở MongoDB Compass.
2. Chọn New Connection.
3. Với local Docker replica set dùng:

```text
mongodb://localhost:27017/?replicaSet=rs0
```

4. Bấm Connect và kiểm tra server/database list.
5. Khi database schema mới được duyệt, tạo database/collections theo hướng dẫn migration/init chính thức; hiện tại chưa có collection business nào được phê duyệt.
6. Không sửa/xóa document trực tiếp trong môi trường shared/staging/production nếu không có quyền và change record.

Compass là công cụ quan sát/quản trị, không thay thế API backend và không phải nơi để client app kết nối.
