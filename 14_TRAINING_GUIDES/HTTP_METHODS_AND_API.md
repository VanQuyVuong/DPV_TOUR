# HTTP Methods và API cơ bản

- GET: đọc dữ liệu; không nên tạo side effect nghiệp vụ.
- POST: tạo resource hoặc thực thi command/action.
- PUT: thay thế representation của resource theo contract.
- PATCH: cập nhật một phần.
- DELETE: xóa/deactivate theo chính sách được định nghĩa; không mặc định xóa vật lý.

Status thường gặp: 200 OK, 201 Created, 204 No Content, 400 Bad Request, 401 Unauthorized (chưa xác thực), 403 Forbidden (đã xác thực nhưng không được phép), 404 Not Found, 409 Conflict, 422 Unprocessable Content (nếu quy ước dùng), 429 Too Many Requests, 500 Internal Server Error.

Các endpoint cụ thể của DPV phải lấy từ API Master Contract đã duyệt; ví dụ trong tài liệu học không phải endpoint đã triển khai.
