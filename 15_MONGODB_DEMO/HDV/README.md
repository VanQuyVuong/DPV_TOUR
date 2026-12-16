# HDV — Mini Web implementation guide

**Role code:** `HDV`  
**Product scope:** DPV TOUR Mini Web — tour sales and basic tour-operation support.  
**Document status:** Proposed reduced scope for implementation planning. The project owner must approve unresolved workflow and data-field details before coding them.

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
