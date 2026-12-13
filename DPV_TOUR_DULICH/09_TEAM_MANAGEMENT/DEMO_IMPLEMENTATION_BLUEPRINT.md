# DPV TOUR — DEMO IMPLEMENTATION BLUEPRINT

**Status:** DRAFT FOR TEAM PLANNING — NOT A BUSINESS / DATABASE / API APPROVAL  
**Base:** `main` after PR #10 and PR #11 were merged  
**Repository layout:** repository root `DPV_TOUR/`; actual project root `DPV_TOUR_DULICH/`  
**Purpose:** Convert the completed UI templates into a coherent, database-backed end-to-end demo.

> Important: The current canonical business, permission, state, database and API documents are still DRAFT / REVIEW_REQUIRED. This blueprint maps work and proposes a demo slice; it does not silently approve business rules, collection names, status enums, endpoint routes, payment policy or permissions. Obtain the required PO / technical approval before treating any proposal below as final.

---

## 1. Current repository assessment

### 1.1 Repository and project root

All project paths in this document are relative to:

`DPV_TOUR_DULICH/`

Do not mistake the GitHub repository root `DPV_TOUR/` for the actual project root. Example:

- Correct Web path: `DPV_TOUR_DULICH/03_SOURCE_CODE/DPV.Web/`
- Correct Backend path: `DPV_TOUR_DULICH/03_SOURCE_CODE/DPV.Backend/`
- Correct Database path: `DPV_TOUR_DULICH/04_DATABASE/`

### 1.2 What exists now

- PR #10 (Shared Auth) and PR #11 (UI completion) are merged into `main`.
- Web uses Next.js App Router, React and TypeScript.
- Desktop uses the existing WPF solution and MVVM structure.
- Backend solution is ASP.NET Core Web API .NET 10 with projects for API, Application, Domain and Infrastructure.
- Application has scaffolded feature folders for Identity, Tours, Departures, Bookings, Payments, Refunds, Departments, Guides, Staff, CustomTours, Notifications, Media, Reports, Reviews and RolesAndPermissions.
- The UI inventory records the role pages as `TEMPLATE_IMPLEMENTED (Mock Data)` and `NEEDS_REVIEW`.
- Shared Auth has Web and WPF screens and mock services. OTP and role routing are simulations.

### 1.3 Critical implementation gaps

The repository currently does NOT establish a production-ready database-backed business application:

1. `02_BUSINESS/USER_FUNCTION_SPEC.md` is DRAFT.
2. `02_BUSINESS/ROLE_PERMISSION_MATRIX.md` is REVIEW_REQUIRED and incomplete.
3. `02_BUSINESS/BUSINESS_RULES_REGISTER.md` contains a TBD placeholder.
4. `02_BUSINESS/STATE_TRANSITION_CATALOG.md` has TBD states and transitions.
5. `04_DATABASE/README.md` explicitly says there is no approved business schema.
6. `04_DATABASE/collections/`, `design/`, `validators/`, `indexes/` and `seed/` do not yet contain approved business definitions; their READMEs are placeholders.
7. The local MongoDB Compose file exists, but it only starts an isolated MongoDB replica-set development container. It does not create the DPV business collections or seed data.
8. Backend Application feature folders are scaffolds; for example Bookings/Tours/Identity Commands and Queries contain only placeholders.
9. Domain Entities and Enums are placeholders.
10. Backend Controllers currently contain only a placeholder; `Program.cs` registers controllers and OpenAPI but does not yet configure the actual application authentication, MongoDB persistence or business use cases.
11. `05_API/API_MASTER_CONTRACT.md` is a blank draft register, not a frozen API contract.
12. The latest UI PRs establish UI templates and Mock Data, not proof of live API/DB integration.

Therefore: do not assign a developer to “connect the UI to the database” until the approved domain model, API contract, permissions and state transitions are available.

---

## 2. Product value and coherent demo story

DPV Tour should be demonstrated as a connected travel-service operation, not as a collection of unrelated dashboards or CRUD pages.

### Proposed end-to-end demo scenario

