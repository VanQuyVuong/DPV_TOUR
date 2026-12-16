# Authentication Flow — Mini Web Phase 1

**Approved business direction from owner discussion:** Email + Password first; OTP is deferred.

## Register

`Web Register Form → POST Auth API → Application Register Use Case → Password Hasher → Account Repository → main DPV TOUR account model`

Rules:
- Public registration creates only `KHACH_HANG`; server assigns the role.
- Normalize email consistently according to approved contract.
- Validate password according to approved policy.
- Hash password using a suitable adaptive password hashing implementation; never store or log plaintext.
- Do not create a privileged account through public registration.
- Do not claim email is verified when no verification was performed.
- If registration needs both account and customer-profile writes, define consistency/compensation only after confirming the approved data model and transaction policy.

## Login

`Web Login Form → POST Auth API → Application Login Use Case → Account Repository → Verify Password Hash → Account Status/Role Check → Issue Access JWT`

Rules:
- Email + Password.
- Return generic invalid-credential errors to reduce account enumeration.
- Check account status and authorization data from the main model.
- Do not accept role claims from the client.
- Use short-lived access JWT only if the token design is approved.
- Refresh token/session persistence is out of phase 1 unless explicitly approved.

## Current user

`Protected Web Request → Bearer JWT middleware → Authorization → GET current-user use case → reload allowed account/profile data → response contract`

Do not trust a client-supplied account ID for `/me`. Determine identity from validated claims and use the agreed account key mapping.

## Logout

If phase 1 uses stateless access JWT only, document the exact logout semantics (client token disposal vs server revocation) before implementation. Do not invent refresh-session collection or revoke persistence without an approved design.

## Endpoint candidates (not frozen)

- `POST /api/v1/auth/register`
- `POST /api/v1/auth/login`
- `GET /api/v1/auth/me`

These are proposed routes only. Freeze them in `05_API/API_MASTER_CONTRACT.md` before FE/BE integration.

## Database boundary

Use only the approved main DPV TOUR account/role/profile model. The candidate schema currently references `TAI_KHOAN`, `VAI_TRO`, `QUYEN`, `TAI_KHOAN_VAI_TRO`, `VAI_TRO_QUYEN` and `KHACH_HANG`; confirm the final schema status first. Never use POC `accounts` or run POC scripts.
