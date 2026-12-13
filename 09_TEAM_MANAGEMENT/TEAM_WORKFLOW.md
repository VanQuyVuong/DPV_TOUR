# Team Engineering Workflow

## Roles (one person may wear multiple hats)

Product Owner/customer representative, Project Lead, BA, UX/UI, Backend, Web, Mobile, Desktop, QA, DevOps, Reviewer. Each task has one accountable assignee and a reviewer; do not leave ownership ambiguous.

## Task flow

`BACKLOG → READY → IN_PROGRESS → IN_REVIEW → TESTING → DONE`

Other states: `BLOCKED`, `CANCELLED`. Move to READY only when scope, dependencies and acceptance criteria are clear.

## Rules

- One task = one clear outcome; split large cross-platform work into linked tasks.
- Do not assign two agents to edit the same files concurrently without coordination.
- PR review checks business behavior, permissions, API/data compatibility, tests and docs.
- Blocked tasks record blocker, owner and next action.
- DONE requires DoD and evidence; merge alone is not completion.
