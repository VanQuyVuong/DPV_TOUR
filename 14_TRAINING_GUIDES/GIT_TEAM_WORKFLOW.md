# Git Workflow cho nhóm

1. Nhận Task ID và cập nhật branch từ nhánh nền theo quy trình nhóm.
2. Tạo branch theo convention được thống nhất, ví dụ `feature/DPV-123-short-name` (ví dụ minh họa).
3. Commit nhỏ, message có Task ID.
4. Push branch và mở PR; không push thẳng protected branch.
5. PR nêu scope, files, tests, DB/API impact và evidence.
6. Reviewer kiểm tra diff, permission, business behavior, tests và docs.
7. Merge theo policy; ghi commit/PR vào Task và Worklog.

Không dùng force push hoặc reset shared branch khi chưa phối hợp. Không commit secret/build artifacts.
