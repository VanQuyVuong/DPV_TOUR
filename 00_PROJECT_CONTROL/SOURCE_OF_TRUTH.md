# Source of Truth & Conflict Resolution

## Nguồn chuẩn theo loại nội dung

| Loại thông tin | Nguồn chuẩn |
|---|---|
| Scope, mục tiêu, stakeholder | `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md` + hợp đồng/biên bản khách hàng |
| Quyết định chính thức | `13_DECISIONS/DECISION_LOG.md` với trạng thái APPROVED và approver |
| Chức năng/actor | `02_BUSINESS/` business specifications đã duyệt |
| State/lifecycle | `02_BUSINESS/STATE_TRANSITION_CATALOG.md` đã duyệt |
| Quyền | `06_SECURITY/ROLE_PERMISSION_MATRIX.md` đã duyệt |
| API | `05_API/API_MASTER_CONTRACT.md` / OpenAPI đã duyệt |
| Database | `04_DATABASE/` domain model, dictionary, schema và migration đã duyệt |
| UX/UI | `07_UI_UX/` master spec và design assets được duyệt |
| Tiến độ | Task board + `00_PROJECT_CONTROL/PROJECT_STATUS.md` |
| Code thực tế | Repository và commit/PR |
| Test status | Test run, report và evidence trong `08_TESTING_QA/` |
| Production status | Release record, deployment log và monitoring evidence |

## Khi tài liệu mâu thuẫn

1. Không chọn file mới nhất theo tên hoặc timestamp một cách máy móc.
2. Kiểm tra Decision Log có quyết định APPROVED còn hiệu lực không.
3. Ghi rõ hai nguồn mâu thuẫn, ảnh hưởng, rủi ro và câu hỏi cần người có thẩm quyền trả lời.
4. Tạo DECISION ID; tạm dừng thay đổi phụ thuộc vào câu trả lời.
5. Sau khi duyệt, cập nhật tài liệu canonical và đánh dấu tài liệu cũ SUPERSEDED/LEGACY.

## Không được coi là nguồn chuẩn

AI-generated draft, code scaffold chưa review, prototype UI, file có chữ FINAL trong tên nhưng chưa có phê duyệt, script candidate và audit snapshot lịch sử.
