# Database Migration Policy

- Distinguish schema initialization, index/validator changes, seed data and business data migration.
- Every migration has ID, source/target version, preconditions, backup checkpoint, dry-run, idempotency, expected counts, validation, rollback/compensation and owner approval.
- Never put `dropDatabase`, broad `drop`, `deleteMany({})` or truncate operations in routine init scripts.
- Production migration requires approved change window, backup verification, reviewer and operator.
- Legacy MySQL SQL file includes destructive database commands; keep read-only and never execute against a live environment.
