# DPV.Desktop — WPF Application (.NET 10 MVVM)

**Solution:** `DPV_DESKTOP.slnx`  
**Framework đã duyệt (ADR-007):** WPF, `.NET 10` (`net10.0-windows`) — MVVM  
**Quy ước tên (D3, D9):** Giữ nguyên tên project `DPV_DESKTOP`.

## 1. Cấu trúc Solution & nơi đặt Class mới

| Thành phần | Đường dẫn | Nhiệm vụ |
|---|---|---|
| `DPV_DESKTOP` | `DPV_DESKTOP/` | Ứng dụng WPF chính. |
| `DPV.Desktop.UnitTests` | `tests/DPV.Desktop.UnitTests/` | Unit tests (xUnit) cho ViewModels, Commands, Converters và Services. |

### Thư mục trong `DPV_DESKTOP/`
- `Views/` — XAML Windows/UserControls (giữ code-behind tối thiểu).
- `ViewModels/` — Trạng thái màn hình, binding properties, commands, gọi `Services/`.
- `Models/` — DTO / UI display models phục vụ binding.
- `Services/` — HTTP API clients gọi **DPV Backend API**, auth/session, dialog/file services.
- `Navigation/` — Điều hướng giữa các View/ViewModel.
- `Commands/` — RelayCommand / AsyncCommand dùng chung.
- `Converters/` — `IValueConverter` / `IMultiValueConverter`.
- `Resources/` — ResourceDictionaries (styles, colors, typography, templates, icons).

## 2. Quy ước phân nhóm `Views/` và `ViewModels/` theo vai trò

Khi triển khai màn hình thực tế theo từng Task, tổ chức subfolder trong `Views/` và `ViewModels/` theo đúng 4 vai trò nội bộ của Desktop:

- `admin` (`Views/Admin/`, `ViewModels/Admin/`) — Quản trị tài khoản, phòng ban, danh mục, báo cáo tổng quan.
- `department-manager` (`Views/DepartmentManager/`, `ViewModels/DepartmentManager/`) — Quản lý nhân sự phòng ban, yêu cầu cần xử lý.
- `manager` (`Views/Manager/`, `ViewModels/Manager/`) — Quản lý đợt khởi hành, phân công HDV, yêu cầu tour riêng, xử lý sự cố.
- `guide` (`Views/Guide/`, `ViewModels/Guide/`) — Tour được phân công, cập nhật tiến độ, báo cáo sự cố.

## 3. Nguyên tắc bắt buộc

- **Desktop chỉ gọi DPV Backend API.** Tuyệt đối không đặt nghiệp vụ Backend, không cài MongoDB driver và không truy vấn MongoDB trực tiếp trong Desktop.
- Không cài thêm package ngoài phạm vi Task được duyệt.

## 4. Lệnh build và test

```bash
cd 03_SOURCE_CODE/DPV.Desktop
dotnet build DPV_DESKTOP.slnx
dotnet test DPV_DESKTOP.slnx
```
