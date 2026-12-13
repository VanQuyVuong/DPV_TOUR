# DPV TOUR DU LICH — TASK ALLOCATION PLAN

## 1. Document Information

| Field      | Value                                                |
| ---------- | ---------------------------------------------------- |
| Project    | DPV_TOUR_DULICH                                      |
| Document   | Task Allocation Plan                                 |
| Start Date | 2026-12-10                                           |
| Status     | PROPOSED                                             |
| Version    | 1.0                                                  |
| Purpose    | Organize development tasks and team responsibilities |

## 2. Current Development Strategy

Dự án không triển khai đồng loạt tất cả các module nghiệp vụ.

Thay vào đó, nhóm sẽ:

1. Hoàn thiện Backend Foundation.
2. Xác định và thống nhất một nghiệp vụ ưu tiên để triển khai thử nghiệm.
3. Làm rõ yêu cầu và quy trình nghiệp vụ.
4. Xây dựng API Contract.
5. Rà soát thiết kế Database tương ứng.
6. Triển khai Backend và Frontend theo contract đã thống nhất.
7. Kiểm thử và đánh giá trước khi mở rộng sang nghiệp vụ tiếp theo.

Nguyên tắc:

- Không tự suy đoán nghiệp vụ còn thiếu.
- Không tự ý thay đổi kiến trúc đã thống nhất.
- Không triển khai API khi chưa có contract.
- Không tạo Database Schema mới khi chưa được duyệt.
- Mỗi công việc phải có Task ID và người chịu trách nhiệm.
- Các thay đổi ảnh hưởng kiến trúc cần Reviewer phê duyệt.

## 3. Task Allocation

### 3.1. Backend Foundation

| Field      | Value                     |
| ---------- | ------------------------- |
| Task ID    | BE-001                    |
| Task       | Backend Foundation        |
| Priority   | HIGH                      |
| Status     | READY FOR ASSIGNMENT      |
| Dependency | Existing Backend Solution |

Scope:

- Dependency Injection.
- Configuration and Options.
- Logging and Trace ID.
- Global Exception Handling.
- Health Check.
- OpenAPI.
- CORS.
- Request Validation Foundation.
- Backend README.
- Foundation Tests.

Output:

- Backend Foundation có thể chạy và kiểm thử.
- Có hướng dẫn cấu hình và chạy dự án.
- Sẵn sàng cho các module tiếp theo.

Không cần MongoDB để bắt đầu task này.

### 3.2. Business Analysis

| Field      | Value                                  |
| ---------- | -------------------------------------- |
| Task ID    | BA-001                                 |
| Task       | Select and Analyze First Business Flow |
| Priority   | HIGH                                   |
| Status     | TO DO                                  |
| Dependency | Existing Business Documents            |

Scope:

- Đọc tài liệu nghiệp vụ hiện có.
- Đề xuất một nghiệp vụ ưu tiên để triển khai.
- Xác định Actor.
- Xác định Business Rules.
- Xác định luồng xử lý chính.
- Xác định trạng thái dữ liệu.
- Xác định các trường hợp ngoại lệ.
- Làm rõ điều kiện thành công và thất bại.

Output:

- Business Flow được thống nhất.
- Danh sách Business Rules.
- State Transition.
- Acceptance Criteria.

Không tự tạo nghiệp vụ mới nếu tài liệu hiện tại chưa có căn cứ.

### 3.3. API Contract

| Field      | Value                                       |
| ---------- | ------------------------------------------- |
| Task ID    | API-001                                     |
| Task       | Define API Contract for First Business Flow |
| Priority   | HIGH                                        |
| Status     | BLOCKED BY BA-001                           |
| Dependency | BA-001                                      |

Scope:

- Xác định endpoint.
- Xác định HTTP Method.
- Xác định Request.
- Xác định Response.
- Xác định Validation Rules.
- Xác định Authentication Requirements nếu có.
- Xác định HTTP Status Codes.
- Xác định Error Cases.

Output:

- API Contract cho nghiệp vụ được chọn.
- Request / Response Examples.
- Danh sách lỗi dự kiến.

Không triển khai API nghiệp vụ trước khi contract được duyệt.

### 3.4. Database Design

| Field      | Value                        |
| ---------- | ---------------------------- |
| Task ID    | DB-001                       |
| Task       | Review and Design Data Model |
| Priority   | HIGH                         |
| Status     | BLOCKED BY BA-001            |
| Dependency | BA-001                       |

Scope:

- Đọc nghiệp vụ đã được thống nhất.
- Đối chiếu Database hiện có.
- Rà soát thiết kế MongoDB hiện tại.
- Xác định document structure.
- Xác định collection liên quan.
- Xác định quan hệ giữa các collection.
- Đề xuất indexes.
- Đề xuất validation rules.
- Xác định dữ liệu mẫu cần thiết.

