# DPV.Mobile — Flutter Application

**Project root:** `03_SOURCE_CODE/DPV.Mobile/dpv_mobile/`  
**Stack đã duyệt (ADR-007):** Flutter (Dart SDK `^3.13.5`, Material Design)  
**Quy ước tên (D3):** Giữ nguyên tên project `dpv_mobile`.

## 1. Cấu trúc thư mục chuẩn & nơi đặt file mới (`dpv_mobile/`)

```text
lib/
  main.dart              # Entry point
  app/                   # App bootstrap, router/, theme/
  core/                  # config/, constants/, errors/, network/, storage/, utils/
  features/              # <feature_name>/{data,domain,presentation}/ (xem lib/features/README.md)
  shared/                # widgets/, models/, extensions/
test/
  widget_test.dart       # Smoke test hiện có
  unit/                  # Unit tests
  widget/                # Widget tests
```

## 2. Nguyên tắc bắt buộc

- Mobile chỉ gọi **DPV Backend API**; tuyệt đối không kết nối trực tiếp MongoDB.
- Không triển khai nghiệp vụ hoặc cài thêm package ngoài `pubspec.yaml` khi chưa có Task/ADR được duyệt.
- Không tự ý chuyển đổi Flutter sang công nghệ khác.

## 3. Lệnh kiểm tra

```bash
cd 03_SOURCE_CODE/DPV.Mobile/dpv_mobile
flutter analyze
flutter test
```
