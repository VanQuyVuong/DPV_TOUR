# DPV Tour Du Lịch – Structure & Team Guide

**Mục đích:** Giúp thành viên và AI Agent hiểu cấu trúc source code, biết mỗi thư mục/project dùng để làm gì và đặt class mới đúng vị trí.  
**Trạng thái:** Hướng dẫn cấu trúc đề xuất; cần đối chiếu với Solution thực tế và quyết định được duyệt trước khi xem là chuẩn chính thức.  
**Phạm vi hiện tại:** Chuẩn bị cấu trúc source. Chưa triển khai nghiệp vụ, chưa khởi chạy MongoDB, chưa tạo dữ liệu thật.

---

## 1. Nguyên tắc chung

1. Mỗi project/layer có trách nhiệm rõ ràng; không tạo project hoặc folder trùng chức năng.
2. Trước khi tạo folder/class mới, tìm trong Solution xem đã có nơi phù hợp chưa.
3. Không đặt nghiệp vụ quan trọng trong UI, Controller hoặc Infrastructure.
4. Các client Web/Mobile/Desktop gọi Backend API; không kết nối trực tiếp MongoDB.
5. MongoDB là hướng database đã chọn, nhưng schema/collection/index/script vẫn cần được thiết kế và duyệt riêng.
6. Không tự ý đổi framework, tên project, namespace, kiến trúc hoặc package lớn. Nếu cần, tạo đề xuất/ADR và xin duyệt.
7. Folder rỗng có thể không được Git theo dõi. Nếu cần giữ folder trống, dùng README.md hoặc .gitkeep.
8. Không commit secrets, connection strings có mật khẩu, token, file cache hoặc build output.
9. AI Agent không được tuyên bố build/test thành công nếu chưa chạy và có kết quả.
10. “Folder structure complete” không đồng nghĩa chức năng đã code hoặc đã kiểm thử.

## 2. Tổng quan source code

```text
03_SOURCE_CODE/
├── DPV.Web/       # Web client (Next.js/React hiện có trong source)
├── DPV.Backend/  # ASP.NET Core API và các layer Backend
├── DPV.Mobile/   # Mobile client (Flutter hiện có trong source)
├── DPV.Desktop/ # Desktop client (WPF hiện có trong source)
└── Shared/       # Chỉ chứa tài nguyên/contract thực sự dùng chung nếu đã thống nhất
```

Các tên thư mục trên mô tả vai trò. Không bắt buộc đổi tên thư mục/project hiện có nếu việc đổi tên gây rủi ro; phải kiểm tra Solution, project reference, namespace và đường dẫn trước.

## 3. Backend – các project/layer

Cấu trúc đích tham khảo:

```text
DPV.Backend/
├── DPV_BACKEND.slnx
├── src/
│   ├── DPV.Api/
│   ├── DPV.Application/
│   ├── DPV.Domain/
│   └── DPV.Infrastructure/
└── tests/
    ├── DPV.UnitTests/
    ├── DPV.IntegrationTests/
    └── DPV.ArchitectureTests/
```

Tên project cần khớp Solution hiện có; đây là tên gợi ý, không phải yêu cầu xóa/đổi project hiện tại ngay.

### 3.1 DPV.Api – HTTP/API layer

**Dùng để:** nhận HTTP request từ Web/Mobile/Desktop, định tuyến, cấu hình HTTP pipeline và trả HTTP response.

Folder thường gặp:
- `Controllers/`: endpoint/controller nhận request và gọi Application.
- `Middleware/`: xử lý request/response xuyên suốt pipeline, ví dụ exception handling, request logging.
- `Filters/`: hành vi áp dụng quanh controller/action nếu cần.
- `Extensions/`: phương thức mở rộng để gom cấu hình service/middleware.
- `Configuration/`: lớp đọc/đại diện cấu hình đã bind.

**Không đặt tại đây:** quy tắc nghiệp vụ booking/payment phức tạp, truy vấn MongoDB trực tiếp trong Controller, secret thật.

### 3.2 DPV.Application – use case/application layer

**Dùng để:** tổ chức các hành động nghiệp vụ mà hệ thống cung cấp, điều phối Domain và các interface dịch vụ.

