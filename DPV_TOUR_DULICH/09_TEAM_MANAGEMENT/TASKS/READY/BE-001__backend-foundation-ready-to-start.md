# BE-001 — Backend Foundation

## 1. Task Information

| Field            | Value                     |
| ---------------- | ------------------------- |
| Task ID          | BE-001                    |
| Task Name        | Backend Foundation        |
| Category         | Backend                   |
| Priority         | HIGH                      |
| Status           | READY FOR ASSIGNMENT      |
| Planned Start    | 2026-12-10                |
| Assignee         | [Điền tên thành viên]     |
| Reviewer         | [Điền tên người kiểm tra] |
| Related Project  | DPV_TOUR_DULICH           |
| Target Framework | .NET 10                   |

## 2. Objective

Xây dựng nền tảng kỹ thuật ban đầu cho Backend của hệ thống DPV Tour Du Lịch.

Mục tiêu là chuẩn hóa cấu hình, Dependency Injection, logging, xử lý exception, health check, OpenAPI, CORS và các thành phần nền tảng cần thiết để các thành viên có thể phát triển những module nghiệp vụ ở các giai đoạn tiếp theo.

Task này chỉ tập trung vào Backend Foundation.

Không triển khai nghiệp vụ du lịch, xác thực người dùng, phân quyền hoặc tích hợp MongoDB trong phạm vi công việc này.

## 3. Repository Structure

Backend Solution:

`03_SOURCE_CODE/DPV.Backend/DPV_BACKEND.slnx`

Các project hiện có:

- `DPV_BACKEND/`: ASP.NET Core Web API.
- `DPV.Application/`: Application Layer.
- `DPV.Domain/`: Domain Layer.
- `DPV.Infrastructure/`: Infrastructure Layer.
- `tests/DPV.UnitTests/`: Unit Tests.
- `tests/DPV.IntegrationTests/`: Integration Tests.
- `tests/DPV.ArchitectureTests/`: Architecture Tests.

Lưu ý: Các project trên nằm cùng cấp theo cấu trúc solution hiện tại, không tự ý tạo lại project hoặc di chuyển thư mục.

## 4. Scope of Work

### 4.1. Dependency Injection

- Chuẩn hóa cách đăng ký service trong từng layer.
- Tạo hoặc hoàn thiện extension method đăng ký Dependency Injection.
- Đảm bảo API chỉ cần gọi các extension method phù hợp để đăng ký service.
- Giữ đúng nguyên tắc phụ thuộc giữa các layer.

Các vị trí có thể làm việc:

- `DPV.Application/DependencyInjection/`
- `DPV.Infrastructure/DependencyInjection/`
- `DPV_BACKEND/Program.cs`

Không đưa logic nghiệp vụ vào Program.cs.

### 4.2. Configuration and Options

- Chuẩn hóa cấu hình ứng dụng.
- Sử dụng Options Pattern khi phù hợp.
- Kiểm tra cấu hình bắt buộc khi ứng dụng khởi động.
- Không hard-code connection string, secret hoặc thông tin nhạy cảm.
- Phân biệt cấu hình Development và Production.

Không tự ý thêm thông tin bí mật vào Git.

### 4.3. Logging and Correlation ID

- Thiết lập logging thống nhất.
- Bổ sung khả năng theo dõi request bằng Trace ID hoặc Correlation ID.
- Đảm bảo thông tin log hữu ích khi xảy ra lỗi.
- Không ghi log mật khẩu, access token, refresh token hoặc dữ liệu nhạy cảm.

### 4.4. Global Exception Handling

- Xây dựng cơ chế xử lý exception tập trung.
- Không để exception chưa xử lý làm lộ stack trace hoặc thông tin nội bộ ra client.
- Phân biệt lỗi hệ thống và lỗi ứng dụng có thể dự đoán.
- Log exception ở phía server.
- Trả về response lỗi có cấu trúc thống nhất.

LƯU Ý QUAN TRỌNG:

Tài liệu `05_API/ERROR_RESPONSE_CONVENTION.md` hiện vẫn là Proposal.

Vì vậy, không tự ý chốt RFC 9457 / Problem Details hoặc một định dạng response lỗi khác thành tiêu chuẩn chính thức trong task này.

Nếu cần chọn định dạng response, hãy ghi nhận đề xuất và chờ người phụ trách dự án phê duyệt ADR tương ứng.

### 4.5. Health Check

Xây dựng hai endpoint:

- `GET /health/live`: Kiểm tra ứng dụng có đang hoạt động hay không.
- `GET /health/ready`: Kiểm tra ứng dụng đã sẵn sàng nhận request hay chưa.

Yêu cầu:

- Response rõ ràng, dễ kiểm tra.
- Không trả về trạng thái Database là Healthy nếu chưa có kết nối Database thực tế.
- Chưa tích hợp MongoDB thì không được giả lập kết quả kiểm tra MongoDB thành công.

### 4.6. OpenAPI

- Hoàn thiện cấu hình OpenAPI hiện có.
- Đảm bảo API có thể xuất tài liệu mô tả endpoint.
- Chỉ bật các giao diện hoặc tài liệu phục vụ phát triển theo cấu hình môi trường phù hợp.
- Không tự ý tạo API nghiệp vụ chưa được thống nhất trong API Contract.

### 4.7. CORS

- Xây dựng cấu hình CORS có thể điều chỉnh theo môi trường.
- Không sử dụng cấu hình cho phép tất cả origin trong Production.
- Không hard-code domain Frontend nếu chưa có thông tin chính thức.

### 4.8. Request Validation Foundation

