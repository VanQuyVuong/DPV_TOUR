# DPV TOUR Mini Web — Team Handoff

## Project intent

Mini Web is a reduced functional slice of the original DPV TOUR repository. It is not a separate demo application or database.

## Stack and integration

- Web: Next.js + React + TypeScript at `03_SOURCE_CODE/DPV.Web/`.
- Backend: ASP.NET Core .NET 10 Modular Monolith at `03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`.
- Database: MongoDB using the approved DPV TOUR main data model. Current schema candidate/DB status must be checked before any DB work.
- Only Web → Backend HTTP → Infrastructure → MongoDB. Web never connects directly to MongoDB.

## Mini Web roles and functions

Roles: ADMIN, QUAN_LY_TONG, KHACH_HANG.
Functions: ADM-01..ADM-05, MGR-01..MGR-03, CUS-01..CUS-05. See `01_DESIGN/DEMO_SCOPE.md`.

## Authentication phase 1

Email + Password; public registration assigns KHACH_HANG server-side; no OTP, refresh token or password reset in phase 1 unless separately approved; never fake email verification.

## Mandatory reading

1. `README.md`
2. `00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md`
3. `01_DESIGN/`
4. `COMMON/`
5. Root `AGENTS.md`, project status/source of truth, platform rules, ADRs and approved business/API/DB docs.

## No-go actions without approval

No independent DB/schema/collections, no POC scripts or seed, no migration, no production DB connection, no package installation, no schema/API/role changes, no merge or remote push. Follow root Git rules.

## Current status

Blueprint/common contracts have been aligned to the intended architecture. Individual function SPEC/AI_TASK pairs still require revalidation/rewrite according to `FUNCTION_DOCS_REBUILD_PLAN.md`; do not treat their former POC-specific details as approved.
