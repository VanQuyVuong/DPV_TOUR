# Test Data Policy

- Use synthetic users and records with explicit role/scope.
- Never copy production PII into development/test without approved sanitization and lawful basis.
- Create at least two owners and two departments when testing isolation.
- Use deterministic IDs or run prefixes for cleanup.
- Tests clean only their own records; no blanket delete/drop on shared environments.
- Do not put credentials in test fixtures or source control.
