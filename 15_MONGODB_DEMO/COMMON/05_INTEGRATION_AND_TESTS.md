# FE–BE–MongoDB Integration & Test Rules (5 Vai trò)

## 1. Luồng request bắt buộc duy nhất

`Browser UI (Next.js) → feature hook/component → feature service → lib/api/auth-client.ts → ASP.NET Core Controller (/api/v1) → Application Validator/Handler → Infrastructure Repository → MongoDB Schema V2 (dpv_tour_dulich)`

- Phản hồi đi ngược theo đúng đường trên; lỗi chuẩn hóa qua `GlobalExceptionMiddleware` → RFC 9457 `ApiError` (`application/problem+json`).
- **Tuyệt đối không** cho Frontend kết nối trực tiếp MongoDB hoặc dùng `*.mock.ts` để giả lập chức năng đã hoàn thiện.

---

## 2. Tiêu chuẩn hoàn thành (Definition of Done) cho từng chức năng

Một chức năng chỉ được báo cáo hoàn thành khi đồng thời đạt:
- Nghiệp vụ chạy thật qua Backend API + MongoDB Schema V2 (không mock data).
- Backend thực thi đầy đủ Authentication, live Role Policy, Ownership / Department Scope / Guide Assignment và State Transition.
- Giao diện Web có đủ 4 trạng thái: **loading**, **empty**, **error** (có khả năng thử lại / xử lý `401` & `403` giữa phiên) và **success**.
- Build & Test chạy thực tế và PASS:
  - Backend (`03_SOURCE_CODE/DPV.Backend`): `dotnet build DPV_BACKEND.slnx` & `dotnet test DPV_BACKEND.slnx` (`DPV.ArchitectureTests`, `DPV.UnitTests`, `DPV.IntegrationTests`).
  - Web (`03_SOURCE_CODE/DPV.Web`): `npm run lint` & `npm run build`.

---

## 3. Các tầng kiểm thử bắt buộc

1. **Architecture Tests (`DPV.ArchitectureTests`):** Đảm bảo ranh giới tham chiếu 4 tầng Clean Architecture không bị vi phạm.
2. **Unit Tests (`DPV.UnitTests`):** Kiểm tra invariant ở Domain, validator và Application handlers (dùng in-memory fake repositories).
3. **HTTP API Integration Tests (`DPV.IntegrationTests/Api/`):** Kiểm tra pipeline ASP.NET Core thật (`WebApplicationFactory<Program>`): JWT, 5 live Role Policies, mã HTTP (`200`/`400`/`401`/`403`/`404`/`405`/`409`), serialization và không rò rỉ dữ liệu nhạy cảm trong raw JSON.
4. **MongoDB Persistence Integration Tests (`DPV.IntegrationTests/Persistence/`):** Kiểm tra mapping BSON (`ObjectId`, `Decimal128`, `DateTime`, `Int32`), transaction Replica Set và strict Schema V2 validators trên **database kiểm thử cô lập riêng** (ví dụ `dpv_tour_dulich_test_admin`, `dpv_tour_dulich_test_tb`, `dpv_tour_dulich_test_hdv`, `dpv_tour_dulich_test_mgr`, `dpv_tour_dulich_test_cus`) qua `DPV_TEST_MONGODB_URI`, và **bắt buộc dọn sạch DB tạm sau test**. Tuyệt đối không chạy test phá dữ liệu trên `dpv_tour_dulich` runtime hay production.
5. **Web Static & Manual/E2E Verification:** `npm run lint`, `npm run build` (Next.js 16 `cacheComponents` & TypeScript), và kiểm thử end-to-end khi tích hợp các nhánh.

---

## 4. Danh sách Negative Security Tests tối thiểu cho 5 vai trò

- **Auth chung:** Thiếu JWT / JWT sai chữ ký / JWT hết hạn → `401 Unauthorized`; tài khoản bị khóa (`DA_KHOA`) hoặc thu hồi vai trò giữa phiên → `403 Forbidden` tức thì; đăng ký công khai không thể tự gán `ADMIN`/`QUAN_LY_TONG`/`TRUONG_BAN`/`HDV`.
- **ADMIN (`ADM-01`..`ADM-05`):** 4 vai trò non-ADMIN bị chặn `403`; không thể tự khóa/tự thu hồi `ADMIN` hay khóa/thu hồi `ADMIN` cuối cùng (`409`); `NHAT_KY_HE_THONG` và 6 danh mục read-only từ chối ghi (`405`); response không chứa `password_hash`/OTP/secret/doanh thu.
- **QUAN_LY_TONG (`MGR-01`..`MGR-03`):** Vai trò khác bị chặn `403`; thao tác ngoài phạm vi tổ chức hoặc sai trạng thái tour/đợt bị từ chối (`403`/`409`); cập nhật sức chứa không làm âm hoặc vượt `so_cho_toi_da`.
- **TRUONG_BAN (`TB-01`..`TB-06`):** Vai trò khác bị chặn `403`; chưa có `PHAN_CONG_BAN` hiệu lực → `403 DEPARTMENT_SCOPE_NOT_ASSIGNED`; truy cập/duyệt tour của phòng ban khác bằng cách đổi ID URL → `404`/`403` và dữ liệu không đổi; tự duyệt tour mình tạo → `409 SELF_APPROVAL_NOT_ALLOWED`; duyệt sai trạng thái hoặc thiếu `ly_do_tu_choi` khi yêu cầu sửa → `409`/`400`; không trả PII khách hay tiền thanh toán.
- **HDV (`HDV-01`..`HDV-03`):** Vai trò khác bị chặn `403`; gửi `guideId`/`accountId` giả mạo bị bỏ qua; truy cập `departureId` của HDV khác → `403 GUIDE_DEPARTURE_ACCESS_DENIED`; raw JSON manifest không lộ `password_hash`, giá bán/tổng tiền, thanh toán, `so_giay_to` plaintext, SĐT khách đi cùng, email/địa chỉ cá nhân.
- **KHACH_HANG (`CUS-01`..`CUS-05`):** Khách hàng A đọc/sửa hồ sơ, yêu thích, booking, thanh toán hoặc hóa đơn của Khách hàng B → bị từ chối (`403`/`404`); khách hàng không thể gọi endpoint nội bộ; không đặt quá chỗ trống hoặc đặt tour chưa `CONG_KHAI`; thanh toán mô phỏng kiểm tra trùng `idempotency_key`, không cho thanh toán lại booking đã `DA_THANH_TOAN` hoặc `DA_HUY`/`HET_HAN` (`409`), và tự tính tiền hoàn toàn ở Backend (`Decimal128`).

---

## 5. Quy tắc bằng chứng

Mọi báo cáo kiểm thử phải ghi rõ lệnh đã chạy, môi trường/DB dùng để test, số lượng test pass/fail/skip. Không được tuyên bố đã hoàn thành tích hợp MongoDB thật hoặc E2E nếu mới chỉ chạy mock/in-memory fake.
