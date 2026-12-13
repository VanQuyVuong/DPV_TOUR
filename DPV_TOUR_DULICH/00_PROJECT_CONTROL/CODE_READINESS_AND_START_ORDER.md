# DPV — Code Readiness & Start Order

**Đối tượng đánh giá:** Repository snapshot `DPV_TOUR_DULICH (8).zip`  
**Căn cứ trạng thái:** `00_PROJECT_CONTROL/PROJECT_STATUS.md` — cập nhật ngày 2026-11-28  
**Kết luận:** Đã hoàn thành platform scaffolding cho 4 nền tảng. Có thể tiếp tục công việc nền tảng theo Task được giao và bắt đầu Discovery/Database Design. Chưa đủ điều kiện để triển khai nghiệp vụ khi requirements, business rules, API contract và data model chưa được xác nhận.

## 1. Cấu trúc dự án hiện tại

Repository đã có cấu trúc cho 4 nền tảng:

| Nền tảng | Đường dẫn                               | Hiện trạng                                                                 |
| -------- | --------------------------------------- | -------------------------------------------------------------------------- |
| Backend  | `03_SOURCE_CODE/DPV.Backend/`           | ASP.NET Core Web API / .NET 10; có `DPV_BACKEND.slnx` và các layer project |
| Web      | `03_SOURCE_CODE/DPV.Web/`               | Next.js / React / TypeScript; có feature-first scaffold                    |
| Mobile   | `03_SOURCE_CODE/DPV.Mobile/dpv_mobile/` | Flutter; có cấu trúc `data/domain/presentation` theo feature               |
| Desktop  | `03_SOURCE_CODE/DPV.Desktop/`           | WPF / .NET 10; có `DPV_DESKTOP.slnx` và cấu trúc MVVM                      |

Backend hiện có 16 module trong `DPV.Application/Features/` và các API Contracts tương ứng trong `DPV_BACKEND/Contracts/`.

Không tự ý đổi tên, di chuyển hoặc tạo lại project/module hiện có. Tuân thủ `AGENTS.md` và các ADR đã được phê duyệt.

## 2. Build/Test baseline đã được ghi nhận

Theo mục **Verified Build & Test Baseline** trong `00_PROJECT_CONTROL/PROJECT_STATUS.md`:

| Nền tảng | Kiểm tra được ghi nhận                             | Kết quả                                                                  |
| -------- | -------------------------------------------------- | ------------------------------------------------------------------------ |
| Backend  | `dotnet build DPV_BACKEND.slnx --nologo`           | PASS — 0 Warning, 0 Error, 7 projects                                    |
| Backend  | `dotnet test DPV_BACKEND.slnx --no-build --nologo` | PASS — ArchitectureTests 5/5; UnitTests và IntegrationTests chưa có test |
| Desktop  | `dotnet build DPV_DESKTOP.slnx --nologo`           | PASS — 0 Warning, 0 Error, 2 projects                                    |
| Desktop  | `dotnet test DPV_DESKTOP.slnx --no-build --nologo` | Exit 0 — chưa có test                                                    |
| Web      | `npm run lint`, `npm run build`                    | PASS                                                                     |
| Mobile   | `flutter analyze`                                  | PASS — No issues found                                                   |

**Lưu ý:** Đây là kết quả được ghi nhận trong `PROJECT_STATUS.md` ngày 28/11/2026, không phải kết quả vừa được chạy lại trong lần rà soát tài liệu này. Khi chuẩn bị triển khai task mới, cần kiểm tra lại trên môi trường thực tế và cập nhật bằng chứng mới nếu có thay đổi.

UnitTests và IntegrationTests hiện chưa có test; vì vậy không được hiểu kết quả test hiện tại là đã kiểm thử đầy đủ nghiệp vụ.

## 3. Những phần chưa đủ điều kiện triển khai nghiệp vụ

Các nội dung sau vẫn cần được hoàn thiện và phê duyệt:

1. **Requirements:** `REQUIREMENTS_REGISTER.md` còn nội dung TBD; cần xác nhận phạm vi và yêu cầu với khách hàng/PO.
2. **Business Rules:** `BUSINESS_RULES_REGISTER.md` cần được hoàn thiện các quy tắc nghiệp vụ và điều kiện xử lý.
3. **Role/Permission:** Cần xác nhận role, quyền, ownership và phạm vi dữ liệu.
4. **API Contract:** `API_MASTER_CONTRACT.md` chưa được freeze; cần thống nhất endpoint, request, response, authentication, permission và error codes cho từng vertical slice.
5. **MongoDB:** Chưa có business schema được phê duyệt; cần thiết kế collections, indexes, validators và data lifecycle dựa trên nghiệp vụ đã xác nhận.
6. **Architecture:** `ADR-005` được `PROJECT_STATUS.md` ghi nhận là `PROPOSED`, chưa phải quyết định đã phê duyệt.
7. **UX/UI:** 51 prototype cần được rà soát để xác định thiết kế nào được sử dụng cho release.

