# Demo scope and boundaries

| Area | Demo behavior | Out of scope |
|---|---|---|
| Authentication | email OTP challenge, access JWT concept, refresh rotation, logout, `/me` | Real email delivery and JWT signing in mongosh |
| Roles | ADMIN, QUAN_LY_TONG, KHACH_HANG | Full 5-role production permission matrix |
| Admin | account/role overview and basic reference data | Full production administration |
| Manager | departments, tours, departures | Detailed assignment/approval workflows |
| Customer | customer profile and booking reference | Payment gateway/refund integration |

Demo is isolated in `DPV_MongoDB_Demo` and must never be used as a production database.
