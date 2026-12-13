# Repository Policy

- Một repository canonical cho source và tài liệu dự án; tránh nhiều bản ZIP cùng được chỉnh sửa song song.
- Không commit `.env`, secret, token, connection string thật, dữ liệu khách hàng, dump production hoặc file cá nhân IDE.
- Không commit `node_modules`, `bin/`, `obj/`, `.vs/`, build output, cache, `.expo/` nếu không có lý do được duyệt.
- Tài liệu active ở đúng thư mục; tài liệu cũ chuyển `99_ARCHIVE/` kèm lý do và trạng thái.
- Không đặt tên `FINAL_FINAL_v3`; dùng version/status trong metadata.
- PR phải có Task ID, mục đích, phạm vi, test evidence, ảnh UI nếu liên quan, DB/API impact và rollback nếu cần.
- Branch protection, reviewer count và merge strategy cần nhóm thống nhất trước khi áp dụng.
