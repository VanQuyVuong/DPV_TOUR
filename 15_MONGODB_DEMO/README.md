# 15 — MongoDB Demo (độc lập)

## Mục đích

Đây là **bản demo/POC nhỏ** để học và minh họa cách MongoDB có thể lưu dữ liệu cho một phần hệ thống DPV TourDuLich. Nó tách biệt với schema đầy đủ ở `04_DATABASE/MONGODB`.

Demo tập trung vào:

1. COMMON: tài khoản, vai trò, xác thực email OTP, phiên đăng nhập/refresh token, nhật ký.
2. ADMIN: quản trị tài khoản và danh mục cơ bản.
3. MANAGER: phòng ban, tour và đợt khởi hành mẫu.
4. CUSTOMER: hồ sơ khách hàng và booking mẫu.

## Phạm vi vai trò demo

Demo chỉ dùng 3 vai trò: `ADMIN`, `QUAN_LY_TONG`, `KHACH_HANG`. Đây là phạm vi thu gọn để trình diễn, **không thay thế 5 vai trò của hệ thống đầy đủ**.

## Database riêng

Script tạo database `DPV_MongoDB_Demo`. Không sử dụng `DPV_TourDuLich`, `DPV_TourDuLich_V2` hoặc database hiện có của bạn.

## Chạy demo

1. Đảm bảo MongoDB Server đang chạy và `mongosh` đã cài.
2. Mở CMD/PowerShell tại thư mục repository gốc.
3. Chạy khởi tạo:

```powershell
mongosh "mongodb://127.0.0.1:27017" --file ".\15_MONGODB_DEMO\scripts\01_init_demo.js"
```

4. Kiểm tra:

```powershell
mongosh "mongodb://127.0.0.1:27017" --file ".\15_MONGODB_DEMO\scripts\02_verify_demo.js"
```

5. Mở MongoDB Compass, kết nối `mongodb://127.0.0.1:27017`, chọn database `DPV_MongoDB_Demo`.

## Luồng Auth minh họa

- Đăng ký công khai chỉ tạo tài khoản `KHACH_HANG`.
- Email OTP phải được gửi qua email provider thật ở backend. Không hardcode OTP, không trả OTP trong API response và không ghi OTP rõ vào log.
- Database chỉ lưu `otp_hash`, mục đích, thời hạn, số lần thử và trạng thái sử dụng.
- Đăng nhập OTP tạo access JWT ngắn hạn; access JWT không cần lưu nguyên văn trong MongoDB.
- Refresh token thô chỉ gửi cho client qua cookie `HttpOnly`, `Secure` (HTTPS) và `SameSite` phù hợp. Database chỉ lưu hash của refresh token.
- Refresh phải rotation: token cũ bị thu hồi, token mới có hash mới; phát hiện reuse thì thu hồi token family.
- Logout thu hồi session; `/me` đọc danh tính từ access JWT và tải thông tin tài khoản.
- `ADMIN` và `QUAN_LY_TONG` được tạo qua seed/bootstrap nội bộ, không được tự chọn từ form đăng ký công khai.

## Giới hạn

Đây là demo dữ liệu MongoDB, không phải backend gửi email hoặc phát JWT hoàn chỉnh. Email provider, JWT signing key, cookie policy, rate limit, transaction và authorization phải được triển khai ở ASP.NET Core. Không dùng dữ liệu cá nhân/thanh toán thật.
