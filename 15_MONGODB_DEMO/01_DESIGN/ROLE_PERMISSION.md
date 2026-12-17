# Mini Product Role & Permission Mapping (5 Vai trò)

**Status:** Working baseline — đồng bộ 5 vai trò chính thức trong `VAI_TRO` với hệ thống Authorization đang chạy ở Backend. Lưu ý: ma trận quyền chi tiết (`QUYEN`, `VAI_TRO_QUYEN`, `06_SECURITY/ROLE_PERMISSION_MATRIX.md`) hiện vẫn là `DRAFT` / `REVIEW_REQUIRED` và chưa có seed chuẩn; không tự bịa mã permission key.

---

## 1. Năm vai trò chính thức trong hệ thống

| Role code (`VAI_TRO.ma_vai_tro`) | ASP.NET Core Policy (đã cài đặt) | Workspace Guard Endpoint (đã cài đặt) | Phạm vi chức năng Mini Web |
|---|---|---|---|
| `ADMIN` | `RequireAdmin` | `GET /api/v1/workspaces/admin` | `ADM-01`..`ADM-05`: quản trị tài khoản, vai trò, nhật ký kiểm toán, hồ sơ ADMIN, tổng quan & danh mục chỉ đọc |
| `QUAN_LY_TONG` | `RequireQuanLyTong` | `GET /api/v1/workspaces/quan-ly-tong` | `MGR-01`..`MGR-03`: quản lý phòng ban, sản phẩm tour, đợt khởi hành trong phạm vi được duyệt |
| `TRUONG_BAN` | `RequireTruongBan` | `GET /api/v1/workspaces/truong-ban` | `TB-01`..`TB-06` *(hoãn `TB-07`)*: tổng quan, hàng chờ duyệt, duyệt/yêu cầu sửa tour, DS tour & đợt khởi hành **trong phòng ban được phân công** |
| `HDV` | `RequireHdv` | `GET /api/v1/workspaces/hdv` | `HDV-01`..`HDV-03` *(hoãn `HDV-04`..`HDV-06`)*: lịch phân công, chi tiết đợt khởi hành, manifest hành khách tối thiểu **cho các đợt được phân công** |
| `KHACH_HANG` | `RequireKhachHang` | `GET /api/v1/workspaces/khach-hang` | `CUS-01`..`CUS-05`: đăng ký OTP, đăng nhập/`/me`, xem tour công khai, hồ sơ cá nhân & booking **của chính mình** |

Cả 5 policy trên đều chạy qua `ActiveRoleAuthorizationHandler`: ngoài việc kiểm tra JWT signature/expiry/role claim, Backend **truy vấn sống (live) MongoDB** để chắc chắn `TAI_KHOAN.trang_thai == "HOAT_DONG"` và có bản ghi `TAI_KHOAN_VAI_TRO` còn hiệu lực (`ngay_ket_thuc == null || ngay_ket_thuc > utcNow`). Khóa tài khoản hoặc thu hồi vai trò có hiệu lực từ chối `403` ngay lập tức.

---

## 2. Sáu lớp kiểm soát phân quyền bắt buộc ở Backend

Mọi endpoint được bảo vệ phải thực thi đầy đủ các lớp áp dụng:

1. **Authentication:** JWT hợp lệ, chưa hết hạn, tài khoản đang `HOAT_DONG`.
2. **Role / Permission:** Caller có vai trò (và permission khi matrix được duyệt) phù hợp với endpoint.
3. **Customer Ownership (`KHACH_HANG`):** Khách hàng chỉ được đọc/cập nhật hồ sơ `KHACH_HANG` và `BOOKING` thuộc về `tai_khoan_id` của chính mình (suy từ JWT `sub`).
4. **Department Scope (`TRUONG_BAN`):** Trưởng ban chỉ được truy cập `TOUR` và `DOT_KHOI_HANH` có `ban_id` thuộc tập phòng ban đang được phân công hợp lệ (`TAI_KHOAN` → `HO_SO_NHAN_SU` → `PHAN_CONG_BAN` với `vi_tri_trong_ban = "TRUONG_BAN"` và `trang_thai = "DANG_THAM_GIA"`).
5. **Guide Assignment (`HDV`):** HDV chỉ được xem `DOT_KHOI_HANH` và manifest `HANH_KHACH` của đợt có bản ghi `PHAN_CONG_HDV` active gắn với `HO_SO_NHAN_SU._id` của chính mình.
6. **Resource State Transition:** Mọi thao tác ghi phải kiểm tra trạng thái hiện tại của tài nguyên trên server (ví dụ `HOAT_DONG ↔ DA_KHOA`, `CHO_DUYET → DA_DUYET | TU_CHOI`, kiểm tra chỗ trống khi tạo booking) và trả `409 Conflict` nếu sai trạng thái hoặc xung đột đồng thời.

> **Cảnh báo:** Route guard ở Frontend, nút bị ẩn trên UI hay ID gửi từ client (`accountId`, `departmentId`, `guideId`, `customerId`, `approverId`) **tuyệt đối không phải cơ chế bảo mật**.

---

## 3. Ranh giới trách nhiệm & giới hạn dữ liệu của 5 vai trò

