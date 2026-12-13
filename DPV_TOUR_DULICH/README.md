# DPV Tour Du Lịch — Project Foundation & Source Repository

**Repository version:** 1.0.0  
**Last documentation review:** 2026-12-09  
**Status:** PLATFORM SCAFFOLDING COMPLETE — sẵn sàng cho giai đoạn Discovery, Database Design và phát triển nền tảng theo Task được duyệt. Chưa triển khai các chức năng nghiệp vụ hoàn chỉnh.  
**Scope:** Monorepo bao gồm Backend ASP.NET Core .NET 10, Web Next.js, Mobile Flutter, Desktop WPF .NET 10, tài liệu dự án, thiết kế dữ liệu, API, QA, quy trình phát triển và AI workflow.

## Bắt đầu trong 5 phút

1. Đọc `00_PROJECT_CONTROL/START_HERE.md`.
2. Đọc `00_PROJECT_CONTROL/PROJECT_STATUS.md` để biết hiện trạng và việc tiếp theo.
3. Đọc `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md` để hiểu phạm vi DPV.
4. Thành viên đọc `14_TRAINING_GUIDES/PROJECT_ENGINEERING_PRINCIPLES.md`.
5. AI Agent đọc `AGENTS.md`, sau đó đọc đúng Task và tài liệu trong `10_AI_WORKFLOW/AI_CONTEXT_MAP.md`.
6. Không chạy script database ngoài hướng dẫn local development. Không kết nối production.
7. Không tự ý thay đổi kiến trúc, công nghệ, API contract, database schema hoặc cấu trúc project đã được thống nhất.

## 1. Định hướng nền tảng và trạng thái hiện tại

| Hạng mục             | Công nghệ / định hướng                              | Trạng thái                                                                                  |
| -------------------- | --------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| Backend              | ASP.NET Core Web API / .NET 10                      | Đã có solution và các layer project; build baseline được ghi nhận trong `PROJECT_STATUS.md` |
| Web                  | Next.js / React / TypeScript                        | Đã có project và feature-first scaffold                                                     |
| Mobile               | Flutter                                             | Đã có project và cấu trúc feature theo `data/domain/presentation`                           |
| Desktop              | WPF / .NET 10 / MVVM                                | Đã có solution và cấu trúc MVVM                                                             |
| Database             | MongoDB, thiết kế lại từ nghiệp vụ đã được xác nhận | Chưa có business schema được phê duyệt; chưa khởi chạy database                             |
| Backend Architecture | Modular Monolith                                    | Đang là đề xuất tại ADR-005; chưa được phê duyệt chính thức                                 |

### Trạng thái triển khai

- Đã hoàn thành nền tảng cấu trúc và module scaffolding cho 4 nền tảng.
- Backend, Desktop, Web và Mobile đã có kết quả build/static analysis được ghi nhận trong `00_PROJECT_CONTROL/PROJECT_STATUS.md`.
- Backend đã có cấu trúc 16 module; API Contracts được tách riêng khỏi Application DTOs.
- Web và Mobile đã có cấu trúc feature cơ bản.
- Chưa hoàn thành các chức năng nghiệp vụ thực tế.
- Yêu cầu nghiệp vụ, API contract và thiết kế dữ liệu vẫn cần được rà soát, xác nhận và phê duyệt trước khi triển khai.

**Lưu ý:** Có project, folder hoặc scaffold không đồng nghĩa với việc chức năng tương ứng đã được triển khai hoàn chỉnh hoặc sẵn sàng production.

## 2. Quy tắc đọc trạng thái

- `FOUND`: Đã thấy trong snapshot hoặc tài liệu, không có nghĩa là đã chạy được.
- `DRAFT`: Nội dung đang soạn, cần review.
- `CANDIDATE`: Phương án để đánh giá, chưa được phép dùng như chuẩn chính thức.
- `APPROVED`: Đã được người có thẩm quyền phê duyệt; cần ghi người duyệt, ngày và Decision ID.
- `VERIFIED`: Có bằng chứng kiểm thử hoặc kiểm tra cụ thể.
- `LEGACY`: Chỉ dùng để tra cứu, không mặc định sử dụng cho phát triển mới.
- `TBD/UNDECIDED`: Chưa có quyết định.

Không tự chuyển trạng thái tài liệu từ `DRAFT`, `CANDIDATE` hoặc `PROPOSED` sang `APPROVED` nếu chưa có xác nhận hợp lệ.

## 3. Phạm vi hiện tại của repository

Repository hiện tại bao gồm:

