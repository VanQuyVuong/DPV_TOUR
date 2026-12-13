# AI Agent cho người mới

AI Agent là công cụ có thể đọc tài liệu và thực hiện tác vụ trong môi trường được cấp quyền. Nó không tự hiểu đầy đủ dự án nếu không có context tốt.

- Prompt: yêu cầu công việc.
- Context: tài liệu/code cần biết.
- Rules: giới hạn và chuẩn phải tuân thủ.
- Session: một lượt làm việc.
- Handoff: báo cáo chuyển việc cho người/agent tiếp theo.
- Evidence: chứng minh kết quả.

Đừng giao "làm hết chức năng". Hãy giao Task ID, scope, allowed paths, required docs, acceptance criteria, tests và prohibited actions. Kiểm tra diff và test evidence trước khi nhận.