1. An internal user signs in through Shared Auth.
2. The Manager creates or selects a Tour and creates a specific Departure.
3. The system exposes only a valid/published Tour and eligible Departure to customers. The exact approval/publishing rule must be approved.
4. A Customer browses Tours, views Tour details, chooses a Departure, enters passenger information and creates a Booking.
5. The Backend validates the booking, calculates the authoritative amount and protects Departure capacity.
6. The Customer initiates a demo payment. The Backend records a payment attempt and changes payment state only through a server-controlled demo result; no real payment gateway or real money is involved.
7. The Manager / Department Head views the operational Departure and assigns an eligible Guide, subject to approved permission and conflict rules.
8. The Guide sees only assigned tours, updates progress and reports an incident.
9. The Manager / Department Head reviews the incident and records the handling result.
10. The Customer can see the updated Booking / Departure information that the Customer is authorized to view.

This scenario demonstrates the business purpose across Customer, Manager, Department Head and Guide, with Admin responsible for platform-level administration and approved governance.

### Important missing screen / decision

The current Admin UI inventory lists these five screens:

- `UX-001 dpv_desk_admin_baocaotongquan`
- `UX-002 dpv_desk_admin_quanlydanhmuc`
- `UX-003 dpv_desk_admin_quanlyphongban`
- `UX-004 dpv_desk_admin_quanlytaikhoan`
- `UX-005 dpv_desk_admin_tongquan`

There is no clearly listed Admin Tour Approval / Review screen in this inventory. If the approved business flow requires Manager to submit a Tour for Admin approval, add and review that screen before claiming the approval flow is implemented. Otherwise, explicitly scope the first demo to a publishing flow that is approved and supported by existing screens. Do not simulate an invisible Admin approval step.

The current role/platform direction discussed by the project owner is Admin = WPF, Manager = WPF, Department Head = WPF + Web, Guide = Web + Mobile Native later, Customer = Web + Mobile Native later. The current UI template scope implements Web Responsive and WPF Desktop; Flutter Mobile Native remains deferred. Record this platform decision in the approved ADR/Decision Log before treating it as canonical. Existing legacy UX documents are archived references, not the current approval source.

---

## 3. UI/UX screens to reuse

Use the exact pages already recorded in `07_UI_UX/SCREEN_INVENTORY.md`. Do not redesign or recreate them as part of backend work. Use the existing route, View, component and prototype mappings.

### 3.1 Shared Authentication

**Web — shared by KHACH_HANG, HDV and TRUONG_BAN**

| Screen | Route | Existing page / component |
|---|---|---|
| Login | `/auth/login` | `app/auth/login/page.tsx` / `LoginScreen.tsx` |
| Register | `/auth/register` | `app/auth/register/page.tsx` / `RegisterScreen.tsx` |
| Verify registration Email OTP | `/auth/verify-email` | `app/auth/verify-email/page.tsx` / `VerifyEmailOtpScreen.tsx` |
| Forgot password | `/auth/forgot-password` | `app/auth/forgot-password/page.tsx` / `ForgotPasswordScreen.tsx` |
| Reset-password OTP | `/auth/reset-password-otp` | `app/auth/reset-password-otp/page.tsx` / `ResetPasswordOtpScreen.tsx` |
| Reset password | `/auth/reset-password` | `app/auth/reset-password/page.tsx` / `ResetPasswordScreen.tsx` |

**WPF — shared by ADMIN, QUAN_LY_TONG and TRUONG_BAN**

- `Views/Auth/LoginView.xaml`
- `Views/Auth/ForgotPasswordView.xaml`
- `Views/Auth/VerifyOtpView.xaml`
- `Views/Auth/ResetPasswordView.xaml`
- Host: `Views/Auth/AuthWindow.xaml`
- ViewModels: `ViewModels/Auth/*ViewModel.cs`

Internal account registration is not included in the current Desktop Auth scope. Reuse the Shared Auth screens; do not make a separate login implementation for every role.

### 3.2 ADMIN — WPF Desktop

Reuse the five Admin screens associated with UX-001 through UX-005: overview/dashboard, category management, department management, account management and overview/reporting as named in the current prototype inventory. Confirm the actual View paths in the Admin section of Screen Inventory before assigning files.

### 3.3 QUAN_LY_TONG — WPF Desktop

Use these 11 existing Views:

