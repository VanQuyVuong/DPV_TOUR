# AI TASK — CUS-02: Đăng nhập OTP, refresh, logout và /me

Bạn chỉ được thực hiện chức năng **CUS-02 — Đăng nhập OTP, refresh, logout và /me** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho khách đăng nhập email OTP, duy trì phiên an toàn và lấy identity hiện tại.

Luồng:
1. POST /auth/login/request-otp tạo challenge LOGIN.
2. POST /auth/login/verify-otp xác minh, cấp access JWT + refresh cookie.
3. GET /auth/me trả identity hiện tại.
4. POST /auth/refresh rotation; POST /auth/logout revoke session và clear cookie.

Quy tắc:
- Refresh raw chỉ ở HttpOnly Secure cookie; DB lưu token_hash.
- Rotation revoke token cũ, tạo token mới; reuse detection revoke family.
- Access JWT không lưu nguyên văn trong MongoDB.
- LOCKED/DISABLED không đăng nhập.
- Routes lấy từ 15 demo AUTH_FLOW; đối chiếu backend vì API_MASTER_CONTRACT toàn repo đang DRAFT.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- OTP LOGIN đúng email/purpose, chưa hết hạn/consumed.
- Refresh hết hạn/revoked/reused bị từ chối.
- Logout revoke session.
- /me lấy identity từ token, không từ account ID client.
- Customer không truy cập admin/manager APIs.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
