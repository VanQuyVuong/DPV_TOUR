# Authentication & Security Rules — Mini Web

## Phase 1 decisions

- Email + Password.
- Public registration creates only `KHACH_HANG`.
- No OTP in phase 1.
- No refresh token/session implementation in phase 1 unless separately approved.
- No forgot/reset password in phase 1 unless separately approved.
- Do not fake email verification.
- Login may be allowed for unverified email according to the agreed business direction; the persistence field/status must match approved main schema.

## Implementation controls

- Adaptive password hash; no plaintext storage/logging.
- JWT signing key from environment/secret store, never source control.
- Validate token issuer, audience, signature, expiry and allowed algorithms.
- Backend enforces role/permission, ownership and manager data scope.
- No privileged role selection in public payload.
- Generic authentication failure response; rate limiting and lockout policy require security decision.
- Never expose password hash, tokens, secrets or unnecessary PII in API responses/logs.
- CORS allowlist and token storage/CSRF policy must be documented before FE integration.

No collection or security flow from the former POC may be copied without approval.