### `ADMIN`
- **Được phép:** Quản lý trạng thái tài khoản (`ADM-01`), danh mục & gán/thu hồi vai trò (`ADM-02`), tra cứu nhật ký hệ thống append-only (`ADM-03`), xem/sửa thông tin an toàn hồ sơ cá nhân (`ADM-04`), xem Dashboard số liệu thật & 6 danh mục chỉ đọc (`ADM-05`).
- **Bị cấm:** Tự khóa hoặc tự thu hồi vai trò `ADMIN` của chính mình; khóa/thu hồi `ADMIN` hoạt động cuối cùng; sửa/xóa `NHAT_KY_HE_THONG`; lộ `password_hash`/token/secret; thay mặt `QUAN_LY_TONG`/`TRUONG_BAN` vận hành tour, booking hay tài chính.

### `QUAN_LY_TONG`
- **Được phép:** Giữ nguyên phạm vi `MGR-01` (quản lý phòng ban), `MGR-02` (quản lý sản phẩm tour), `MGR-03` (quản lý đợt khởi hành) theo các quyết định đã thống nhất cho phân hệ Manager.
- **Bị cấm / Giới hạn:** Không tự động mặc định toàn quyền hệ thống nếu tài liệu/code chưa xác nhận; không quản lý tài khoản/gán vai trò thay `ADMIN`; không tự động chuyển giao chức năng của mình sang `TRUONG_BAN`; không làm thanh toán/hoàn tiền/lương/nhân sự ngoài phạm vi Mini Web.

### `TRUONG_BAN`
- **Được phép:** Xem tổng quan, hàng chờ duyệt, chi tiết duyệt, duyệt (`DA_DUYET`) hoặc yêu cầu chỉnh sửa (`TU_CHOI` kèm lý do bắt buộc), xem danh sách tour (ẩn `NHAP`) và tổng quan đợt khởi hành (số liệu tổng hợp, không PII/không tiền) **chỉ trong phạm vi phòng ban được phân công**.
- **Bị cấm:** Truy cập chéo phòng ban khác; tự duyệt tour do chính mình tạo (`SELF_APPROVAL_NOT_ALLOWED`); tạo/sửa tour gốc thay `QUAN_LY_TONG` hoặc tự công khai `DA_DUYET → CONG_KHAI`; quản lý tài khoản/vai trò/tất cả phòng ban; xem doanh số tài chính (`TB-07` đã hoãn).

### `HDV`
- **Được phép:** Xem lịch phân công của mình (`HDV-01`), chi tiết đợt khởi hành & lịch trình + ghi chú `TIEN_TRINH_TOUR` chỉ đọc (`HDV-02`), và danh sách hành khách tối thiểu (`HDV-03`: chỉ booking `DA_XAC_NHAN | DA_THANH_TOAN | HOAN_THANH`, chỉ SĐT người liên hệ, `so_giay_to` che `****XXXX`).
- **Bị cấm:** Xem hoặc thao tác đợt của HDV khác (`403 GUIDE_DEPARTURE_ACCESS_DENIED`); xem giá tour, tổng tiền booking, thanh toán, hoàn tiền, email/địa chỉ cá nhân hành khách hoặc danh sách khách toàn hệ thống; sửa tour/đợt/booking; điểm danh (`HDV-04`), đổi trạng thái đợt (`HDV-05`) hoặc tạo sự cố mới (`HDV-06`) khi chưa được phê duyệt.

### `KHACH_HANG`
- **Được phép:** Đăng ký công khai qua Email OTP (`CUS-01`), đăng nhập/đăng xuất/`/me` (`CUS-02`), xem tour công khai & đợt mở bán + quản lý tour yêu thích (`TOUR_YEU_THICH`) & giỏ hàng tạm phía Web (`CUS-03`), xem/cập nhật hồ sơ `KHACH_HANG` của chính mình (`CUS-04`), tạo & xem `BOOKING`, thanh toán mô phỏng (`THANH_TOAN`) và xem/in hóa đơn + QR **của chính mình** (`CUS-05`).
- **Bị cấm:** Gửi role nội bộ trong đăng ký công khai; đọc/sửa hồ sơ, yêu thích, booking, giao dịch thanh toán hoặc hóa đơn của khách hàng khác (BOLA/IDOR); tự sửa giá/tổng tiền từ client; truy cập bất kỳ endpoint nội bộ nào của `ADMIN`, `QUAN_LY_TONG`, `TRUONG_BAN`, `HDV`.

---

## 4. Quy tắc bắt buộc về đăng ký & kiểm thử bảo mật

- **Đăng ký công khai:** Server luôn gán duy nhất `KHACH_HANG` sau khi xác minh Email OTP; không bao giờ nhận role/permission từ client.
- **Tối thiểu các negative security test bắt buộc trên toàn hệ thống:**
  1. Request ẩn danh / JWT sai / JWT hết hạn → `401 Unauthorized`.
  2. Tài khoản sai vai trò, bị khóa (`DA_KHOA`) hoặc vừa bị thu hồi vai trò dù JWT còn hạn → `403 Forbidden`.
  3. Khách hàng A đọc/sửa hồ sơ hoặc booking của Khách hàng B → từ chối (`403`/`404`).
  4. `TRUONG_BAN` ban A đọc/duyệt tour hoặc đợt của ban B → từ chối (`404`/`403`), dữ liệu không đổi.
  5. `HDV` A đọc chi tiết hoặc danh sách hành khách của đợt gán cho `HDV` B → `403 GUIDE_DEPARTURE_ACCESS_DENIED`.
  6. Chuyển trạng thái không hợp lệ hoặc thao tác xung đột đồng thời → `409 Conflict`.
  7. Mọi response API tuyệt đối không rò rỉ `password_hash`, OTP, JWT secret, hoặc PII/tài chính vượt thẩm quyền vai trò.
