# Backend Modular Monolith — Proposed

## Suggested layers

- API/Presentation: HTTP, routing, authentication middleware, DTO binding.
- Application: use cases, commands/queries, orchestration, transactions boundary.
- Domain: entities/aggregates, invariants, state transitions, domain policies.
- Infrastructure: MongoDB repositories, Redis, storage, email, payment adapters.

## Candidate modules (validate against requirements)

Identity, AccessControl, Customers, Tours, Departures, Bookings, Payments, Refunds, CustomTours, Guides, Staff, Departments, Reviews, Notifications, Media, Reports.

## Boundaries

- Module không truy cập collection/repository nội bộ của module khác tùy tiện.
- Giao tiếp qua application contract, domain event hoặc interface rõ ràng.
- Không biến mỗi module thành microservice ngay từ đầu.
- Transaction chỉ bao quanh nghiệp vụ cần atomicity; thiết kế aggregate để giảm multi-document transaction.
- Controllers/endpoints mỏng; không chứa business rules.
