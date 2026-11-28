# MongoDB Persistence Workspace (`DPV.Infrastructure/Persistence/MongoDB/`)

**Status:** STRUCTURE ONLY — MongoDB chưa được khởi chạy, chưa cài driver và chưa chốt schema.

Khi thiết kế MongoDB tại `04_DATABASE/` được phê duyệt:
- `Configuration/` — MongoDB settings, client setup, database context.
- `Documents/` — Persistence document models (tách biệt hoàn toàn khỏi `DPV.Domain/Entities` và API DTOs).
- `Mappings/` — BSON class maps / converters (`Decimal128`, UTC `DateTime`, ID convention).
- `Repositories/` — MongoDB repository implementations cho các interface trong `DPV.Application/Common/Interfaces/` (D8 / ADR-009).

Không đặt document MongoDB trong `DPV.Domain` hoặc trả trực tiếp MongoDB document ra API Controller.