Folder thường gặp:
- `Features/`: nhóm chức năng theo nghiệp vụ (Tours, Bookings, Payments...).
- `Commands/`: yêu cầu làm thay đổi trạng thái/dữ liệu, ví dụ tạo booking.
- `Queries/`: yêu cầu đọc dữ liệu, ví dụ tìm danh sách tour.
- `DTOs/`: dữ liệu đầu vào/đầu ra của use case; không nhất thiết giống database document.
- `Validators/`: kiểm tra dữ liệu và điều kiện đầu vào của use case.
- `Interfaces/`: interface mà Application cần, ví dụ abstraction repository hoặc service.
- `Common/`: thành phần dùng chung thật sự cho nhiều feature, không gom mọi thứ vào đây.

**Feature là gì?** Feature là một nhóm chức năng theo nghiệp vụ, ví dụ `Tours`, `Bookings`, `Payments`. Một feature có thể chứa các use case, DTO, validator và interface liên quan. Feature không phải một framework hay một project bắt buộc; đó là cách tổ chức code theo chức năng.

Ví dụ:
```text
Application/Features/Tours/
├── CreateTour/
│   ├── CreateTourCommand.cs
│   ├── CreateTourHandler.cs
│   └── CreateTourValidator.cs
├── GetTourById/
│   ├── GetTourByIdQuery.cs
│   └── GetTourByIdHandler.cs
└── DTOs/
```
Có thể dùng kiểu tổ chức khác nếu team đã chọn; không trộn nhiều kiểu tùy tiện trong cùng Backend.

### 3.3 DPV.Domain – nghiệp vụ cốt lõi

**Dùng để:** biểu diễn khái niệm và quy tắc nghiệp vụ độc lập với database, HTTP và UI.

Folder thường gặp:
- `Entities/`: đối tượng nghiệp vụ có định danh và vòng đời, ví dụ Tour, Booking.
- `ValueObjects/`: giá trị được xác định bởi các thuộc tính, ví dụ Money hoặc Address nếu nghiệp vụ cần.
- `Enums/`: tập trạng thái/loại cố định đã được nghiệp vụ duyệt.
- `Events/`: sự kiện nghiệp vụ nếu kiến trúc có sử dụng.
- `Exceptions/`: lỗi nghiệp vụ đặc thù.
- `Common/`: base entity hoặc abstraction chung thực sự cần thiết.

**Không đặt tại đây:** MongoDB driver, HTTP Controller, UI ViewModel, file cấu hình server.

### 3.4 DPV.Infrastructure – triển khai kỹ thuật

**Dùng để:** triển khai các interface mà Application/Domain cần, kết nối công nghệ ngoài.

Folder thường gặp:
- `Persistence/`: lưu trữ và truy xuất dữ liệu.
- `Persistence/MongoDB/`: cấu hình MongoDB, mapping, repository implementation, database registration.
- `Repositories/`: lớp thực thi truy vấn/lưu dữ liệu theo abstraction đã thống nhất.
- `Caching/`: cache hoặc Redis adapter khi cần.
- `Storage/`: lưu file/object storage.
- `Payments/`: tích hợp nhà cung cấp thanh toán.
- `Email/`, `Notifications/`: tích hợp gửi email/thông báo.
- `DependencyInjection/`: đăng ký implementation vào Dependency Injection container.

**Persistence là gì?** Persistence nghĩa là lưu trữ dữ liệu bền vững, để dữ liệu vẫn tồn tại sau khi ứng dụng tắt. Trong DPV, phần Persistence/MongoDB sẽ chịu trách nhiệm làm việc với MongoDB khi thiết kế và tích hợp database được duyệt. Hiện tại chưa cần chạy MongoDB hoặc tạo dữ liệu thật.

**Repository là gì?** Repository là lớp/abstraction cung cấp cách đọc và ghi dữ liệu theo nhu cầu ứng dụng, giúp use case không phải viết truy vấn database trực tiếp. Không nên tạo repository cho mọi class một cách máy móc; tuân theo quy ước được team chốt.

## 4. Các thuật ngữ code thường gặp

