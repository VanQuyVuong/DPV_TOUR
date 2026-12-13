# API Security Checklist

- [ ] Authentication required or explicitly public.
- [ ] Permission checked server-side.
- [ ] Ownership and department/tenant scope checked.
- [ ] Input validated and normalized.
- [ ] State transition checked on server.
- [ ] Sensitive fields excluded from response.
- [ ] Rate limit configured where needed.
- [ ] Idempotency/concurrency addressed for money/capacity.
- [ ] Audit event recorded where required.
- [ ] Error does not leak internals.
- [ ] API tests cover anonymous, wrong role, cross-owner and cross-department cases.
