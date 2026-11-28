# DPV Architecture Overview

**Status:** PROPOSED — cần technical owner và PO duyệt.

## Proposed logical architecture

```text
Web Client ─┐
Mobile App ─┼─ HTTPS ─ Edge/WAF/CDN ─ Reverse Proxy ─ ASP.NET Core API
Desktop App ┘                                      │
                                                  ├─ Identity / Access
                                                  ├─ Tour & Departure
                                                  ├─ Booking / Payment / Refund
                                                  ├─ Guide / Staff / Department
                                                  ├─ Notification / Media / Reporting
                                                  │
                           ┌──────────────────────┼──────────────────────┐
                           MongoDB             Object Storage          Redis (optional)
                           Queue/Worker (when justified)     External payment/email/maps
```

## Architecture principles

1. Client platforms communicate through Backend API; never connect directly to MongoDB.
2. Business rules, permission checks, pricing, booking state and payment verification belong on Backend.
3. Start with one Backend Modular Monolith for a small team; do not split microservices without measured need.
4. Separate API DTOs from database documents and UI models.
5. Use object storage for large images/videos; database stores metadata and storage keys.
6. Add Redis/queue only for a defined need and operational capability.
7. Every external callback must be authenticated/verified and idempotent.
8. All platform choices must be recorded in ADRs.

## Not decided

Cloud/vendor, Windows Server vs Linux, IIS vs container, API gateway product, mobile framework, desktop framework, object storage provider, queue provider, CDN/WAF provider.