Không tự điền giả định vào các tài liệu còn TBD. Khi chưa có thông tin, giữ trạng thái TBD và yêu cầu người có thẩm quyền xác nhận.

## 4. Công việc có thể bắt đầu

### 4.1. Backend Foundation — Task BE-001

Có thể tiếp tục Task `BE-001 — Backend Foundation` theo nội dung và `Allowed Paths` của task.

Phạm vi kỹ thuật được phép gồm:

- Cấu hình Dependency Injection.
- Options và application configuration.
- Structured logging.
- Health checks.
- Exception handling.
- Correlation/Trace ID.
- CORS theo cấu hình môi trường.
- OpenAPI.
- Validation pipeline.
- Smoke tests và integration tests cho các thành phần nền tảng.

Không mở rộng task sang chức năng nghiệp vụ nếu chưa có phê duyệt.

**Giới hạn:** Không triển khai Identity/JWT, role/permission nghiệp vụ, tour, departure, booking, payment, refund hoặc MongoDB repository trong Task BE-001.

### 4.2. Web shell

Có thể tiếp tục các công việc giao diện nền tảng không phụ thuộc nghiệp vụ, ví dụ layout, shared components và API client theo Task được giao.

Không tự triển khai luồng nghiệp vụ hoặc giả định API khi contract chưa được duyệt.

### 4.3. Discovery và Database Design

Có thể thực hiện các công việc phân tích, thu thập thông tin và thiết kế tài liệu:

- Xác nhận actor, role và quyền.
- Xác nhận nghiệp vụ tour, departure và booking.
- Xác nhận payment, refund và các trạng thái.
- Xác nhận báo cáo, media và yêu cầu lưu trữ.
- Thiết kế API contract cho vertical slice đầu tiên.
- Thiết kế MongoDB data model dựa trên nghiệp vụ đã xác nhận.

Tham khảo `01_PROJECT_DOCUMENTATION/DISCOVERY_REQUIRED_BEFORE_FEATURES.md`.

## 5. Trình tự triển khai đề xuất

1. Đọc `AGENTS.md`, `PROJECT_STATUS.md`, tài liệu kiến trúc và Task được giao.
2. Kiểm tra lại trạng thái source code và build/test baseline trên môi trường làm việc hiện tại.
3. Thực hiện Task nền tảng được giao, trước mắt là `BE-001` nếu Task vẫn được reviewer xác nhận.
4. Song song, PO/BA hoàn thiện requirements, business rules và role/permission cho vertical slice đầu tiên.
5. Chốt API contract của vertical slice đó.
6. Thiết kế MongoDB collections, indexes, validators và lifecycle tương ứng.
7. Sau khi các tài liệu được phê duyệt, triển khai vertical slice theo thứ tự:

   Domain → Application → Infrastructure → API Contract/Controller → Tests → Client Integration.

8. Cập nhật `PROJECT_STATUS.md` bằng kết quả thực tế sau mỗi giai đoạn.

## 6. Go / No-Go

| Công việc                                             | Trạng thái      | Điều kiện                                       |
| ----------------------------------------------------- | --------------- | ----------------------------------------------- |
| Kiểm tra và duy trì platform scaffolding              | GO              | Tuân thủ cấu trúc và Task                       |
| Backend Foundation                                    | GO có điều kiện | Có Task BE-001 và reviewer xác nhận phạm vi     |
| Web shell / shared API client                         | GO có điều kiện | Không phụ thuộc nghiệp vụ chưa được duyệt       |
| Discovery nghiệp vụ                                   | GO              | Làm rõ với PO/khách hàng                        |
| Thiết kế API cho vertical slice                       | GO có điều kiện | Có requirements và business rules đã xác nhận   |
| Thiết kế MongoDB business schema                      | GO có điều kiện | Dựa trên nghiệp vụ đã xác nhận; cần phê duyệt   |
| Code tour/booking/payment/refund/permission nghiệp vụ | NO-GO           | Chờ requirements, state, API và data được duyệt |
| Tạo production database, schema hoặc seed             | NO-GO           | Chưa có phê duyệt và quy trình production       |

## 7. Nguyên tắc an toàn

- Không xóa hoặc tạo lại solution/project hiện có.
- Không tự ý đổi tên hoặc di chuyển module.
- Không chạy migration, seed hoặc script tác động đến production.
- Không sử dụng schema/API trong `99_ARCHIVE/` làm chuẩn hiện hành khi chưa được review.
- Không commit secret hoặc thông tin kết nối thật.
- Không tuyên bố hoàn thành nếu chưa có build/test evidence.
- Nếu phát hiện tài liệu thiếu hoặc mâu thuẫn, dừng ở phạm vi bị ảnh hưởng và báo reviewer.

**Kết luận:** DPV đã có nền tảng source code cho 4 nền tảng và build baseline được ghi nhận. Giai đoạn tiếp theo cần tập trung vào Backend Foundation theo Task, Discovery nghiệp vụ, API contract và MongoDB design. Chỉ triển khai business features sau khi các đầu vào tương ứng được xác nhận và phê duyệt.