- Source projects và platform scaffolds cho Backend, Web, Mobile và Desktop.
- Tài liệu quản lý dự án, yêu cầu nghiệp vụ và kiến trúc.
- Tài liệu API, Security và Database.
- Tài liệu UX/UI và các prototype tham khảo.
- Tài liệu kiểm thử, quản lý công việc và quy trình phát triển.
- Hướng dẫn sử dụng AI Agent và quy tắc làm việc trong repository.
- MongoDB demo độc lập trong `15_MONGODB_DEMO/`.

Repository hiện chưa có đầy đủ:

- Các chức năng nghiệp vụ hoàn chỉnh đã được triển khai.
- API contracts được phê duyệt cho toàn bộ module.
- MongoDB business schema được phê duyệt.
- Bộ kiểm thử nghiệp vụ đầy đủ.
- Bằng chứng triển khai và vận hành production.
- Quy trình backup/restore production đã được xác minh.

Không được nhầm các project scaffold, tài liệu thiết kế hoặc dữ liệu demo với hệ thống production.

## 4. Nguyên tắc làm việc với Database

- Thiết kế MongoDB phải xuất phát từ nghiệp vụ, truy vấn thực tế và vòng đời dữ liệu đã được xác nhận.
- Không tự ý khởi chạy MongoDB, tạo collection, seed, migration hoặc dữ liệu production khi chưa có Task và hướng dẫn được duyệt.
- Không sử dụng schema trong `99_ARCHIVE/` làm schema hiện hành nếu chưa được review và phê duyệt.
- Không để Web, Mobile hoặc Desktop kết nối trực tiếp đến MongoDB; các nền tảng client chỉ giao tiếp với Backend API.
- `15_MONGODB_DEMO/` là khu vực demo riêng, không mặc định là database chính của hệ thống.

## 5. UX/UI and Task Assignment

- Snapshot nguồn trước đây đã có 51 thư mục prototype UX/UI với HTML và hình ảnh minh họa. Các tài sản này được lưu tại `07_UI_UX/REFERENCE_DESIGNS/EXISTING_PROTOTYPES/`.
- Các prototype là tài sản tham khảo đã được tìm thấy (`FOUND`), không mặc định là thiết kế cuối cùng đã được khách hàng phê duyệt.
- Rà soát `EXISTING_UX_UI_ASSET_REGISTER.md` và `SCREEN_INVENTORY.md` trước khi triển khai giao diện.
- `09_TEAM_MANAGEMENT/TASKS/TASK_CATALOG.md` chứa các task theo từng workstream.
- Khi giao việc, sao chép task phù hợp vào `ASSIGNED/`, điền thành viên và reviewer, giữ nguyên Task ID. Có thể thêm tên thành viên vào filename nhưng không được làm mất Task ID.

## 6. Quy tắc dành cho AI Agent và thành viên phát triển

1. Đọc `AGENTS.md` và `00_PROJECT_CONTROL/PROJECT_STATUS.md` trước khi thực hiện thay đổi.
2. Chỉ làm việc trong phạm vi Task được giao và `Allowed Paths`.
3. Không tự ý đổi tên, di chuyển hoặc xóa project, module, folder và file hiện có.
4. Không tự ý thay đổi API contract, database schema, role/permission hoặc business state.
5. Không cài thêm package hoặc tạo project mới nếu chưa được reviewer chấp thuận khi cần thiết.
6. Không ghi secret, token, mật khẩu, connection string thật hoặc dữ liệu cá nhân vào source code, log hay commit.
7. Không tuyên bố build/test thành công nếu chưa chạy lệnh và có kết quả thực tế.
8. Khi gặp tài liệu mâu thuẫn hoặc thiếu quyết định, cần báo reviewer/Project Owner thay vì tự suy diễn.

## 7. Tài liệu trạng thái và nguồn thông tin chính

- `00_PROJECT_CONTROL/PROJECT_STATUS.md`: Trạng thái triển khai và bằng chứng build/test.
- `00_PROJECT_CONTROL/PROJECT_OVERVIEW.md`: Tổng quan phạm vi dự án.
- `00_PROJECT_CONTROL/SOURCE_OF_TRUTH.md`: Quy tắc xác định nguồn thông tin chính thức.
- `AGENTS.md`: Quy tắc dành cho AI Agent và cấu trúc repository.
- `13_DECISIONS/`: Các quyết định kiến trúc và nhật ký quyết định.
- `09_TEAM_MANAGEMENT/TASKS/`: Danh sách task và trạng thái công việc.

Khi có khác biệt giữa tài liệu, không tự chọn một phương án làm chuẩn. Cần kiểm tra nguồn quyết định, trạng thái phê duyệt và trao đổi với người có thẩm quyền.
