# Mini Web Role & Permission Mapping

## Mini Web role subset

| Mini Web role code | Intended function group |
|---|---|
| `ADMIN` | ADM-01 through ADM-05, subject to approved permissions |
| `QUAN_LY_TONG` | MGR-01 through MGR-03, subject to approved data scope |
| `KHACH_HANG` | CUS-01 through CUS-05, own-resource restrictions |

These codes are the scope labels specified for Mini Web. Their actual IDs, display names, permission links and assignment rules must map to the main DPV TOUR role model after approval.

## Authorization layers

Backend authorization must evaluate as applicable:
1. Authentication: is the caller authenticated?
2. Role/permission: is the action allowed?
3. Ownership: does the resource belong to this customer/account?
4. Organizational scope: is the resource within the manager's permitted scope?
5. Resource state: is the action allowed in the current business state?

Frontend route guards and hidden buttons are UX only, never security controls.

## Non-negotiable registration rule

Public registration always assigns `KHACH_HANG` on the server. Never accept role or permission assignments from the public registration payload. Privileged accounts/role changes must use a controlled, authorized process defined by the main project.

## Pending approval

The repository's current role/permission matrix is marked draft/review-required. Do not invent permission keys or claim the matrix is approved. Record unresolved actions in the decision log and wait for owner approval.
