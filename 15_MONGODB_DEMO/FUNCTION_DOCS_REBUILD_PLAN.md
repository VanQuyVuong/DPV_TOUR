# Function SPEC / AI_TASK Rebuild Plan

**Status: REVIEW_REQUIRED — do not execute legacy function prompts until each pair is revalidated.**

The former SPEC/AI_TASK files were written against an independent POC database, POC collections and OTP flow. The Mini Web now follows the DPV TOUR main repository architecture and approved main data model. Keep the old files for history; do not delete them in this task. Their business intent may be reused only after checking source-of-truth documents.

## Required rewrite for every function

Every SPEC must contain:
1. Purpose, actor, preconditions, main flow, alternate/exception flows.
2. Business rules and state transitions with source references.
3. Role/permission/ownership/department scope.
4. Exact approved main MongoDB collections, fields, BSON types, references, indexes and validators; if not approved, mark BLOCKED.
5. API contract: method, path, request, response, HTTP codes, error codes, auth policy.
6. Backend flow and exact existing project paths: Controller → Application use case → interface → Infrastructure repository → MongoDB.
7. Frontend flow and exact existing paths: route/page → component/hook → feature service → shared API client.
8. FE/BE/DB integration mapping table.
9. Acceptance criteria and unit/integration/E2E/negative security tests.
10. Explicit out-of-scope behavior.

Every AI_TASK must contain:
- Task ID and allowed files/paths.
- Source files and docs that must be read.
- REUSE / MODIFY / CREATE / BLOCKED file plan requirement.
- Detailed implementation sequence.
- API/DB contract references.
- Test/build commands.
- Git safety/commit rules.
- Stop conditions and approval gates.

## Function inventory

| ID | Function | SPEC | AI_TASK | Current instruction |
|---|---|---|---|---|
| ADM-01 | Quản lý tài khoản | Existing file in ADMIN/FUNCTIONS | Existing paired AI_TASK | Revalidate against main identity model |
| ADM-02 | Danh mục role và gán role | Existing file in ADMIN/FUNCTIONS | Existing paired AI_TASK | Revalidate against approved role/permission model |
| ADM-03 | Tra cứu nhật ký kiểm toán | Existing file in ADMIN/FUNCTIONS | Existing paired AI_TASK | Map to approved audit design |
| ADM-04 | Hồ sơ quản trị/bootstrap tài khoản đặc quyền | Existing file in ADMIN/FUNCTIONS | Existing paired AI_TASK | No self-registration/seed without approval |
| ADM-05 | Tổng quan và danh mục | Existing file in ADMIN/FUNCTIONS | Existing paired AI_TASK | Confirm exact dashboard metrics/reference entities |
| MGR-01 | Quản lý phòng ban | Existing file in MANAGER/FUNCTIONS | Existing paired AI_TASK | Map to approved department/staff model |
| MGR-02 | Quản lý sản phẩm tour | Existing file in MANAGER/FUNCTIONS | Existing paired AI_TASK | Use approved TOUR lifecycle |
| MGR-03 | Quản lý đợt khởi hành | Existing file in MANAGER/FUNCTIONS | Existing paired AI_TASK | Use approved departure/capacity lifecycle |
| CUS-01 | Đăng ký Email + Password | Existing file in CUSTOMER/FUNCTIONS | Existing paired AI_TASK | Replace OTP-only POC assumptions |
| CUS-02 | Đăng nhập/logout/me | Existing file in CUSTOMER/FUNCTIONS | Existing paired AI_TASK | Replace OTP + refresh-session assumptions |
| CUS-03 | Xem tour/đợt khởi hành công khai | Existing file in CUSTOMER/FUNCTIONS | Existing paired AI_TASK | Map to approved TOUR/DOT_KHOI_HANH |
| CUS-04 | Hồ sơ cá nhân | Existing file in CUSTOMER/FUNCTIONS | Existing paired AI_TASK | Map to approved KHACH_HANG/account relation |
| CUS-05 | Booking của tôi | Existing file in CUSTOMER/FUNCTIONS | Existing paired AI_TASK | Map to approved BOOKING and capacity rules |

## Approval gates

- Do not execute a SPEC/AI_TASK while it still references `DPV_MongoDB_Demo`, POC `accounts`, OTP, refresh sessions, or POC-only collections.
- Do not assume the candidate 56-collection script is approved; verify Decision Log and project status.
- Do not invent API paths or field names. Freeze each contract in `05_API/API_MASTER_CONTRACT.md`.
- Do not run MongoDB scripts, seed or migrations.
- Do not code a blocked feature until required business/API/DB decisions are approved.

## Rebuild order

1. Revalidate common contracts and scope.
2. Rebuild CUS-01/CUS-02 Authentication SPEC + AI_TASK.
3. Rebuild CUS-03 public tour/departure read slice.
4. Rebuild MGR-02/MGR-03 write slices.
5. Rebuild CUS-04/CUS-05 customer profile and booking.
6. Rebuild MGR-01 department.
7. Rebuild ADM-01 through ADM-05.
8. Run cross-document consistency audit for role, API, DB, FE paths and error contract.
