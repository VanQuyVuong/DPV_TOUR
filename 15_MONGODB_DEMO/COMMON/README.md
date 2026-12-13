# COMMON — shared identity and security data

Collections created by `scripts/01_init_demo.js`:

- `roles`: role catalogue.
- `accounts`: normalized email, status, role codes.
- `email_otp_challenges`: OTP hash, purpose, expiry, attempts and consumption state.
- `refresh_sessions`: refresh-token hash, token family, expiry and revocation state.
- `audit_logs`: security and administrative audit events.

OTP and refresh-token plaintext must never be persisted. Email sending, OTP verification, JWT signing and cookie handling belong to ASP.NET Core, not MongoDB scripts.
