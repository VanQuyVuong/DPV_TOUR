# DPV Tour Du Lịch — Project Overview

**Status:** DRAFT — cần đối chiếu với hợp đồng/phạm vi khách hàng.

## Mục đích

DPV là hệ thống quản lý và cung cấp dịch vụ du lịch, được định hướng có nhiều nền tảng giao diện và một Backend/API tập trung. Tài liệu cũ thể hiện các nhóm nghiệp vụ như khách hàng, tour, lịch khởi hành, booking, thanh toán/hủy/hoàn tiền, hướng dẫn viên, nhân viên, quản lý và báo cáo. Danh sách này là baseline tham khảo; phải xác nhận lại với khách hàng trước khi đóng phạm vi.

## Định hướng kỹ thuật

- Web: React + TypeScript là hướng source hiện có; cấu trúc mới để nhóm tạo project.
- Backend: ASP.NET Core Web API; đề xuất Modular Monolith.
- Mobile: chưa chốt công nghệ.
- Desktop: chưa chốt công nghệ.
- Database: MongoDB, thiết kế mới từ nghiệp vụ.
- Media: Object Storage + CDN là phương án đề xuất, chưa triển khai.

## Actors / role candidates

Các tài liệu trước có nhắc Customer, Admin, Manager/Head, Staff, Guide (HDV), nhân viên nghiệp vụ và các vai trò vận hành. Tên role, quyền, phạm vi chi nhánh/phòng ban và phân cấp phải được chuẩn hóa trong `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`; không lấy tên role trong code cũ làm quyết định cuối.

## Phạm vi chưa được mặc định

- Payment gateway thật hay mock.
- Quy trình refund và cancellation chính xác.
- Multi-branch / department scope.
- Tour departure capacity, pricing, discounts, vouchers.
- Custom tour, guide assignment, staff workflows.
- Offline mode trên Mobile/Desktop.
- Phạm vi quản trị và báo cáo.

## Definition of success

Sản phẩm được nghiệm thu theo hợp đồng và acceptance criteria do khách hàng duyệt; các nền tảng sử dụng cùng API/business rules; phân quyền và dữ liệu an toàn; có test evidence; có quy trình triển khai, backup/restore, vận hành, bảo trì và bàn giao.
