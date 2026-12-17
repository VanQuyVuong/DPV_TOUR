# AI Implementation & Parallel Vibe Coding Rules — DPV TOUR Mini Web (5 Vai trò)

Tài liệu này là quy chuẩn bắt buộc để **5 phân hệ phát triển độc lập nhưng vẫn đồng bộ** khi vibe coding trên cùng 1 repository `DPV_TOUR`.

---

## 1. Phân công sở hữu theo 5 vai trò

| Phân hệ | Chủ sở hữu / Agent | Phạm vi thư mục riêng được tự do phát triển (trong nhánh/worktree được giao) |
|---|---|---|
| `ADMIN` | ADMIN Agent | Backend: `Admin*Controller`, `Contracts/{Users,RolesAndPermissions,Reports}/Admin*`, `Features/{Users,RolesAndPermissions,Reports}/Admin*`, `AdminInfrastructureServiceCollectionExtensions.cs`, `AdminUsersServiceCollectionExtensions.cs`, tests riêng. Web: `app/role/admin/*`, `features/admin/*`. |
| `QUAN_LY_TONG` | Thành viên Manager | Backend: Controller/Contracts/Features/Repositories/DI extension/ReadDocuments riêng cho `MGR-01`..`MGR-03` (dùng tiền tố `Manager*` rõ ràng, không ghi đè file của `TRUONG_BAN`/`HDV`/`ADMIN`). Web: `app/role/quan-ly-tong/*`, `features/manager/*`. |
| `TRUONG_BAN` | TRUONG_BAN Agent | Backend: `DepartmentHeadController.cs`, `DepartmentHeadReadDocuments.cs`, `DepartmentHead*ServiceCollectionExtensions.cs`, `TourReview*` / `DepartmentHead*` handlers/repos/tests. Web: `app/role/truong-ban/*`, `features/department-head/*` (code thật, không đụng mock cũ). |
| `HDV` | HDV Agent | Backend: `GuidesController.cs`, `GuideReadDocuments.cs`, `Guide*ServiceCollectionExtensions.cs`, `Features/Guides/*`, `Contracts/Guides/*`, tests riêng. Web: `app/role/hdv/*`, `features/guide/*` (code thật, không đụng mock cũ). |
| `KHACH_HANG` | Thành viên Customer | Backend: Controller/Contracts/Features/Repositories/DI extension/ReadDocuments riêng cho `CUS-03`..`CUS-05` (tái sử dụng `AuthController` cho `CUS-01`/`CUS-02`). Web: `app/role/khach-hang/*`, `features/customer/*` (hoặc `features/{tours,bookings,profile}/*` theo cấu trúc chuẩn, không trộn mock). |

---

## 2. Quy tắc thành phần dùng chung & chống xung đột (BẮT BUỘC)

**KHÔNG ĐƯỢC để nhiều thành viên/Agent tự ý sửa đồng thời các thành phần dùng chung sau:**

| Nhóm thành phần dùng chung | File / Vị trí cụ thể | Quy tắc kiểm soát thay đổi |
|---|---|---|
| Auth & Authorization | `AuthController.cs`, `RoleWorkspacesController.cs`, `AuthServiceCollectionExtensions.cs`, `ActiveRoleAuthorizationHandler.cs`, `HttpContextCurrentUserService.cs` | **KHÓA CỨNG** — chỉ tái sử dụng; mọi sửa đổi phải qua Change Request riêng. |
| Error & API Common | `GlobalExceptionMiddleware.cs`, `DPV_BACKEND/Common/ApiError.cs`, `DPV.Application/Common/Exceptions/AppException.cs`, `PagedResult.cs` | **KHÓA CỨNG** — dùng chung RFC 9457 `ApiError`, không tạo envelope mới. |
| Shared Domain & Role Constants | `DPV.Domain/Entities/{Account,Role,AccountRoleAssignment,SystemAuditLog}.cs` | **KHÓA CỨNG** — hằng số riêng của phân hệ đặt trong file riêng của phân hệ (ví dụ `AdminAuditActions.cs`, `TourReviewRules.cs`, `GuideScheduleRules.cs`). |
| MongoDB Context, Collections & Shared Documents | `MongoCollectionNames.cs`, `MongoDbContext.cs`, `HoSoNhanSuDocument.cs`, `IAuthPersistence.cs`, `04_DATABASE/Mongodb/schema/*` | Mỗi phân hệ tạo file `*ReadDocuments.cs` cô lập và dùng `context.Database.GetCollection<T>(...)`; chỉ bổ sung tên collection vào `MongoCollectionNames.cs` khi đã thống nhất chính tả chuẩn Schema V2 và báo điều phối viên. |
| Dependency Injection & `Program.cs` | `DPV_BACKEND/Program.cs`, `DPV.Infrastructure/DependencyInjection/InfrastructureServiceCollectionExtensions.cs` | **KHÔNG sửa `InfrastructureServiceCollectionExtensions.cs`** — mỗi phân hệ tạo extension riêng (`Add<Role>Infrastructure()` gọi từ `Add<Role>Services()`) và chỉ xin thêm tối đa 1 dòng đăng ký trong `Program.cs` khi tích hợp. |
| API Master Contract & Decision Log | `05_API/API_MASTER_CONTRACT.md`, `13_DECISIONS/DECISION_LOG.md` | Không để 5 nhánh sửa đồng thời gây conflict; mỗi nhánh xuất bảng API contract trong báo cáo nghiệm thu để Điều phối viên gộp tập trung theo trình tự. |
| Shared Web Client, Auth & Layout | `DPV.Web/lib/api/auth-client.ts`, `DPV.Web/features/auth/*`, `DPV.Web/app/layout.tsx`, `DPV.Web/package.json` | **KHÓA CỨNG** — Web dùng chung `apiRequest`, `AuthApiError`, `OFFICIAL_ROLE_ROUTES`. Mỗi vai trò tự quản lý Shell/Sidebar riêng theo cùng chuẩn cố định viewport (`h-screen`/`h-dvh`, header & footer `shrink-0`, menu giữa `flex-1 min-h-0 overflow-y-auto`). |

