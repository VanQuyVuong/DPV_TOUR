@echo off
setlocal
cd /d "%~dp0"
echo This script creates/updates ONLY DPV_TourDuLich_Mongo_SCHEMA_TEST.
echo It does not target DPV_TourDuLich or DPV_TourDuLich_Mongo.
pause
mongosh "mongodb://127.0.0.1:27017" --file ".\01_init_test_database.js"
if errorlevel 1 exit /b 1
mongosh "mongodb://127.0.0.1:27017" --file ".\02_verify_test_database.js"
if errorlevel 1 exit /b 1
mongosh "mongodb://127.0.0.1:27017" --file ".\03_validator_smoke_tests.js"
if errorlevel 1 exit /b 1
echo Candidate test run completed.
pause
