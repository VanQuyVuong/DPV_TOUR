// Run with: mongosh "mongodb://localhost:27017/?replicaSet=rs0" 04_DATABASE/scripts/verify-local.js
// Safe connectivity check only. Does not create, modify, or delete application data.
const ping = db.adminCommand({ ping: 1 });
printjson({ pingOk: ping.ok === 1, database: db.getName() });
try {
  const status = rs.status();
  printjson({ replicaSet: status.set, state: status.myState, ok: status.ok });
} catch (error) {
  print(`Replica set status unavailable: ${error.message}`);
}
