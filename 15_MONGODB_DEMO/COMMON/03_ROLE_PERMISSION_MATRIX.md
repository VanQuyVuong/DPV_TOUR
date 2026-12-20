# Role & Permission Contract — Mini Web (5 Vai trò)

Mini Web sử dụng đầy đủ **5 vai trò chính thức trong `VAI_TRO`**:

1. `ADMIN` (Policy `RequireAdmin`)
2. `QUAN_LY_TONG` (Policy `RequireQuanLyTong`)
3. `TRUONG_BAN` (Policy `RequireTruongBan`)
4. `HDV` (Policy `RequireHdv`)
5. `KHACH_HANG` (Policy `RequireKhachHang`)

> **Trạng thái quản trị quyền:** Hệ thống Backend đã cài đặt đủ 5 live Role Policy qua `ActiveRoleAuthorizationHandler` (kiểm tra sống `TAI_KHOAN.trang_thai == "HOAT_DONG"` và `TAI_KHOAN_VAI_TRO` còn hiệu lực). Tuy nhiên, ma trận permission chi tiết (`06_SECURITY/ROLE_PERMISSION_MATRIX.md`, `02_BUSINESS/ROLE_PERMISSION_MATRIX.md`) và các collection `QUYEN` / `VAI_TRO_QUYEN` hiện vẫn ở trạng thái **`DRAFT` / `REVIEW_REQUIRED`** và chưa có seed chuẩn. **Tuyệt đối không tự bịa mã permission key** hoặc tuyên bố ma trận quyền đã được `APPROVED`.

---

## Bảng phạm vi dữ liệu & ranh giới bắt buộc theo từng vai trò

| Role (`ma_vai_tro`) | Phạm vi chức năng Mini Web | Giới hạn dữ liệu (Data Scope) | Cấm tuyệt đối |
|---|---|---|---|
| `ADMIN` | `ADM-01`..`ADM-05` | Tài khoản, vai trò, nhật ký hệ thống, hồ sơ bản thân, số liệu tổng quan & 6 danh mục chỉ đọc | Tự khóa/tự hạ quyền `ADMIN`; khóa/hạ quyền `ADMIN` cuối cùng; sửa/xóa `NHAT_KY_HE_THONG`; đọc doanh thu/thanh toán; lộ `password_hash` |
| `QUAN_LY_TONG` | `MGR-01`..`MGR-03` | Phòng ban, sản phẩm tour, đợt khởi hành theo phạm vi tổ chức được duyệt *(giữ nguyên chức năng đã phân; không tự chuyển sang `TRUONG_BAN`)* | Mặc định toàn quyền ngoài phạm vi được xác nhận; quản trị tài khoản/gán vai trò thay `ADMIN`; làm thanh toán/hoàn tiền/nhân sự/lương |
| `TRUONG_BAN` | `TB-01`..`TB-06` *(hoãn `TB-07`)* | Chỉ `TOUR` và `DOT_KHOI_HANH` thuộc `ban_id` được gán hiệu lực trong `PHAN_CONG_BAN` (`vi_tri_trong_ban = "TRUONG_BAN"`, `trang_thai = "DANG_THAM_GIA"`) | Truy cập chéo phòng ban khác; tự duyệt tour do mình tạo; tạo/sửa tour gốc thay `QUAN_LY_TONG` hoặc tự công khai `DA_DUYET → CONG_KHAI`; xem doanh số (`TB-07` hoãn) hay PII khách |
| `HDV` | `HDV-01`..`HDV-03` *(hoãn `HDV-04`..`HDV-06`)* | Chỉ `DOT_KHOI_HANH` có bản ghi `PHAN_CONG_HDV` active gắn với `HO_SO_NHAN_SU._id` của chính mình; manifest tối thiểu từ booking hợp lệ | Xem đợt/hành khách của HDV khác (`403 GUIDE_DEPARTURE_ACCESS_DENIED`); xem giá/tổng tiền/thanh toán/PII dư thừa; sửa tour/đợt/booking; điểm danh (`HDV-04`), đổi trạng thái (`HDV-05`) hay tạo sự cố (`HDV-06`) khi chưa duyệt |
| `KHACH_HANG` | `CUS-01`..`CUS-05` *(gồm yêu thích `TOUR_YEU_THICH`, giỏ hàng Web 1A, thanh toán mô phỏng `THANH_TOAN` 3A, hóa đơn + QR 2A)* | Chỉ xem tour/đợt công khai và chỉ đọc/ghi hồ sơ `KHACH_HANG`, `TOUR_YEU_THICH`, `BOOKING`, `THANH_TOAN` & hóa đơn thuộc `tai_khoan_id` của chính mình | Tự chọn vai trò khi đăng ký công khai; truy cập hồ sơ/yêu thích/booking/giao dịch/hóa đơn của khách hàng khác (BOLA/IDOR); tự sửa giá tiền từ client; gọi bất kỳ endpoint nội bộ nào |

---

## Yêu cầu bắt buộc cho mọi Endpoint

Mọi API endpoint mới đều phải ghi rõ và thực thi tại Backend:
1. Yêu cầu xác thực (anonymous hay JWT Bearer).
2. Role Policy (và permission khi matrix được duyệt).
3. Quy tắc Ownership / Department Scope / Guide Assignment (suy từ JWT `sub`, không tin ID từ client).
4. Trạng thái tài nguyên hợp lệ (`409 Conflict` khi sai trạng thái).
5. Danh sách trường cho phép trả ra (Data Minimization).
6. Negative authorization tests cho mọi ranh giới trên.
