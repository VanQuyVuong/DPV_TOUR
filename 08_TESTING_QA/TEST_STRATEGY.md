# DPV Test Strategy

## Test levels

1. Unit: business rules, validators, state transitions, permission policies.
2. Integration: MongoDB repositories, validators, indexes, transaction behavior, external adapters.
3. API: contract, auth, authorization, validation, errors, pagination, rate limits.
4. Concurrency: booking capacity, duplicate callbacks, idempotency, simultaneous updates.
5. UI: role-based screens, validation, loading/empty/error/success states.
6. E2E: end-to-end business journeys across API and client.
7. Security: BOLA/IDOR, privilege escalation, token lifecycle, upload/webhook abuse, injection, data leakage.
8. Performance/reliability: representative load, timeout, retry, backup/restore and failure handling.

## Minimum feature coverage

- Positive path and alternate path.
- Missing/invalid input and boundary values.
- Anonymous and wrong-role user.
- Cross-owner and cross-department access.
- Invalid state transition.
- Duplicate/retry/idempotency.
- Concurrency when capacity, money or state is affected.
- UI loading/empty/error/success.
- Evidence and defect links.

Never test against production. Use isolated test database and synthetic data. Transaction tests require replica set/sharded topology. Test cleanup must target only data created by that test run.
