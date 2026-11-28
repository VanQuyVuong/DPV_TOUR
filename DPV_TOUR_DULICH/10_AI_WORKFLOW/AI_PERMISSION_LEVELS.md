# AI Permission Levels

| Level | Permission | Default |
|---|---|---|
| L0 | Read-only analysis | Allowed |
| L1 | Create report/proposal in docs task scope | Allowed with Task |
| L2 | Edit explicitly allowed files | Requires Task scope |
| L3 | Run build/test/lint in local or isolated test env | Requires Task permission; no prod |
| L4 | Commit/push/merge/release | Human explicit approval and repository policy |
| L5 | Destructive migration, production deploy, data deletion, secret rotation | Human operator approval, change plan and rollback; never autonomous |

Tool-specific auto-approval settings do not override this policy.
