# Role & Permission Contract — Mini Web

Mini Web scope uses `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG`. This is not a replacement for the full-system role model.

For every endpoint, specify:
- authenticated/anonymous;
- role/permission requirement;
- ownership rule;
- department/resource scope;
- allowed resource states;
- negative authorization tests.

Public registration always assigns `KHACH_HANG` server-side. Never accept role/permission IDs from public client input.

The main project permission matrix is currently draft/review-required in the repository snapshot. Do not invent permission keys or role IDs. Map Mini Web subset only after approval of the canonical matrix.
