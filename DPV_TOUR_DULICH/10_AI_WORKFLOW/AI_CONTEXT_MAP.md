# AI Context Map — Read Only What the Task Needs

## Always read

1. Root `AGENTS.md`.
2. `00_PROJECT_CONTROL/PROJECT_STATUS.md`.
3. Task file assigned to the agent.
4. `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md` when resolving requirements or conflicts.

## Task-based reading map

| Task type | Required docs | Read deeper when |
|---|---|---|
| Login/Auth | Business use case, Security Baseline, Role Matrix, API Contract, Test Strategy | Token/session, reset, MFA, abuse risk |
| Role/permission | Business Role Matrix, Security Role Matrix, Threat Model, API Security Checklist | Cross-owner/department access |
| Tour catalog | Feature Catalog, approved tour requirements, API contract, data model | Search/filter/index/performance |
| Booking | Booking use cases, state catalog, business rules, API, DB aggregate design, concurrency tests | Capacity, payment, cancellation, retries |
| Payment/refund | Payment/refund approved flows, webhook security, idempotency, audit, test strategy | Provider callback, reconciliation, money movement |
| Web UI | Web rules, UX screen inventory, design handoff, API contract | Auth, responsive, accessibility |
| Mobile | Platform ADR, mobile rules (after decision), API, offline/push/device requirements | Native permissions, store release |
| Desktop | Platform ADR, desktop rules (after decision), API, distribution/offline requirements | Windows integration/update |
| MongoDB | Database redesign method, decisions register, data dictionary, migration policy | Index/validator/transaction/restore |
| API endpoint | API Governance, relevant use case, permission, data model, error convention | Versioning, idempotency, pagination |
| Test case | Requirement, use case, state catalog, role matrix, API/data contract, Test Strategy | Boundary, decision table, state/concurrency |
| Deployment | Architecture, DevOps, Operations, Security, Release Checklist | Production/customer data |

## Token discipline

- Start from Task and map; do not read every module spec by default.
- Read only relevant sections when a document is large.
- Follow links to dependencies and conflict sources.
- Summarize decisions in Task/Handoff so the next session need not re-read the entire conversation.
- Never omit a required security/business dependency solely to save tokens.
