// Smoke tests for DPV_TourDuLich_Mongo_SCHEMA_TEST only. Never change DB_NAME to a user/prod database.
const DB_NAME = "DPV_TourDuLich_Mongo_SCHEMA_TEST";
const d = db.getSiblingDB(DB_NAME);
function pass(label, fn) { try { fn(); print(`[PASS] ${label}`); } catch (e) { print(`[FAIL] ${label}: ${e.message}`); throw e; } }
function fail(label, fn) { let rejected=false; try { fn(); } catch (e) { rejected=true; } if (!rejected) throw new Error(`Expected rejection: ${label}`); print(`[PASS] rejected invalid case: ${label}`); }
const oid = () => new ObjectId();
const dec = Decimal128.fromString("100.00");

// tours: nullable maxGroupSize is allowed; if supplied, min must not exceed max.
const tourBase = { _id:oid(), code:`TST-${new ObjectId()}`, name:"Schema smoke test", durationDays:2, durationNights:1, adultPrice:dec, minGroupSize:2, maxGroupSize:null, tourTypeId:oid(), status:"NHAP", createdByEmployeeId:oid(), createdAt:new Date() };
pass("tour with maxGroupSize=null", () => d.tours.insertOne(tourBase));
d.tours.deleteOne({_id:tourBase._id});
const badTour = {...tourBase, _id:oid(), code:`TST-${new ObjectId()}`, minGroupSize:5, maxGroupSize:3};
fail("tour minGroupSize > maxGroupSize", () => d.tours.insertOne(badTour));

// departures: capacity and date invariants.
const departureBase = { _id:oid(), tourId:oid(), code:`DEP-${new ObjectId()}`, startDate:new Date("2027-01-01T00:00:00Z"), endDate:new Date("2027-01-03T00:00:00Z"), capacity:10, bookedSeats:2, adultPrice:dec, status:"MO_DANG_KY", createdAt:new Date() };
pass("valid departure", () => d.departures.insertOne(departureBase));
d.departures.deleteOne({_id:departureBase._id});
fail("departure bookedSeats > capacity", () => d.departures.insertOne({...departureBase,_id:oid(),code:`DEP-${new ObjectId()}`,bookedSeats:11}));
fail("departure endDate <= startDate", () => d.departures.insertOne({...departureBase,_id:oid(),code:`DEP-${new ObjectId()}`,endDate:new Date("2027-01-01T00:00:00Z")}));

// scheduleChangeRequests: each response must retain a typed bookingId and be unique per booking.
const changeBase = { _id:oid(), departureId:oid(), proposedByEmployeeId:oid(), newContent:"Updated itinerary", reason:"Weather", status:"CHO_DUYET", proposedAt:new Date(), responses:[{_id:oid(),bookingId:oid(),status:"CHAP_NHAN"}] };
pass("schedule response with bookingId ObjectId", () => d.scheduleChangeRequests.insertOne(changeBase));
d.scheduleChangeRequests.deleteOne({_id:changeBase._id});
fail("schedule response missing bookingId", () => d.scheduleChangeRequests.insertOne({...changeBase,_id:oid(),responses:[{_id:oid(),status:"CHAP_NHAN"}]}));
const dupBooking=oid();
fail("duplicate bookingId inside responses array", () => d.scheduleChangeRequests.insertOne({...changeBase,_id:oid(),responses:[{_id:oid(),bookingId:dupBooking,status:"CHAP_NHAN"},{_id:oid(),bookingId:dupBooking,status:"TU_CHOI"}]}));

// unique indexes: duplicate username/email must fail.
const account={_id:oid(),username:`test-${new ObjectId()}`,email:`${new ObjectId()}@example.invalid`,passwordHash:"not-a-real-hash-fixture",status:"HOAT_DONG",createdAt:new Date(),updatedAt:new Date()};
pass("first account fixture",()=>d.accounts.insertOne(account));
fail("duplicate account email",()=>d.accounts.insertOne({...account,_id:oid(),username:`other-${new ObjectId()}`}));
d.accounts.deleteOne({_id:account._id});

print("ALL CRITICAL VALIDATOR SMOKE TESTS PASSED");
