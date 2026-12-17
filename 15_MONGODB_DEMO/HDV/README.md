# HDV — Mini Web implementation guide

**Role code:** `HDV`  
**ASP.NET Core Policy:** `RequireHdv` (live check via `ActiveRoleAuthorizationHandler`; workspace guard `GET /api/v1/workspaces/hdv`)  
**Product scope:** DPV TOUR Mini Web (5-role reduced scope) — guide schedule, assigned departure details, and minimal passenger manifest.  
**Document status:** Synchronized working guide. Core Web + Backend scope (`HDV-01`..`HDV-03`; `HDV-04`..`HDV-06` deferred/blocked) has been implemented on isolated worktree branch `feature/hdv-module` (`9cc8a37`) awaiting Phase 5 integration. Unresolved canonical governance items (`02_BUSINESS/STATE_TRANSITION_CATALOG.md`, `06_SECURITY/ROLE_PERMISSION_MATRIX.md`, `05_API/API_MASTER_CONTRACT.md` full freeze) remain `DRAFT` / `REVIEW_REQUIRED`.

## 1. Who should read this document?

This document has two audiences:

- **AI coding agent / developer:** Read this file before implementing any `HDV` screen, API, use case, repository operation, database write or test. Treat it as the feature boundary.
- **Project owner / reviewer / tester:** Use it to verify that the guide workflow remains small, protects customer data and does not grow into a full travel-operations platform.

Do not treat this document as permission to redesign shared architecture or add unrelated features.

## 2. Role purpose

`HDV` is a tour guide who can view only the departures assigned to that guide and perform a small number of operational updates for those departures.

In this reduced tour-selling system, HDV is not responsible for selling tours, managing prices, creating departures, managing customers' accounts or handling payments.

## 3. Minimum in-scope functions

| ID | Function | Minimum expected behavior |
|---|---|---|
| HDV-01 | My schedule | View upcoming and in-progress departures assigned to the signed-in guide. |
| HDV-02 | Departure detail | View departure date/time, meeting point, itinerary, tour notes and operational contact information approved for guides. |
| HDV-03 | Passenger manifest | View the minimum passenger/booking information needed to conduct the assigned tour. Do not expose payment details or unrelated customer profile data. |
| HDV-04 | Attendance/check-in | Mark a passenger or booking as present only if the canonical booking model supports this operation and the owner approves the workflow. |
| HDV-05 | Trip status update | Submit a small set of allowed operational statuses (for example, not started / in progress / completed) if these states already exist in the approved model. |
| HDV-06 | Operational note | Submit a short tour-operation note or incident note tied to an assigned departure, if an existing note/history mechanism is available. |

**Scope minimization:** HDV-01, HDV-02 and HDV-03 are the core target. HDV-04 through HDV-06 are optional and must not trigger a new attendance, incident-management or workflow subsystem without approval.

## 4. Frontend screens

Implement only:

1. **My schedule:** upcoming and active assigned departures.
2. **Departure detail:** itinerary, meeting point, schedule and guide instructions.
3. **Passenger list:** minimal manifest for the selected assigned departure.
4. **Simple operational update:** only if HDV-04, HDV-05 or HDV-06 is approved and supported by the existing data model.

Use the existing app shell, navigation, authentication state, API client, shared components and design system. Do not create a separate HDV application.

## 5. Backend/API responsibilities

The Backend must enforce the guide assignment and resource scope for every request. A frontend route guard or hidden button is not sufficient.

Suggested API route shapes (candidates only; align with the API master contract before implementation):

- `GET /api/v1/workspaces/hdv`
- `GET /api/v1/guides/me/departures`
- `GET /api/v1/departures/{departureId}/guide-detail`
- `GET /api/v1/departures/{departureId}/passengers`
- `POST /api/v1/departures/{departureId}/attendance` (optional; approval required)
- `PATCH /api/v1/departures/{departureId}/operational-status` (optional; approval required)
- `POST /api/v1/departures/{departureId}/notes` (optional; approval required)

These are proposals, not existing routes. Reuse the repository's established `/api/v1` convention and existing endpoint patterns. Do not implement duplicate endpoints if equivalent functionality already exists.

For every read or write:
- Derive the guide identity from the validated JWT/account mapping.
- Verify the selected departure is assigned to that guide.
- Return only fields needed for the guide workflow.
- Validate current departure/booking state before updates.
- Record actor and timestamp through the existing history/audit mechanism when supported.
- Reject attempts to access another guide's departure, even if the caller supplies a valid ID.

## 6. Data and privacy rules

- Use the canonical DPV TOUR database and approved collection/document models only.
- Reuse existing account, role, guide/staff profile, tour, departure, booking and audit/history models where they exist.
- Do not create parallel POC collections such as `guides`, `departures` or `passengers`.
- Do not invent field names or assume the guide assignment relationship. Inspect the canonical schema and existing service code first.
- If guide-to-departure assignment is not represented in the approved model, report the gap and propose the smallest schema change for approval before implementing it.
- Passenger data must follow data minimization: expose only the information needed to identify and serve assigned passengers. Never return password hashes, authentication data, payment credentials, full billing details or unrelated profile fields.
- Do not return a global passenger list. Every passenger query must be scoped to one departure assigned to the current guide.

