# DESKTOP RULES — WPF .NET 10 (MVVM)

**Solution:** `03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP.slnx`  
**Quyết định liên quan:** `ADR-007` (APPROVED)

## 1. Cấu trúc thư mục chuẩn (MVVM)
- `DPV_DESKTOP/Views/` — XAML Windows & UserControls (code-behind tối thiểu).
- `DPV_DESKTOP/ViewModels/` — Presentation state, binding properties, commands.
- `DPV_DESKTOP/Models/` — DTO / UI models.
- `DPV_DESKTOP/Services/` — Backend API clients và desktop services (auth, dialog, navigation).
- `DPV_DESKTOP/Navigation/`, `Commands/`, `Converters/`, `Resources/`.
- `tests/DPV.Desktop.UnitTests/` — xUnit tests cho ViewModels, Commands, Converters, Services.

## 2. Quy tắc bắt buộc
- Giữ nguyên tên project `DPV_DESKTOP` và công nghệ WPF `.NET 10` (ADR-007).
- **Tuyệt đối không** đặt nghiệp vụ Backend hoặc truy vấn MongoDB trực tiếp trong Desktop. Desktop chỉ tích hợp qua **DPV Backend API**.
- Không cài thêm package ngoài yêu cầu của Task; khi thiếu folder/interface dùng chung thì báo reviewer.
- Verify trước khi bàn giao: `dotnet build DPV_DESKTOP.slnx` và `dotnet test DPV_DESKTOP.slnx` (tại `03_SOURCE_CODE/DPV.Desktop`).
