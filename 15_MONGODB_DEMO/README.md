# DPV TOUR Mini Web — Bộ tài liệu phạm vi và triển khai (5 Vai trò)

> **Định hướng cốt lõi:** Mini Web là một **vertical slice thu gọn của DPV TOUR gốc** dùng chung **1 repository, 1 Backend ASP.NET Core .NET 10, 1 Frontend Next.js và 1 MongoDB Schema V2 (`dpv_tour_dulich`, 57 collections)**. Không phải ứng dụng demo độc lập và không có database/schema riêng cho từng vai trò.
>
> **Trạng thái tài liệu:** Working baseline đã đồng bộ cho **5 vai trò** (`ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`, `KHACH_HANG`) theo tình trạng code và nhánh Git thực tế. Các mục vẫn còn `DRAFT` / `REVIEW_REQUIRED` / `TBD` trong tài liệu gốc (`00_PROJECT_CONTROL/`, `02_BUSINESS/`, `05_API/`, `06_SECURITY/`, `13_DECISIONS/`) **không** được tự coi là đã `APPROVED`.

---

## 1. Bắt đầu đọc theo thứ tự

1. Tài liệu gốc của dự án: [AGENTS.md](../AGENTS.md), [PROJECT_STATUS.md](../00_PROJECT_CONTROL/PROJECT_STATUS.md), [SOURCE_OF_TRUTH.md](../00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md), [DECISION_LOG.md](../13_DECISIONS/DECISION_LOG.md).
2. Tài liệu kiến trúc & handoff Mini Web: [00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md](00_MINI_WEB_IMPLEMENTATION_BLUEPRINT.md) và [TEAM_HANDOFF.md](TEAM_HANDOFF.md).
3. Thiết kế phạm vi, phân quyền, Auth & mô hình dữ liệu: [01_DESIGN/DEMO_SCOPE.md](01_DESIGN/DEMO_SCOPE.md), [01_DESIGN/ROLE_PERMISSION.md](01_DESIGN/ROLE_PERMISSION.md), [01_DESIGN/AUTH_FLOW.md](01_DESIGN/AUTH_FLOW.md), [01_DESIGN/COLLECTION_MODEL.md](01_DESIGN/COLLECTION_MODEL.md).
4. Hợp đồng dùng chung & quy tắc Vibe Coding song song: toàn bộ thư mục [COMMON/](COMMON/README.md).
5. README đúng vai trò được giao:
   - [ADMIN/README.md](ADMIN/README.md) (`ADM-01`..`ADM-05`)
   - [MANAGER/README.md](MANAGER/README.md) (`MGR-01`..`MGR-03`)
   - [TRUONG_BAN/README.md](TRUONG_BAN/README.md) (`TB-01`..`TB-06`, hoãn `TB-07`)
   - [HDV/README.md](HDV/README.md) (`HDV-01`..`HDV-03`, hoãn `HDV-04`..`HDV-06`)
   - [CUSTOMER/README.md](CUSTOMER/README.md) (`CUS-01`..`CUS-05`)
6. Với các phân hệ có bộ Function SPEC/AI_TASK (`ADMIN`, `MANAGER`, `CUSTOMER`), **chỉ dùng cặp có hậu tố `_MINI_WEB_SPEC.md` và `_MINI_WEB_AI_TASK.md`** (đối chiếu thêm với phần cập nhật trạng thái thực tế trong README từng vai trò). Không dùng file POC cũ không có hậu tố `_MINI_WEB_`.

---

## 2. Bộ chức năng Mini Web theo 5 vai trò (Đồng bộ thực tế)

