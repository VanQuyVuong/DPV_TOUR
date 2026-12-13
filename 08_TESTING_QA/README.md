# DPV Testing & QA Structure

Tài liệu này liên kết cấu trúc **QA & Test Documentation (`08_TESTING_QA/`)** với các **Automated Test Projects trong `03_SOURCE_CODE/`**.

## 1. Cấu trúc tài liệu & bằng chứng QA (`08_TESTING_QA/`)

| Thư mục / File | Mục đích |
|---|---|
| `TEST_STRATEGY.md` | Chiến lược kiểm thử 8 tầng (Unit, Integration, API, Concurrency, UI, E2E, Security, Performance). |
| `TEST_DATA_POLICY.md` | Chính sách dữ liệu test synthetic, cô lập môi trường, cấm test trên production. |
| `TEST_EVIDENCE_POLICY.md` | Quy chuẩn lưu bằng chứng kiểm thử. |
| `test-cases/` | Đặc tả test case theo module/nền tảng và traceability matrix (`QA-001`, `QA-002`). |
| `automation/` | Kế hoạch & script kiểm thử tự động liên nền tảng (API/E2E/Performance). |
| `test-runs/` | Nhật ký thực thi test theo ngày/sprint/build. |
| `evidence/` | Ảnh chụp, log lệnh build/test, báo cáo lỗi gắn với Task ID. |

## 2. Cấu trúc Automated Test Projects trong Source Code (`03_SOURCE_CODE/`)

| Nền tảng | Test Project / Folder | Công cụ | Phạm vi |
|---|---|---|---|
| **Backend (.NET 10)** | `DPV.Backend/tests/DPV.UnitTests/` | xUnit | Unit tests cho `DPV.Domain` & `DPV.Application` (`Domain/`, `Application/`). |
| **Backend (.NET 10)** | `DPV.Backend/tests/DPV.IntegrationTests/` | xUnit | Integration tests cho API pipeline & Persistence (`Api/`, `Persistence/`). |
| **Backend (.NET 10)** | `DPV.Backend/tests/DPV.ArchitectureTests/` | xUnit | Kiểm tra tự động ranh giới layer Modular Monolith bằng reflection & chống circular dependency. |
| **Desktop (WPF .NET 10)** | `DPV.Desktop/tests/DPV.Desktop.UnitTests/` | xUnit | Unit tests cho ViewModels, Commands, Converters, Services. |
| **Mobile (Flutter)** | `DPV.Mobile/dpv_mobile/test/` (`unit/`, `widget/`, `widget_test.dart`) | `flutter_test` | Unit & Widget tests cho Dart/Flutter. |
| **Web (Next.js/React)** | `DPV.Web/tests/` | Sẽ chốt trong `WEB-001` | Unit, component & E2E tests cho frontend. |

## 3. Quy tắc bắt buộc

- Không tuyên bố PASS khi chưa chạy lệnh kiểm thử thực tế và ghi nhận kết quả.
- Không chạy integration test ghi dữ liệu thật hoặc kết nối production.
- Mọi tính năng mới phải đi kèm test tương ứng trước khi chuyển Task sang `DONE`.
