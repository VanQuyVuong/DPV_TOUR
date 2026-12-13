# MySQL candidate

- Schema: `schema/DPV_TourDuLich_FINAL_V2.sql`
- Tool: MySQL Workbench hoặc MySQL client
- Database target: `DPV_TourDuLich_V2`
- Đây là phương án quan hệ độc lập với MongoDB candidate.

Mở file SQL trong MySQL Workbench, kiểm tra nội dung và xác nhận connection/schema trước khi Execute. File dùng `CREATE DATABASE IF NOT EXISTS` và `USE DPV_TourDuLich_V2`; không chạy file SQL legacy có `DROP DATABASE` trên dữ liệu đang dùng.