## 7. Authorization rules

Every request must satisfy:

1. Authenticated account is active.
2. Account has the `HDV` role and the required permission.
3. The departure is assigned to the current guide.
4. Any write operation is permitted in the current departure/booking state.
5. Returned fields are restricted to the guide's approved operational needs.

Do not trust a guide ID, account ID or assignment ID supplied by the client as proof of access. Resolve the caller from validated authentication context and check the assignment on the server.

## 8. Explicitly out of scope

Do not implement:

- Create/edit/delete tour products, prices, discounts or departure capacity.
- Create/edit/cancel customer bookings.
- Collect payments, refunds, invoices or commissions.
- Manage customer accounts, roles or permissions.
- Assign guides to departures or manage other guides' schedules.
- HR, payroll, contracts, leave requests or staff attendance.
- Supplier, hotel, restaurant, transport or full itinerary procurement management.
- Live GPS tracking, geofencing, real-time location sharing or mobile app.
- In-app chat, customer CRM, marketing or loyalty programs.
- Expense claims, accounting or financial reports.
- A full incident-management or emergency-response platform.

## 9. Acceptance checklist

- [ ] A user without `HDV` authorization cannot access guide endpoints.
- [ ] HDV sees only departures assigned to the signed-in guide.
- [ ] HDV cannot read another guide's departure by changing the ID.
- [ ] Passenger manifest contains only approved minimum fields.
- [ ] Optional attendance/status/note actions are absent until approved.
- [ ] Any enabled write validates the current resource state on the Backend.
- [ ] Lists and detail screens include loading, empty and error states.
- [ ] No POC collection or fake data is used by production feature code.
- [ ] Tests cover role denial, assignment-scope denial and privacy filtering.

## 10. Instructions to the coding agent

Before coding:

1. Read the root project instructions and current Mini Web scope.
2. Read `15_MONGODB_DEMO/COMMON/README.md`, `01_DESIGN/ROLE_PERMISSION.md`, the API master contract and canonical database schema.
3. Inspect the current Manager departure workflow and the actual guide-to-departure assignment model.
4. Confirm which optional operations are supported and approved. If not confirmed, implement only HDV-01 through HDV-03.
5. Report missing schema/permission decisions instead of inventing fields or workflows.

During coding:

- Reuse existing authentication, authorization, API client and UI components.
- Keep changes within the HDV feature.
- Apply server-side assignment checks to every departure and passenger request.
- Add tests for cross-guide access and passenger-data filtering.
- Run relevant builds/tests and report actual results.

Git:

- Commit each independent screen, API/use case, repository/schema change or test group separately.
- Use specific commit messages, for example `feat(hdv): add assigned departure schedule`.
- Do not bundle unrelated changes into one commit.
- Do not reset, clean, rebase or force-push shared branches without explicit approval.

## 11. Platform delivery: WPF Desktop and Web

For the current demonstration, provide the minimum HDV workflow on both existing clients so the role can be demonstrated from Desktop and browser:

**WPF Desktop**
- My assigned schedule.
- Assigned departure detail.
- Minimum passenger manifest.
- Optional operational update only after explicit approval.

**Next.js Web**
- The same schedule, departure detail and minimum passenger manifest in the existing Web application.
- Optional attendance/status/note actions remain disabled until approved.
- Apply the same guide-assignment checks and field filtering as WPF.

Both clients must call the same ASP.NET Core API and operate on the same MongoDB records. Do not duplicate business logic in WPF and Web. No mobile application is included in this reduced delivery.

> **Current delivery sequence:** Web (`/role/hdv`, `/role/hdv/departures/[departureId]`) + ASP.NET Core API + MongoDB Schema V2 are delivered first; WPF Desktop will integrate against the same Backend API in a later phase. Legacy `/guide/*` mock templates are retained untouched and are NOT completed features.

---

## 12. Current Implementation Status, Shared Dependencies & Open `TBD`/`BLOCKED` Items

### 12.1. Verified status against codebase & branches
- **Implemented on isolated worktree branch (`feature/hdv-module` @ `9cc8a37`, awaiting integration into main working branch):**
  - `HDV-01`..`HDV-03` Backend (`GET /api/v1/guides/me/departures`, `GET /api/v1/departures/{departureId}/guide-detail`, `GET /api/v1/departures/{departureId}/passengers`), `GuidesController.cs`, `GuideReadDocuments.cs`, `GuideScheduleRules.cs`, unit + HTTP security/privacy tests + live Schema V2 MongoDB persistence test (`GuideScheduleMongoRepositoryTests.cs`).
  - Web `/role/hdv` and `/role/hdv/departures/[departureId]` (`GuidePortalShell.tsx` with viewport-pinned sidebar, `GuideScheduleView.tsx`, `GuideDepartureDetailView.tsx`).
