# FE–BE–MongoDB Integration & Test Rules

## Required request path

`Browser UI → feature hook/component → feature service → shared API client → ASP.NET Core Controller → Application Handler → Infrastructure Repository → approved DPV TOUR MongoDB model`

Response follows the reverse path. No frontend-to-database connection.

## Per-function integration contract

Every Function SPEC must include:

| Contract item | Required content |
|---|---|
| UI action | user action and visible state |
| FE location | exact route/component/hook/service/type file |
| HTTP | method, versioned path, auth headers |
| Request | exact JSON/query/path schema and validation |
| Backend | controller, command/query, handler, validator |
| Authorization | role, permission, ownership, data scope |
| Database | approved collection, fields, BSON types, indexes |
| Response | JSON shape, HTTP status, error codes |
| UI behavior | loading, empty, success, validation, server error |
| Tests | unit, integration, negative security, E2E |

## Test layers

- Domain/Application unit tests: business invariants and validation.
- API integration tests: real HTTP pipeline, auth, authorization, serialization.
- Persistence integration tests: MongoDB mapping/query/validator behavior against an approved isolated test instance only.
- Web tests: service contract, component states, route access.
- E2E: complete browser → API → test DB path for each approved vertical slice.

Do not use runtime Mini Web data as test fixtures. Do not connect tests to production or a user's live database.

## Minimum negative tests

- Missing/invalid/expired JWT.
- Wrong role/permission.
- Customer attempts to read/update another customer's resource.
- Manager attempts data outside authorized scope.
- Public registration attempts privileged role assignment.
- Duplicate unique business key.
- Invalid BSON type / missing required field.
- Invalid state transition.
- Duplicate request/idempotency and concurrent write where applicable.

## Evidence

Record command, environment, test count, pass/fail and artifact. Do not report E2E/database integration as complete if only mocked repositories were used.
