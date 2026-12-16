# Main MongoDB Model Mapping — Mini Web

**This file does not define a new database schema.** It records how Mini Web features must map to the approved DPV TOUR data model.

## Source of truth

Use `04_DATABASE/` domain model, data dictionary, schema, indexes, validators and migrations only when their status is approved. Check `00_PROJECT_CONTROL/PROJECT_STATUS.md`, `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md` and `13_DECISIONS/DECISION_LOG.md`.

The current `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` is a candidate artifact in the repository snapshot; project status says MongoDB design has not yet been approved/initialized. Do not execute it or claim it is production-ready.

## Candidate collection references to verify

The candidate schema contains the following relevant names. They are references for analysis only until approved:

| Concern | Candidate main collection(s) | Notes |
|---|---|---|
| Account identity | `TAI_KHOAN` | Candidate includes `password_hash`; verify final fields and lifecycle |
| Roles | `VAI_TRO` | Role catalogue |
| Permissions | `QUYEN` | Permission catalogue |
| Account-role assignment | `TAI_KHOAN_VAI_TRO` | Reference to account and role |
| Role-permission assignment | `VAI_TRO_QUYEN` | Reference to role and permission |
| Staff profile | `HO_SO_NHAN_SU` | Not assumed needed for Mini Web |
| Customer profile | `KHACH_HANG` | Candidate links to `TAI_KHOAN` |
| Departments | `BAN` | Confirm mapping and whether Mini Web manager scope includes this |
| Tours | `TOUR` | Confirm lifecycle and visibility rules |
| Departures | `DOT_KHOI_HANH` | Confirm capacity/state rules |
| Booking | `BOOKING` | Confirm ownership, snapshot, capacity and status rules |
| Audit | `NHAT_KY_HE_THONG` | Confirm event contract and access rules |

Do not assume these candidate collection names/fields are approved until DB design approval is recorded.

## Required mapping for every Function SPEC

| Item | Required detail |
|---|---|
| Read collections | exact approved collection names |
| Write collections | exact approved collection names |
| Fields | exact field names, BSON types, required/optional, null policy |
| References | referenced collection + key + existence check |
| Indexes | exact approved index and query it supports |
| Validators | constraints enforced by MongoDB and Application |
| Query pattern | filter, sort, pagination, projection |
| Consistency | single-document atomic update or approved transaction boundary |
| Security | role, ownership, department scope, sensitive fields |
| Test evidence | valid/invalid document and query behavior |

## Prohibited

- Do not use `accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions` from the old POC as the Mini Web data model.
- Do not create a parallel collection set.
- Do not create/alter indexes, validators or documents without an approved DB task.
- Do not run `15_MONGODB_DEMO/scripts/*.js`.
