# INTEGRATION & TEST MATRIX — DEMO

## End-to-end flows
### Flow 1 — Customer registration and login
Customer register → OTP challenge created → verify email → account ACTIVE → request login OTP → verify login OTP → access JWT + refresh cookie → GET /auth/me → refresh rotation → logout/revoke.

### Flow 2 — Manager creates a tour and departure
Manager authenticated → create/update department as allowed → create tour under a valid department → set tour PUBLISHED only through permitted manager flow in demo → create departure referencing that tour → customer can discover only public tour and available departure.

Note: the current tour enum is DRAFT/PUBLISHED/INACTIVE; departure enum is OPEN/FULL/CANCELLED/COMPLETED. Do not import the full-system approval lifecycle into this demo.

### Flow 3 — Customer books a departure
Customer authenticated → choose departure → backend validates availability according to implemented capacity rule → create booking with customer identity from token → customer lists own bookings. The current script has no booked-seat counter or payment collection; do not claim capacity reservation/payment is implemented unless backend adds an approved design.

### Flow 4 — Admin security oversight
Admin authenticated → view accounts/role catalogue/audit events/admin profile → sensitive account/role operation validated by backend → audit event written. Role assignments limited to three seeded role codes.

## Required negative tests
- No token / invalid token / expired token.
- Authenticated user with wrong role.
- Customer changes account/profile/booking ID to another user's ID.
- Manager tries admin account/role endpoint.
- Customer attempts to register as ADMIN or QUAN_LY_TONG.
- Disabled/locked account attempts login.
- OTP wrong, expired, consumed, too many attempts, resend too early.
- Refresh token reuse after rotation; revoked/expired token.
- Duplicate email, duplicate role code, duplicate profile per account.
- Reference ObjectId does not exist.
- Tour/departure status does not allow public display or booking.
- Duplicate booking request / concurrent capacity contention if capacity reservation is implemented.
- Audit read denied to non-admin.

## Definition of Done
- Business flow matches Function Spec.
- Role + ownership enforced in backend.
- API matches approved contract; client does not rely on mock response.
- MongoDB access uses exact demo database/collections.
- Validation, errors, loading, empty and success states are handled.
- Unit/integration tests run; commands/results recorded.
- No unrelated file changed and no existing information removed.
