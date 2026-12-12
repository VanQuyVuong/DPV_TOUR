# Shared Authentication & Shared Components — DPV TourDuLich

- **Trạng thái:** `TEMPLATE_IMPLEMENTED (Mock Data)` — `NEEDS_REVIEW` (chưa phê duyệt cuối cùng, chưa kết nối Backend/API/Database thật).
- **Branch triển khai:** `feature/Vuong_fe_auth` (tách từ `origin/develop` `d751cc8`).
- **Phạm vi:** Giao diện xác thực dùng chung cho **Web** (`Next.js + React + TypeScript`) và **WPF Desktop** (`C# + XAML + .NET 10 + MVVM`). Không bao gồm Mobile native Flutter trong đợt này.

---

## 1. Phân bổ màn hình dùng chung theo nền tảng & vai trò

| Nền tảng | Đối tượng sử dụng | Các màn hình đã triển khai | Không triển khai trên nền tảng này |
|---|---|---|---|
| **Web (`DPV.Web`)** | `KHACH_HANG`, `HDV`, `TRUONG_BAN` | 6 màn hình: `DPVWEBAuthDangNhap`, `DPVWEBAuthDangKy`, `DPVWEBAuthXacThucOTP`, `DPVWEBAuthQuenMatKhau`, `DPVWEBAuthXacThucOTPDatLaiMatKhau`, `DPVWEBAuthDatLaiMatKhau` | Dashboard Web cho `ADMIN` và `QUAN_LY_TONG` (nếu đăng nhập trên Web, hệ thống hiện thông báo hướng dẫn mở ứng dụng Desktop, không điều hướng tới route giả) |
| **WPF Desktop (`DPV_DESKTOP`)** | `ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN` | 4 màn hình: `DPVDESKAuthDangNhap`, `DPVDESKAuthQuenMatKhau`, `DPVDESKAuthXacThucOTP`, `DPVDESKAuthDatLaiMatKhau` | **Đăng ký tài khoản** (theo UX/UI Master Spec, tài khoản nội bộ do `ADMIN` cấp phát). Tài khoản `KHACH_HANG` / `HDV` bị từ chối bằng thông báo hướng dẫn dùng Web/Mobile |
| **Mobile Native (Flutter)** | `KHACH_HANG`, `HDV` (tương lai) | Chưa triển khai trong đợt này (`DPVMOBAuthDangNhap`, `DPVMOBAuthDangKy`, `DPVMOBAuthQuenMatKhau`, `DPVMOBAuthDatLaiMatKhau`) | Tái sử dụng thiết kế luồng & hợp đồng API Backend, **không** sao chép nguyên UI Web sang Flutter |

---

## 2. Bảng định tuyến sau khi đăng nhập thành công (Mô phỏng)

| Vai trò | Nền tảng Web (`DPV.Web`) | Nền tảng WPF Desktop (`DPV_DESKTOP`) |
|---|---|---|
| `KHACH_HANG` | `/customer/home` (hoặc `?next=/customer/...`) | Cảnh báo: vai trò Web/Mobile |
| `HDV` | `/guide/dashboard` | Cảnh báo: vai trò Web/Mobile |
| `TRUONG_BAN` | `/department-head/dashboard` | `DepartmentHeadMainWindow` |
| `QUAN_LY_TONG` | Cảnh báo: dùng ứng dụng Desktop | `ManagerMainWindow` |
| `ADMIN` | Cảnh báo: dùng ứng dụng Desktop | `MainWindow` (Admin Desktop) |

---

## 3. Shared Components & Services đã xây dựng

