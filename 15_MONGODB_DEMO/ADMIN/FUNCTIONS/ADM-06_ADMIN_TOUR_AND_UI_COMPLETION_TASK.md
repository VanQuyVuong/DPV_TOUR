# ADM-06 — ADMIN internal business operations and Web completion

- **Status:** PHASE_A_DISCOVERY
- **Priority:** HIGH
- **Assignee:** Codex
- **Reviewer:** Project owner / technical reviewer
- **Requester/PO:** Project owner
- **Due date:** TBD
- **Feature/Requirement ID:** ADM-06
- **Platform/module:** Web + Backend / Admin, Tours, Internal Business Operations

## 1. Goal / Business Value

Continue the in-progress tour-sale experience so the project owner can test tour operations before the team finishes `QUAN_LY_TONG`. The requester confirms that ADMIN has full internal business-operation authority, including capabilities assigned to `QUAN_LY_TONG`, `TRUONG_BAN`, and `HDV`. ADMIN does not inherit customer-personal actions belonging to `KHACH_HANG`.

This task also reviews and completes the customer-facing departure-card, tour media, wishlist interaction, and agreed Web motion work already started by Antigravity.

## 2. Owner Permission Decision — Recorded in This Task

The project owner explicitly confirms:

> ADMIN has full administrative and internal business-operation authority, including the capabilities of QUAN_LY_TONG, TRUONG_BAN, and HDV. ADMIN does not inherit customer-personal actions of KHACH_HANG.

Implications:

1. ADMIN can create, view, edit, and manage tours within approved business lifecycle rules, and perform other internal operations after their existing workflows and contracts are inspected.
2. ADMIN may operate across departments and operational scopes where applicable, while preserving data integrity, audit requirements, and privacy constraints.
3. Backend authorization is authoritative; Web visibility alone is insufficient.
4. ADMIN does not automatically receive customer self-service actions such as personal wishlist management or booking as a customer. Existing administrative customer-management capabilities remain subject to their separately approved scope and privacy rules.
5. Existing documentation that limits ADMIN to system administration or read-only tour counts must be reconciled with this owner decision. Do not silently retain conflicting restrictions or invent permissions, permission keys, endpoints, or schema fields. Inspect the authorization design and propose the smallest consistent change.

This owner decision is recorded as requester approval in this task. Canonical decision/role/API documentation still needs reconciliation during discovery; this task does not itself freeze a new API contract or permission-key mapping.

## 3. Scope — Included

### Phase A — Discovery only

The first phase is read-only. Trace `Web → Backend API → Authentication/Authorization → Application → Domain/Infrastructure → MongoDB Schema V2`. Record current implementation, evidence paths/classes/endpoints, authorization gaps, lifecycle/data relationships, tests and related commits. Do not modify source, API, schema, permissions, role mapping or UI in Phase A. Produce a discovery report and a proposed implementation plan with exact files, tests, dependencies, risks and genuinely unresolved decisions. The already approved ADMIN policy is not an open approval question.

### 3.1 Discovery and implementation audit

Trace the current Web-to-Backend tour flow and inventory endpoints, role policies, permission checks, domain entities/lifecycle states, Schema V2 fields, repositories, Application handlers, media integration, tests, recent commits, and Antigravity changes. Map Web page/component → service/API client → HTTP → controller → Application → Domain → repository/database. Identify ADMIN restrictions at Web, Backend, Application, Domain, and data-scope layers.

### 3.2 ADMIN internal business operations

Begin with tour management. ADMIN must be able to create, view, edit, and delete or safely retire tours according to approved lifecycle and referential-integrity rules. Include departure and media operations only where supported by the existing approved contract. Reuse `QUAN_LY_TONG` workflows and avoid duplicated business logic. Consider the approved ADMIN policy when reviewing existing `TRUONG_BAN` and `HDV` operations, but do not implement unrelated screens or invent their workflows.

### 3.3 Customer departure cards

Verify each bookable departure appears as its own journey card with correct start/end dates, price, availability, cover image, and direct navigation to the matching departure detail/booking journey. Preserve tour-level metadata separately from departure-level data and keep the approved wishlist identity/behavior.

### 3.4 Tour media

