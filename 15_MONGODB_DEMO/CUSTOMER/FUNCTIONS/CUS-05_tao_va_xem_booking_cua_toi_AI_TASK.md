# AI TASK — CUS-05: Tạo và xem booking của tôi

Bạn chỉ được thực hiện chức năng **CUS-05 — Tạo và xem booking của tôi** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho khách tạo booking mẫu cho departure và chỉ xem booking thuộc account của mình.

Luồng:
1. Khách chọn departure hợp lệ.
2. Backend lấy customer identity từ token, kiểm tra departure tồn tại/trạng thái.
3. Tạo booking code, customer_id, departure_id, status=PENDING, created_at.
4. Khách list/detail booking của mình.

Quy tắc:
- bookings fields code, customer_id, departure_id, status, created_at.
- Status PENDING/CONFIRMED/CANCELLED.
- Không có payment, passenger, price snapshot, seat counter, cancellation/refund trong demo.
- Không tin customer_id client gửi.
- Không khẳng định chống overbooking/capacity reservation đã hoàn chỉnh.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Booking owner lấy từ principal.
- Customer chỉ list/detail booking của mình.
- Departure không hợp lệ bị từ chối.
- Request lặp/concurrent phải ghi rõ giới hạn nếu chưa có idempotency/capacity design.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
