# MANAGER — Mini Web scope

Trong Mini Web, nhóm này được giới hạn cho actor `QUAN_LY_TONG` theo phạm vi đã trao đổi.

Functions:
- MGR-01: quản lý phòng ban.
- MGR-02: quản lý sản phẩm tour.
- MGR-03: quản lý đợt khởi hành.

Không suy diễn rằng QUAN_LY_TONG có quyền trên mọi phòng ban hoặc mọi dữ liệu. Backend phải enforce permission + data scope + resource state theo ma trận được duyệt. Dùng collection và field từ main DPV TOUR data model sau khi được duyệt; không dùng POC `departments`, `tours`, `departures` collections.
