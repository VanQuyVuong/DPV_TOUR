# TRUONG_BAN — Mini Web implementation guide

**Role code:** `TRUONG_BAN`  
**ASP.NET Core Policy:** `RequireTruongBan` (live check via `ActiveRoleAuthorizationHandler`; workspace guard `GET /api/v1/workspaces/truong-ban`)  
**Product scope:** DPV TOUR Mini Web (5-role reduced scope) — tour review and department-scoped monitoring.  
**Document status:** Synchronized working guide. Core Web + Backend scope (`TB-01`..`TB-06`; `TB-07` deferred) has been implemented on isolated worktree branch `feature/truong-ban-module` (`6c281ab`) awaiting Phase 5 integration. Unresolved canonical governance items (`02_BUSINESS/STATE_TRANSITION_CATALOG.md`, `06_SECURITY/ROLE_PERMISSION_MATRIX.md`, `05_API/API_MASTER_CONTRACT.md` full freeze) remain `DRAFT` / `REVIEW_REQUIRED`.

## 1. Who should read this document?

This document has two audiences:

- **AI coding agent / developer:** Treat this file as the feature boundary and implementation checklist. Read it before creating screens, API endpoints, services, repositories, database writes or tests for `TRUONG_BAN`.
- **Project owner / reviewer / tester:** Use it to check whether the implementation is within the agreed reduced scope and whether access is correctly restricted.

Do not treat this document as permission to redesign the whole application or change shared architecture.

## 2. Role purpose

`TRUONG_BAN` is a department-level reviewer for tour products belonging to the department(s) explicitly assigned to the account.

The role is intentionally smaller than a full department-management system. Its purpose in the tour-selling product is to review tour information prepared by `QUAN_LY_TONG`, monitor the assigned department's tours and departures, and view a small set of sales/operation summaries.

The role is not a second system administrator and is not the owner of all company operations.

## 3. Minimum in-scope functions

| ID | Function | Minimum expected behavior |
|---|---|---|
| TB-01 | Department dashboard | Show a compact summary for the department scope assigned to the signed-in user. |
| TB-02 | Tour review queue | List tour products in the assigned scope that are waiting for review. |
| TB-03 | Review tour details | Read tour description, itinerary, included services, images/references, price and publication information needed for review. |
| TB-04 | Approve / request changes | Approve a tour for the next publication step or return it with a required reason. Only allow valid state transitions. |
| TB-05 | Department tour list | View approved/draft/rejected tour products within assigned scope; no unrestricted cross-department access. |
| TB-06 | Departure overview | View departure dates, capacity/availability and booking totals for tours in assigned scope. |
| TB-07 | Basic sales summary | View aggregate booking/revenue figures only when the existing data model and reporting rules support them. Do not expose payment credentials or unnecessary customer personal data. |

**Scope minimization:** TB-01 through TB-06 are the core implementation target. TB-07 is optional and must be omitted if it requires a new financial/reporting subsystem or unsupported calculations.

## 4. Frontend screens

Implement only these screens in the existing application shell and design system:

1. **Department overview:** summary cards and a short list of pending tour reviews / upcoming departures.
2. **Tour review queue:** searchable/filterable list with status and basic tour identifiers.
3. **Tour review detail:** read-only tour information plus Approve and Request changes actions.
4. **Department tours:** table/list of tours within the user's assigned department scope.
5. **Departure overview:** compact table of departures, dates, capacity and booking totals.

Do not create a separate frontend application. Reuse existing navigation, authentication state, API client, shared components, error handling and loading/empty states.

## 5. Backend/API responsibilities

The frontend is not a security boundary. The Backend must enforce authentication, role/permission, department scope and resource state on every protected operation.