Output:

- Data Dictionary.
- Document Structure.
- Collection Mapping.
- Index Proposal.
- Validation Proposal.
- Các vấn đề cần quyết định.

Lưu ý:

File schema 56 collections hiện tại chỉ là candidate, chưa mặc định được xem là thiết kế cuối cùng.

Không tự ý chạy script tạo hoặc cập nhật toàn bộ schema.

Không tự ý xóa Database hoặc dữ liệu hiện có.

### 3.5. Frontend Foundation

| Field      | Value                       |
| ---------- | --------------------------- |
| Task ID    | FE-001                      |
| Task       | Frontend Foundation         |
| Priority   | MEDIUM                      |
| Status     | READY FOR PLANNING          |
| Dependency | Existing Frontend Structure |

Scope:

- Rà soát cấu trúc Frontend.
- Chuẩn hóa API Base URL qua environment configuration.
- Chuẩn bị API Client dùng chung.
- Chuẩn bị xử lý lỗi API.
- Chuẩn bị trạng thái Loading.
- Chuẩn bị cơ chế quản lý cấu hình môi trường.
- Kiểm tra khả năng tích hợp với Backend.

Output:

- Frontend Foundation.
- API Client có thể tái sử dụng.
- Cấu hình môi trường rõ ràng.

Không tự ý triển khai các màn hình nghiệp vụ chưa có API Contract.

Không tự ý redesign giao diện hiện tại.

### 3.6. Quality Assurance

| Field      | Value                                  |
| ---------- | -------------------------------------- |
| Task ID    | QA-001                                 |
| Task       | Test Strategy and Smoke Test Checklist |
| Priority   | MEDIUM                                 |
| Status     | READY FOR PLANNING                     |
| Dependency | Existing Project Structure             |

Scope:

- Rà soát các project test hiện có.
- Kiểm tra khả năng Build.
- Kiểm tra các Architecture Tests.
- Chuẩn bị Smoke Test Checklist.
- Xác định cách ghi nhận lỗi.
- Chuẩn bị test checklist cho Backend Foundation.

Output:

- Smoke Test Checklist.
- Test Execution Report.
- Danh sách lỗi và vấn đề cần xử lý.

## 4. Tasks After Prerequisites

Các task sau chỉ được bắt đầu khi điều kiện tương ứng đã đáp ứng.

### DB-002 — Local MongoDB Environment

Điều kiện:

- Docker Engine hoặc MongoDB local đã được cài đặt.
- Kiểm tra được trạng thái hoạt động.
- Đã thống nhất Database Name.
- Đã kiểm tra cấu hình local.
- Đã thống nhất cách lưu trữ dữ liệu.

Phạm vi:

- Khởi động môi trường MongoDB local.
- Kiểm tra kết nối.
- Kiểm tra volume lưu trữ.
- Kiểm tra health.
- Ghi lại hướng dẫn sử dụng.

Không chạy schema candidate khi chưa được duyệt.

### BE-002 — MongoDB Integration

Điều kiện:

- DB-001 được duyệt.
- Database design được thống nhất.
- Có cấu hình MongoDB rõ ràng.
- Reviewer chấp thuận thay đổi cần thiết.

Phạm vi:

- MongoDB Driver.
- Connection Configuration.
- Database Registration.
- Repository Foundation nếu được kiến trúc yêu cầu.
- Kiểm tra kết nối và xử lý lỗi Database.

### BE-003 — Authentication and Authorization

Điều kiện:

- Role Matrix được thống nhất.
- Authentication Flow được thống nhất.
- API Security Requirements được xác nhận.
- Các quyết định kiến trúc liên quan được phê duyệt.

Phạm vi:

- Authentication.
- JWT.
- Refresh Token.
- Authorization.
- Role / Permission.
- Các chức năng bảo mật liên quan.

Không tự suy đoán quyền của từng vai trò.

### BE-FE-001 — First Business Vertical Slice

Điều kiện:

- BA-001 hoàn thành.
- API-001 được duyệt.
- DB-001 được duyệt.
- Backend Foundation đủ điều kiện.
- Frontend Foundation đủ điều kiện.

Phạm vi:

- Triển khai một luồng nghiệp vụ hoàn chỉnh.
- Kết nối Frontend và Backend.
- Kiểm thử request / response.
- Xử lý lỗi.
- Kiểm tra dữ liệu lưu trữ.

### QA-002 — API and Integration Testing

Điều kiện:

- API Contract đã được duyệt.
- Endpoint đã được triển khai.
- Có dữ liệu test phù hợp.

