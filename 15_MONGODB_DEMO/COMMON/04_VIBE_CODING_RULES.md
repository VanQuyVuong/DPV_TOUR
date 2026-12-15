# AI Implementation Rules — DPV TOUR Mini Web

## Before work
1. Read root `AGENTS.md`, `PROJECT_STATUS.md`, `SOURCE_OF_TRUTH.md`, relevant ADRs and platform rules.
2. Read `00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md` and the exact approved Function SPEC/AI_TASK.
3. Inspect actual source files, project references, API contracts, database documents and tests on the current branch.
4. Check branch, `git status`, diff and user changes.
5. Produce a REUSE / MODIFY / CREATE / BLOCKED file plan with exact paths before coding.

## Architecture rules
- Reuse existing solution/projects/modules; do not create parallel app/solution.
- Backend: Domain → Application → Infrastructure → API; preserve project reference boundaries in root `AGENTS.md`.
- Web calls Backend only through HTTP shared API client; never MongoDB directly.
- Keep controllers thin; business logic in Application/Domain.
- Keep MongoDB Driver and BSON documents in Infrastructure.
- API Request/Response contracts remain in `DPV_BACKEND/Contracts/<Module>/`, not Application.
- Web routes in `app/`; feature UI/hooks/services/types in `features/<feature>/`; shared HTTP client in `lib/api/`.

## Data and contract rules
- Use only approved main DPV TOUR database design.
- Never use POC collections/scripts/data for Mini Web.
- Never invent collection, field, enum, role, permission, endpoint, DTO, error code or state.
- If a required decision is missing, stop the dependent work and report it.
- No database script, seed, migration or live DB mutation without explicit task approval.

## Change and Git safety
- Do not overwrite/delete unrelated user changes.
- No package install, schema change, branch merge or remote push without approval where required by root rules.
- Build/lint/test before a commit; separate independent work into separate Conventional Commits.
- Do not claim test pass unless command was actually run.

## Required report
- Files read and source-of-truth evidence.
- Files reused/modified/created and why.
- API ↔ FE ↔ BE ↔ DB mapping.
- Authorization/ownership checks.
- Build/test commands and actual output.
- Remaining blockers and decisions requiring owner approval.
