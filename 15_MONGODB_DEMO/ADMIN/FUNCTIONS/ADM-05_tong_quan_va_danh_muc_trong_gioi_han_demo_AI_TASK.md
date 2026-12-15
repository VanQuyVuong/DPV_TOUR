# AI TASK — ADM-05: Tổng quan và danh mục trong giới hạn demo

Bạn chỉ được thực hiện chức năng **ADM-05 — Tổng quan và danh mục trong giới hạn demo** trong MongoDB Demo DPV TOUR.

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
Mục tiêu: Phân biệt trang Admin template với dữ liệu thực; chỉ làm dashboard read-only từ collection demo có thật.

Luồng:
1. ADMIN mở dashboard → backend tổng hợp counts từ accounts, roles, departments, tours, departures, bookings, audit_logs nếu đã có API.
2. Hiển thị thời điểm truy vấn và trạng thái dữ liệu; không hiển thị số giả.
3. Với từng tab danh mục, kiểm tra collection tương ứng trước khi bật CRUD.

Quy tắc:
- AdminTongQuanViewModel đang dùng IAdminDemoDataService, pending tours/workload/audit là template, chưa chứng minh tích hợp DB.
- AdminQuanLyDanhMucViewModel liệt kê QUOC_GIA, TINH_THANH, DIA_DIEM, LOAI_TOUR, NGON_NGU, CHUYEN_MON_HDV; các collection này không có trong 11 collections demo.
- Không tự thêm master-data collections hoặc approval workflow.
- Tour demo chỉ DRAFT/PUBLISHED/INACTIVE; không có CHO_DUYET/DA_DUYET/TU_CHOI.
- Không có payment collection nên không hiển thị doanh thu.

- Làm trên Solution hiện tại theo AGENTS.md và ADR; không tạo project song song.
- Backend enforce authentication, role, ownership và business rules.
- Frontend chỉ gọi Backend API, không kết nối MongoDB.
- Không thêm role ngoài ADMIN, QUAN_LY_TONG, KHACH_HANG.
- Không sửa/xóa file ngoài scope; không commit/push/merge.
- Không ghi secret, OTP hoặc token vào source/log.

## E. Kiểm thử và báo cáo
Nghiệm thu:
- Dashboard chỉ lấy data có thật; không hard-code KPI.
- Widget thiếu data source phải ẩn hoặc ghi OUT OF DEMO SCOPE.
- Master data không có collection phải BLOCKED, không dùng mock như dữ liệu thật.
- Không triển khai approve tour trong demo.

Chạy test phù hợp, ghi nguyên văn command và kết quả. Báo cáo file đã đọc/reuse/modify/create, API và collection thực tế, authorization/ownership tests, build/test status và điểm blocked. Chưa chạy thì ghi NOT TESTED; không tuyên bố PASS.
