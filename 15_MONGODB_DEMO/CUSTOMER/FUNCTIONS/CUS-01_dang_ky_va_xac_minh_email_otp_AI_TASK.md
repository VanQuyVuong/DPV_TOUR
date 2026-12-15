# AI TASK — CUS-01: Đăng ký và xác minh email OTP

Bạn chỉ được thực hiện chức năng **CUS-01 — Đăng ký và xác minh email OTP** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho khách tự đăng ký KHACH_HANG và xác minh email bằng OTP challenge.

Luồng:
1. Khách nhập thông tin → backend validate.
2. Tạo account PENDING_EMAIL, gán KHACH_HANG, tạo OTP challenge REGISTER_VERIFY.
3. Email provider gửi OTP.
4. Backend kiểm tra otp_hash, expires_at, attempts, consumed_at; hợp lệ thì activate account.

Quy tắc:
- Public registration chỉ tạo KHACH_HANG; role không nhận từ client.
- Collections accounts, email_otp_challenges, customer_profiles.
- OTP plaintext không lưu/không trả response/không log.
- TTL, attempt limit, cooldown, rate limit lấy từ backend config đã duyệt.
- MÂU THUẪN: RegisterScreen.tsx yêu cầu password/confirmPassword nhưng accounts validator demo không có password_hash; AUTH_FLOW mô tả OTP. Không tự lưu password hoặc sửa UI/schema để giải quyết.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Email duplicate bị xử lý an toàn.
- Account pending chưa active.
- OTP sai/hết hạn/đã dùng/quá attempts bị từ chối.
- Không thể đăng ký role khác.
- Mâu thuẫn password phải được owner chốt.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
