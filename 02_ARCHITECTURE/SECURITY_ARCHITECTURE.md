# Security Architecture — Baseline Proposal

- HTTPS everywhere; secrets qua environment/secret manager, không commit.
- Authentication xác minh danh tính; Authorization quyết định hành động và phạm vi dữ liệu.
- RBAC kết hợp permission, ownership và department/resource scope.
- Admin nên có MFA; access token ngắn hạn; refresh token rotation/revocation nếu dùng refresh flow.
- Cookie-based auth cần CSRF strategy; CORS chỉ allowlist origin cần thiết.
- Rate limiting theo endpoint/identity/IP và lớp edge; 429/Retry-After khi phù hợp.
- Validate input server-side; output encoding; upload validation; secure headers.
- Payment callback verify signature, amount, currency, provider transaction, idempotency.
- Audit log cho hành động nhạy cảm; không log secret/OTP/token hoặc PII không cần thiết.
- Dependency scanning, code review, SAST/DAST và security test trước release.
