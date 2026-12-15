# AI TASK — ADM-02: Danh mục role và gán role demo

Bạn chỉ được thực hiện chức năng **ADM-02 — Danh mục role và gán role demo** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho ADMIN xem 3 role seed và gán role code hợp lệ cho account theo chính sách demo.

Luồng:
1. ADMIN đọc danh sách roles.
2. ADMIN chọn account và role code cần gán/bỏ.
3. Backend kiểm tra ADMIN, account tồn tại, role code hợp lệ và chính sách bảo vệ admin cuối cùng nếu đã được duyệt.
4. Cập nhật accounts.role_codes và ghi audit.

Quy tắc:
- roles chỉ seed ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không có permissions/role_permissions collection hoặc dynamic permission CRUD.
- Public registration luôn gán KHACH_HANG; client không được gửi role để tự nâng quyền.
- Không gán TRUONG_BAN/HDV dù UI template cũ có hiển thị.
- Quy tắc không được tước quyền ADMIN cuối cùng cần owner chốt; không tự đặt.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Role list đúng 3 role seed.
- Không thể gán role ngoài 3 role demo.
- Customer/manager không thể gán role.
- Role change có audit actor/event nếu audit được bật.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
