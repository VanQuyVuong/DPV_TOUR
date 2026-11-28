# MOBILE RULES — Flutter Application

**Project root:** `03_SOURCE_CODE/DPV.Mobile/dpv_mobile/`  
**Quyết định liên quan:** `ADR-007` (APPROVED)

## 1. Cấu trúc thư mục chuẩn
- `lib/app/` — `router/`, `theme/`, app bootstrap.
- `lib/core/` — `config/`, `constants/`, `errors/`, `network/`, `storage/`, `utils/`.
- `lib/features/<feature_name>/` — thống nhất 3 tầng `data/{models,datasources,repositories}`, `domain/{entities,repositories}`, `presentation/{screens,widgets,state}`.
- `lib/shared/` — `widgets/`, `models/`, `extensions/`.
- `test/` — `unit/`, `widget/`, `widget_test.dart`.

## 2. Quy tắc bắt buộc
- Giữ nguyên tên project `dpv_mobile` và công nghệ Flutter (ADR-007).
- Mobile chỉ gọi DPV Backend API; tuyệt đối không kết nối trực tiếp MongoDB.
- Không cài thêm package ngoài `pubspec.yaml` và không tự viết nghiệp vụ khi chưa có Task/API contract được duyệt.
- Không đặt HTTP calls trực tiếp trong Widget/Screen; bảo vệ token bằng secure storage; xin quyền thiết bị tối thiểu.
- Khi thiếu folder/interface dùng chung, báo reviewer.
- Verify trước khi bàn giao: `flutter analyze` và `flutter test` (tại `03_SOURCE_CODE/DPV.Mobile/dpv_mobile`).
