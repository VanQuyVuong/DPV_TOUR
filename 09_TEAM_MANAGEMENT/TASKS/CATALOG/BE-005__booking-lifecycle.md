# BE-005 — Booking lifecycle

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
Implement booking creation, retrieval, cancellation and state transitions.

## 2. Phạm vi công việc
Implement validation, reservation, idempotency, state transitions, audit and notification integration.

## 3. Ngoài phạm vi và điều cấm
Client cannot set authoritative status or final amount.

## 4. Tài liệu bắt buộc đọc
Booking spec; state machine; payment contract; permissions; DB

Bắt buộc đọc thêm `AGENTS.md`, `00_PROJECT_CONTROL/PROJECT_STATUS.md` và `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`. Mở rộng tài liệu nếu phát hiện dependency hoặc mâu thuẫn.

## 5. Kết quả bàn giao
Booking API; test suite; logs.

## 6. Acceptance Criteria
Transition, duplicate request, concurrency and role tests pass.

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