1. `Views/Manager/Dashboard/DPVDESKManagerTongQuanView.xaml`
2. `Views/Manager/Tours/DPVDESKManagerQuanLyTourView.xaml`
3. `Views/Manager/Tours/DPVDESKManagerTaoTourView.xaml`
4. `Views/Manager/Tours/DPVDESKManagerChiTietTourView.xaml`
5. `Views/Manager/Departures/DPVDESKManagerQuanLyDotKhoiHanhView.xaml`
6. `Views/Manager/Departures/DPVDESKManagerTaoDotKhoiHanhView.xaml`
7. `Views/Manager/Departures/DPVDESKManagerChiTietDotKhoiHanhView.xaml`
8. `Views/Manager/GuideAssignment/DPVDESKManagerPhanCongHDVView.xaml`
9. `Views/Manager/CustomTourRequests/DPVDESKManagerQuanLyYeuCauTourRiengView.xaml`
10. `Views/Manager/CustomTourRequests/DPVDESKManagerChiTietYeuCauTourRiengView.xaml`
11. `Views/Manager/Incidents/DPVDESKManagerXuLySuCoView.xaml`

Existing Desktop prototypes to reuse: UX-013, UX-014, UX-015, UX-016, UX-017, UX-018. UX-037 and UX-038 are Web reference prototypes converted into the Manager Desktop layout.

### 3.4 TRUONG_BAN — WPF Desktop + Web Responsive

**Desktop Views**

- `Views/DepartmentHead/Dashboard/DPVDESKDepartmentHeadTongQuanView.xaml`
- `Views/DepartmentHead/Department/DPVDESKDepartmentHeadPhongBanView.xaml`
- `Views/DepartmentHead/Staff/DPVDESKDepartmentHeadNhanSuView.xaml`
- `Views/DepartmentHead/Guides/DPVDESKDepartmentHeadHuongDanVienView.xaml`
- `Views/DepartmentHead/Tours/DPVDESKDepartmentHeadTourView.xaml`
- `Views/DepartmentHead/Departures/DPVDESKDepartmentHeadDotKhoiHanhView.xaml`
- `Views/DepartmentHead/Reports/DPVDESKDepartmentHeadBaoCaoView.xaml`

**Web routes**

- `/department-head/dashboard`
- `/department-head/department`
- `/department-head/staff`
- `/department-head/guides`
- `/department-head/tours`
- `/department-head/departures`
- `/department-head/reports`

### 3.5 HDV — Web Responsive

- `/guide/dashboard` — `GuideDashboardScreen.tsx`
- `/guide/assigned-tours` — `GuideAssignedToursScreen.tsx`
- `/guide/assigned-tours/[id]` — `GuideTourDetailScreen.tsx`
- `/guide/progress` — `GuideProgressScreen.tsx`
- `/guide/incidents` — `GuideIncidentsScreen.tsx`

### 3.6 KHACH_HANG — Web Responsive

- `/customer/home` — `CustomerHomeScreen.tsx`
- `/customer/tours` — `CustomerToursScreen.tsx`
- `/customer/tours/[id]` — `CustomerTourDetailScreen.tsx`
- `/customer/booking` — `CustomerBookingScreen.tsx`
- `/customer/payment` — `CustomerPaymentScreen.tsx`
- `/customer/booking-result` — `CustomerBookingResultScreen.tsx`
- `/customer/my-bookings` — `CustomerMyBookingsScreen.tsx`
- `/customer/my-bookings/[id]` — `CustomerBookingDetailScreen.tsx`

Customer cancellation request, private-tour request, profile and password-change pages are marked deferred in the current inventory. Do not include them in the first demo unless scope is expanded.

---

## 4. Demo scope by business capability

| Capability | Primary actors | UI screens | Backend module(s) | Data concepts |
|---|---|---|---|---|
| Authentication / session | All roles | Shared Auth | Identity, RolesAndPermissions | Account, Role, Permission, Session/Refresh Token, OTP/Reset Token |
| Manage accounts / departments / categories | Admin | Admin account, department, category screens | Identity, Users, RolesAndPermissions, Departments | User, Role, Permission, Department, Category, Audit |
| Tour catalog | Manager, Customer, Admin if approval applies | Manager Tour list/create/detail; Customer home/list/detail | Tours | Tour, TourCategory, TourMedia, Itinerary/Day, TourPublication |
| Departure operations | Manager, Department Head, Customer | Manager departure list/create/detail; Department Head departures; Customer Tour detail/booking | Departures | Departure, Tour reference, schedule, capacity, price snapshot/policy |
| Booking / passenger details | Customer, Manager read/operate as approved | Customer booking, result, list, detail; Manager screens only where supported | Bookings | Booking, Passenger, BookingItem/Departure reference, contact snapshot |
| Demo payment | Customer, authorized internal viewer | Customer payment, result, booking detail | Payments | PaymentAttempt, PaymentTransaction/reference, amount/currency, status, provider/demo reference |
| Guide assignment | Manager, Department Head | Manager assignment; Department Head guide/departure screens | Guides, Departments, Staff, Departures | Guide, Department membership, GuideAssignment, schedule/conflict |
| Tour progress | Guide, Department Head, Manager | Guide assigned tour/detail/progress; relevant department/manager detail | Guides / Departures | ProgressUpdate, Departure, GuideAssignment |
| Incident workflow | Guide, Manager, Department Head | Guide incidents; Manager incident handling | Guides / Notifications / relevant operations module | Incident, IncidentUpdate, attachment metadata, audit |
| Reporting | Admin, Manager, Department Head | Existing dashboards/reports | Reports | Aggregated booking, payment, departure, staff and operational data |

