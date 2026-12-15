# TEAM HANDOFF — 15_MONGODB_DEMO

## Đọc theo thứ tự
1. `README.md` hiện có — mục tiêu, cách chạy demo và ranh giới database.
2. `01_DESIGN/DEMO_SCOPE.md`, `AUTH_FLOW.md`, `COLLECTION_MODEL.md`, `ROLE_PERMISSION.md`.
3. `COMMON/01_DEMO_DATA_CONTRACT.md`, `02_AUTH_AND_SECURITY.md`, `03_ROLE_PERMISSION_MATRIX.md`, `04_VIBE_CODING_RULES.md`, `05_INTEGRATION_AND_TESTS.md`.
4. Đọc đúng `FUNCTIONS/README.md` trong role được giao.
5. Mỗi chức năng có hai file: `*_SPEC.md` là yêu cầu nghiệp vụ; `*_AI_TASK.md` là prompt triển khai.

## Phạm vi role chính xác
- ADMIN
- QUAN_LY_TONG
- KHACH_HANG

Không thêm HUONG_DAN_VIEN, TRUONG_BAN hoặc role khác vào MongoDB Demo. Các role này thuộc phạm vi hệ thống lớn hơn, không thuộc demo hiện tại.

## Nguồn dữ liệu demo
- Database: `DPV_MongoDB_Demo`.
- Collection và validator được định nghĩa trong `scripts/01_init_demo.js`.
- Kiểm tra collection/role seed bằng `scripts/02_verify_demo.js`.
- Không lấy 56-collection schema ở `04_DATABASE/Mongodb/schema/` làm schema của demo.
- Không dùng database `dpv_tour_dulich`, `DPV_TourDuLich` hoặc `DPV_TourDuLich_V2` cho demo này.

## Trạng thái triển khai
Các màn hình Desktop/Web hiện có là template/scaffold/mock ở những phần được ghi rõ trong source. Script MongoDB định nghĩa cấu trúc dữ liệu demo, không chứng minh backend API hoặc nghiệp vụ đã được implement. Không tuyên bố một chức năng đã kết nối DB nếu chưa có code và test evidence.

## Nguyên tắc bàn giao
- Chỉ làm chức năng được giao.
- Không tạo Solution/project mới; làm trong repository hiện tại.
- Không xóa/sửa các file sẵn có ngoài phạm vi được duyệt.
- Không tự thêm collection/field/index/API/state.
- Nếu chức năng UI không có collection tương ứng, ghi BLOCKED/OUT OF CURRENT DEMO DATA MODEL và báo người phụ trách.
- Không commit/push/merge trừ khi người phụ trách giao riêng.
