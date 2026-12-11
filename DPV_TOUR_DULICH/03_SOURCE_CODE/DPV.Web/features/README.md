# Web Features Convention (`DPV.Web/features/`)

8 feature chuẩn đã dựng sẵn cho Giai đoạn 2:
`auth`, `tours`, `bookings`, `payments`, `custom-tours`, `profile`, `guide`, `manager`.

Mỗi feature gồm đúng 4 thư mục:

```text
features/<feature>/
  components/   # UI components chỉ thuộc feature này
  hooks/        # Hooks riêng của feature
  services/     # Hàm gọi Backend API cho feature (dùng base client từ @/lib/api)
  types/        # DTO/model TypeScript riêng của feature
```

- Route trong `app/` chỉ đóng vai trò routing, layout và compose feature components.
- Không tạo thêm feature trùng chức năng hoặc thư mục `services/` ở root khi đã có `lib/api/`.