Review and complete cover image, additional image metadata, gallery order/positions, rendering, and media handling in tour create/edit flows. Use the approved media-storage contract; never store binary image data in MongoDB documents.

### 3.5 Wishlist interaction

Provide visible success feedback, clear loading, understandable errors, correct persisted state, keyboard-accessible interaction, and consistent visual feedback. Keep ADMIN internal permissions distinct from customer-personal wishlist actions.

### 3.6 Web interaction and motion

Complete agreed Web interaction/motion consistently and accessibly, prioritizing tour browsing, departure cards/detail navigation, wishlist, ADMIN tour management, and other screens already changed by Antigravity that are in the approved Web scope. Include hover, focus, press, loading, transition, and feedback states. Respect `prefers-reduced-motion`. Do not claim all platforms are covered unless verified.

## 4. Out of Scope

- Implementing `QUAN_LY_TONG` screens; its team-owned implementation remains in progress.
- Implementing unrelated `TRUONG_BAN` or `HDV` screens/workflows.
- Changing business states, schema, API contracts, permission keys, or workflows beyond this owner's decision and required technical review.
- Reworking unrelated platforms/screens outside the agreed Web scope.
- MongoDB startup, migration, seed execution, production access, deployment, or package installation.
- Modifying `07_UI_UX/REFERENCE_DESIGNS/EXISTING_PROTOTYPES/` or team-owned `QUAN_LY_TONG` implementation.
- Commit/push/merge/rebase until repository policy and the requester's per-part commit workflow are reconciled.

## 5. Actor / Role / Permission / Ownership / Scope

- `ADMIN`: internal administration and business operations available to `QUAN_LY_TONG`, `TRUONG_BAN`, and `HDV`, subject to approved lifecycle, audit, integrity, and privacy constraints.
- `KHACH_HANG`: customer-facing browsing, wishlist, and booking journey; ADMIN does not inherit customer-personal actions merely by being ADMIN.
- Backend must enforce authentication, authorization, audit, integrity, and data privacy. Do not rely on Web-only guards or permit bypass of domain validation.

## 6. Preconditions / State Transitions

- Use only approved Schema V2 fields; verify the schema's approval status.
- Validate tour/departure transitions against canonical approved sources; candidate states in MGR-02 are not automatically approved.
- Do not delete audit records or bypass booking/departure references.
- For tours with departures, bookings, or audit references, inspect and propose hard delete only if explicitly safe and approved, soft archive/retirement, or rejecting deletion while dependencies exist. Do not implement destructive semantics without recorded approval.

## 7. Required Reading

- `AGENTS.md`; `00_PROJECT_CONTROL/PROJECT_STATUS.md`; `PROJECT_OVERVIEW.md`; `SOURCE_OF_TRUTH.md`
- `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`; `10_AI_WORKFLOW/rules/GLOBAL_RULES.md`; `WEB_RULES.md`; `BACKEND_RULES.md`
- `15_MONGODB_DEMO/ADMIN/README.md`; `MANAGER/README.md`; relevant ADM/MGR specs and AI tasks
- `15_MONGODB_DEMO/01_DESIGN/ROLE_PERMISSION.md`; `COLLECTION_MODEL.md`; `TEAM_HANDOFF.md`; `COMMON/03_ROLE_PERMISSION_MATRIX.md`
- `05_API/API_MASTER_CONTRACT.md`; `13_DECISIONS/DECISION_LOG.md`; approved Schema V2; `02_ARCHITECTURE/MEDIA_STORAGE.md`
- `03_SOURCE_CODE/DPV.Web/AGENTS.md` and relevant Next.js docs under `node_modules/next/dist/docs/`
- Current Web tours/customer/admin source; `ToursController`; tour Application/Domain/Infrastructure; authorization policies and related tests.

## 8. Allowed Files / Paths

- **Discovery:** read the required documents and relevant source/tests; run read-only inspection commands. A discovery report may be provided in the handoff without changing project source.
- **Documentation:** this task, `13_DECISIONS/DECISION_LOG.md`, and canonical role/API/spec documents affected by the owner decision.
- **Implementation:** exact source and test paths must be listed in the discovery report and added here after technical review. No implementation paths are pre-approved.

## 9. Prohibited Files / Actions