### 3.1. Web (`03_SOURCE_CODE/DPV.Web/features/auth/`)
- `components/AuthShell.tsx`: Khung layout dùng chung cho toàn bộ route `/auth/*`.
- `components/AuthCard.tsx`: `AuthSplitCard`, `AuthCenteredCard`, `AuthAlertBanner`, `AuthStepProgress`.
- `components/FormField.tsx`: Trường nhập liệu kèm nhãn, dấu bắt buộc, gợi ý và thông báo lỗi theo từng trường (`role="alert"`).
- `components/PasswordInput.tsx`: Ô mật khẩu hỗ trợ bật/tắt `Hiện` / `Ẩn`.
- `components/PasswordStrength.tsx`: Thanh đánh giá độ mạnh mật khẩu + danh sách kiểm tra tiêu chí (`≥ 8 ký tự`, `Chữ hoa`, `Chữ thường`, `Chữ số`).
- `components/OtpInput.tsx`: Bộ 6 ô nhập OTP hỗ trợ tự chuyển ô, Backspace lùi ô, phím mũi tên và dán (Ctrl+V) chuỗi 6 chữ số.
- `components/EmailOtpStep.tsx`: Khối xác thực Email OTP tái sử dụng giữa **Đăng ký (`REGISTER_EMAIL`)** và **Đặt lại mật khẩu (`RESET_PASSWORD`)** với ngữ cảnh tách biệt hoàn toàn, khóa nút gửi khi chưa đủ mã, bộ đếm ngược gửi lại và các trạng thái `SENT` / `INVALID` / `EXPIRED` / `VERIFIED`.
- `services/auth.validation.ts`: Các hàm kiểm tra Email, SĐT Việt Nam, độ mạnh mật khẩu và validation form.
- `services/auth.mock.ts`: Mock service phân vai trò, quản lý phiên tạm không chứa mật khẩu văn bản (`sessionStorage` / `localStorage` chỉ lưu metadata hồ sơ và email ghi nhớ).

### 3.2. WPF Desktop (`03_SOURCE_CODE/DPV.Desktop/DPV_DESKTOP/`)
- `Views/Auth/AuthWindow.xaml` & `ViewModels/Auth/AuthShellViewModel.cs`: Cửa sổ xác thực nội bộ dùng chung.
- `Controls/AuthPasswordBox.xaml`: Control mật khẩu dùng chung hỗ trợ Show/Hide và TwoWay Binding theo MVVM.
- `Controls/AuthOtpInput.xaml`: Control nhập OTP 6 ô hỗ trợ tự chuyển ô, Backspace lùi ô và Ctrl+V dán chuỗi số.
- `Navigation/DesktopAuthNavigationService.cs`: Điều hướng giữa 4 màn hình AUTH và phát sự kiện mở cửa sổ vai trò tương ứng (`MainWindow` / `ManagerMainWindow` / `DepartmentHeadMainWindow`).
- `Models/Auth/DesktopAuthModels.cs` & `Services/Auth/DesktopAuthMockService.cs`: Model không chứa mật khẩu văn bản + dịch vụ mô phỏng đăng nhập/OTP/chính sách mật khẩu.
- `Resources/AuthDataTemplates.xaml`: Liên kết `ViewModel` → `View` cho toàn bộ 4 màn hình AUTH Desktop.

---

## 4. Điểm cần tích hợp & thống nhất với Backend ở giai đoạn tiếp theo

1. **API đã có trong UX/UI Master Specification (tham chiếu, chưa gọi thật):**
   - `POST /api/auth/login`
   - `POST /api/auth/register`
   - `POST /api/auth/forgot-password`
   - `POST /api/auth/reset-password` (sử dụng `Token` có hạn và dùng một lần)
   - `POST /api/auth/refresh-token`, `POST /api/auth/logout`, `GET /api/auth/me`
2. **Các điểm cần thống nhất chính thức với Backend:**
   - Endpoint gửi/xác thực **Email OTP đăng ký** và **OTP đặt lại mật khẩu** (độ dài mã, thời gian hết hạn, thời gian chờ gửi lại, số lần thử tối đa). Hiện tại giao diện dùng giá trị mô phỏng (`6` chữ số, hiệu lực `5` phút, chờ gửi lại `60` giây, mã hợp lệ mẫu `123456`, mã hết hạn mẫu `000000`).
   - Liên thông giữa xác thực OTP đặt lại mật khẩu và `Token` một lần của `POST /api/auth/reset-password` (UI hiện tạo `MockResetToken` sau bước OTP để tương thích hợp đồng `Token` trong đặc tả).
   - Chính sách mật khẩu chính thức, lưu trữ phiên an toàn (`HttpOnly` cookie / token storage cho Desktop), và kiểm tra phân quyền thực thi hoàn toàn ở phía Server.