| Vai trò (`ma_vai_tro`) | Function IDs trong phạm vi | Trạng thái xác minh thực tế từ code/nhánh Git | Tài liệu vai trò |
|---|---|---|---|
| `ADMIN` | `ADM-01`..`ADM-05` | **Đã có code & test** (`ADM-01`..`ADM-05` trên nhánh `feature/admin-management` @ `b6d6b9e`; chưa merge `develop`/`main`) | [ADMIN/README.md](ADMIN/README.md) |
| `QUAN_LY_TONG` | `MGR-01`..`MGR-03` | **Đang phát triển riêng / chưa có Backend API & Web thật trên nhánh hiện tại** (Web `/role/quan-ly-tong` mới là placeholder; `feature/Vuong_fe_manager` là template WPF cũ) | [MANAGER/README.md](MANAGER/README.md) |
| `TRUONG_BAN` | `TB-01`..`TB-06` *(hoãn `TB-07`)* | **Đã có code & test trên nhánh/worktree riêng chờ tích hợp** (`feature/truong-ban-module` @ `6c281ab`; `/department-head/*` trên nhánh chính chỉ là UI mock cũ) | [TRUONG_BAN/README.md](TRUONG_BAN/README.md) |
| `HDV` | `HDV-01`..`HDV-03` *(hoãn `HDV-04`..`HDV-06`)* | **Đã có code & test trên nhánh/worktree riêng chờ tích hợp** (`feature/hdv-module` @ `9cc8a37`; `/guide/*` trên nhánh chính chỉ là UI mock cũ) | [HDV/README.md](HDV/README.md) |
| `KHACH_HANG` | `CUS-01`..`CUS-05` | **`CUS-01`/`CUS-02` (Auth Email OTP + Login + `/me`) đã có code thật** trên `origin/main` & `origin/develop`. **`CUS-03`..`CUS-05` đang phát triển riêng / chưa có Backend API thật trên nhánh hiện tại** (`/customer/*` mới là UI mock cũ) | [CUSTOMER/README.md](CUSTOMER/README.md) |

> **Lưu ý về tài liệu chỉ mục cũ:** [FUNCTION_DOCS_REBUILD_PLAN.md](FUNCTION_DOCS_REBUILD_PLAN.md) là bản kiểm đếm lịch sử thời điểm nhánh `update3` (chỉ liệt kê 13 cặp SPEC/AI_TASK của `ADM`, `MGR`, `CUS`). Phạm vi 5 vai trò hiện hành bao gồm thêm `TRUONG_BAN` và `HDV` theo bảng trên.

---

## 3. Ranh giới bắt buộc & Chức năng đã cắt giảm

- **Luồng runtime duy nhất:** `Next.js Web → ASP.NET Core .NET 10 Backend (/api/v1) → MongoDB Schema V2 (dpv_tour_dulich, 57 collections)`.
- **Tuyệt đối cấm:**
  - Tạo database `DPV_MongoDB_Demo` hoặc database/schema riêng cho từng vai trò.
  - Dùng `15_MONGODB_DEMO/scripts/01_init_demo.js`, `02_verify_demo.js`, `data/` hoặc POC collections (`accounts`, `customer_profiles`, `email_otp_challenges`, `refresh_sessions`, `audit_logs`) làm nguồn triển khai.
  - Cho Frontend kết nối trực tiếp MongoDB hoặc tự tạo collection/field/enum/permission/state/endpoint chưa xác nhận.
  - Khôi phục các chức năng đã cắt giảm ngoài phạm vi Mini Web: **cổng thanh toán tiền thật / lưu tài khoản ngân hàng cá nhân trên Git, hoàn tiền (`HOAN_TIEN`), đối soát kế toán, báo cáo doanh thu / BI tài chính, nhân sự / chấm công / lương / hoa hồng, nhà cung cấp / vận tải / khách sạn, CRM / chat / marketing / loyalty, GPS theo dõi trực tiếp, Flutter Mobile app**. *(Lưu ý: Khách hàng vẫn **giữ đầy đủ** luồng thương mại cốt lõi gồm Yêu thích `TOUR_YEU_THICH`, Giỏ hàng tạm phía Web, Đặt tour `BOOKING`, Thanh toán mô phỏng lưu thật vào `THANH_TOAN` và Hóa đơn/Phiếu xác nhận + QR từ snapshot `BOOKING` + `THANH_TOAN` — không thêm collection ngoài 57 collections Schema V2. WPF Desktop sẽ tích hợp giai đoạn sau dùng chung Backend API.)*

---

## 4. Quy tắc phối hợp song song & Tài liệu legacy

- 5 phân hệ phát triển độc lập theo từng vai trò (3 worktree cho `ADMIN`/`TRUONG_BAN`/`HDV` và 2 thành viên phụ trách `QUAN_LY_TONG`/`KHACH_HANG`), nhưng **bắt buộc dùng chung hợp đồng Auth, Schema V2, Error Envelope, Shared API Client và không tự ý sửa đồng thời các file dùng chung** — xem chi tiết tại [COMMON/04_VIBE_CODING_RULES.md](COMMON/04_VIBE_CODING_RULES.md) và [TEAM_HANDOFF.md](TEAM_HANDOFF.md).
- Các file script/data và cặp `*_SPEC.md` / `*_AI_TASK.md` cũ không có hậu tố `_MINI_WEB_` được giữ nguyên để bảo toàn lịch sử; không xóa và không dùng làm tài liệu triển khai hiện hành.
