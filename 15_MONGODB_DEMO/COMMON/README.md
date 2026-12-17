# COMMON — Hợp đồng dùng chung cho Mini Web (5 Vai trò)

Đọc theo thứ tự trước khi phân tích hoặc viết bất kỳ dòng code nào:

1. [../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) — Kiến trúc tổng thể và phạm vi 5 vai trò.
2. [01_DEMO_DATA_CONTRACT.md](01_DEMO_DATA_CONTRACT.md) — Quy tắc dùng MongoDB Schema V2 (57 collections, `dpv_tour_dulich`) và hợp đồng dữ liệu liên phân hệ; cấm dùng POC DB.
3. [02_AUTH_AND_SECURITY.md](02_AUTH_AND_SECURITY.md) — Hợp đồng AUTH-03 thực tế (Email OTP đăng ký, Username+Password đăng nhập, JWT, 5 live policies) & bảo mật.
4. [03_ROLE_PERMISSION_MATRIX.md](03_ROLE_PERMISSION_MATRIX.md) — Ma trận phạm vi dữ liệu & phân quyền cho 5 vai trò (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`).
5. [04_VIBE_CODING_RULES.md](04_VIBE_CODING_RULES.md) — Quy tắc Vibe Coding, làm việc song song 5 phân hệ, quản lý Worktree và khóa file dùng chung.
6. [05_INTEGRATION_AND_TESTS.md](05_INTEGRATION_AND_TESTS.md) — Luồng FE ↔ API ↔ Backend ↔ MongoDB, kiểm thử bảo mật âm tính và bằng chứng nghiệm thu.

Các file trong `COMMON/` là hợp đồng dùng chung bắt buộc cho cả 5 vai trò và mọi AI Agent. Khi phát hiện mâu thuẫn với nguồn gốc, đối chiếu [AGENTS.md](../../AGENTS.md), [SOURCE_OF_TRUTH.md](../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md) và [DECISION_LOG.md](../../13_DECISIONS/DECISION_LOG.md); ghi nhận mâu thuẫn để chủ dự án quyết định, không tự ý chọn một phía.
