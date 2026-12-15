# AI TASK — MGR-03: Quản lý đợt khởi hành

Bạn chỉ được thực hiện chức năng **MGR-03 — Quản lý đợt khởi hành** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Cho manager tạo/cập nhật departure gắn với tour demo.

Luồng:
1. Manager chọn tour → danh sách departures.
2. Tạo departure với tour_id, start_date, capacity, status.
3. Backend kiểm tra tour tồn tại, capacity >= 1, ngày hợp lệ.
4. Manager xem/cập nhật status theo state rule.

Quy tắc:
- departures fields: tour_id, start_date, capacity, status.
- Status OPEN/FULL/CANCELLED/COMPLETED.
- Không có booked_seats/remaining_seats field.
- Không tuyên bố capacity reservation atomic đã có; script chưa định nghĩa logic giữ chỗ.
- Không thêm HDV assignment/itinerary vào demo.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Departure tham chiếu tour tồn tại.
- Capacity là số nguyên >= 1.
- CANCELLED/COMPLETED không phải lựa chọn đặt mới.
- State transition được backend kiểm tra.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