These are domain concepts for traceability, not approved MongoDB collection names.

---

## 5. Database plan — MongoDB

### 5.1 Non-negotiable architecture rule

All clients (Web and WPF Desktop) call the ASP.NET Core Backend API over HTTPS. Only Backend Infrastructure accesses MongoDB. Never connect from React, WPF or Mobile directly to MongoDB.

### 5.2 Current state

- MongoDB is the selected database direction in the current project architecture.
- `04_DATABASE/` is a redesign workspace.
- No approved business collection schema exists yet.
- The local Compose file only starts MongoDB 8.0 with a local replica set.
- No approved business seed data or schema migration is present.

### 5.3 Candidate data domains to design

The DB team must derive the final documents from approved use cases and query patterns. At minimum, analyze:

- Identity: user/account, role, permission, user-role assignment, session/refresh token, email verification and password-reset token.
- Organization: department, staff/department membership, guide profile.
- Tour catalog: tour, category, itinerary/day, destination, media metadata, publication/review record if approval is approved.
- Operations: departure, guide assignment, progress update, incident and incident history.
- Sales: booking, passenger, booking price snapshot, payment attempt/transaction reference.
- Cross-cutting: notification and append-only audit event.

Do not create one collection per screen. Do not copy the archived 44-collection candidate or old 50/56-table SQL schema as the new design.

### 5.4 Required DB deliverables

1. Domain/aggregate diagram linked to requirement IDs.
2. Collection design with field names, BSON types, IDs, references/embedded subdocuments and lifecycle.
3. Data dictionary.
4. Query catalog mapped to screens and API use cases.
5. Unique/compound/TTL index design with rationale.
6. MongoDB validators and integrity strategy.
7. Concurrency strategy for departure capacity and guide assignment conflicts.
8. Synthetic seed dataset for the demo.
9. Idempotent local initialization and verification scripts.
10. Backup/restore instructions for the local demo dataset.

No destructive script may run against production or a developer's existing database.

### 5.5 Important consistency rules to design

- Tour and Departure are separate concepts.
- Booking must reference a specific Departure, not only a Tour.
- Preserve passenger and booking price snapshots where the approved business rules require historical accuracy.
- Booking state and Payment state are separate state machines.
- Departure capacity must not be oversold under concurrent booking requests.
- Guide assignment must check department scope and schedule conflicts if those rules are approved.
- Use UTC for persisted timestamps and display in the agreed business timezone.
- Use Decimal128 (or another explicitly approved money representation) for money; never binary floating-point.
- Store media in object storage later; MongoDB stores metadata/storage keys, not large binary image/video payloads.
- Sensitive tokens/OTP must be hashed or otherwise protected, expire, be single-use where required, and never appear in logs.

---

## 6. Backend/API plan

### 6.1 Existing architecture to preserve

Backend root:

`03_SOURCE_CODE/DPV.Backend/`

Solution:

`DPV_BACKEND.slnx`

Projects:

- `DPV_BACKEND/` — API / Presentation.
- `DPV.Application/` — use cases, Commands, Queries, DTOs, Validators.
- `DPV.Domain/` — entities/aggregates, value objects, enums, domain rules.
- `DPV.Infrastructure/` — MongoDB repositories and external adapters.
- `tests/DPV.UnitTests/`
- `tests/DPV.IntegrationTests/`
- `tests/DPV.ArchitectureTests/`

Keep the existing Modular Monolith layer boundaries. Controllers stay thin. Business rules belong in Domain/Application, persistence in Infrastructure, HTTP concerns in API.

