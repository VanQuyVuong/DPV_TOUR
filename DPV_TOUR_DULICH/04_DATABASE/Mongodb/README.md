# MongoDB candidate

- Schema: `schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js`
- Tool: MongoDB Shell (`mongosh`)
- Database target: `DPV_TourDuLich_V2`
- Không phải demo auth nhỏ ở `15_MONGODB_DEMO`; đây là schema ứng viên cho hệ thống DPV TourDuLich đầy đủ.

Chạy từ CMD/PowerShell (thay đường dẫn theo máy):

```powershell
mongosh "mongodb://127.0.0.1:27017" --file ".\04_DATABASE\MONGODB\schema\DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js"
```

Nên review schema trên database local mới trước. Script không drop database, nhưng có thể cập nhật validator của collection đã tồn tại cùng tên trong database đích.
