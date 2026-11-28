# DPV MongoDB — Readiness & Remediation Report

**Audit date:** 18/11/2026  \  **Source:** uploaded project ZIP, SQL schema, 44-collection candidate bundle, 50-collection schema file, business specs and Technical Blueprint.

## 1. Current conclusion

**Database is NOT accepted as final. Do not run any bootstrap against the existing Compass database until its exact name and structure are captured read-only.**

The 44-collection model is the current review baseline because the project root README and 18/11 candidate bundle target `DPV_TourDuLich_Mongo`; it maps all 56 SQL tables into 44 collections and uses 12 embedded child tables. The older 50-collection file targets `DPV_TourDuLich` and embeds only six child tables. This is a model choice, not a verified runtime result.

## 2. Static checks completed

- Uploaded source ZIP integrity: 2,470 entries; ZIP test returned no corrupt member.
- SQL source: 56 `CREATE TABLE` blocks; 432 mapped column definitions in candidate mapping CSV.
- 44 candidate: 44 schema definitions, 70 declared indexes (30 unique), 12 embedded SQL child tables, six role seeds.
- Node.js syntax check passed for 44 candidate init/verify scripts (syntax only; no MongoDB runtime).
- No `dropDatabase()`, `drop()`, `deleteMany()` or destructive rewrite found in the 44 candidate init script.
- MongoDB runtime execution was not performed in this environment; `mongosh`/`mongod` are not available in this audit container.

## 3. Defects found and patched in isolated review copy

1. `scheduleChangeRequests.responses` `$expr` checks uniqueness of `bookingId`, and SQL `PHAN_HOI_THAY_DOI.booking_id` is NOT NULL, but the original 44 candidate nested schema did not declare `bookingId`. The review copy now requires it as ObjectId.
2. The original `tours` validator allowed nullable `maxGroupSize` but compared `minGroupSize <= maxGroupSize` unconditionally. The review copy permits null/missing maximum and checks the comparison only when a maximum is supplied.
3. Original field mapping incorrectly mapped embedded child-table `id` values to the parent document `_id`. The review CSV now maps child IDs to nested paths such as `bookings.passengers._id` and `departures.itinerary._id`.
4. Original mapping mislabeled `PHAN_HOI_THAY_DOI.booking_id` as a parent reference omitted by nesting. It is a cross-reference to a separate Booking and must remain as `responses.bookingId`; the review copy corrects this.
5. Original verify script checked index names but not whether each index was unique as designed, and did not detect unexpected extra collections. The review verifier now checks exact collection set, validator presence/action/level, index names and uniqueness flags.

## 4. Remaining design gaps / decisions

- SQL `VARCHAR(n)` lengths are not enforced by the generated JSON Schema; add maxLength rules after field-level review.
- Decimal precision/scale from MySQL `DECIMAL(p,s)` is not fully carried into validators/API rounding rules.
- Date-only fields (for example birth dates) need a calendar-date policy distinct from UTC instants.
- `TOUR_TYPE` seed decision is unresolved: SQL includes six `LOAI_TOUR` rows, but the 44 candidate intentionally leaves `tourTypes` empty based on an earlier instruction to await catalog approval. Do not seed until owner confirms.
- Existing mapping CSV did not use fully qualified nested paths; corrected review CSV is included, but every path still requires review against API usage.
- No SQL-to-MongoDB data migration script is included or tested. The candidate creates structure only.
- ObjectId replacement for SQL numeric IDs requires an explicit migration strategy if existing SQL data must be imported.
- `additionalProperties: true` allows unknown fields; decide whether typo-resistant strict schemas are required per collection.
- Embedded array growth and document-size limits need application-level caps/monitoring.
- Unique index creation against a populated database can fail if duplicates already exist; inspect and resolve duplicates in a test copy first.

## 5. Runtime acceptance still required

- [ ] Identify actual Compass database name, collections, documents, indexes and validators using read-only inspection.
- [ ] Run corrected init only against `DPV_TourDuLich_Mongo_SCHEMA_TEST`.
- [ ] Run corrected verify script and save output.
- [ ] Run validator smoke tests (valid and invalid documents) and save output.
- [ ] Test every unique index with duplicate fixtures in the test DB.
- [ ] Test ObjectId references and nested array update paths in Backend integration tests.
- [ ] Test booking capacity under concurrent requests; no overbooking.
- [ ] Test payment callback idempotency and amount/currency/signature verification.
- [ ] Test multi-document transactions on a replica set.
- [ ] Perform backup/restore into a separate database and compare counts/indexes.
- [ ] Owner approves database name, embedding decisions, seed data and Data Dictionary.

## 6. Isolated test candidate

`DPV.Analysis/DPV_MongoDB_CANDIDATE_REVIEW_ONLY/` contains scripts hard-coded to `DPV_TourDuLich_Mongo_SCHEMA_TEST`. They are not pointed at the existing user database. Running them creates/updates only the named test database; it does not migrate existing user data.
