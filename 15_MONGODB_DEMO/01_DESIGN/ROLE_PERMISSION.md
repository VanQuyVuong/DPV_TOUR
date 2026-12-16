# Mini Product Role & Permission Mapping

## 1. Roles retained by the project

| Role code | Mini product function group | Delivery priority |
|---|---|---|
| `ADMIN` | System administration within the reduced tour-selling scope | First |
| `QUAN_LY_TONG` | Tour products, departures and sales operations | First |
| `KHACH_HANG` | Browse tours and manage own bookings | First |
| `TRUONG_BAN` | Review tours and monitor assigned department | Next |
| `HDV` | View assigned departures and minimum tour-operation information | Next |

All five roles remain in the canonical project role model. "Next" means feature implementation is phased, not that the role should be deleted or omitted from authentication/authorization design.

## 2. Authorization layers

For every protected Backend operation, evaluate the applicable layers:

1. **Authentication:** caller is authenticated and account is active.
2. **Role/permission:** caller has the role and permission required for the action.
3. **Ownership:** customer can access only their own profile and bookings.
4. **Department scope:** `TRUONG_BAN` can access only tours/departures within explicitly assigned department scope.
5. **Guide assignment:** `HDV` can access only departures assigned to that guide.
6. **Resource state:** action is valid for the current business state (for example, tour review or booking state).

Frontend route guards, hidden buttons and client-supplied IDs are not security controls.

## 3. Minimum role boundaries

### ADMIN
- Manage accounts and role assignments only through approved privileged workflows.
- Cannot bypass audit requirements or expose secrets.
- Does not need to own day-to-day tour product or guide operations.

### QUAN_LY_TONG
- Owns day-to-day tour product and departure management in the approved organizational scope.
- May view the booking/sales information required to operate tour sales.
- Does not automatically gain unrestricted access to every HR, finance or customer-private field.

### TRUONG_BAN
- Reviews tours and sees summaries only within assigned department scope.
- Does not create/delete accounts, assign roles, manage all departments, collect payments or administer bookings.
- Approval actions must enforce valid state transitions and record the reviewer where the canonical model supports it.

### HDV
- Views only assigned departures and the minimum passenger/itinerary information needed to conduct them.
- Cannot change tour prices, capacity, customer bookings, payments or guide assignments.
- Optional attendance/status/note writes remain disabled until the data model and workflow are approved.

### KHACH_HANG
- Public registration always creates `KHACH_HANG`; role is assigned server-side.
- Can browse published tours and available departures.
- Can create/read only their own bookings and profile.
- Cannot access internal staff, department, guide or administration endpoints.

## 4. Non-negotiable registration rule

Never accept role or permission assignments from a public registration payload. The server assigns `KHACH_HANG`. Internal accounts and role changes must use a controlled, authorized process defined by the main project.

## 5. Data-scope enforcement

- Every customer booking query must be scoped to the authenticated customer.
- Every `TRUONG_BAN` tour/departure query must be scoped to the department(s) assigned to that account.
- Every `HDV` departure/passenger query must be scoped to the guide assignment.
- Validate resource state on the Backend before every write.
- Return only fields needed by the role; do not expose password hashes, tokens, payment credentials or unnecessary personal data.
- Do not trust account IDs, department IDs, guide IDs or role codes supplied by the client as proof of authorization.

## 6. Mapping and approval rules

The codes above are role identifiers, not a substitute for the canonical role/permission collections. Actual role IDs, permission keys, assignment relationships and display labels must map to the main DPV TOUR model.

The existing permission matrix may still be draft/review-required. Do not invent permission keys or claim the matrix is approved. Record unresolved permission/schema decisions and request owner approval before implementing them.

## 7. Required security tests

- Unauthenticated request is rejected.
- Authenticated user with the wrong role is rejected.
- Customer A cannot read or change Customer B's booking.
- A department head cannot access a tour outside assigned department scope.
- A guide cannot access a departure assigned to another guide.
- Invalid resource-state transitions are rejected.
- Public registration cannot assign ADMIN, QUAN_LY_TONG, TRUONG_BAN or HDV.
