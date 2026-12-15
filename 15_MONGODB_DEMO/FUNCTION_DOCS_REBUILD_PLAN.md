# Mini Web Function Documentation — Completion & Governance

**Status: 13/13 SPEC + 13/13 AI_TASK files created on branch update3.**  
**Readiness: DOCUMENTATION BASELINE COMPLETE; business implementation remains gated by source-of-truth approvals.**

## Authoritative function documents

For Mini Web, use only the files ending in `_MINI_WEB_SPEC.md` and `_MINI_WEB_AI_TASK.md`. The older files ending in `_SPEC.md` and `_AI_TASK.md` are legacy POC documents retained for history; they are NOT implementation instructions.

| ID | Function | SPEC | AI_TASK |
|---|---|---|---|
| ADM-01 | Quản lý tài khoản | [SPEC](ADMIN/FUNCTIONS/ADM-01_MINI_WEB_SPEC.md) | [AI_TASK](ADMIN/FUNCTIONS/ADM-01_MINI_WEB_AI_TASK.md) |
| ADM-02 | Tra cứu và gán vai trò | [SPEC](ADMIN/FUNCTIONS/ADM-02_MINI_WEB_SPEC.md) | [AI_TASK](ADMIN/FUNCTIONS/ADM-02_MINI_WEB_AI_TASK.md) |
| ADM-03 | Tra cứu nhật ký kiểm toán | [SPEC](ADMIN/FUNCTIONS/ADM-03_MINI_WEB_SPEC.md) | [AI_TASK](ADMIN/FUNCTIONS/ADM-03_MINI_WEB_AI_TASK.md) |
| ADM-04 | Hồ sơ quản trị và tài khoản đặc quyền | [SPEC](ADMIN/FUNCTIONS/ADM-04_MINI_WEB_SPEC.md) | [AI_TASK](ADMIN/FUNCTIONS/ADM-04_MINI_WEB_AI_TASK.md) |
| ADM-05 | Tổng quan và danh mục quản trị | [SPEC](ADMIN/FUNCTIONS/ADM-05_MINI_WEB_SPEC.md) | [AI_TASK](ADMIN/FUNCTIONS/ADM-05_MINI_WEB_AI_TASK.md) |
| MGR-01 | Quản lý phòng ban | [SPEC](MANAGER/FUNCTIONS/MGR-01_MINI_WEB_SPEC.md) | [AI_TASK](MANAGER/FUNCTIONS/MGR-01_MINI_WEB_AI_TASK.md) |
| MGR-02 | Quản lý sản phẩm tour | [SPEC](MANAGER/FUNCTIONS/MGR-02_MINI_WEB_SPEC.md) | [AI_TASK](MANAGER/FUNCTIONS/MGR-02_MINI_WEB_AI_TASK.md) |
| MGR-03 | Quản lý đợt khởi hành | [SPEC](MANAGER/FUNCTIONS/MGR-03_MINI_WEB_SPEC.md) | [AI_TASK](MANAGER/FUNCTIONS/MGR-03_MINI_WEB_AI_TASK.md) |
| CUS-01 | Đăng ký Email + Password | [SPEC](CUSTOMER/FUNCTIONS/CUS-01_MINI_WEB_SPEC.md) | [AI_TASK](CUSTOMER/FUNCTIONS/CUS-01_MINI_WEB_AI_TASK.md) |
| CUS-02 | Đăng nhập, đăng xuất và tài khoản hiện tại | [SPEC](CUSTOMER/FUNCTIONS/CUS-02_MINI_WEB_SPEC.md) | [AI_TASK](CUSTOMER/FUNCTIONS/CUS-02_MINI_WEB_AI_TASK.md) |
| CUS-03 | Xem tour và đợt khởi hành công khai | [SPEC](CUSTOMER/FUNCTIONS/CUS-03_MINI_WEB_SPEC.md) | [AI_TASK](CUSTOMER/FUNCTIONS/CUS-03_MINI_WEB_AI_TASK.md) |
| CUS-04 | Hồ sơ cá nhân | [SPEC](CUSTOMER/FUNCTIONS/CUS-04_MINI_WEB_SPEC.md) | [AI_TASK](CUSTOMER/FUNCTIONS/CUS-04_MINI_WEB_AI_TASK.md) |
| CUS-05 | Tạo và xem booking của tôi | [SPEC](CUSTOMER/FUNCTIONS/CUS-05_MINI_WEB_SPEC.md) | [AI_TASK](CUSTOMER/FUNCTIONS/CUS-05_MINI_WEB_AI_TASK.md) |

## Important project readiness facts

The repository's current `PROJECT_STATUS.md` says MongoDB is not started, the main schema is not approved, business requirements are not revalidated, the API Master Contract is not frozen, and business features are not implemented. Therefore the new documents intentionally distinguish:
- confirmed repository architecture and source paths;
- Mini Web scope requested by the owner;
- candidate data collections to investigate;
- decisions that are still DRAFT/CANDIDATE/TBD and must be approved.

This prevents an AI agent from treating the 56-collection candidate schema, draft role matrix, draft API table, or old archived specs as approved contracts. For blocked decisions, the agent must complete discovery and report the exact questions; it must not invent missing rules or start dependent business implementation.

## Legacy file handling

- Keep old POC documents and scripts unchanged for history.
- Never use old `*_SPEC.md` / `*_AI_TASK.md` pairs as current Mini Web tasks.
- Never execute POC scripts or use POC collections (`accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions`, `audit_logs`) for the main project.
- The authoritative Mini Web docs are the explicitly suffixed `*_MINI_WEB_*` files listed above.

## Completion checklist

- [x] 13 function SPEC files created.
- [x] 13 function AI_TASK files created.
- [x] All 26 files state the main repository architecture and Git safety requirements.
- [x] Candidate/unapproved DB, API, role and business decisions are marked as approval gates.
- [ ] Cross-document review by project owner/team.
- [ ] Business, DB, security and API decisions approved in canonical project docs.
- [ ] Only then start implementation tasks.