- Chuẩn bị cơ chế validation dùng chung.
- Đảm bảo có thể mở rộng khi triển khai các module nghiệp vụ.
- Không tự ý thêm package NuGet mới khi chưa được Reviewer đồng ý.
- Không triển khai validation cho nghiệp vụ cụ thể trong task này.

### 4.9. Testing

Thực hiện kiểm tra:

- Dependency Injection đăng ký thành công.
- Configuration được đọc đúng.
- Global Exception Handling hoạt động.
- Health Check hoạt động.
- OpenAPI hoạt động trong môi trường Development.
- CORS áp dụng đúng cấu hình.
- Các kiểm thử hiện tại không bị ảnh hưởng.

Ưu tiên sử dụng các package và project test hiện có.

Nếu cần thêm package để xây dựng Integration Test Host, phải đề xuất và được Reviewer phê duyệt trước khi thay đổi `.csproj`.

## 5. Allowed Paths

Chỉ được chỉnh sửa các vị trí sau:

### API

`03_SOURCE_CODE/DPV.Backend/DPV_BACKEND/`

- `Program.cs`
- `Common/`
- `Configuration/`
- `Extensions/`
- `Middleware/`
- `Filters/`
- `appsettings.json`
- `appsettings.Development.json`

### Application

`03_SOURCE_CODE/DPV.Backend/DPV.Application/`

- `DependencyInjection/`
- `Common/`
- `Behaviors/`
- `Exceptions/`

### Infrastructure

`03_SOURCE_CODE/DPV.Backend/DPV.Infrastructure/`

- `DependencyInjection/`

Chỉ tạo các thành phần đăng ký DI cần thiết, không triển khai MongoDB.

### Tests

`03_SOURCE_CODE/DPV.Backend/tests/`

- `DPV.UnitTests/`
- `DPV.IntegrationTests/`

### Documentation

`03_SOURCE_CODE/DPV.Backend/README.md`

Có thể cập nhật hướng dẫn cấu hình, chạy ứng dụng và kiểm thử.

## 6. Forbidden Paths and Changes

Không chỉnh sửa hoặc tạo code trong các thư mục sai vị trí sau:

- `DPV_BACKEND/DPV.Application/`
- `DPV_BACKEND/DPV.Infrastructure/`
- `DPV_BACKEND/tests/`

Đây không phải vị trí project thực tế trong solution.

Không tự ý:

- Thay đổi cấu trúc solution `.slnx`.
- Thay đổi file `.csproj`.
- Thêm package NuGet.
- Thay đổi kiến trúc giữa các layer.
- Di chuyển hoặc xóa project hiện tại.

Nếu phát hiện cần thay đổi, phải báo Reviewer và chờ phê duyệt.

## 7. Out of Scope

Các nội dung sau KHÔNG thuộc BE-001:

### MongoDB

- Cài đặt MongoDB Driver.
- Tạo MongoDB Connection.
- Repository và Unit of Work.
- Tạo collection, index hoặc validator.
- Seed dữ liệu.
- Migration dữ liệu từ MySQL sang MongoDB.

### Authentication and Authorization

- Login / Register.
- JWT Access Token.
- Refresh Token.
- OTP / Email Verification.
- Session Management.
- Role / Permission.
- Authorization Policies.

### Business Modules

- User Management.
- Tour Management.
- Booking.
- Payment.
- Hotel.
- Restaurant.
- Guide.
- Review.
- Các module nghiệp vụ khác.

### API Contract

Không tự ý thiết kế hoặc triển khai endpoint nghiệp vụ khi chưa có API Contract được phê duyệt.

## 8. Acceptance Criteria

Task được xem là hoàn thành khi đáp ứng các tiêu chí:

1. Backend Foundation được tổ chức rõ ràng.
2. Dependency Injection hoạt động đúng.
3. Configuration được quản lý hợp lý.
4. Logging và Trace ID có thể sử dụng.
5. Global Exception Handling hoạt động.
6. Health Check hoạt động đúng mục đích.
7. OpenAPI hoạt động trong Development.
8. CORS có thể cấu hình theo môi trường.
9. Các kiểm thử hiện có không bị phá vỡ.
10. README được cập nhật đầy đủ.
11. Không vi phạm kiến trúc phân tầng.
12. Không triển khai các nội dung ngoài phạm vi task.

## 9. Required Verification

Chạy lệnh từ thư mục:

`03_SOURCE_CODE/DPV.Backend/`

Build:

```powershell
dotnet build DPV_BACKEND.slnx --nologo
```

Test:

```powershell
dotnet test DPV_BACKEND.slnx --nologo
```

Ghi nhận kết quả thực tế:

- Build: PASS / FAIL
- Test: PASS / FAIL
- Warning: [Ghi số lượng]
- Error: [Ghi số lượng]
- Issues: [Mô tả nếu có]

Không được ghi PASS nếu chưa thực sự chạy lệnh và kiểm tra kết quả.

## 10. Definition of Done

Trước khi bàn giao:

- [ ] Hoàn thành toàn bộ phạm vi BE-001.
- [ ] Build solution thành công.
- [ ] Test các project hiện có.
- [ ] Kiểm tra không làm hỏng Architecture Tests.
- [ ] Cập nhật README.
- [ ] Kiểm tra lại các file đã thay đổi.
- [ ] Không đưa secret vào Git.
- [ ] Không thêm package chưa được phê duyệt.
- [ ] Gửi Reviewer kiểm tra.

## 11. Handover Report

Sau khi hoàn thành, người thực hiện phải báo cáo:

1. Những file đã tạo.
2. Những file đã chỉnh sửa.
3. Các chức năng nền tảng đã hoàn thành.
4. Kết quả Build.
5. Kết quả Test.
6. Những vấn đề còn tồn tại.
7. Những đề xuất cần phê duyệt trước khi triển khai tiếp.

**End of BE-001**