| Thuật ngữ | Giải thích ngắn | Ví dụ/vị trí thường gặp |
|---|---|---|
| Solution (.sln/.slnx) | Tệp gom và quản lý nhiều project trong IDE | Backend Solution |
| Project (.csproj) | Đơn vị build, có cấu hình framework và dependency | DPV.Api |
| Layer | Tầng có trách nhiệm riêng trong kiến trúc | API, Application, Domain, Infrastructure |
| Feature | Nhóm chức năng theo nghiệp vụ | Tours, Bookings |
| Module | Nhóm nghiệp vụ lớn có ranh giới rõ | Identity, Tours, Payments |
| Entity | Đối tượng nghiệp vụ có định danh | Booking |
| DTO | Data Transfer Object – cấu trúc dữ liệu truyền qua API/use case | CreateBookingRequest |
| Model | Tên chung cho đối tượng dữ liệu; cần xem ngữ cảnh cụ thể | API model, domain model |
| Controller | Nhận HTTP request, gọi use case, trả response | ToursController |
| Service | Lớp thực hiện một trách nhiệm; tên rộng, phải ghi rõ service làm gì | EmailSender, TourSearchService |
| Use case / Handler | Thực hiện một hành động ứng dụng cụ thể | CreateBookingHandler |
| Validator | Kiểm tra dữ liệu/điều kiện đầu vào | CreateBookingValidator |
| Repository | Abstraction/implementation đọc ghi dữ liệu | BookingRepository |
| Persistence | Cơ chế lưu dữ liệu bền vững | MongoDB persistence |
| Middleware | Thành phần xử lý request/response theo pipeline | ExceptionHandlingMiddleware |
| Dependency Injection (DI) | Cơ chế cung cấp dependency cho class thay vì tự tạo thủ công | đăng ký service ở startup/extensions |
| Interface | Hợp đồng mô tả các thao tác mà implementation phải cung cấp | IBookingRepository |
| Configuration | Cấu hình ứng dụng theo môi trường | appsettings / options |
| Authentication | Xác minh người dùng là ai | đăng nhập/token |
| Authorization | Kiểm tra người dùng được phép làm gì | role/permission/resource access |
| Rate Limiting | Giới hạn số request trong khoảng thời gian | giới hạn đăng nhập/API |
| CORS | Quy tắc trình duyệt cho phép web origin nào gọi API | cấu hình API |
| Unit Test | Kiểm tra đơn vị nhỏ, thường không cần dịch vụ thật | test Domain/Handler |
| Integration Test | Kiểm tra nhiều thành phần phối hợp | API + persistence test environment |
| Architecture Test | Kiểm tra quy tắc phụ thuộc giữa project/layer | Domain không tham chiếu Infrastructure |
| Seed data | Dữ liệu mẫu ban đầu cho môi trường test/dev | chưa tạo ở giai đoạn này |
| Migration | Thay đổi có kiểm soát cấu trúc/dữ liệu theo phiên bản | chỉ làm sau khi DB plan được duyệt |
| Mock/Fake | Đối tượng giả lập dependency trong test | giả lập repository |
| Build | Biên dịch project/solution | `dotnet build` |
| Handoff | Bàn giao công việc và trạng thái cho người/AI tiếp theo | task report |

## 5. Quy tắc đặt class mới

Trước khi tạo class:
1. Đọc task và acceptance criteria.
2. Tìm class/interface tương tự đã có.
3. Xác định class thuộc API, Application, Domain hay Infrastructure.
4. Tạo class trong feature/folder tương ứng; không tạo folder mới nếu folder hiện có đáp ứng.
5. Cập nhật test tương ứng.
6. Nếu không rõ vị trí, hỏi reviewer/lead trước; không tự tạo một cấu trúc mới.

Ví dụ một luồng tạo booking (minh họa, chưa phải nghiệp vụ DPV đã duyệt):
- API: `BookingsController` nhận request.
- Application: `CreateBookingCommand`/handler điều phối use case.
- Domain: `Booking` và quy tắc trạng thái.
- Infrastructure: implementation lưu booking vào MongoDB sau khi database được tích hợp.
- Tests: kiểm tra quy tắc Domain/handler và tích hợp persistence.

## 6. Web / Mobile / Desktop – vai trò folder

### Web (Next.js/React hiện có)
- `app/`: route, layout và page theo convention của Next.js.
- `features/`: code theo nghiệp vụ (tours, bookings, profile...).
- `components/`: UI component dùng chung.
- `services/` hoặc `lib/api/`: client gọi Backend API.
- `hooks/`: React hooks dùng chung.
- `types/`: TypeScript types/interfaces.
- `utils/`: hàm tiện ích thuần.
- `public/`: static assets.

Không đặt business rules quan trọng hoặc thông tin bí mật ở frontend.

