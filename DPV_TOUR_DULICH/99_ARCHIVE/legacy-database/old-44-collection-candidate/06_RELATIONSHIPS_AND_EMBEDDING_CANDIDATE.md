# MongoDB Relationships & Embedding Decisions — candidate 44

**Status:** CANDIDATE. ObjectId references are application-enforced; MongoDB does not provide relational foreign keys.

## 1. Embedded child tables (12)

| SQL child table | Parent collection | Embedded array path | Child identity | Parent FK handling |
|---|---|---|---|---|
| `TOUR_DIA_DIEM` | `tours` | `destinations[]` | `destinations._id` | Omitted; represented by containment |
| `LICH_TRINH` | `departures` | `itinerary[]` | `itinerary._id` | Omitted; represented by containment |
| `HINH_ANH_TIEN_TRINH` | `tourProgress` | `attachments[]` | `attachments._id` | Omitted; represented by containment |
| `QUY_TAC_HUY` | `cancellationPolicies` | `rules[]` | `rules._id` | Omitted; represented by containment |
| `HANH_KHACH` | `bookings` | `passengers[]` | `passengers._id` | Omitted; represented by containment |
| `YEU_CAU_TOUR_DIA_DIEM` | `customTourRequests` | `requestedLocations[]` | `requestedLocations._id` | Omitted; represented by containment |
| `CHI_TIET_BAO_GIA` | `customTourQuotations` | `items[]` | `items._id` | Omitted; represented by containment |
| `CHI_TIET_NGAN_SACH` | `departureBudgets` | `items[]` | `items._id` | Omitted; represented by containment |
| `CHUNG_TU_CHI_PHI` | `expenses` | `attachments[]` | `attachments._id` | Omitted; represented by containment |
| `DUYET_CHI_PHI` | `expenses` | `approvals[]` | `approvals._id` | Omitted; represented by containment |
| `CHUNG_TU_SU_CO` | `tourIncidents` | `attachments[]` | `attachments._id` | Omitted; represented by containment |
| `PHAN_HOI_THAY_DOI` | `scheduleChangeRequests` | `responses[]` | `responses._id` | thay_doi_id represented by containment; booking_id retained as bookingId |

## 2. Reference rules

- Every field ending in `Id` (and any explicit reference field) is an ObjectId reference, not an enforced MongoDB foreign key.
- Backend repositories/services must verify referenced document existence and enforce owner/department scope.
- For embedded child documents, use the nested `_id` for stable API addressing (for example `bookings.passengers._id`).
- `scheduleChangeRequests.responses[].bookingId` is a cross-aggregate reference and must remain stored as ObjectId; it is not replaced by containment.

## 3. Aggregate boundaries

- `tours` owns its ordered destinations.
- `departures` owns its itinerary; `tourProgress` refers to itinerary items by nested ObjectId.
- `cancellationPolicies` owns its cancellation rules.
- `bookings` owns its passenger list; the existing API addresses passengers under a booking, so nested `_id` is required.
- `customTourRequests` owns requested locations.
- `customTourQuotations` owns quotation line items.
- `departureBudgets` owns budget line items.
- `expenses` owns attachments and approval-history entries; approvals should be append-only from Backend.
- `tourIncidents` owns attachments.
- `scheduleChangeRequests` owns per-booking responses; each response retains `bookingId`.

## 4. Important operational constraints

- Keep file bytes in object storage; documents store metadata and protected file references only.
- Bound embedded arrays at the application layer and monitor document size; MongoDB documents have a 16 MiB maximum.
- Use atomic conditional updates for capacity and other single-document invariants.
- Use a replica set or sharded deployment for multi-document transactions; a standalone local server does not prove transaction behavior.
- Decimal128 is the storage type for money/decimal quantities; API serialization and rounding rules must be explicit.
- Date-only SQL fields need a documented conversion policy; do not silently treat a calendar date as a timezone-bearing instant. Store instants in UTC.
