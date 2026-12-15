# AI TASK — ADM-03: Tra cứu nhật ký kiểm toán

Bạn chỉ được thực hiện chức năng **ADM-03 — Tra cứu nhật ký kiểm toán** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho ADMIN xem các sự kiện bảo mật/quản trị trong audit_logs.

Luồng:
1. ADMIN mở audit → backend xác thực role.
2. Lọc theo event, target_type, actor_account_id hoặc thời gian nếu API hỗ trợ.
3. Backend truy vấn audit_logs, mới nhất trước, phân trang.
4. Chi tiết record chỉ đọc.

Quy tắc:
- audit_logs fields: actor_account_id, event, target_type, target_id, ip_address, created_at.
- Không tự thêm payload/user-agent nếu chưa duyệt.
- Audit append-only về nghiệp vụ; không có edit/delete.
- Không log password, OTP, JWT, refresh token, secret hoặc PII không cần thiết.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Chỉ ADMIN xem logs.
- Sort created_at giảm dần.
- Không có thao tác sửa/xóa audit.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
