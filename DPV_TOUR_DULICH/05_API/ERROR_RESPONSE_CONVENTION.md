# Error Response Convention — Proposal

Standardize a stable machine-readable error code, safe user-facing message, optional field errors, trace/correlation ID and timestamp. Never expose stack traces, database errors, secrets or internal paths to clients.

Illustrative shape only (not frozen):

```json
{
  "type": "about:blank",
  "title": "Validation failed",
  "status": 400,
  "code": "VALIDATION_ERROR",
  "traceId": "server-generated-id",
  "errors": { "field": ["Reason"] }
}
```

Choose RFC 9457 Problem Details or a compatible project-specific convention through ADR; do not mix formats per controller.