- **Deferred / `BLOCKED` (NOT implemented; no fake UI controls):**
  - `HDV-04` (Attendance/check-in) — `BLOCKED` because Schema V2 `HANH_KHACH`/`BOOKING` has no attendance field or collection.
  - `HDV-05` (Operational status update) — `DEFERRED` because departure state transitions and `HDV_CHINH` vs `HDV_PHU` permissions remain `DRAFT`/`TBD`.
  - `HDV-06` (Write operational notes/incidents) — `DEFERRED` pending enum standardization (`SU_CO_TOUR`) and media decision; `HDV-02` only displays existing `TIEN_TRINH_TOUR` notes read-only.
- **Clear boundary vs `QUAN_LY_TONG` & `TRUONG_BAN`:** `HDV` is strictly read-only for assigned departures in the current slice and never creates/edits tours, departures, department assignments, customer bookings, or prices.

### 12.2. Shared components depended on & parallel coordination rules
- **Reused read-only (do NOT modify unilaterally):** `AuthController`, `RoleWorkspacesController` (`GET /api/v1/workspaces/hdv`), `AuthServiceCollectionExtensions` (`RequireHdv`), `ActiveRoleAuthorizationHandler`, `ICurrentUserService`, `GlobalExceptionMiddleware`, `ApiError`, `HoSoNhanSuDocument.cs`, `DPV.Web/lib/api/auth-client.ts`.
- **Shared files requiring Orchestrator coordination:** `Program.cs` (+1 line `AddGuideServices()`), `MongoCollectionNames.cs`, `05_API/API_MASTER_CONTRACT.md` (contract rows `API-HDV01-01..03` ready for Phase 5 merge).
- **Data contract shared with `QUAN_LY_TONG` & `KHACH_HANG`:**
  - `PHAN_CONG_HDV.nhan_su_id` references `HO_SO_NHAN_SU._id`; active assignment statuses accepted are `DA_PHAN_CONG | DA_XAC_NHAN | DANG_THAM_GIA` (excluding `DA_HUY | TU_CHOI`).
  - `HDV-01` defaults to `DOT_KHOI_HANH.trang_thai ∈ {MO_DANG_KY, DA_DAY, DONG_DANG_KY, DA_KHOI_HANH, DANG_DI}` with optional `DA_HOAN_THANH` filter (hiding `MOI_TAO`, `DA_HUY`).
  - `HDV-03` reads `HANH_KHACH` only from `BOOKING.trang_thai ∈ {DA_XAC_NHAN, DA_THANH_TOAN, HOAN_THANH}`, exposes phone only when `la_nguoi_lien_he == true`, masks `so_giay_to` as `****XXXX`, and strips all pricing/payment/email/address fields.

### 12.3. Mandatory reading before modifying this module
1. [../../AGENTS.md](../../AGENTS.md), [../../00_PROJECT_CONTROL/PROJECT_STATUS.md](../../00_PROJECT_CONTROL/PROJECT_STATUS.md), [../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md](../../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md).
2. [../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](../00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) and [../TEAM_HANDOFF.md](../TEAM_HANDOFF.md).
3. [../01_DESIGN/DEMO_SCOPE.md](../01_DESIGN/DEMO_SCOPE.md), [../01_DESIGN/ROLE_PERMISSION.md](../01_DESIGN/ROLE_PERMISSION.md), [../01_DESIGN/COLLECTION_MODEL.md](../01_DESIGN/COLLECTION_MODEL.md).
4. Toàn bộ [../COMMON/](../COMMON/README.md), [../MANAGER/README.md](../MANAGER/README.md) và [../CUSTOMER/README.md](../CUSTOMER/README.md).

### 12.4. Remaining `TBD` / `BLOCKED` / `REVIEW_REQUIRED` items
- Formal enum standardization for `PHAN_CONG_HDV.{vai_tro,trang_thai}` and `HANH_KHACH.loai_hanh_khach` across `QUAN_LY_TONG`, `KHACH_HANG` and `HDV`.
- Schema V2 gaps for `HDV-04` (attendance), `HDV-05` (departure operational transitions), and UI template fields absent in Schema V2 (`meetingPoint`, `transportSummary`, `cabinOrSeat`).
- `06_SECURITY/ROLE_PERMISSION_MATRIX.md` & `QUYEN`/`VAI_TRO_QUYEN` remain `DRAFT`.
- Runtime dev data dependency: `demo_hdv` in `02_seed_default_accounts.js` has no `HO_SO_NHAN_SU` / `PHAN_CONG_HDV` by design (`HDV-01` gracefully returns `hasStaffProfile: false` empty state until real staff profile & departure assignment records exist).
