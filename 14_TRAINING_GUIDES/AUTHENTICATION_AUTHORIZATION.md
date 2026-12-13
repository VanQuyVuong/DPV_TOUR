# Authentication vs Authorization

- Authentication: xác minh bạn là ai (đăng nhập, token/session).
- Authorization: xác định bạn được làm gì và trên dữ liệu nào.

Ví dụ: nhân viên đăng nhập thành công (authenticated) nhưng không có quyền hoàn tiền hoặc không được xem booking của phòng ban khác (not authorized). Backend phải kiểm tra quyền trên từng use case/resource; không chỉ kiểm tra role ở frontend.
