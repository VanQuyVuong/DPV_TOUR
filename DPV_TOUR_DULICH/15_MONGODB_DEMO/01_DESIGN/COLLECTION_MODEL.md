# Demo collection model

| Collection | Purpose | Main references |
|---|---|---|
| `roles` | 3 demo role definitions | referenced by account role codes |
| `accounts` | login identity and account status | role codes |
| `email_otp_challenges` | hashed OTP challenges | account optional |
| `refresh_sessions` | hashed refresh token sessions | account |
| `audit_logs` | security/admin events | actor account optional |
| `admin_profiles` | admin-specific profile | account |
| `departments` | demo department records | manager account optional |
| `tours` | tour product | department |
| `departures` | scheduled tour departure | tour |
| `customer_profiles` | customer details | account |
| `bookings` | customer booking | customer, departure |

The demo uses references for independently managed records. MongoDB does not enforce foreign keys; backend services must validate referenced documents and ownership.
