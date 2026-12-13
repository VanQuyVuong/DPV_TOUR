// Verify only the isolated DPV_MongoDB_Demo database.
'use strict';
const DB_NAME = 'DPV_MongoDB_Demo';
const demoDb = db.getSiblingDB(DB_NAME);
const expected = ['roles','accounts','email_otp_challenges','refresh_sessions','audit_logs','admin_profiles','departments','tours','departures','customer_profiles','bookings'];
const actual = demoDb.getCollectionNames();
const missing = expected.filter(name => !actual.includes(name));
print('Database: ' + DB_NAME);
print('Expected collections: ' + expected.length);
print('Actual collections: ' + actual.length);
print('Missing: ' + (missing.length ? missing.join(', ') : 'none'));
print('Demo roles: ' + demoDb.roles.find({}, { _id: 0, code: 1, name: 1 }).toArray().map(x => x.code).join(', '));
if (missing.length) throw new Error('Demo verification failed');
print('SUCCESS: demo collections and role seeds verified.');
