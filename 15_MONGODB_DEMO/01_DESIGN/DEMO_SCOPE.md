# Mini Web Scope — DPV TOUR

**Status:** scope proposal based on owner-stated constraints; detailed business rules still require source-of-truth review.

## Product definition

Mini Web là phiên bản thu gọn chức năng của DPV TOUR gốc, triển khai Web + ASP.NET Core Backend + MongoDB theo data model chính được duyệt. Đây không phải hệ thống demo độc lập.

## Platforms

- In scope: Next.js Web, ASP.NET Core .NET 10 Backend, MongoDB.
- Out of scope: Flutter Mobile, WPF Desktop, full production deployment.

## Roles in Mini Web

- `ADMIN`
- `QUAN_LY_TONG`
- `KHACH_HANG`

Đây là role subset của mini scope. Phải ánh xạ sang role/permission model chính thức; không tạo role catalogue riêng. Các role khác của hệ thống đầy đủ không được xóa hoặc đổi chỉ vì Mini Web không triển khai.

## Function groups

| ID | Role group | Function |
|---|---|---|
| ADM-01 | ADMIN | Account management |
| ADM-02 | ADMIN | Role catalogue/assignment |
| ADM-03 | ADMIN | Audit log lookup |
| ADM-04 | ADMIN | Admin profile/privileged account bootstrap |
| ADM-05 | ADMIN | Dashboard/reference data within approved scope |
| MGR-01 | QUAN_LY_TONG | Department management |
| MGR-02 | QUAN_LY_TONG | Tour management |
| MGR-03 | QUAN_LY_TONG | Departure management |
| CUS-01 | KHACH_HANG | Email + Password registration |
| CUS-02 | KHACH_HANG | Email + Password login, logout, current user |
| CUS-03 | KHACH_HANG | Public tour/departure browsing |
| CUS-04 | KHACH_HANG | Own profile |
| CUS-05 | KHACH_HANG | Create/view own booking |

The function names are scope labels, not approval of every field, endpoint, state transition, or database write.

## Authentication decisions

- Email + Password for first phase.
- Public registration creates KHACH_HANG only.
- Password stored as secure hash.
- No OTP, refresh token, forgot-password or reset-password in first phase unless separately approved.
- Do not mark email verified unless real verification occurred.
- Login may be allowed while email is unverified, as previously agreed; persistence must follow approved main schema.

## Exclusions

- Do not implement all 56 full-system business areas.
- Do not add guide/staff/department-head roles to Mini Web without owner approval.
- No payment gateway/revenue features unless separately added to scope.
- No independent demo database/schema/seed.
- No execution of MongoDB initialization scripts as part of documentation or code tasks.
