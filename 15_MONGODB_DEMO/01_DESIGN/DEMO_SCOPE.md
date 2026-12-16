# Mini Product Scope — DPV TOUR

**Status:** Reduced product scope for the current delivery. The five role identities remain part of the project; the feature set below is deliberately smaller than the full DPV TOUR ecosystem. Detailed permissions and schema mappings must be approved against the canonical project model before implementation.

## 1. Product definition

The current deliverable is a **tour-selling and basic tour-operation system**, not a full tourism ecosystem.

The system supports publishing and managing tour products/departures, customer booking, and the minimum operational work needed to deliver a booked tour. Avoid unrelated enterprise modules.

## 2. Platforms and shared architecture

- **Web:** Next.js / React for public tour browsing, customer registration/login/booking, and internal web screens where the existing project has a corresponding workflow.
- **Desktop:** WPF for internal staff workflows that are suited to a Windows desktop application, especially administration and management.
- **Backend:** one ASP.NET Core .NET 10 API used by both clients.
- **Database:** one canonical MongoDB database and approved DPV TOUR data model.
- **Consistency:** Web and Desktop must call the same Backend APIs and operate on the same records. Do not create separate databases or duplicate business rules in the clients.
- Do not build a second implementation of a screen merely for symmetry. Build both Web and Desktop versions when the workflow is required on both platforms; otherwise use the platform appropriate to that role. Customer-facing tour browsing and booking are Web-first. No mobile application is included in this reduced delivery.

## 3. Roles

The project retains these five role identities:

- `ADMIN`
- `QUAN_LY_TONG`
- `TRUONG_BAN`
- `HDV`
- `KHACH_HANG`

All five roles must be represented in authentication/authorization and role-permission mapping. Implementation is phased: prioritize ADMIN, QUAN_LY_TONG and KHACH_HANG, then implement the reduced TRUONG_BAN and HDV workflows described in their role folders. Do not delete or rename roles in the canonical project model just because some features are deferred.

## 4. Reduced function groups

| ID | Role | Minimum function group |
|---|---|---|
| ADM-01 | ADMIN | Account and role administration within approved permissions |
| ADM-02 | ADMIN | Basic system reference/configuration functions already supported by the project |
| ADM-03 | ADMIN | View audit records where available |
| MGR-01 | QUAN_LY_TONG | Manage tour products |
| MGR-02 | QUAN_LY_TONG | Manage departure dates, capacity and availability |
| MGR-03 | QUAN_LY_TONG | View booking/sales overview needed to operate tour sales |
| TB-01 | TRUONG_BAN | View assigned department dashboard and tour review queue |
| TB-02 | TRUONG_BAN | Review/approve or request changes for tours in assigned scope |
| TB-03 | TRUONG_BAN | View assigned department tours and departure overview |
| HDV-01 | HDV | View only the guide's assigned departure schedule |
| HDV-02 | HDV | View assigned departure details and minimum passenger manifest |
| HDV-03 | HDV | Optional attendance/status/operation note only if supported by the canonical model and explicitly approved |
| CUS-01 | KHACH_HANG | Register, login, logout and view own account |
| CUS-02 | KHACH_HANG | Browse published tours and available departures |
| CUS-03 | KHACH_HANG | Create and view own bookings |
| CUS-04 | KHACH_HANG | Complete the agreed booking confirmation and receive booking confirmation/invoice/QR where implemented by the approved purchase flow |

The function groups are scope boundaries, not permission to invent field names, endpoints, collection names, financial calculations or state transitions. Read the detailed role README files before implementation.

## 5. Core business flow

1. Internal manager creates/maintains tour products and departure availability.
2. Department head reviews tours in their assigned scope where the review workflow is supported and approved.
3. Customer browses published tours and available departures.
4. Customer creates a booking through the agreed customer flow.
5. The system confirms the booking and provides the agreed confirmation artifacts (email/invoice/QR) only where the corresponding flow and data model are defined in the API/database contracts.
6. A guide views only the departures assigned to them and the minimum operational information needed to conduct the tour.

Do not add payment-gateway integration, refund processing or complex financial accounting unless separately approved.

## 6. Authentication and authorization

- Reuse the existing DPV TOUR authentication and role model.
- Public customer registration can create `KHACH_HANG` only; the server assigns the role.
- Internal roles must be provisioned through the authorized process, never through public registration.
- Backend authorization must enforce role/permission, resource ownership, department scope, guide assignment and resource state as applicable.
- Frontend guards and hidden controls are UX only, not security.
- Do not create a separate role catalogue for the reduced product.

## 7. Explicit exclusions

- Full tourism ecosystem modules not required to sell and deliver a tour.
- Supplier procurement, hotel/restaurant inventory, transport fleet management and complex partner portals.
- Payroll, HR files, leave, commissions, expense claims and internal accounting.
- Full CRM, marketing automation, loyalty and campaign systems.
- Live GPS tracking, geofencing, real-time guide location and mobile app.
- Advanced BI/reporting platform.
- Payment gateway/refund automation unless explicitly approved.
- New POC database, parallel demo collections or fake business data.
- Any unrelated feature not listed in the reduced function groups.

## 8. Implementation rules for AI agents and developers

1. Read this scope, the relevant role README, COMMON guidance, API contract and canonical database schema before coding.
2. Inspect existing code and reuse the current architecture. Do not assume a placeholder/demo screen is a completed feature.
3. Use only real collections and fields from the canonical data model. If a required relationship or state is missing, report the gap and propose the smallest change for approval.
4. Do not implement all five roles at once. Follow the agreed priority and keep each feature independently reviewable.
5. Both Web and WPF clients must call the same API for shared business operations; do not duplicate business rules in UI code.
6. Add backend authorization tests, including cross-department, cross-guide and customer-ownership denial cases where applicable.
7. Report actual build/test results. Never claim a command or test ran if it did not.

## 9. Git discipline

- Work on the branch explicitly assigned for the task.
- Commit each independent page, component, API/use case, schema change or test group separately.
- Use descriptive commit messages; do not bundle unrelated changes.
- Do not reset, clean, rebase or force-push shared branches without explicit approval.
