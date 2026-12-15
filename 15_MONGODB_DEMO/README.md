# DPV TOUR Mini Web — Bộ tài liệu phạm vi và triển khai

> **Đây là bộ tài liệu mô tả Mini Web được thu gọn từ dự án DPV TOUR gốc.**
> Thư mục này không định nghĩa một sản phẩm độc lập, không tạo database riêng và không thay thế kiến trúc, schema, API governance hay quy tắc code của repository.

## Mục tiêu

Xây dựng một lát cắt chức năng có thể chạy end-to-end:

**Next.js Web → ASP.NET Core .NET 10 Backend → MongoDB của dự án DPV TOUR**

Mini Web chỉ triển khai một tập chức năng được chọn để trình diễn. Mọi code, contract, quy tắc và dữ liệu đều phải kế thừa nguồn chuẩn của dự án gốc.

## Bắt đầu từ đâu?

1. Đọc `00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md` — tài liệu định hướng triển khai tổng thể.
2. Đọc `01_DESIGN/DEMO_SCOPE.md` — phạm vi nghiệp vụ mini web.
3. Đọc `01_DESIGN/COLLECTION_MODEL.md` — nguyên tắc dùng mô hình dữ liệu dự án chính.
4. Đọc các tài liệu trong `COMMON/` trước khi nhận task.
5. Đọc Function SPEC và AI_TASK tương ứng. Nếu có mâu thuẫn, ưu tiên Source of Truth của repository và blueprint này; báo cáo điểm chưa thống nhất, không tự đoán.

## Ranh giới bắt buộc

- Không tạo database `DPV_MongoDB_Demo` hoặc database riêng cho mini web.
- Không dùng `scripts/01_init_demo.js`, `scripts/02_verify_demo.js`, `data/` làm nguồn dữ liệu triển khai.
- Không chạy seed, migration hoặc bootstrap MongoDB khi chưa có Task và phê duyệt rõ ràng.
- Không lấy collection demo như `accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions` thay cho mô hình dữ liệu chính.
- Không tự thêm collection, field, enum, role, permission, API route hoặc business state.
- Frontend chỉ gọi ASP.NET Core API; tuyệt đối không kết nối MongoDB trực tiếp.
- Không tạo solution/project hoặc module song song. Giữ nguyên cấu trúc repository.

## Nguồn chuẩn

- Repository rules: `AGENTS.md`
- Project status và source of truth: `00_PROJECT_CONTROL/`
- Architecture/ADRs: `02_ARCHITECTURE/`, `13_DECISIONS/`
- Business requirements: `02_BUSINESS/` và tài liệu được PO phê duyệt
- Database design: `04_DATABASE/` và quyết định DB được phê duyệt
- API contract: `05_API/` và OpenAPI được phê duyệt
- Security: `06_SECURITY/`
- Backend: `03_SOURCE_CODE/DPV.Backend/`
- Web: `03_SOURCE_CODE/DPV.Web/`

## Trạng thái database

Tại snapshot nguồn được kiểm tra, `PROJECT_STATUS.md` ghi MongoDB chưa được khởi chạy và thiết kế schema cần hoàn tất/phê duyệt. File schema 56 collections trong `04_DATABASE/Mongodb/schema/` là tài liệu candidate theo README/Decision Log, không được tự chạy hoặc coi là schema đã duyệt. Khi thiết kế DB chính được phê duyệt, Mini Web phải dùng đúng thiết kế đó; trong thời gian chờ, ghi rõ dependency BLOCKED thay vì dựng database thay thế.

## Tài liệu cũ

Các file script/data trong thư mục này là artifact của hướng POC trước đây. Chúng được giữ nguyên để bảo toàn lịch sử, nhưng **không thuộc quy trình chạy Mini Web**. Không sửa/xóa chúng trong task tài liệu này.
