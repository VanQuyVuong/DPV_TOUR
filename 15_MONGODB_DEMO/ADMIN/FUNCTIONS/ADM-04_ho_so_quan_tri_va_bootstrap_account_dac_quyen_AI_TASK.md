# AI TASK — ADM-04: Hồ sơ quản trị và bootstrap account đặc quyền

Bạn chỉ được thực hiện chức năng **ADM-04 — Hồ sơ quản trị và bootstrap account đặc quyền** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho ADMIN xem profile gắn với account hiện tại; quy định bootstrap account ADMIN/QUAN_LY_TONG qua quy trình nội bộ.

Luồng:
1. ADMIN đăng nhập; backend lấy identity từ token.
2. Tra admin_profiles bằng account_id của principal.
3. Xem display_name; cập nhật chỉ khi API contract cho phép.
4. Account đặc quyền chỉ tạo qua seed/bootstrap nội bộ có kiểm soát, không qua public signup.

Quy tắc:
- admin_profiles có account_id unique, display_name.
- Không nhận account_id từ client để đọc profile người khác.
- Script chỉ seed role definitions, KHÔNG seed admin account.
- Không tạo public endpoint cấp ADMIN/QUAN_LY_TONG.
- Bootstrap credential/secret phải do owner/security reviewer duyệt, không lưu trong repository.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- ADMIN chỉ xem/sửa profile của mình.
- Không public signup role đặc quyền.
- Thiếu quyết định bootstrap thì BLOCKED, không tạo account giả.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
