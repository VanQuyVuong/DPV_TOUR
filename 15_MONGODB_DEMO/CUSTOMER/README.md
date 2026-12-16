# CUSTOMER — Mini Web scope

Trong Mini Web, khách hàng có các chức năng:

- CUS-01: đăng ký bằng Email + Password.
- CUS-02: đăng nhập, đăng xuất và xem thông tin tài khoản hiện tại.
- CUS-03: xem tour và đợt khởi hành công khai.
- CUS-04: xem/cập nhật hồ sơ của chính mình.
- CUS-05: tạo và xem booking của chính mình.

Public registration chỉ tạo `KHACH_HANG` do server gán. Không có OTP trong phase 1; không giả email đã xác minh. Mọi truy cập hồ sơ/booking phải kiểm tra ownership ở Backend. Không dùng POC collections `accounts`, `customer_profiles`, `bookings`.
