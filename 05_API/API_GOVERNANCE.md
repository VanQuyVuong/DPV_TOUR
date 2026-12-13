# API Governance

- Contract-first: API contract is agreed before multiple clients integrate.
- Use `/api/v1` versioning convention only after approval; don't assume final route names.
- HTTP semantics: GET read; POST create/command; PUT replace; PATCH partial update; DELETE remove/deactivate per documented business policy.
- Separate request/response DTO from persistence document.
- Standardize validation errors, error codes, pagination, sorting, filtering, correlation ID and timestamps.
- Document auth scheme, permissions, ownership/scope, rate limit, idempotency and audit behavior per endpoint.
- Breaking changes require version/deprecation plan and client compatibility strategy.