Phạm vi:

- API Testing.
- Validation Testing.
- Error Testing.
- Integration Testing.
- End-to-End Testing khi đủ điều kiện.

## 5. Recommended Execution Order

### Phase 1 — Preparation

Có thể thực hiện song song:

- BE-001: Backend Foundation.
- BA-001: Business Analysis.
- FE-001: Frontend Foundation.
- QA-001: Test Strategy.

### Phase 2 — Contract and Database

Sau khi BA-001 hoàn thành:

- API-001: API Contract.
- DB-001: Database Design Review.

Hai task này cần được đối chiếu với nhau trước khi phê duyệt.

### Phase 3 — Infrastructure

Sau khi Database Design được duyệt:

- DB-002: Local MongoDB Environment.
- BE-002: MongoDB Integration.

Không bắt buộc chờ toàn bộ nghiệp vụ hoàn thành mới chuẩn bị môi trường local, nhưng không được tích hợp theo schema chưa duyệt.

### Phase 4 — Business Implementation

Sau khi các điều kiện đầu vào hoàn tất:

- BE-003: Authentication and Authorization nếu nghiệp vụ yêu cầu.
- BE-FE-001: First Business Vertical Slice.
- QA-002: API and Integration Testing.

## 6. Work Assignment Rules

Mỗi task phải có:

- Task ID.
- Task Name.
- Assignee.
- Reviewer.
- Priority.
- Status.
- Dependencies.
- Allowed Paths.
- Acceptance Criteria.
- Handover Report.

Không tự ý giao hai thành viên cùng chỉnh sửa một nhóm file nếu chưa thống nhất cách phối hợp.

Mọi thay đổi ngoài Allowed Paths phải được Reviewer phê duyệt.

Các task phụ thuộc chưa hoàn thành phải được giữ trạng thái BLOCKED.

Không đánh dấu DONE khi chưa có bằng chứng kiểm tra.

## 7. First Working Day — 2026-12-10

Thứ tự thực hiện đề xuất:

1. Kiểm tra Git Status và xác nhận working tree.
2. Phân công người phụ trách BE-001.
3. Phân công người phụ trách BA-001.
4. Phân công người phụ trách FE-001 và QA-001 nếu đủ nhân lực.
5. Chạy Build và Test baseline để ghi nhận tình trạng ban đầu.
6. Kiểm tra Docker / MongoDB Environment.
7. Chốt nghiệp vụ ưu tiên đầu tiên.
8. Cập nhật trạng thái task và các vấn đề phát sinh.

Không chạy schema MongoDB 56 collections trong ngày đầu khi chưa được phê duyệt.

## 8. Project Decisions Required

Các vấn đề sau cần được xác nhận trước khi triển khai nghiệp vụ:

- Nghiệp vụ đầu tiên được chọn.
- API Contract tương ứng.
- Database Model tương ứng.
- Error Response Convention.
- Authentication Flow.
- Role and Permission Matrix.
- MongoDB Schema Version được phê duyệt.
- Cách triển khai và kiểm thử giữa các thành viên.

## 9. Status Tracking

| Task ID   | Task Name                        | Status                        | Assignee |
| --------- | -------------------------------- | ----------------------------- | -------- |
| BE-001    | Backend Foundation               | READY FOR ASSIGNMENT          | [TBD]    |
| BA-001    | Business Analysis                | TO DO                         | [TBD]    |
| API-001   | API Contract                     | BLOCKED BY BA-001             | [TBD]    |
| DB-001    | Database Design                  | BLOCKED BY BA-001             | [TBD]    |
| FE-001    | Frontend Foundation              | READY FOR PLANNING            | [TBD]    |
| QA-001    | Test Strategy                    | READY FOR PLANNING            | [TBD]    |
| DB-002    | Local MongoDB Environment        | BLOCKED BY DB-001 APPROVAL    | [TBD]    |
| BE-002    | MongoDB Integration              | BLOCKED BY DB-001 APPROVAL    | [TBD]    |
| BE-003    | Authentication and Authorization | BLOCKED BY SECURITY DECISIONS | [TBD]    |
| BE-FE-001 | First Business Vertical Slice    | BLOCKED BY BA/API/DB          | [TBD]    |
| QA-002    | API and Integration Testing      | BLOCKED BY IMPLEMENTATION     | [TBD]    |

## 10. Final Notes

Đây là kế hoạch phân chia công việc đề xuất, không thay thế các tài liệu kiến trúc, nghiệp vụ và quy định kỹ thuật chính thức của dự án.

Nếu phát hiện mâu thuẫn giữa task và tài liệu đã được phê duyệt, phải dừng phần công việc bị ảnh hưởng và báo Reviewer.

**End of Document**
