# WEB-003 — Admin, manager and staff web workflows

**Status:** BACKLOG DRAFT  
**Workstream:** Web  
**Suggested role:** Frontend Developer  
**Assignee:** `[Điền tên thành viên]`  
**Reviewer:** `[Điền tên reviewer]`  
**Priority:** TBD  
**Target date:** TBD  
**Requirement IDs:** TBD  
**Dependencies:** TBD  
**PR/Commit:** TBD

## 1. Mục tiêu
Implement approved internal management screens with role and scope awareness.

## 2. Phạm vi công việc
Dashboard, master data, staff/departments, tour/departure management, booking operations and reports as approved.

## 3. Ngoài phạm vi và điều cấm
UI hiding is not authorization; never bypass backend permission.

## 4. Tài liệu bắt buộc đọc
Role matrix; admin UX; API contracts; security rules

Bắt buộc đọc thêm `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md` và `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`. Mở rộng tài liệu nếu phát hiện dependency hoặc mâu thuẫn.

## 5. Kết quả bàn giao
Screens; tests; evidence.

## 6. Acceptance Criteria
Role UI tests and API negative tests pass; scope isolation verified.

## 7. Kiểm thử và bằng chứng
- Test Case IDs: TBD.
- Lưu log/ảnh/video tại `08_TESTING_QA/evidence/`.
- Không ghi PASS nếu chưa thực thi và lưu bằng chứng.
- Ghi rõ giới hạn môi trường, phần chưa kiểm tra và blocker.

## 8. Quy tắc AI Agent
- Đọc task này trước khi thay đổi.
- Chỉ sửa file trong phạm vi; xin xác nhận nếu cần mở rộng.
- Không tự đổi nghiệp vụ, API, schema, permission hoặc kiến trúc đã duyệt.
- Trước khi làm: nêu cách hiểu, assumptions và file dự kiến sửa.
- Sau khi làm: liệt kê file thay đổi, lệnh chạy, kết quả thực tế, tests/evidence và việc còn lại.
- Không commit/push/merge/deploy hoặc chạy script phá hủy nếu chưa được cấp quyền.

## 9. Handoff
- Completed:
- Files changed:
- Tests and results:
- Evidence:
- Decisions/approvals:
- Known issues:
- Remaining work:
- Recommended next task:
