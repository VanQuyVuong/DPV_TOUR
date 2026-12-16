# Main Data & Contract Rules — Mini Web

This document replaces the former POC-specific data contract for Mini Web.

- Mini Web uses the DPV TOUR main data model after approval.
- No independent demo database, collection set, seed or init script.
- Do not run `15_MONGODB_DEMO/scripts/01_init_demo.js` or `02_verify_demo.js`.
- Do not use POC collections such as `accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions`.
- Current 56-collection schema file is candidate until project DB approval is recorded; do not execute it.
- Every feature must cite exact approved collection/field/index/validator references.
- Missing or conflicting DB design = BLOCKED, propose a decision, wait for approval.
- Test fixtures belong only to approved automated test infrastructure and must never be seeded into the Mini Web runtime database.
