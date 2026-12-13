# Database — MongoDB Redesign Workspace

**Status:** REDESIGN REQUIRED / NO APPROVED BUSINESS SCHEMA.

This directory is the active place for the new MongoDB design. Old 44-collection and 50/56-table artifacts are retained only under `99_ARCHIVE/legacy-database/` for reference. Do not execute those scripts as the new database initializer.

## Required order

1. Approve business requirements and use cases.
2. Identify aggregates, ownership, state, lifecycle and query patterns.
3. Decide embed/reference boundaries and consistency requirements.
4. Draft collection model and data dictionary.
5. Define BSON types, validators, indexes and uniqueness constraints.
6. Create isolated test database and test scripts.
7. Verify constraints, transactions, concurrency, backup/restore.
8. Obtain owner approval before production schema use.
