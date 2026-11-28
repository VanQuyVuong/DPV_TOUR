# DB-001 — Analyze domain data from business workflows

**Status:** BACKLOG DRAFT  
**Workstream:** Database  
**Suggested role:** Database Architect / BA  
**Assignee:** `[Điền tên thành viên]`  
**Reviewer:** `[Điền tên reviewer]`  
**Priority:** TBD  
**Target date:** TBD  
**Requirement IDs:** TBD  
**Dependencies:** TBD  
**PR/Commit:** TBD

## 1. Mục tiêu
Redesign MongoDB from use cases and lifecycle, not by copying old collection counts.

## 2. Phạm vi công việc
Identify aggregates, ownership, read/write patterns, consistency boundaries, retention, PII, audit and embed/reference trade-offs.

## 3. Ngoài phạm vi và điều cấm
Do not assume old 44-collection candidate is authoritative; do not run destructive scripts.

## 4. Tài liệu bắt buộc đọc
Business specs; state specs; role matrix; data classification

Bắt buộc đọc thêm `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md` và `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`. Mở rộng tài liệu nếu phát hiện dependency hoặc mâu thuẫn.

## 5. Kết quả bàn giao
Domain model; candidate collection map; data dictionary; ADR.

## 6. Acceptance Criteria
Each aggregate has purpose, lifecycle, relationships and rationale; Backend/QA review recorded.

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