### 6.2 Backend modules to implement for the demo

| Module | Minimum use cases |
|---|---|
| Identity | Login, register customer, verify email, forgot/reset password, current user, logout/refresh if included |
| RolesAndPermissions | Resolve role/permissions and enforce access |
| Users | Customer/internal user profile lookup and management |
| Departments | Department and membership queries/commands |
| Tours | Public tour listing/detail/search; internal create/update and publication workflow only as approved |
| Departures | List/detail/create/update; capacity eligibility; assignment relationship |
| Bookings | Create booking, get own bookings, booking detail, authorized operational lookup |
| Payments | Create demo payment attempt, server-controlled demo success/failure, payment lookup |
| Guides | Assigned tour list/detail, progress updates, incident create/update |
| Staff | Internal staff and guide availability/scope queries |
| Notifications | Optional in-app notification records for key workflow changes |
| Reports | Only the summary queries required by the demo dashboards |

Refunds, Reviews, CustomTours, Media and other modules are not automatically part of the first demo. Implement them only if the agreed demo scenario requires them.

### 6.3 API contract status and candidate endpoints

The current `API_MASTER_CONTRACT.md` is a blank draft register. The following are endpoint groups to specify, not approved final routes:

- Auth: login, register, email OTP send/verify, forgot password, reset password, refresh, logout, current user.
- Tours: public list/search, public detail, internal create/update, submit/review/publish if approved.
- Departures: list/detail/create/update and eligible departures.
- Bookings: create, own list, own detail, authorized internal search/detail.
- Payments: create demo payment attempt, demo result callback/action protected for development, payment status.
- Guide operations: assigned departures, progress update, incident create/list/detail/update.
- Departments/Staff: department scope, staff/guide list and availability, assignment create/change.
- Reports: only approved dashboard aggregates.

For every endpoint specify: API ID, method/path, actor, auth, permission, ownership/scope, request/response DTO, validation, errors, state transition, idempotency/concurrency, audit and tests.

Do not allow the Frontend to submit authoritative booking/payment states or final amounts.

### 6.4 Required security behavior

- Backend validates authentication and authorization on every protected request.
- Role alone is insufficient where ownership or department scope is required.
- Customer can read only their own bookings/passenger data.
- Guide can access only assigned departures and permitted related data.
- Department Head access is restricted to approved department scope.
- Manager/Admin permissions follow the approved matrix; do not infer from UI.
- Reject client attempts to set privileged roles, final payment status, final booking state, price or remaining capacity.
- Rate-limit login, OTP and password-reset endpoints.
- Never log passwords, OTP, refresh tokens or reset tokens.
- Use secure token/session handling and audit sensitive actions.

---

## 7. Team task breakdown and dependencies

Use the existing task lifecycle in `09_TEAM_MANAGEMENT/TEAM_WORKFLOW.md`:
`BACKLOG → READY → IN_PROGRESS → IN_REVIEW → TESTING → DONE`.

The existing 34-task catalog is a good workstream skeleton, but is not yet specific enough to hand directly to implementers for the newly completed screens. The following breakdown adds screen-to-function-to-data-to-API traceability.

### Phase 0 — Confirm scope and business rules (must precede implementation)

| Task ID | Existing task | Owner profile | Deliverable / gate |
|---|---|---|---|
| GOV-001 | Product scope and customer goals | PO / project owner | Approved demo scope, user groups, success criteria and out-of-scope list |
| BA-001 | Actor, role and permission analysis | BA + Security | Complete role/permission/ownership/department-scope matrix, including deny cases |
| BA-002 | Functional requirements and business flows | BA | Function IDs and main/alternate/error flows mapped to each screen |
| BA-003 | Booking/payment/refund state machine | BA + Backend reviewer | Approved Booking and Payment state machines; refund may be deferred |
| UX-001 | Review 51 UX/UI prototypes | UX + PO | Confirm actual UI screens, missing approval screens and acceptance per screen |

Do not move dependent DB/API/BE tasks to READY while required business decisions are unresolved.

### Phase 1 — Database and API contracts

