// DPV TourDuLich MongoDB mini demo — safe, isolated bootstrap.
// Target DB: DPV_MongoDB_Demo. This script never drops a database or collection.
'use strict';

const DB_NAME = 'DPV_MongoDB_Demo';
const demoDb = db.getSiblingDB(DB_NAME);

const definitions = [
  ['roles', { $jsonSchema: { bsonType: 'object', required: ['code','name'], properties: {
    _id: { bsonType: 'objectId' }, code: { bsonType: 'string' }, name: { bsonType: 'string' }, description: { bsonType: ['string','null'] }, created_at: { bsonType: 'date' }
  }, additionalProperties: true } }],
  ['accounts', { $jsonSchema: { bsonType: 'object', required: ['email','status','role_codes','created_at'], properties: {
    _id: { bsonType: 'objectId' }, email: { bsonType: 'string' }, status: { enum: ['PENDING_EMAIL','ACTIVE','LOCKED','DISABLED'] }, role_codes: { bsonType: 'array', items: { enum: ['ADMIN','QUAN_LY_TONG','KHACH_HANG'] } }, email_verified_at: { bsonType: ['date','null'] }, created_at: { bsonType: 'date' }, updated_at: { bsonType: 'date' }
  }, additionalProperties: true } }],
  ['email_otp_challenges', { $jsonSchema: { bsonType: 'object', required: ['email','purpose','otp_hash','expires_at','attempts','created_at'], properties: {
    _id: { bsonType: 'objectId' }, account_id: { bsonType: ['objectId','null'] }, email: { bsonType: 'string' }, purpose: { enum: ['REGISTER_VERIFY','LOGIN'] }, otp_hash: { bsonType: 'string' }, expires_at: { bsonType: 'date' }, consumed_at: { bsonType: ['date','null'] }, attempts: { bsonType: ['int','long'], minimum: 0 }, created_at: { bsonType: 'date' }
  }, additionalProperties: true } }],
  ['refresh_sessions', { $jsonSchema: { bsonType: 'object', required: ['account_id','token_hash','family_id','expires_at','created_at'], properties: {
    _id: { bsonType: 'objectId' }, account_id: { bsonType: 'objectId' }, token_hash: { bsonType: 'string' }, family_id: { bsonType: 'string' }, expires_at: { bsonType: 'date' }, revoked_at: { bsonType: ['date','null'] }, replaced_by_session_id: { bsonType: ['objectId','null'] }, created_at: { bsonType: 'date' }
  }, additionalProperties: true } }],
  ['audit_logs', { $jsonSchema: { bsonType: 'object', required: ['event','created_at'], properties: {
    _id: { bsonType: 'objectId' }, actor_account_id: { bsonType: ['objectId','null'] }, event: { bsonType: 'string' }, target_type: { bsonType: ['string','null'] }, target_id: { bsonType: ['objectId','null'] }, ip_address: { bsonType: ['string','null'] }, created_at: { bsonType: 'date' }
  }, additionalProperties: true } }],
  ['admin_profiles', { $jsonSchema: { bsonType: 'object', required: ['account_id','display_name'], properties: { _id: { bsonType: 'objectId' }, account_id: { bsonType: 'objectId' }, display_name: { bsonType: 'string' } }, additionalProperties: true } }],
  ['departments', { $jsonSchema: { bsonType: 'object', required: ['code','name','status'], properties: { _id: { bsonType: 'objectId' }, code: { bsonType: 'string' }, name: { bsonType: 'string' }, manager_account_id: { bsonType: ['objectId','null'] }, status: { enum: ['ACTIVE','INACTIVE'] } }, additionalProperties: true } }],
  ['tours', { $jsonSchema: { bsonType: 'object', required: ['code','name','department_id','status'], properties: { _id: { bsonType: 'objectId' }, code: { bsonType: 'string' }, name: { bsonType: 'string' }, department_id: { bsonType: 'objectId' }, status: { enum: ['DRAFT','PUBLISHED','INACTIVE'] } }, additionalProperties: true } }],
  ['departures', { $jsonSchema: { bsonType: 'object', required: ['tour_id','start_date','capacity','status'], properties: { _id: { bsonType: 'objectId' }, tour_id: { bsonType: 'objectId' }, start_date: { bsonType: 'date' }, capacity: { bsonType: ['int','long'], minimum: 1 }, status: { enum: ['OPEN','FULL','CANCELLED','COMPLETED'] } }, additionalProperties: true } }],
  ['customer_profiles', { $jsonSchema: { bsonType: 'object', required: ['account_id','full_name'], properties: { _id: { bsonType: 'objectId' }, account_id: { bsonType: 'objectId' }, full_name: { bsonType: 'string' }, phone: { bsonType: ['string','null'] } }, additionalProperties: true } }],
  ['bookings', { $jsonSchema: { bsonType: 'object', required: ['code','customer_id','departure_id','status','created_at'], properties: { _id: { bsonType: 'objectId' }, code: { bsonType: 'string' }, customer_id: { bsonType: 'objectId' }, departure_id: { bsonType: 'objectId' }, status: { enum: ['PENDING','CONFIRMED','CANCELLED'] }, created_at: { bsonType: 'date' } }, additionalProperties: true } }]
];

