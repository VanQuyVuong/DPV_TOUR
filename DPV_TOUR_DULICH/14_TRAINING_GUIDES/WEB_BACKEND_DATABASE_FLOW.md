# Web, Backend và Database liên kết thế nào?

1. Người dùng thao tác trên Web.
2. Web kiểm tra dữ liệu cơ bản để trải nghiệm tốt, sau đó gửi HTTPS request.
3. Backend xác thực token/session, kiểm tra permission, ownership, state và business rules.
4. Application use case gọi Domain/Infrastructure.
5. Repository đọc/ghi MongoDB; Backend định dạng response DTO.
6. Web hiển thị kết quả và xử lý loading/error/success.

Web không được kết nối thẳng DB. DTO API không nhất thiết giống document MongoDB. Nếu DB đổi cấu trúc, API có thể giữ contract ổn định bằng mapping ở Backend.