| Task ID | Existing task | Owner profile | Dependency | Deliverable |
|---|---|---|---|---|
| DB-001 | Analyze domain data from business workflows | DB Architect + BA | GOV-001, BA-001..003 | Domain model, aggregate boundaries, query patterns |
| DB-002 | Design MongoDB collections and documents | DB Architect + Backend | DB-001 | Approved collection/document model and data dictionary |
| DB-003 | Design indexes, validators and integrity rules | DB Engineer | DB-002 | Indexes, validators, uniqueness and concurrency design |
| DB-004 | Prepare safe local database scripts | DB Engineer + DevOps | DB-002, DB-003 | Local init, synthetic seed, verify, backup/restore |
| API-001 | API conventions and error contract | Backend Architect | BA-002, DB-001 | Standard API envelope, validation/errors, pagination |
| API-002 | Authentication and authorization API contract | Backend + Security | BA-001, DB-001 | Auth/session/OTP contract and negative security cases |

Add domain API contracts for Tours, Departures, Bookings, Payments, Guide operations and Departments/Staff before frontend integration begins.

### Phase 2 — Backend implementation

| Task ID | Existing task | Module | Dependency | Minimum demo result |
|---|---|---|---|---|
| BE-001 | Backend foundation | API + DI + configuration | API-001, DB-004 | API starts, health/OpenAPI, configuration and MongoDB connectivity |
| BE-002 | Identity and account lifecycle | Identity, Users, RolesAndPermissions | API-002, DB-002 | Real persisted login/register/OTP/reset/session and role checks |
| BE-003 | Tour catalog and search | Tours | DB-002, Tour API contract | Tour list/detail/search and internal create/update as approved |
| BE-004 | Departure and capacity management | Departures | DB-002, BA-003 | Departure CRUD/queries and concurrency-safe capacity |
| BE-005 | Booking lifecycle | Bookings | BE-003, BE-004, BA-003 | Create booking, passenger data, own booking list/detail, legal transitions |
| BE-006 | Payment and refund integration | Payments | BE-005, payment contract | Demo payment attempt and server-controlled simulated result; no real gateway |
| BE-007 | Staff, department and guide operations | Departments, Staff, Guides | BA-001, DB-002 | Department scope, guide availability/assignment, progress and incident workflow |

Do not implement refund integration for the first demo unless refund rules and provider/policy are approved.

### Phase 3 — Frontend integration with the real API

These are separate integration tasks. The existing UI code should be retained and its Mock Services replaced behind the same feature boundaries by typed API services.

| Proposed task ID | UI owner | Screens to integrate | Main API/data flows |
|---|---|---|---|
| FE-INT-01 | Shared Auth developer | Web 6 Auth routes; WPF 4 Auth views | Identity login/register/OTP/reset/session/current user |
| FE-INT-02 | Admin Desktop developer | Admin overview, categories, departments, accounts | Users, RolesAndPermissions, Departments, Reports |
| FE-INT-03 | Manager Desktop developer | Manager 11 Views | Tours, Departures, GuideAssignment, CustomTours only if in scope, Incidents |
| FE-INT-04 | Department Head developer | 7 WPF Views + 7 Web routes | Department scope, staff/guides, tours/departures, reports |
| FE-INT-05 | Guide Web developer | 5 Guide routes | Assigned departures, passenger/itinerary read scope, progress, incidents |
| FE-INT-06 | Customer Web developer | 8 Customer routes | Public tours, departures, booking, passenger data, demo payment, own bookings |

Acceptance for every FE task:
- Use the exact existing page/component from Screen Inventory.
- Loading, empty, error, success and validation states are handled.
- No hard-coded production data or direct database access.
- No mock fallback that silently hides API failure in the integrated demo.
- Correct role/ownership/scope behavior is tested.
- UI does not calculate authoritative amount or set authoritative state.
- API DTOs are typed and mapped to UI models.
- Screenshots/video and test evidence are attached.

### Phase 4 — End-to-end QA and demo rehearsal

| Task ID | Owner | Scope | Required evidence |
|---|---|---|---|
| QA-001 | QA + BA | Requirement-to-test traceability | Every demo function maps to test IDs |
| QA-002 | QA | Functional and negative test cases | Test cases for all roles, invalid input and invalid transitions |
| QA-003 | QA | API/UI/security/regression | Test run, defects and retest evidence |
| DEMO-001 | Project Lead + all owners | Rehearse the end-to-end scenario in section 2 | Recorded demo, seeded account matrix, reset instructions and known limitations |

---

## 8. Minimum demo acceptance criteria

A demo is not considered database-backed merely because the UI displays data.

