# Task Catalog — DPV

Các task mẫu được chia theo workstream/vai trò. Tất cả bắt đầu ở trạng thái BACKLOG DRAFT và chưa được phân công/duyệt.
**Số task mẫu:** 34

## Cách giao task

1. Chọn file trong `CATALOG/` và copy sang `ASSIGNED/`.
2. Điền Assignee, Reviewer, Priority, Target date, Requirement IDs và Dependencies.
3. Có thể thêm tên thành viên vào filename theo mẫu `TASK-ID__TEN_THANH_VIEN.md`; giữ nguyên Task ID trong nội dung.
4. Giao nguyên task file cho thành viên và AI Agent.
5. DONE cần review, test và evidence.

| Task ID | Task | Suggested role | Workstream |
|---|---|---|---|
| GOV-001 | Product scope and customer goals | Product Owner / BA | Discovery |
| BA-001 | Actor, role and permission analysis | Business Analyst / Security | Discovery |
| BA-002 | Functional requirements and business flows | Business Analyst | Discovery |
| BA-003 | Booking/payment/refund state machine | Business Analyst + Backend Reviewer | Discovery |
| UX-001 | Review existing 51 UX/UI prototypes | UX/UI Designer | Design |
| UX-002 | Create shared design system | UX/UI Designer | Design |
| UX-003 | Screen-level design handoff | UX/UI Designer | Design |
| DB-001 | Analyze domain data from business workflows | Database Architect / BA | Database |
| DB-002 | Design MongoDB collections and documents | Database Architect + Backend | Database |
| DB-003 | Design indexes, validators and integrity rules | Database Engineer | Database |
| DB-004 | Prepare safe local database scripts | Database Engineer / DevOps | Database |
| API-001 | API conventions and error contract | Backend Architect | API |
| API-002 | Authentication and authorization API contract | Backend Engineer / Security | API |
| BE-001 | Backend foundation after solution creation | Backend Developer | Backend |
| BE-002 | Identity and account lifecycle | Backend Developer | Backend |
| BE-003 | Tour catalog and search | Backend Developer | Backend |
| BE-004 | Departure and capacity management | Backend Developer | Backend |
| BE-005 | Booking lifecycle | Backend Developer | Backend |
| BE-006 | Payment and refund integration | Backend Developer + Security | Backend |
| BE-007 | Staff, department and guide operations | Backend Developer | Backend |
| WEB-001 | Web app shell and frontend foundation | Frontend Developer | Web |
| WEB-002 | Customer web journeys | Frontend Developer | Web |
| WEB-003 | Admin, manager and staff web workflows | Frontend Developer | Web |
| MOB-001 | Choose mobile technology via technical spike | Mobile Owner / Architect | Platform Decision |
| MOB-002 | Implement mobile app after platform approval | Mobile Developer | Mobile |
| DESK-001 | Confirm desktop need and technology | Desktop Owner / Architect | Platform Decision |
| DESK-002 | Implement desktop app after technology approval | Desktop Developer | Desktop |
| QA-001 | Requirement-to-test traceability | QA / BA | Quality |
| QA-002 | Design functional test cases | QA Engineer | Quality |
| QA-003 | Execute API/UI/security/regression tests | QA Engineer | Quality |
| OPS-001 | Environment and CI/CD pipeline | DevOps Engineer | Operations |
| OPS-002 | Monitoring, backup and restore readiness | DevOps / Operations | Operations |
| PM-001 | Sprint, dependency and blocker coordination | Project Manager | Management |
| PM-002 | Worklog, AI session and handoff tracking | Project Manager / Team Lead | Management |
