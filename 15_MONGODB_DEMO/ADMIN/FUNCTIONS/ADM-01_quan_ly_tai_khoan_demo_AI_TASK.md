# AI TASK — ADM-01: Quản lý tài khoản demo

Bạn chỉ được thực hiện chức năng **ADM-01 — Quản lý tài khoản demo** trong MongoDB Demo DPV TOUR.

## A. Đọc trước khi làm
Đọc `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md`, `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md`, `15_MONGODB_DEMO/README.md`, `TEAM_HANDOFF.md`, toàn bộ `15_MONGODB_DEMO/COMMON/`, README trong role folder và Function Spec này.

## B. Khảo sát — chưa sửa code
1. Kiểm tra branch và `git status`; không reset/stash/checkout hoặc ghi đè thay đổi đang có.
2. Tìm project hiện tại, UI/template, API client, controller, Application feature, Domain, MongoDB document/repository/config và tests.
3. Ghi bảng file `REUSE / MODIFY / CREATE / NOT NEEDED / TO_VERIFY` với đường dẫn thật.
4. Đối chiếu collection/field/enum trong `15_MONGODB_DEMO/scripts/01_init_demo.js`.
5. Đối chiếu route với backend source và `05_API/API_MASTER_CONTRACT.md` (đang DRAFT). Không bịa endpoint/class.
6. Chỉ ra UI nào còn mock/template.

## C. Kế hoạch cần trình bày trước
Nêu flow UI → API → Application → Infrastructure/MongoDB; request/response dự kiến; auth/role/ownership/state checks; collection/field; file dự kiến; test cases.

DỪNG và xin owner duyệt nếu cần thêm collection/field/index, đổi Auth flow, thay API contract hoặc giải quyết mâu thuẫn nghiệp vụ. Không tự quyết.

## D. Triển khai sau khi duyệt
Mục tiêu: Tra cứu tài khoản demo, xem trạng thái và thực hiện thao tác quản trị được duyệt.

Luồng:
1. ADMIN mở danh sách → backend xác thực ADMIN → truy vấn accounts.
2. Mở chi tiết xem email, status, role_codes, created_at, updated_at.
3. Nếu có thao tác khóa/mở khóa/disable đã được duyệt: xác nhận → backend cập nhật accounts → ghi audit_logs.

Quy tắc:
- Collection accounts; fields theo script: email, status, role_codes, email_verified_at, created_at, updated_at.
- Status chỉ PENDING_EMAIL, ACTIVE, LOCKED, DISABLED.
- Không hard-delete account; không trả password/OTP/token; validator demo không có password_hash.
- Desktop AdminQuanLyTaiKhoanViewModel hiện là template/mock và có role TRUONG_BAN, HDV; demo chỉ có ADMIN, QUAN_LY_TONG, KHACH_HANG.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Chỉ ADMIN xem danh sách/chi tiết account từ DB demo.
- Manager/customer bị 403; customer không xem account người khác.
- Mọi status change hợp lệ có xác nhận và audit nếu chức năng audit được triển khai.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