1. Create/update a Tour through UI → API → MongoDB; refresh/reopen the page and verify persisted data.
2. Create a Departure linked to the correct Tour; verify the relationship in MongoDB.
3. Customer booking writes Booking and Passenger data; the Customer can retrieve only their own booking.
4. Two concurrent booking attempts cannot exceed approved Departure capacity.
5. Payment attempt is persisted separately from Booking; demo result is changed by Backend, not by client-supplied status.
6. Manager/Department Head assignment writes a GuideAssignment linked to the correct Departure and Guide.
7. Guide progress update and incident report persist and are visible only to authorized internal roles.
8. Unauthorized role, wrong owner and wrong department scope requests are rejected by Backend, not merely hidden in UI.
9. Audit records exist for selected sensitive operations.
10. Build, unit tests, integration tests and role-based E2E tests have actual run evidence.
11. Seed/reset process is repeatable and uses synthetic data only.
12. Demo is labelled as a development simulation; no real payment provider, real email delivery or production security claim is made unless implemented and tested.

---

## 9. Open decisions that must not be invented

Create Decision IDs and record approver/date before implementation:

- Exact approved role names, permissions, ownership and department scopes.
- Whether Manager-created Tours require Admin review and which screen supports that review.
- Who may create/update/publish Tours and Departures.
- Exact Booking states and allowed transitions.
- Payment methods/provider and whether first demo is simulated only.
- Price source, discounts, taxes/fees, currency and price snapshot rules.
- Capacity reservation timing, expiry and concurrency behavior.
- Cancellation/refund rules and whether they are excluded from the demo.
- Guide assignment eligibility and conflict rules.
- Whether a Department Head can update Tours/Departures or only propose/coordinate them.
- Email OTP length, expiry, resend limits, attempt limits and delivery provider.
- Session/token strategy for Web and WPF.
- Platform ADR update for Department Head Web and deferred Mobile Native scope.

Until approved, label these as assumptions or demo-only examples and do not present them as final business rules.

---

## 10. File updates required after the team agrees

Update these canonical files in their correct locations:

- `00_PROJECT_CONTROL/PROJECT_STATUS.md` — phase, verified implementation and remaining gaps.
- `00_PROJECT_CONTROL/ROADMAP.md` — demo milestones and dependencies.
- `02_BUSINESS/USER_FUNCTION_SPEC.md` — approved Function IDs and screen mapping.
- `02_BUSINESS/ROLE_PERMISSION_MATRIX.md` — approved role/scope rules.
- `02_BUSINESS/BUSINESS_RULES_REGISTER.md` — approved rule IDs and test references.
- `02_BUSINESS/STATE_TRANSITION_CATALOG.md` — approved state machines.
- `04_DATABASE/` — domain model, collections, dictionary, indexes, validators, seed and migrations/scripts.
- `05_API/API_MASTER_CONTRACT.md` — approved endpoint specifications and OpenAPI.
- `07_UI_UX/SCREEN_INVENTORY.md` — requirement/function/API mapping and review status.
- `09_TEAM_MANAGEMENT/TASKS/TASK_CATALOG.md` and task cards — assignees, reviewers, dependencies, AC and PR links.

Do not mark a document APPROVED or a task DONE without the required owner review and evidence.

---

## 11. Task handoff template for each member

Every assigned task must include:

- Task ID and title.
- Assignee and Reviewer.
- Branch name and base branch.
- Exact UI screens / routes / Views affected.
- Function IDs and business rules.
- API endpoints and DTOs.
- MongoDB collections/documents read or written (only after DB approval).
- Backend module / layer affected.
- Files allowed to change.
- Dependencies and blockers.
- Acceptance criteria.
- Unit/integration/E2E test IDs.
- Evidence location.
- PR link and commit hashes.
- Handoff notes and remaining work.

One task must have one accountable assignee and a separate reviewer. Do not let two members edit the same files concurrently without explicit coordination.

## 12. Definition of Done

A task is DONE only when:

- Approved scope and acceptance criteria are met.
- Correct UI screens are integrated.
- API and database behavior match approved contracts.
- Role, ownership and department scope are enforced by Backend.
- Tests are executed and results recorded.
- Build/lint results are recorded.
- No unresolved blocker or known defect is hidden.
- Documentation and Screen Inventory are updated.
- Reviewer approval is recorded.
- PR is merged only through the team's agreed review workflow.

**End of blueprint.**