### Quy trình Change Request khi buộc phải sửa file dùng chung
1. Nêu chính xác đường dẫn file bị ảnh hưởng.
2. Nêu rõ lý do kỹ thuật và nội dung dự kiến thay đổi.
3. Đánh giá tác động tới 4 phân hệ còn lại.
4. Xác định rõ Agent/thành viên chịu trách nhiệm sửa và **chờ chủ dự án / Điều phối viên phê duyệt trước khi sửa**.

---

## 3. Quy tắc Git, Worktree & An toàn mã nguồn

- **Các Git Worktree và nhánh độc lập KHÔNG tự động nhận commit của nhau.** Mọi tích hợp phải đi qua quy trình review, merge tuần tự và kiểm thử tổng thể theo Git workflow.
- Trước khi làm bất kỳ việc gì: chạy `git branch --show-current`, `git status --short`, `git rev-parse HEAD` (và `git worktree list` nếu dùng worktree). Bảo toàn tuyệt đối thay đổi chưa commit của người dùng.
- **Không** chạy `git reset`, `git clean`, `git checkout` làm mất thay đổi, `git stash` tự ý, `rebase`, `force-push`, xóa file người dùng, tự ý merge vào `main`/`develop`, hoặc push khi chưa được yêu cầu.
- **Không** tự cài package mới (NuGet/npm), chạy migration/seed hay thao tác DB live ngoài phạm vi được duyệt.
- **Không** khôi phục chức năng đã cắt giảm (cổng thanh toán tiền thật / lưu thông tin ngân hàng cá nhân lên Git, hoàn tiền tự động, đối soát kế toán, doanh thu/BI, HR/lương, CRM, GPS, Mobile). *(Riêng luồng Khách hàng vẫn giữ Yêu thích `TOUR_YEU_THICH`, Giỏ hàng Web 1A, Đặt tour `BOOKING`, Thanh toán mô phỏng `THANH_TOAN` 3A và Hóa đơn + QR 2A.)*
- **Không** coi UI prototype mock (`app/customer/*`, `app/department-head/*`, `app/guide/*`, `*.mock.ts`) hay folder scaffold rỗng là tính năng đã hoàn thành.
- Tuân thủ nghiêm kiến trúc Clean Architecture (`DPV.Domain` → `DPV.Application` → `DPV.Infrastructure` → `DPV_BACKEND`, giữ `DPV.ArchitectureTests` PASS) và Next.js 16 (`03_SOURCE_CODE/DPV.Web/AGENTS.md` + `node_modules/next/dist/docs/`).

---

## 4. Báo cáo bắt buộc cuối mỗi phiên làm việc

Mỗi thành viên/AI Agent phải báo cáo trung thực:
1. File đã đọc và bằng chứng từ source/tài liệu hiện hành.
2. Danh sách file tạo/sửa/giữ nguyên và lý do (nêu rõ mọi file dùng chung đã chạm).
3. Kiểm soát phân quyền / ownership / scope đã triển khai ở Backend.
4. Lệnh build/lint/test đã chạy thực tế + kết quả thật (không tuyên bố PASS nếu chưa chạy).
5. Danh sách Commit SHA (nếu có commit) và các điểm còn `TBD`/`BLOCKED` chờ chủ dự án phê duyệt.
