# Cách đưa gói này vào repository hiện tại

1. Giải nén ZIP này vào **thư mục gốc bên trong repository** — thư mục đang chứa `00_PROJECT_CONTROL`, `04_DATABASE`, `05_API`, `14_TRAINING_GUIDES`.
2. Chọn merge thư mục `04_DATABASE` nếu Windows hỏi.
3. Sau khi kiểm tra file mới đã có ở `04_DATABASE/MONGODB/schema/`, xóa bản trùng cũ ở `04_DATABASE/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` để tránh hai bản gây nhầm lẫn.
4. Thư mục `15_MONGODB_DEMO` sẽ nằm ngang hàng với `14_TRAINING_GUIDES` và `04_DATABASE`.
5. Không xóa các tài liệu hiện có trong `04_DATABASE`.

Gói này là overlay, không bao gồm toàn bộ source code/repository và không tự thay đổi Git.