- Do not modify source until discovery is complete and exact implementation paths are reviewed.
- During Phase A, do not modify any source, API, schema, permissions, role mapping, UI, or install packages; do not start a database, migrate, seed, deploy, commit or push.
- Do not reinterpret the owner decision as system-administration-only or grant ADMIN customer-personal actions.
- Do not invent permissions, permission keys, endpoints, collections, fields, enums, or business states.
- Do not modify protected UX prototypes, team-owned QUAN_LY_TONG implementation, production, DB runtime/schema/seed/migrations, or install packages.
- No deployment or Git commit/push/merge/rebase unless separately allowed by repository policy.

## 10. API / Database / UX Dependencies

- Current `ToursController` was observed to expose public read endpoints only; reconfirm during discovery.
- Inspect existing review/public-departure handlers and repositories before proposing write endpoints.
- Backend must enforce ADMIN authorization. Use approved Schema V2 and media contract; no binary data in MongoDB.
- Customer experience represents departure instances separately while preserving tour metadata and approved wishlist identity.
- UI remains keyboard-accessible and respects reduced-motion preferences.

## 11. Acceptance Criteria

1. Discovery maps Web → API → Controller → Application → Domain/repository and identifies all role gates.
2. Owner's ADMIN internal-operations policy is reconciled in the decision log and canonical role/API/security docs; permission-key/API mappings are not invented.
3. ADMIN can create/edit and safely delete/retire tours through Backend-enforced APIs and Web UI; non-authorized roles receive expected denials.
4. ADMIN's approved internal scope is considered for existing `TRUONG_BAN`/`HDV` operations without implementing unrelated screens.
5. ADMIN does not automatically receive customer-personal actions; tour/departure lifecycle validation remains enforced.
6. Safe deletion behavior for linked departures/bookings is approved and tested.
7. Each eligible customer departure has its own card with correct dates, price, availability, cover, and matching detail/booking navigation.
8. Tour create/edit supports cover and additional image metadata under the approved media contract; gallery order/positions render correctly.
9. Wishlist has visible success/loading/error states and keyboard access.
10. Agreed Web surfaces have consistent hover/focus/press/loading/feedback motion and honor reduced-motion preferences.
11. Relevant Backend tests and Web lint/build pass, or actual environment failures and test gaps are documented.
12. Final review lists changed files, test evidence, risks/approvals, and proposed per-part Conventional Commit messages. Do not claim commits unless actually made under approved policy.

## 12. Test Scenarios / Test Case IDs

Assign IDs during discovery from the existing test strategy. At minimum cover ADMIN create/edit/safe-retire allowed; role denial; QUAN_LY_TONG existing behavior; TRUONG_BAN/HDV boundaries; KHACH_HANG forbidden from admin operations; ADMIN forbidden from customer-personal operations; lifecycle validation; linked-record deletion; departure cards; wishlist success/error; media/gallery order; keyboard and reduced-motion behavior.

## 13. Commands Permitted and Expected Evidence

- Read-only Git inspection: `git status`, `git log`, `git diff`; source searches.
- After implementation approval: from `03_SOURCE_CODE/DPV.Backend`, `dotnet build DPV_BACKEND.slnx --nologo` and `dotnet test DPV_BACKEND.slnx --nologo`; from `03_SOURCE_CODE/DPV.Web`, `npm run lint` and `npm run build`.
- Record actual exit codes/results; never claim unrun checks passed.

## 14. Risks / Open Questions / Approvals

- **Owner policy:** ADMIN internal authority across `QUAN_LY_TONG`, `TRUONG_BAN`, and `HDV` is confirmed by the requester and recorded above; it excludes customer-personal actions.
- Discover current authorization implementation and permission-key mapping; reconcile canonical docs without inventing keys.
- Approve safe delete/archive semantics for tours linked to departures/bookings/audit references.
- Define exact customer/admin Web routes included in the motion acceptance scope.
- Repository policy prohibits agent commits while requester wants per-part commits; resolve through authorized policy update before committing.
- Verify Schema V2 and media fields against canonical approval status.

## 15. Handoff Report

Phase A discovery not yet completed. Owner permission policy is recorded in this task. Implementation requires completion and review of the discovery report, exact path approval, and resolution of any genuinely open lifecycle/contract decisions.
