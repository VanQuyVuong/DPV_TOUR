# Flutter Features Convention (`lib/features/`)

8 feature chuẩn đồng bộ với Web (dùng `snake_case` theo chuẩn Dart):
`auth`, `tours`, `bookings`, `payments`, `custom_tours`, `profile`, `guide`, `manager`.

Mỗi feature tuân theo cấu trúc 3 tầng thống nhất:

```text
lib/features/<feature_name>/
  data/          # models, datasources (gọi qua lib/core/network), repositories impl
  domain/        # entities, abstract repositories
  presentation/  # screens, widgets, state
```

- Tên file dùng `snake_case.dart` theo chuẩn Dart.
- Không đặt logic gọi HTTP trực tiếp trong Widget/Screen; không kết nối MongoDB trực tiếp.
- Không duplicate business rules của Backend.