### Mobile (Flutter hiện có)
- `lib/app/`: khởi tạo app, routing, theme.
- `lib/core/`: cấu hình, network, error handling, tiện ích nền.
- `lib/features/`: màn hình và logic theo feature.
- `lib/shared/`: widget/model dùng chung thật sự.
- `data/`: API/data source/repository implementation nếu team chọn phân lớp trong từng feature.
- `domain/`: entity/use case nếu team chọn Clean Architecture cho mobile.

Chốt một convention duy nhất trước khi chia task; không để mỗi thành viên chọn pattern riêng.

### Desktop (WPF hiện có)
- `Views/`: XAML UI.
- `ViewModels/`: trạng thái và hành vi trình bày theo MVVM.
- `Models/`: model dùng trong desktop, không tự động đồng nhất với Backend entity.
- `Services/`: dịch vụ desktop, ví dụ API client, dialog/navigation service.
- `Commands/`: command binding nếu cần.
- `Converters/`: value converters.
- `Resources/`: style, theme, resource.

Desktop gọi Backend API, không truy cập MongoDB trực tiếp.

## 7. Database và MongoDB – chưa triển khai ở giai đoạn cấu trúc

Thư mục tài liệu database có thể chuẩn bị:
```text
04_DATABASE/MongoDB/
├── design/
├── collections/
├── indexes/
├── validators/
├── scripts/
├── seed/
├── migrations/
└── verification/
```

Hiện tại chỉ chuẩn bị folder/tài liệu. **Không**:
- Khởi chạy MongoDB.
- Tạo database thật.
- Chạy script destructive.
- Tự suy ra schema từ code scaffold.
- Chuyển dữ liệu legacy khi chưa có migration plan được duyệt.

MongoDB sẽ được thiết kế riêng dựa trên nghiệp vụ, API contract, quan hệ dữ liệu, index, validation và yêu cầu giao dịch. Sau đó mới thiết lập môi trường local và kiểm thử.

## 8. Git – trước khi chia task

Trước khi push cấu trúc nền:
- Kiểm tra `.gitignore` của từng công nghệ.
- Không commit `.vs/`, `bin/`, `obj/`, `node_modules/`, `.next/`, `build/`, `.dart_tool/`, file IDE cache, secret và file build output.
- Không xóa `.git` lồng trong từng project một cách tự động; trước hết xác định repository nào là repo chính và có repo lồng không.
- Commit riêng phần structure/scaffolding.
- Ghi rõ build/test nào đã chạy và kết quả.
- Push lên branch cấu trúc, tạo Pull Request để reviewer duyệt trước khi giao task nghiệp vụ.

## 9. Definition of Done cho “Structure Setup”

Coi cấu trúc nền hoàn thành khi:
- [ ] Tất cả Solution/Project hiện có được kiểm kê.
- [ ] Project cần thiết đã được tạo hoặc có quyết định ghi rõ chưa tạo.
- [ ] Project references đúng, không có dependency vòng.
- [ ] Folder conventions được ghi rõ trong tài liệu.
- [ ] Không có class nghiệp vụ giả/placeholder gây hiểu nhầm là đã implement.
- [ ] Không khởi chạy MongoDB và không tạo database/data.
- [ ] `.gitignore` phù hợp, không đưa cache/build/secrets vào commit.
- [ ] Build các project có thể build được; lỗi môi trường được ghi rõ.
- [ ] AI instructions và `PROJECT_STATUS.md` cập nhật đúng.
- [ ] Có danh sách thay đổi, build/test evidence và việc còn lại.

---

## 10. Từ vựng nhanh

- **FE (Frontend):** phần giao diện người dùng.
- **BE (Backend):** phần xử lý API và nghiệp vụ phía server.
- **API:** cách các ứng dụng trao đổi dữ liệu với Backend.
- **DB (Database):** nơi lưu dữ liệu.
- **CRUD:** Create, Read, Update, Delete – tạo, đọc, cập nhật, xóa.
- **DI:** Dependency Injection – cơ chế cấp dependency cho class.
- **DTO:** dữ liệu dùng để truyền giữa các phần.
- **Persistence:** lưu trữ dữ liệu bền vững.
- **Infrastructure:** phần tích hợp công nghệ/hệ thống bên ngoài.
- **Scaffold:** bộ khung ban đầu do template/tool tạo ra; chưa phải chức năng hoàn chỉnh.
- **Convention:** quy ước chung mà toàn team phải tuân thủ.
- **ADR:** Architecture Decision Record – ghi lại quyết định kiến trúc, lý do và hệ quả.
