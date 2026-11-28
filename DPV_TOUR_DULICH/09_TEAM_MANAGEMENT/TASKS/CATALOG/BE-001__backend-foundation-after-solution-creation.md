# BE-001 — Backend foundation after solution creation

**Status:** BACKLOG DRAFT  
**Workstream:** Backend  
**Suggested role:** Backend Developer  
**Assignee:** `[Điền tên thành viên]`  
**Reviewer:** `[Điền tên reviewer]`  
**Priority:** TBD  
**Target date:** TBD  
**Requirement IDs:** TBD  
**Dependencies:** TBD  
**PR/Commit:** TBD

## 1. Mục tiêu
Implement ASP.NET Core foundation once the team owner has created the solution.

## 2. Phạm vi công việc
Configure DI, settings, logging, health checks, exception handling, validation, OpenAPI and module boundaries.

## 3. Ngoài phạm vi và điều cấm
Do not recreate solution; do not change DB provider/architecture without approval.

## 4. Tài liệu bắt buộc đọc
Backend Architecture; API conventions; Coding Rules

Bắt buộc đọc thêm `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md` và `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`. Mở rộng tài liệu nếu phát hiện dependency hoặc mâu thuẫn.

## 5. Kết quả bàn giao
PR; build log; setup and verification report.

## 6. Acceptance Criteria
Build log passes; health checks work; secrets excluded; smoke test evidence exists.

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