let created = 0;
let updated = 0;
for (const [name, validator] of definitions) {
  const exists = demoDb.getCollectionInfos({ name }).length > 0;
  if (!exists) {
    demoDb.createCollection(name, { validator, validationLevel: 'strict', validationAction: 'error' });
    created++;
    print('[CREATED] ' + name);
  } else {
    demoDb.runCommand({ collMod: name, validator, validationLevel: 'strict', validationAction: 'error' });
    updated++;
    print('[VALIDATOR UPDATED] ' + name);
  }
}

const indexes = [
  ['roles', [{ code: 1 }, { unique: true, name: 'uq_roles_code' }]],
  ['accounts', [{ email: 1 }, { unique: true, name: 'uq_accounts_email' }]],
  ['accounts', [{ status: 1, role_codes: 1 }, { name: 'ix_accounts_status_roles' }]],
  ['email_otp_challenges', [{ email: 1, purpose: 1, created_at: -1 }, { name: 'ix_otp_email_purpose_date' }]],
  ['email_otp_challenges', [{ expires_at: 1 }, { expireAfterSeconds: 0, name: 'ttl_otp_expiry' }]],
  ['refresh_sessions', [{ token_hash: 1 }, { unique: true, name: 'uq_refresh_token_hash' }]],
  ['refresh_sessions', [{ account_id: 1, family_id: 1 }, { name: 'ix_refresh_account_family' }]],
  ['audit_logs', [{ created_at: -1 }, { name: 'ix_audit_created' }]],
  ['admin_profiles', [{ account_id: 1 }, { unique: true, name: 'uq_admin_profile_account' }]],
  ['departments', [{ code: 1 }, { unique: true, name: 'uq_department_code' }]],
  ['tours', [{ code: 1 }, { unique: true, name: 'uq_tour_code' }]],
  ['tours', [{ department_id: 1, status: 1 }, { name: 'ix_tour_department_status' }]],
  ['departures', [{ tour_id: 1, start_date: 1 }, { name: 'ix_departure_tour_date' }]],
  ['customer_profiles', [{ account_id: 1 }, { unique: true, name: 'uq_customer_profile_account' }]],
  ['bookings', [{ code: 1 }, { unique: true, name: 'uq_booking_code' }]],
  ['bookings', [{ customer_id: 1, created_at: -1 }, { name: 'ix_booking_customer_date' }]]
];
for (const [collectionName, keys, options] of indexes) demoDb.getCollection(collectionName).createIndex(keys, options);

const roleSeeds = [
  { code: 'ADMIN', name: 'Quản trị viên', description: 'Quản trị demo' },
  { code: 'QUAN_LY_TONG', name: 'Quản lý tổng', description: 'Quản lý vận hành demo' },
  { code: 'KHACH_HANG', name: 'Khách hàng', description: 'Người dùng dịch vụ demo' }
];
for (const role of roleSeeds) {
  demoDb.roles.updateOne({ code: role.code }, { $setOnInsert: { ...role, created_at: new Date() } }, { upsert: true });
}

print('');
print('Database: ' + DB_NAME);
print('Collections expected: ' + definitions.length);
print('Collections created: ' + created);
print('Existing validators updated: ' + updated);
print('Seed roles: ' + demoDb.roles.countDocuments({}));
print('No existing database was dropped.');
print('Demo bootstrap completed.');