Suggested API route shapes (candidates only; align with the repository's API master contract before implementation):

- `GET /api/v1/workspaces/truong-ban`
- `GET /api/v1/managerial-departments/current/tours/review-queue`
- `GET /api/v1/tours/{tourId}/review-detail`
- `POST /api/v1/tours/{tourId}/approve`
- `POST /api/v1/tours/{tourId}/request-changes`
- `GET /api/v1/managerial-departments/current/tours`
- `GET /api/v1/managerial-departments/current/departures`

These are route proposals, not existing endpoints. Do not duplicate an existing route or implement a second API convention. Use the repository's established `/api/v1` routing convention.

For approval actions:
- Validate the tour exists and belongs to the caller's assigned department scope.
- Validate its current state permits the requested transition.
- Require a reason when requesting changes.
- Record the actor, action, time and reason using the existing audit/history mechanism if one is defined.
- Return a clear conflict/validation response for invalid transitions.
- Never accept department scope or approver identity from an untrusted request body; derive the caller from validated authentication context and authorized assignments.

## 6. Data and integration rules

- Use the canonical DPV TOUR MongoDB database and approved collections/documents only.
- Reuse the existing tour, department, departure, account, role, permission and audit models where available.
- Do not create parallel demo collections such as `departments`, `tours` or `departures`.
- Do not invent MongoDB field names. Inspect the canonical schema and map the required behavior to real fields.
- If the current schema does not represent review status, review history or department assignment, stop and document the schema gap. Propose the smallest compatible change for approval before writing data-model changes.
- Do not expose full customer records in department dashboards. Prefer aggregate counts and only the minimum booking information required by an approved workflow.

## 7. Authorization rules

Every request must satisfy all applicable checks:

1. Authenticated account is active.
2. Account has the `TRUONG_BAN` role and the required permission.
3. Requested tour/departure belongs to a department assigned to this account.
4. The requested action is valid for the resource's current state.
5. The requested data is limited to the role's approved fields.

A hidden button or frontend route guard is not authorization. Cross-department access must be denied by the Backend even if a user manually changes an ID in the URL.

## 8. Explicitly out of scope

Do not implement these for this reduced role:

- Create or delete accounts; assign roles or permissions.
- Manage all departments or change department assignments.
- Create/edit tour products or departures as the primary owner (that remains with `QUAN_LY_TONG` in this Mini Web scope).
- Manage bookings, collect payments, issue refunds or edit invoices.
- Payroll, staff attendance, HR files, commissions, expenses or internal accounting.
- Supplier contracts, transport/hotel operations or a full travel ecosystem.
- Customer support inbox, chat, marketing campaigns or CRM.
- Mobile application, GPS tracking or real-time guide tracking.
- A new reporting/BI subsystem.

## 9. Acceptance checklist

- [ ] A user without `TRUONG_BAN` authorization cannot open or call protected functions.
- [ ] A `TRUONG_BAN` user sees only assigned department data.
- [ ] Tour review queue returns only eligible tours in the assigned scope.
- [ ] Approve and Request changes enforce valid state transitions.
- [ ] Request changes requires a reason.
- [ ] Invalid, cross-department and stale-state requests are rejected by the Backend.
- [ ] Dashboard and lists have loading, empty, error and success states.
- [ ] No POC collection or fake data is used by production feature code.
- [ ] Tests cover role denial, department-scope denial and invalid state transitions.

## 10. Instructions to the coding agent

Before coding:

1. Read the root project instructions and current Mini Web scope.
2. Read `15_MONGODB_DEMO/COMMON/README.md`, `01_DESIGN/ROLE_PERMISSION.md`, the API master contract and the canonical database schema.
3. Inspect the existing Manager tour workflow to understand who creates/edits tours and what states already exist.
4. Report any missing permission, schema field or state transition. Do not silently invent one.
5. Implement only the approved items in this file, reusing existing architecture.

During coding:

- Keep changes limited to the assigned feature.
- Do not redesign unrelated screens or refactor unrelated modules.
- Add tests for authorization and department scope.
- Run the relevant build/tests and report actual results; never claim tests passed without running them.

Git:

- Commit each independent screen, API/use case, repository/schema change or test group separately.
- Use specific commit messages, for example `feat(truong-ban): add department review queue`.
- Do not bundle unrelated changes into one commit.
- Do not reset, clean, rebase or force-push shared branches without explicit approval.

## 11. Platform delivery: WPF Desktop and Web

For this role, the approved reduced workflow is required on both existing internal clients:

**WPF Desktop**
- Department overview screen.
- Tour review queue screen.
- Tour review detail screen with approve/request-changes actions.
- Department tour and departure overview screens.

**Next.js Web**
- Provide the same role workflow in the existing Web application if the internal Web workspace is enabled for this role.
- Keep the same actions, status rules and department scope as WPF.
- Do not implement a separate business rule or separate data store for Web.

Both clients must call the same ASP.NET Core API and operate on the same MongoDB records. Reuse each platform's existing shell, navigation, components and API client. If a screen already exists on one platform, inspect and extend it rather than creating a duplicate route or a new application.

> **Current delivery sequence:** Web (`/role/truong-ban/*`) + ASP.NET Core API + MongoDB Schema V2 are delivered first; WPF Desktop will integrate against the same `/api/v1/department-head/*` API in a later phase. Legacy `/department-head/*` mock templates are retained untouched and are NOT completed features.

---

## 12. Current Implementation Status, Shared Dependencies & Open `TBD`/`BLOCKED` Items

### 12.1. Verified status against codebase & branches
- **Implemented on isolated worktree branch (`feature/truong-ban-module` @ `6c281ab`, awaiting integration into main working branch):**
  - `TB-01`..`TB-06` Backend (`/api/v1/department-head/{dashboard,tours/review-queue,tours,tours/{tourId},tours/{tourId}/approve,tours/{tourId}/request-changes,departures}`), `DepartmentHeadController.cs`, `DepartmentHeadReadDocuments.cs`, `TourReviewRules.cs`, unit & HTTP integration tests + conditional Schema V2 MongoDB persistence test (`TourReviewMongoRepositoryTests.cs`).
  - Web `/role/truong-ban/*` (`layout.tsx`, `page.tsx`, `review-queue`, `tours`, `tours/[tourId]`, `departures`, `TruongBanShell.tsx` with viewport-pinned sidebar).
- **Deferred / Out of scope:** `TB-07` (sales summary — deferred due to missing financial/revenue rules); all items in Section 8; WPF Desktop (deferred to later phase).
- **Clear boundary vs `QUAN_LY_TONG`:** `TRUONG_BAN` does NOT take over `MGR-01`..`MGR-03` from `QUAN_LY_TONG` (does not create/edit base tour products, manage all departments, or publish `DA_DUYET → CONG_KHAI`).

### 12.2. Shared components depended on & parallel coordination rules
- **Reused read-only (do NOT modify unilaterally):** `AuthController`, `RoleWorkspacesController` (`GET /api/v1/workspaces/truong-ban`), `AuthServiceCollectionExtensions` (`RequireTruongBan`), `ActiveRoleAuthorizationHandler`, `ICurrentUserService`, `ITransactionUnitOfWork`, `ISystemAuditLogRepository`, `GlobalExceptionMiddleware`, `ApiError`, `DPV.Web/lib/api/auth-client.ts`.
- **Shared files requiring Orchestrator coordination:** `Program.cs` (+1 line `AddDepartmentHeadServices()`), `MongoCollectionNames.cs`, `05_API/API_MASTER_CONTRACT.md`, `13_DECISIONS/DECISION_LOG.md`.
- **Data contract shared with `QUAN_LY_TONG` & `KHACH_HANG`:** `TOUR.nguoi_tao_id`/`nguoi_duyet_id` reference `HO_SO_NHAN_SU._id`; `PHAN_CONG_BAN` active department leaders use `vi_tri_trong_ban = "TRUONG_BAN"` and `trang_thai = "DANG_THAM_GIA"`; `TB-05` hides `NHAP`; `TB-06` aggregates `BOOKING` excluding `DA_HUY` and `HET_HAN`.

### 12.3. Mandatory reading before modifying this module
1. [../../AGENTS.md](../../AGENTS.md), [../../00_PROJECT_CONTROL/PROJECT_STATUS.md](../../00_PROJECT_CONTROL/PROJECT_STATUS.md), [../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md](../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md).
2. [../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) and [../TEAM_HANDOFF.md](../TEAM_HANDOFF.md).
3. [../01_DESIGN/DEMO_SCOPE.md](../01_DESIGN/DEMO_SCOPE.md), [../01_DESIGN/ROLE_PERMISSION.md](../01_DESIGN/ROLE_PERMISSION.md), [../01_DESIGN/COLLECTION_MODEL.md](../01_DESIGN/COLLECTION_MODEL.md).
4. Toàn bộ [../COMMON/](../COMMON/README.md) và [../MANAGER/README.md](../MANAGER/README.md).

### 12.4. Remaining `TBD` / `BLOCKED` / `REVIEW_REQUIRED` items
- Formal sign-off of `02_BUSINESS/STATE_TRANSITION_CATALOG.md` (specifically `TU_CHOI → CHO_DUYET` resubmission and `DA_DUYET → CONG_KHAI` publication owned by `QUAN_LY_TONG`).
- `06_SECURITY/ROLE_PERMISSION_MATRIX.md` & `QUYEN`/`VAI_TRO_QUYEN` permission keys remain `DRAFT` (currently enforced via live `RequireTruongBan` role policy + `PHAN_CONG_BAN` department scope).
- `TB-03` tour images / included services / tour-level itinerary remain `BLOCKED` by Schema V2 (only real Schema V2 fields + `TOUR_DIA_DIEM` are shown).
- Runtime dev data dependency: `demo_truongban` in `02_seed_default_accounts.js` has no `HO_SO_NHAN_SU` / `PHAN_CONG_BAN` by design, so live E2E requires valid department assignment & tour records created via Manager workflow or an approved isolated test fixture.
