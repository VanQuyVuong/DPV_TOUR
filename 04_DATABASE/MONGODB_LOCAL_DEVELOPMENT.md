# MongoDB Local Development

This guide starts an isolated **local development-only** MongoDB replica set with Docker Compose. It is optional; it does not create DPV business collections or seed customer data.

## Requirements

- Docker Desktop running with Linux containers.
- Docker Compose v2 (`docker compose`).
- PowerShell or terminal.

## Start

From repository root:

```powershell
cd 04_DATABASE/local-dev
Copy-Item .env.example .env
# Review .env; values are local-only placeholders.
docker compose up -d
```

Wait for container health, then initialize the single-node replica set once:

```powershell
docker exec -it dpv-mongodb mongosh --quiet --eval "rs.initiate({_id:'rs0',members:[{_id:0,host:'localhost:27017'}]})"
```

If the replica set was already initialized, MongoDB may return an already-initialized error; inspect `rs.status()` instead of reinitializing blindly.

## Verify

```powershell
docker exec -it dpv-mongodb mongosh --quiet --eval "db.adminCommand({ping:1})"
docker exec -it dpv-mongodb mongosh --quiet --eval "rs.status().ok"
```

Expected ping response contains `ok: 1`; replica status should report `1` when initialized and healthy. Save actual output in a setup worklog; do not claim it passed without running it.

## Connect Compass

`mongodb://localhost:27017/?replicaSet=rs0`

Database name reserved for local dev: `dpv_tour_dulich_dev`. No production connection string belongs in this file.

## Stop / remove

```powershell
docker compose stop
# To remove only the local container/network but preserve volume:
docker compose down
# DESTRUCTIVE: removes local database volume. Only use when you intentionally want to erase local dev data:
docker compose down -v
```

## Security warning

This compose profile has no authentication and binds to localhost. It is only for an isolated developer machine. Never expose port 27017 to LAN/Internet or reuse this configuration for staging/production. Production requires authentication, TLS, private networking, least-privilege users, backups, monitoring and restore drills.
