# Environment Strategy

| Environment | Purpose | Data | Access |
|---|---|---|---|
| Local | Developer work | Synthetic/local | Individual |
| Shared Dev | Integration | Synthetic | Team |
| Test/QA | Automated/manual testing | Synthetic | Team |
| Staging/UAT | Release rehearsal/customer acceptance | Sanitized/synthetic | Authorized team/customer |
| Production | Live operations | Real customer data | Restricted operators |

Never point local app to production by default. Use separate DB, storage bucket, credentials and payment sandbox/live keys per environment. No secret in Git.
