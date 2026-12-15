# DPV TOUR Mini Web — Bộ tài liệu phạm vi và triển khai

> Mini Web là một vertical slice thu gọn của DPV TOUR gốc. Không phải ứng dụng demo độc lập và không có database/schema riêng.

## Bắt đầu

1. Đọc root `AGENTS.md`, `00_PROJECT_CONTROL/START_HERE.md`, `PROJECT_STATUS.md`, `SOURCE_OF_TRUTH.md`.
2. Đọc `00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md`.
3. Đọc `COMMON/` và README của role được giao.
4. Chọn đúng cặp `*_MINI_WEB_SPEC.md` + `*_MINI_WEB_AI_TASK.md` theo Function ID.
5. Không chạy file cũ không có hậu tố `_MINI_WEB_`.

## Bộ chức năng Mini Web

- ADMIN: ADM-01 đến ADM-05.
- QUAN_LY_TONG: MGR-01 đến MGR-03.
- KHACH_HANG: CUS-01 đến CUS-05.

Danh sách và link đầy đủ: `FUNCTION_DOCS_REBUILD_PLAN.md`.

## Ranh giới bắt buộc

- Runtime flow: Next.js Web → ASP.NET Core .NET 10 Backend → MongoDB của DPV TOUR sau khi schema chính được phê duyệt.
- Không tạo database `DPV_MongoDB_Demo` hay database riêng cho Mini Web.
- Không dùng `scripts/01_init_demo.js`, `scripts/02_verify_demo.js`, `data/` hoặc POC collections `accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions`, `audit_logs` làm implementation source.
- Không tự tạo collection, field, API, role, permission, state hoặc workflow.
- Không có payment, revenue, refund trong Mini Web scope.
- Web chỉ gọi Backend API; không truy cập MongoDB trực tiếp.

## Trạng thái readiness — đọc kỹ

Theo `00_PROJECT_CONTROL/PROJECT_STATUS.md` (2026-11-28), MongoDB chưa khởi chạy, schema chính chưa approved, business requirements chưa revalidated, API Master Contract chưa frozen và business implementation chưa bắt đầu. Vì vậy, các SPEC/AI_TASK mới cung cấp đủ bối cảnh để AI **khảo sát, đối chiếu, lập kế hoạch và chỉ triển khai phần đã được duyệt**. Những phần phụ thuộc quyết định còn DRAFT/CANDIDATE/TBD phải dừng ở trạng thái BLOCKED; không được bịa để tuyên bố có thể code ngay.

## Tài liệu legacy

Các file script/data và function docs cũ được giữ nguyên để bảo toàn lịch sử. Chúng không phải nguồn hướng dẫn Mini Web hiện hành. Luôn dùng các file có hậu tố `_MINI_WEB_`.
