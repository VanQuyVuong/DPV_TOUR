# Role & Permission Matrix — Business Draft

**Status:** REVIEW_REQUIRED. Tên role dưới đây chỉ là nhóm candidate rút ra từ tài liệu cũ.

| Role candidate | Module | Action | Data scope | Conditions | Status |
|---|---|---|---|---|---|
| Customer | Booking | View own booking | Own records only | Authenticated + ownership | DRAFT |
| Staff | TBD | TBD | Department/assigned scope TBD | TBD | TBD |
| Guide | Guide operations | TBD | Assigned tours only? verify | TBD | DRAFT |
| Manager | Department/report | TBD | Department scope TBD | TBD | DRAFT |
| Admin | Administration | TBD | Global scope? verify | MFA and audit required proposal | DRAFT |

## Required distinctions

- Role: nhóm chức danh.
- Permission: hành động cụ thể.
- Ownership: bản ghi thuộc về ai.
- Department/tenant scope: phạm vi đơn vị.
- Resource state: trạng thái có cho phép hành động hay không.

Không cấp quyền chỉ vì UI ẩn nút. Backend phải enforce quyền ở mọi endpoint và kiểm tra resource ownership/scope (chống BOLA/IDOR).
