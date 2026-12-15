# VIBE CODING RULES — DPV TOUR DEMO

## Trước khi sửa code
1. Đọc `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md`, `SOURCE_OF_TRUTH.md`.
2. Đọc `15_MONGODB_DEMO/README.md`, `TEAM_HANDOFF.md` và toàn bộ COMMON contract liên quan.
3. Đọc đúng Function Spec và AI Task của chức năng được giao.
4. Kiểm tra branch, `git status`, cấu trúc solution, module scaffold, API contract, MongoDB documents/repositories, client service và test hiện tại.
5. Lập bảng file `REUSE / MODIFY / CREATE / NOT NEEDED / TO_VERIFY` bằng đường dẫn thật.

## Quy tắc không được vi phạm
- Làm trên Solution/repository hiện tại; không tạo solution/backend/frontend song song.
- Không đổi tên project/module hoặc cấu trúc đã được ADR duyệt.
- Không sửa/xóa file ngoài scope; không xóa file hiện có.
- Không tự thêm role, permission collection, collection, field, enum, API route, response envelope hoặc business state.
- Không lấy schema 56 collections của database chính làm schema của `DPV_MongoDB_Demo`.
- Không kết nối frontend trực tiếp MongoDB; chỉ gọi ASP.NET Core API.
- Không để business rules trong controller hoặc UI.
- Không tin account ID/role/price/status từ client khi backend phải tự xác định.
- Không đưa secrets, PII, OTP hoặc token vào source/log.
- Không chạy bootstrap script trên database khác `DPV_MongoDB_Demo`.
- Không drop database/collection, xóa data, reset seed, chạy migration phá hủy.
- Không commit/push/merge trừ khi có yêu cầu riêng.

## Khi thiếu contract
- Không tự bịa tên file/class/API/collection/field.
- Ghi rõ câu hỏi, lựa chọn, tác động FE/BE/DB/QA.
- Nếu cần thay schema/API, tạo đề xuất thay đổi và chờ người phụ trách duyệt.
- Nếu chức năng UI không có dữ liệu trong 11 collections hiện tại, đánh dấu BLOCKED/OUT OF DEMO SCOPE.

## Báo cáo sau task
- File đã đọc và đường dẫn thật.
- File reuse/modify/create.
- API và collection thực tế đã dùng.
- Rule quyền/ownership đã enforce.
- Test command và kết quả thực tế.
- Những phần chưa làm/blocked; không ghi PASS nếu chưa chạy.
