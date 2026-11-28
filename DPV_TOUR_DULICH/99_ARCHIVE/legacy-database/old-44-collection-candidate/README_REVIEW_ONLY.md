# DPV MongoDB 44-collection candidate — isolated review copy

**Status: CANDIDATE, not FINAL.** This copy was patched after static review on 18/11/2026.

## Safety
- The scripts target only `DPV_TourDuLich_Mongo_SCHEMA_TEST`.
- They do not target the existing `DPV_TourDuLich` or `DPV_TourDuLich_Mongo` databases.
- No database/collection drop or existing-data migration is performed.
- Do not edit the DB name to point at an existing user database until the read-only inspection, backup and approval gates are complete.

## Files
- `01_init_test_database.js`: creates 44 candidate collections, validators, 70 indexes and six role seeds in the isolated test database.
- `02_verify_test_database.js`: checks exact collection set, validator settings, index names/uniqueness and role seeds.
- `03_validator_smoke_tests.js`: tests critical validator cases and unique email index using disposable fixtures; removes successful fixtures.
- `04_sql_to_mongodb_field_mapping_REVIEWED.csv`: 432 SQL columns with full nested paths and SQL type/nullability/default metadata.
- `05_MONGODB_DATA_DICTIONARY_CANDIDATE.md`: field dictionary derived from candidate schemas.
- `06_RELATIONSHIPS_AND_EMBEDDING_CANDIDATE.md`: aggregate boundaries and reference rules.
- `07_READINESS_AND_REMEDIATION.md`: audit findings and acceptance gates.

## Run on Windows (test database only)
1. Confirm MongoDB service is running.
2. Open PowerShell in this folder.
3. Run `mongosh --version`.
4. Run `mongosh "mongodb://127.0.0.1:27017" --file ".\01_init_test_database.js"`.
5. Run `mongosh "mongodb://127.0.0.1:27017" --file ".\02_verify_test_database.js"`.
6. Run `mongosh "mongodb://127.0.0.1:27017" --file ".\03_validator_smoke_tests.js"`.

Or double-click `run_test_database.bat`; it pauses before running.

## Important unresolved decisions
- Seed the six SQL `LOAI_TOUR` rows or leave `tourTypes` empty until explicit approval. Current candidate intentionally leaves it empty.
- Decide whether all SQL VARCHAR lengths and DECIMAL precision/scale must be enforced at MongoDB validator level.
- Confirm date-only BSON representation and UTC conversion.
- Confirm current Compass database identity before any integration.
