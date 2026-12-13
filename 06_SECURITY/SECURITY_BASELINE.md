# Security Baseline

This is a baseline checklist, not a completed security assessment.

## Identity and sessions

- Store passwords using a modern adaptive password hashing function; never plaintext or reversible encryption.
- Define password reset, email/phone verification, lockout and session revocation policies.
- Use short-lived access tokens; if refresh tokens are used, rotate and revoke securely.
- Require MFA for privileged/admin accounts where feasible and agreed.

## Authorization

- Enforce least privilege at API/use-case layer.
- Check role + permission + ownership + department/resource scope + state.
- Prevent IDOR/BOLA by testing access to another user's IDs.
- Do not rely on frontend route guards or hidden buttons.

## Application and infrastructure

- HTTPS, secure headers, strict CORS allowlist, CSRF strategy for cookie auth.
- Validate input, encode output, use parameterized queries/driver APIs.
- Rate limit login, OTP, password reset, search, booking, upload and public endpoints.
- Protect uploads, webhooks, payment callbacks and file downloads.
- Secrets management, dependency scanning, backups encrypted at rest and in transit.
- Logs avoid credentials, tokens, OTP, payment secrets and unnecessary PII.
