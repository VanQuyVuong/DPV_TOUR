# Cách thiết kế Test Case từ nghiệp vụ

1. Đọc requirement và acceptance criteria.
2. Xác định actor, role, permission, ownership.
3. Xác định precondition và state.
4. Liệt kê input hợp lệ/không hợp lệ.
5. Dùng equivalence partitioning, boundary value, decision table và state transition khi phù hợp.
6. Kiểm tra API response và DB persistence, không chỉ nhìn UI.
7. Kiểm tra negative authorization và retry/concurrency cho nghiệp vụ nhạy cảm.
8. Ghi expected result rõ ràng, actual result và evidence.

Ví dụ ranh giới số lượng 1–10 chỉ được dùng nếu business rule thực tế được duyệt là 1 đến 10; không tự lấy ví dụ thành rule của DPV.
