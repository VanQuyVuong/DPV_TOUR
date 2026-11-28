# DPV Tour Du Lịch — Project Foundation Pack

**Pack version:** 1.0.0  
**Created:** 2026-11-24  
**Status:** FOUNDATION DRAFT — cần nhóm/đại diện khách hàng rà soát và phê duyệt  
**Scope:** cấu trúc thư mục, tài liệu, quy tắc, mẫu quản lý, AI workflow, QA, hướng dẫn MongoDB. **Không chứa Solution Code.**

## Bắt đầu trong 5 phút

1. Đọc `00_PROJECT_CONTROL/START_HERE.md`.
2. Đọc `00_PROJECT_CONTROL/PROJECT_STATUS.md` để biết hiện trạng và việc tiếp theo.
3. Đọc `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md` để hiểu phạm vi DPV.
4. Thành viên đọc `14_TRAINING_GUIDES/PROJECT_ENGINEERING_PRINCIPLES.md`.
5. AI Agent đọc `AGENTS.md`, sau đó đọc đúng Task và tài liệu trong `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`.
6. Không chạy script database nào ngoài hướng dẫn local dev. Không kết nối production.

## Quyết định khởi tạo đã được người dùng xác nhận

| Hạng mục | Hướng hiện tại | Trạng thái |
|---|---|---|
| Web | React là hướng source hiện có; cấu trúc chờ | FOUND direction / implementation cần kiểm tra lại |
| Backend | ASP.NET Core Web API là hướng source hiện có | FOUND scaffold; chưa xác minh build/runtime |
| Mobile | Chưa chốt công nghệ | UNDECIDED |
| Desktop | Chưa chốt công nghệ | UNDECIDED |
| Database | Thiết kế lại MongoDB từ nghiệp vụ | DRAFT / chưa có schema được duyệt |
| Kiến trúc | Monorepo + Backend Modular Monolith là đề xuất baseline | PROPOSED |

## Quy tắc đọc trạng thái

- `FOUND`: đã thấy trong snapshot/tài liệu, không có nghĩa chạy được.
- `DRAFT`: nội dung đang soạn, cần review.
- `CANDIDATE`: phương án để đánh giá, chưa được phép dùng như chuẩn.
- `APPROVED`: người có thẩm quyền đã duyệt, cần ghi người/ngày/Decision ID.
- `VERIFIED`: có bằng chứng kiểm thử/kiểm tra cụ thể.
- `LEGACY`: chỉ để tra cứu, không dùng cho phát triển mới.
- `TBD/UNDECIDED`: chưa có quyết định.

## Không nằm trong phạm vi ZIP

Không tạo `.sln`, `.csproj`, `package.json`, Android Gradle project, Flutter project, WPF project hoặc source ứng dụng. Các thư mục nền tảng trong `03_SOURCE_CODE/` chỉ là placeholder và hướng dẫn tạo project.


## UX/UI and Task Assignment
- The old source snapshot already contained 51 UX/UI prototype folders with HTML and screenshots. They are preserved in `07_UI_UX/REFERENCE_DESIGNS/EXISTING_PROTOTYPES/`.
- These prototypes are FOUND assets, not automatically customer-approved final designs. Review `EXISTING_UX_UI_ASSET_REGISTER.md` and `SCREEN_INVENTORY.md`.
- `09_TEAM_MANAGEMENT/TASKS/TASK_CATALOG.md` contains detailed task cards by workstream. Copy a card to `ASSIGNED/`, fill in the member and reviewer, and optionally add the member name to the filename while retaining the Task ID.
