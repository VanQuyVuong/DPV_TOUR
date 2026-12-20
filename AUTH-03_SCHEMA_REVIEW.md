# AUTH-03 — SCHEMA REVIEW & TECHNICAL DESIGN (CẬP NHẬT SAU PHÊ DUYỆT D1–D6)

> **Chế độ thực hiện:** `REVIEW ONLY` — Chỉ đọc repository và cập nhật báo cáo này.  
> **Cam kết phạm vi:** Không sửa source code, không sửa Schema V2, không sửa Docker Compose, không cài/nâng NuGet package, không chạy seed, không commit/push, không chuyển hoặc merge branch.  
> **Branch hiện tại:** `feature/Vuong_backend_auth` (đồng bộ `origin/feature/Vuong_backend_auth`, HEAD `590d50f`).  
> **Quy ước nhãn trạng thái trong báo cáo:**
> - `[Đã tồn tại]` — Đã xác minh trực tiếp trong repository.
> - `[Đã phê duyệt]` — Đã được chủ dự án phê duyệt về nghiệp vụ / thiết kế (D1–D6 & luồng AUTH-03).
> - `[Đề xuất kỹ thuật]` — Giải pháp kỹ thuật đề xuất, chưa triển khai code.
> - `[Cần xác nhận]` — Điểm còn cần chủ dự án chọn phương án trước khi code.

---

## 1. Các quyết định D1–D6 đã được phê duyệt `[Đã phê duyệt]`

| ID | Nội dung phê duyệt | Ràng buộc triển khai thực tế |
|---|---|---|
| **D1** | **Quy ước đặt tên trường khớp Schema V2** | Dùng `password_hash`, `ten_dang_nhap`, `email`, `ngay_tao`, `ngay_cap_nhat`, `thoi_gian_het_han`, `thoi_gian_het_han_otp`, `thoi_gian_gui_lai_tiep_theo`, `so_lan_nhap_sai`, `so_lan_gui_otp`, `otp_hash` — **không** dùng `mat_khau_hash`, `created_at`, `updated_at`, `expires_at`. |
| **D2** | **Bổ sung trực tiếp vào Schema V2 chính thức** | Không tạo file schema cạnh tranh. Khi sang giai đoạn triển khai, bổ sung `DANG_KY_CHO_XAC_MINH` vào `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js`, cập nhật tên file sang **57 Collections** và rà soát toàn bộ tài liệu tham chiếu (xem danh sách file ở Mục 10). |
| **D3** | **Unique Index chọn lọc trên bảng tạm** | `DANG_KY_CHO_XAC_MINH`: **Unique Index trên `email`** (đã chuẩn hóa lowercase), **KHÔNG đặt Unique Index trên `ten_dang_nhap`**. Tính duy nhất cuối cùng của `ten_dang_nhap` do `TAI_KHOAN.uq_tai_khoan_ten_dang_nhap` đảm bảo; luôn kiểm tra lại cả `ten_dang_nhap` và `email` khi `verify-otp`. |
| **D4** | **Chính sách OTP & Rate Limiting** | 6 chữ số (CSPRNG); TTL OTP **5 phút**; sai tối đa **5 lần** (vô hiệu OTP hiện tại, vẫn được `resend-otp` nếu chưa vượt giới hạn gửi và reset `so_lan_nhap_sai = 0`); cooldown **60 giây**; tối đa **5 lần gửi/giờ** kiểm soát theo **Email và IP**; hạn lượt đăng ký **30 phút**; lưu HMAC hash, so sánh constant-time, single-use, tự kiểm tra hạn ở Backend (không dựa hoàn toàn vào TTL Monitor). |
| **D5** | **Loại bỏ `POST /api/v1/auth/register` trực tiếp** | Gỡ endpoint tạo tài khoản trực tiếp của AUTH-02 (tránh bypass xác minh Email), thay bằng 3 endpoint `request-otp`, `verify-otp`, `resend-otp`. Giữ nguyên `POST /api/v1/auth/login` (đăng nhập bằng `ten_dang_nhap` + `password` từ commit `590d50f`) và `GET /api/v1/auth/me`. |
| **D6** | **MailKit, Mailpit, Secret & NuGet Audit** | Dùng `MailKit` (`MailKitEmailService` cài đặt `IEmailService`) + `Mailpit` trong `04_DATABASE/local-dev/compose.yaml` (không ghi đè cấu hình `mongodb`). Quản lý `Smtp:Password` & `Otp:SecretKey` qua User Secrets / Env, phân biệt Dev/Prod. Đánh giá kỹ `NU1902/NU1903` trước khi nâng gói (Mục 10). |

---

## 2. Cấu trúc Collection `DANG_KY_CHO_XAC_MINH` (Khớp quy ước Schema V2) `[Đề xuất kỹ thuật]`

### 2.1. Đối chiếu quy ước đặt tên thực tế trong Schema V2 `[Đã tồn tại]`
Kiểm tra trực tiếp `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js`:
- `TAI_KHOAN` (dòng 115–120): `ten_dang_nhap`, `email`, `password_hash`, `trang_thai`, `ngay_tao`, `ngay_cap_nhat`, `email_da_xac_thuc`, `so_lan_dang_nhap_that_bai`, `khoa_den`.
- `PHIEN_DANG_NHAP` (dòng 335–341): `refresh_token_hash`, `thoi_gian_tao`, `thoi_gian_het_han`, `trang_thai`.
- `DAT_LAI_MAT_KHAU` (dòng 342–345): `token_hash`, `thoi_gian_tao`, `thoi_gian_het_han`, `thoi_gian_su_dung`, `trang_thai`.
- `BOOKING` (dòng 202): `thoi_gian_het_han_giu_cho`.
- Validator chuẩn (dòng 77–86): `validationLevel: 'strict'`, `validationAction: 'error'`, `_id: T.oid`, `additionalProperties: true`.

### 2.2. Định nghĩa chi tiết từng Field cho `DANG_KY_CHO_XAC_MINH`

| Tên Field (Chuẩn V2) | Kiểu BSON (`T.*`) | Required | Ý nghĩa & Ràng buộc | Đối chiếu quy ước V2 |
|---|---|---|---|---|
| `_id` | `objectId` (`T.oid`) | Có | Khóa chính tự sinh của lượt đăng ký chờ xác minh | Chuẩn chung toàn bộ 56 collections |
| `ten_dang_nhap` | `string` (`T.s`) | Có | Tên đăng nhập đã `Trim()` (3–100 ký tự, không khoảng trắng) | Khớp `TAI_KHOAN.ten_dang_nhap` |
| `email` | `string` (`T.s`) | Có | Email đã chuẩn hóa `Trim().ToLowerInvariant()` | Khớp `TAI_KHOAN.email` |
| `password_hash` | `string` (`T.s`) | Có | Mật khẩu đã băm bằng `MicrosoftPasswordHasher` (tuyệt đối không lưu plaintext) | Khớp `TAI_KHOAN.password_hash` (dòng 116) |
| `otp_hash` | `string` (`T.s`) | Có | HMAC-SHA256 hash của OTP hiện tại (`email\|otp` + pepper bí mật) | Khớp hậu tố `*_hash` (`password_hash`, `token_hash`, `refresh_token_hash`) |
| `thoi_gian_het_han_otp` | `date` (`T.d`) | Có | Thời điểm hết hạn của **OTP hiện tại** (UTC = `now + 5 phút`) | Khớp `thoi_gian_het_han_*` (`BOOKING.thoi_gian_het_han_giu_cho`) |
| `so_lan_nhap_sai` | `int / long` (`minimum: 0`) | Có | Số lần nhập sai của OTP hiện tại (`0..5`); reset về `0` khi gửi OTP mới | Khớp `TAI_KHOAN.so_lan_dang_nhap_that_bai` |
| `so_lan_gui_otp` | `int / long` (`minimum: 0`) | Có | Tổng số lần đã gửi OTP thành công trong lượt đăng ký hiện tại | Khớp tiền tố `so_lan_*` |
| `thoi_gian_gui_lai_tiep_theo` | `date` (`T.d`) | Có | Mốc UTC sớm nhất cho phép gọi `resend-otp` (`now + 60 giây`) | Khớp tiền tố `thoi_gian_*` |
| `trang_thai_gui_otp` | `string` (`enum: ['DANG_GUI','DA_GUI','GUI_THAT_BAI']`) | Có | Trạng thái giao nhận SMTP gần nhất phục vụ xử lý lỗi/crash (xem Mục 6) | Khớp `trang_thai` trong Schema V2 `[Cần xác nhận]` |
| `otp_hash_truoc` *(chỉ nếu chọn Phương án 6.A)* | `string \| null` (`T.sN`) | Không | Backup hash OTP cũ còn hạn trong lúc đang gửi SMTP ở `resend-otp` | Khớp hậu tố `*_hash` `[Cần xác nhận]` |
| `thoi_gian_het_han_otp_truoc` *(chỉ nếu chọn Phương án 6.A)* | `date \| null` (`T.dN`) | Không | Backup hạn OTP cũ khi `resend-otp` đang chạy | Khớp `thoi_gian_het_han_*` `[Cần xác nhận]` |
| `ngay_tao` | `date` (`T.d`) | Có | Thời điểm UTC tạo lượt đăng ký chờ xác minh | Khớp `TAI_KHOAN.ngay_tao` (dòng 117) |
| `ngay_cap_nhat` | `date` (`T.d`) | Có | Thời điểm UTC cập nhật gần nhất | Khớp `TAI_KHOAN.ngay_cap_nhat` (dòng 117) |
| `thoi_gian_het_han` | `date` (`T.d`) | Có | Thời điểm UTC hết hạn **toàn bộ lượt đăng ký** (`ngay_tao + 30 phút`) — **dùng cho TTL Index** | Khớp `PHIEN_DANG_NHAP.thoi_gian_het_han` & `DAT_LAI_MAT_KHAU.thoi_gian_het_han` |

---

## 3. Danh sách Index và TTL Index `[Đề xuất kỹ thuật]`

| Tên Index (Chuẩn đặt tên V2) | Keys | Options | Vai trò |
|---|---|---|---|
| `uq_dang_ky_cho_xac_minh_email` | `{ email: 1 }` | `{ unique: true }` | Đảm bảo mỗi email chuẩn hóa chỉ có tối đa 1 bản ghi đăng ký chờ xác minh tại một thời điểm (D3) |
| `ix_dang_ky_cho_xac_minh_ten_dang_nhap` | `{ ten_dang_nhap: 1 }` | `{}` *(KHÔNG unique)* | Tra cứu/kiểm tra nhanh theo `ten_dang_nhap`, không khóa username của người khác trong 30 phút (D3) |
| `ttl_dang_ky_cho_xac_minh_het_han` | `{ thoi_gian_het_han: 1 }` | `{ expireAfterSeconds: 0 }` | Tự động dọn bản ghi đăng ký tạm quá 30 phút. **TUYỆT ĐỐI KHÔNG đặt trên `thoi_gian_het_han_otp` (5 phút)** |

### Phân tích đồng thời hai yêu cầu đăng ký dùng cùng `email` hoặc cùng `ten_dang_nhap` (D3)
1. **Hai request `request-otp` cùng `email` đến đồng thời:**
   - Cả hai có thể vượt qua bước kiểm tra `ExistsByEmail` cùng lúc, nhưng `uq_dang_ky_cho_xac_minh_email` ở MongoDB chỉ cho phép **1 request Insert thành công**; request thứ 2 nhận `MongoWriteException` mã `11000` → Backend bắt lỗi và trả phản hồi an toàn mà không ghi đè bản ghi của request 1 và không gửi 2 email trùng.
2. **Hai request `request-otp` cùng `ten_dang_nhap` nhưng khác `email` đến đồng thời:**
   - Vì không đặt Unique Index trên `ten_dang_nhap` ở `DANG_KY_CHO_XAC_MINH`, cả 2 cùng được tạo bản ghi chờ xác minh (ngăn tấn công chiếm giữ username bằng email ảo).
   - Khi xác minh OTP (`verify-otp`): ai xác minh thành công trước sẽ chèn vào `TAI_KHOAN` thành công; người còn lại gặp kiểm tra tồn tại hoặc `TAI_KHOAN.uq_tai_khoan_ten_dang_nhap` (`11000`) → Transaction abort → trả lỗi để đăng ký với username khác.
3. **Bản ghi quá `thoi_gian_het_han` (30 phút) nhưng MongoDB TTL Monitor chưa kịp xóa (~60s trễ):**
   - `request-otp`: Trước khi Insert, xóa bản ghi cùng `email` nếu `thoi_gian_het_han <= utcNow` (hoặc gặp `11000` thì kiểm tra lại: nếu bản ghi hiện có đã hết hạn → `FindOneAndDelete` với filter `{ email, thoi_gian_het_han: { $lte: utcNow } }` rồi Insert lại).
   - `verify-otp` & `resend-otp`: Luôn tự kiểm tra `utcNow >= doc.ThoiGianHetHan` ở code Backend và chủ động xóa bản ghi hết hạn, **không phụ thuộc TTL Monitor**.

---

## 4. Luồng đăng ký OTP (`request-otp` → `verify-otp`) `[Đã phê duyệt + Đề xuất kỹ thuật]`

### 4.1. Luồng `POST /api/v1/auth/register/request-otp` (Khởi tạo đăng ký mới)
1. **ASP.NET Core Rate Limiter:** Kiểm tra giới hạn **5 lần gửi/giờ** theo **IP** và theo **normalized Email** (vượt → `429`).
2. **Validation:** Kiểm tra `username` (3–100 ký tự, không khoảng trắng), `email` (định dạng hợp lệ → `Trim().ToLowerInvariant()`), `password` (≥ 8 ký tự, hoa/thường/số).
3. **Kiểm tra tài khoản chính thức `TAI_KHOAN`:** Kiểm tra trùng `ten_dang_nhap` và `email` trong `TAI_KHOAN`.
   - *Lưu ý chống tiết lộ tài khoản (Mục 3.3):* Phân tích 2 chế độ phản hồi tại Mục 12 để chủ dự án chốt (thông điệp chung `202` chống enumeration vs `409` tường minh cho demo).
4. **Kiểm tra bản ghi chờ xác minh `DANG_KY_CHO_XAC_MINH` theo `email`:**
   - Nếu tồn tại bản ghi **đã quá `thoi_gian_het_han` (30 phút)** → xóa sạch bản ghi quá hạn.
   - Nếu tồn tại bản ghi **còn hạn (`thoi_gian_het_han > now`)** → **KHÔNG tự ghi đè** mật khẩu/username hay bỏ qua cooldown! Trả phản hồi hướng dẫn xác minh OTP hiện có hoặc dùng `resend-otp` (`409 PENDING_REGISTRATION_EXISTS` hoặc `202` chung tùy chính sách chống enumeration được duyệt).
5. **Hash & Sinh OTP:**
   - Băm mật khẩu bằng `MicrosoftPasswordHasher` (`password_hash`).
   - Sinh OTP 6 chữ số bằng `RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6")`.
   - Băm OTP bằng `HMAC-SHA256(Otp:SecretKey, $"{normalizedEmail}|{otp}")`.
6. **Lưu vào `DANG_KY_CHO_XAC_MINH` trước khi gửi SMTP** (`so_lan_nhap_sai = 0`, `so_lan_gui_otp = 0`, `trang_thai_gui_otp = 'DANG_GUI'`, `thoi_gian_het_han_otp = now + 5m`, `thoi_gian_het_han = now + 30m`, `thoi_gian_gui_lai_tiep_theo = now`).
7. **Gửi Email qua `IEmailService` (`MailKitEmailService`)** *(ngoài MongoDB Transaction)*:
   - Nếu gửi thành công → cập nhật `trang_thai_gui_otp = 'DA_GUI'`, `so_lan_gui_otp = 1`, `thoi_gian_gui_lai_tiep_theo = now + 60s` → trả `202 Accepted` (không trả OTP, không trả `password_hash`).
   - Nếu SMTP thất bại → xóa bù bản ghi pending vừa tạo (vì chưa có OTP nào đến tay user) và trả `503 EMAIL_DELIVERY_FAILED`.

### 4.2. Luồng `POST /api/v1/auth/register/verify-otp` (Xác minh OTP & Tạo tài khoản)
1. **Validation:** Kiểm tra `email` hợp lệ (→ lowercase) và `otp` đúng 6 chữ số.
2. **Đọc `DANG_KY_CHO_XAC_MINH` theo `email`:**
   - Không tồn tại → `400/404`.
   - `utcNow >= thoi_gian_het_han` (quá 30 phút) → xóa bản ghi quá hạn → `400 REGISTRATION_EXPIRED`.
   - `so_lan_nhap_sai >= 5` → `429 OTP_MAX_ATTEMPTS_EXCEEDED` (OTP hiện tại hết hiệu lực; hướng dẫn dùng `resend-otp` nếu còn lượt gửi).
   - `utcNow >= thoi_gian_het_han_otp` (quá 5 phút) → `400 OTP_EXPIRED` (hướng dẫn dùng `resend-otp`).
3. **So sánh OTP an toàn:** Tính `expectedHash = HMAC-SHA256(pepper, $"{email}|{otp}")`, so sánh với `pending.OtpHash` bằng `CryptographicOperations.FixedTimeEquals`.
   - Nếu **sai:** chạy atomic `UpdateOne` với `$inc: { so_lan_nhap_sai: 1 }, $set: { ngay_cap_nhat: utcNow }` → trả `400 INVALID_OTP` (hoặc `429 OTP_MAX_ATTEMPTS_EXCEEDED` khi chạm lần thứ 5).
4. **Nếu OTP đúng → Thực thi MongoDB Transaction trên Replica Set `rs0` (xem chi tiết Mục 7):**
   - Atomic `FindOneAndDelete` trên `DANG_KY_CHO_XAC_MINH` (khóa & tiêu thụ OTP dùng 1 lần).
   - Kiểm tra lại `ten_dang_nhap` và `email` trong `TAI_KHOAN`.
   - Lấy vai trò `KHACH_HANG` từ collection `VAI_TRO` (không tự tạo vai trò).
   - Insert `TAI_KHOAN` (`trang_thai = "HOAT_DONG"`, **`email_da_xac_thuc = true`**, `password_hash = pending.PasswordHash`, `so_lan_dang_nhap_that_bai = 0`, `khoa_den = null`).
   - Insert `TAI_KHOAN_VAI_TRO` (`tai_khoan_id`, `vai_tro_id = KHACH_HANG._id`, `ngay_gan = utcNow`, `ngay_ket_thuc = null`).
   - **KHÔNG tạo `KHACH_HANG`**, **KHÔNG tạo `HO_SO_NHAN_SU`**, **KHÔNG cấp JWT**.
   - Commit Transaction → trả `201 Created` thông báo đăng ký thành công và yêu cầu người dùng đăng nhập tại `POST /api/v1/auth/login` bằng `ten_dang_nhap` + `password`.

---

## 5. Luồng gửi lại OTP (`POST /api/v1/auth/register/resend-otp`) `[Đề xuất kỹ thuật]`

1. **ASP.NET Core Rate Limiter:** Kiểm tra giới hạn **5 lần gửi/giờ** theo **IP** và **normalized Email** (vượt → `429`).
2. **Validation:** Kiểm tra `email` hợp lệ → chuẩn hóa lowercase.
3. **Tìm bản ghi `DANG_KY_CHO_XAC_MINH` theo `email`:**
   - Không tồn tại → trả lỗi an toàn (hoặc thông điệp chung theo chính sách enumeration).
   - `utcNow >= thoi_gian_het_han` (quá 30 phút) → xóa bản ghi quá hạn → `400 REGISTRATION_EXPIRED` (yêu cầu gọi lại `request-otp`).
   - `utcNow < thoi_gian_gui_lai_tiep_theo` (chưa đủ 60 giây) → `429 OTP_COOLDOWN_ACTIVE` (kèm số giây còn lại).
   - `so_lan_gui_otp >= 5` → `429 OTP_RATE_LIMIT_EXCEEDED`.
4. **Cấp OTP mới và gửi SMTP theo Phương án nhất quán được chọn ở Mục 6:**
   - Sinh OTP 6 chữ số mới bằng CSPRNG + tính `otp_hash` mới.
   - Đặt lại `so_lan_nhap_sai = 0`, `thoi_gian_het_han_otp = now + 5 phút` (KHÔNG gia hạn vô tận `thoi_gian_het_han` gốc 30 phút để tránh giữ bản ghi vô hạn!).
   - Gửi Email qua `MailKitEmailService` và hoàn tất cập nhật `so_lan_gui_otp + 1`, `thoi_gian_gui_lai_tiep_theo = now + 60 giây`, `trang_thai_gui_otp = 'DA_GUI'`.

---

## 6. Phân tích phương án xử lý lỗi SMTP / MongoDB khi gửi lại OTP `[Cần xác nhận]`

**Bản chất vấn đề:** Giao tiếp SMTP (MailKit) là tác vụ mạng ngoài, **không thể nằm trong MongoDB Transaction**. Nếu gửi SMTP trước rồi mới cập nhật MongoDB (như bản nháp trước), khi SMTP gửi xong nhưng MongoDB lỗi/mạng rớt, người dùng nhận OTP mới nhưng DB vẫn giữ OTP cũ → **lệch trạng thái nghiêm trọng**.

### Bảng so sánh 3 phương án nhất quán hơn

| Tiêu chí | Phương án 6.A *(Đề xuất ưu tiên)*: **Save-Before-Send + Backup OTP cũ (`Dual-Slot`)** | Phương án 6.B: **Save-Before-Send đơn giản (`Single-Slot` + `trang_thai_gui_otp`)** | Phương án 6.C: **Transactional Outbox (`HANG_DOI_EMAIL` + Background Worker)** |
|---|---|---|---|
| **Cơ chế hoạt động** | 1. Atomic update DB trước: lưu `otp_hash_truoc = otp_hash` (nếu OTP cũ còn hạn & `so_lan_nhap_sai < 5`), ghi `otp_hash = newHash`, `so_lan_nhap_sai = 0`, `trang_thai_gui_otp = 'DANG_GUI'`.<br>2. Gửi SMTP.<br>3. Thành công → set `trang_thai_gui_otp = 'DA_GUI'`, `so_lan_gui_otp + 1`, cooldown +60s, xóa `otp_hash_truoc = null`.<br>4. SMTP lỗi → khôi phục `otp_hash = otp_hash_truoc` (nếu còn), set `GUI_THAT_BAI`, không phạt cooldown. | 1. Atomic update DB trước: ghi `otp_hash = newHash`, `so_lan_nhap_sai = 0`, `trang_thai_gui_otp = 'DANG_GUI'`.<br>2. Gửi SMTP.<br>3. Thành công → `DA_GUI`, `so_lan_gui_otp + 1`, cooldown +60s.<br>4. SMTP lỗi → `GUI_THAT_BAI`, giữ nguyên cooldown = `now` để user bấm lại ngay. | 1. Trong 1 Transaction: cập nhật `DANG_KY_CHO_XAC_MINH` + Insert vào collection mới `HANG_DOI_EMAIL`.<br>2. `BackgroundService` đọc `HANG_DOI_EMAIL` và gửi SMTP có retry. |
| **Khi SMTP thất bại** | Trả `503`. Khôi phục `otp_hash` cũ nên mã cũ (nếu còn hạn) **vẫn dùng được**, user không mất lượt và bấm gửi lại được ngay. | Trả `503`. User bấm gửi lại được ngay, nhưng mã cũ đã bị ghi đè. | API trả `202` sớm (user không biết SMTP hỏng ngay); worker retry ngầm đến khi timeout. |
| **Khi MongoDB thất bại ở Bước 1** | **Chưa gửi SMTP** → không sinh email rác, trả `500/503`. | **Chưa gửi SMTP** → không sinh email rác. | Transaction abort → không sinh email rác. |
| **Khi MongoDB thất bại / App crash SAU khi SMTP đã gửi thành công (giữa Bước 2 và Bước 3)** | `otp_hash` mới **ĐÃ có trong MongoDB từ Bước 1** → user nhập OTP vừa nhận trong Email **vẫn xác minh thành công 100%**! | `otp_hash` mới **ĐÃ có trong MongoDB từ Bước 1** → user nhập OTP vừa nhận **vẫn xác minh thành công 100%**! | Worker có thể gửi lại 1 email trùng (at-least-once) nếu crash trước khi mark `SENT`. |
| **Độ phức tạp & Tác động Schema** | Thêm 3 field nhẹ trên `DANG_KY_CHO_XAC_MINH`; **không thêm collection thứ 58**; dễ giải thích & trình diễn. | Chỉ thêm 1 field `trang_thai_gui_otp`; **không thêm collection**; cực gọn. | **Phải thêm collection thứ 58 (`HANG_DOI_EMAIL`)** + hosted worker + quản lý lock worker — **quá phức tạp** cho quy mô Mini Web. |

> **Khuyến nghị kỹ thuật:** Chọn **Phương án 6.A** (hoặc **6.B** nếu muốn schema tối giản tuyệt đối) vì cả hai đều loại bỏ hoàn toàn lỗi *"user nhận được OTP nhưng DB chưa lưu"*, không cần tạo collection thứ 58, dễ viết Unit/Integration Test giả lập lỗi SMTP & crash.

---

## 7. Phương án chống xác minh OTP đồng thời & Độ tin cậy MongoDB Transaction `[Đề xuất kỹ thuật]`

### 7.1. Trình tự thực thi trong `VerifyRegisterOtpCommandHandler`
1. **Tiền kiểm tra ngoài Transaction:** Đọc `DANG_KY_CHO_XAC_MINH`, kiểm tra hạn 30 phút, hạn OTP 5 phút, `so_lan_nhap_sai < 5`, so sánh `otp_hash` bằng `CryptographicOperations.FixedTimeEquals`. Nếu sai OTP → `UpdateOne` atomic `$inc: { so_lan_nhap_sai: 1 }` ngoài Transaction (tránh bị rollback lượt sai) và thoát ngay.
2. **Mở MongoDB Transaction (`rs0`) với cơ chế Retry chuẩn (`WithTransactionAsync`):**
   - **Điểm cần nâng cấp trên code hiện có `[Đã tồn tại]`:** `MongoTransactionUnitOfWork.cs` hiện gọi `StartTransaction()`/`CommitTransactionAsync()` 1 lần duy nhất, **chưa có retry** cho `TransientTransactionError` / `UnknownTransactionCommitResult`. Khi triển khai AUTH-03, cần nâng cấp lên `session.WithTransactionAsync(...)` của `MongoDB.Driver`.
   - **Bên trong callback Transaction (chạy trên cùng `IClientSessionHandle`):**
     - **Bước A:** `FindOneAndDeleteAsync(session, filter: { _id, otp_hash, thoi_gian_het_han: { $gt: now }, thoi_gian_het_han_otp: { $gt: now }, so_lan_nhap_sai: { $lt: 5 } })`.
       - Nếu trả `null` → ném `ConflictAppException` / `ValidationAppException` (không phải lỗi tạm thời → Transaction dừng và không retry).
     - **Bước B:** Kiểm tra lại tồn tại `ten_dang_nhap` và `email` trong `TAI_KHOAN` (trên cùng `session`) + đọc `VAI_TRO` (`ma_vai_tro == "KHACH_HANG"`).
     - **Bước C:** `InsertOneAsync(session, TAI_KHOAN)` (`email_da_xac_thuc = true`, `trang_thai = "HOAT_DONG"`).
     - **Bước D:** `InsertOneAsync(session, TAI_KHOAN_VAI_TRO)` (`KHACH_HANG`).
     - **Bước E:** Commit Transaction.

### 7.2. Phân tích 5 kịch bản biên (không khẳng định an toàn tuyệt đối nếu chưa xử lý đủ)
1. **Hai request `verify-otp` cùng 1 OTP đến đồng thời:** WiredTiger giữ write-lock ở mức document trên bản ghi `DANG_KY_CHO_XAC_MINH` tại Bước A. Request 1 chạy trước và Commit; Request 2 gặp `WriteConflict` (`TransientTransactionError`), khi `WithTransactionAsync` tự retry thì Bước A `FindOneAndDelete` trả `null` (vì bản ghi đã bị Request 1 xóa) → Request 2 thất bại có kiểm soát, **chỉ đúng 1 tài khoản được tạo**.
2. **Username hoặc Email bị tài khoản khác tạo ngay trong lúc đang xác minh:** Bước B hoặc Unique Index `TAI_KHOAN.uq_tai_khoan_ten_dang_nhap` / `uq_tai_khoan_email` (`11000`) chặn Insert ở Bước C → Transaction abort → không tạo tài khoản mồ côi. *(Lưu ý: khi abort, bản ghi pending quay lại như cũ; nếu trùng `ten_dang_nhap`, trả `409 USERNAME_ALREADY_EXISTS` để user đăng ký lại với tên khác).*
3. **Lỗi tạm thời (`TransientTransactionError` — đổi Primary, mạng chập chờn):** `WithTransactionAsync` tự động retry toàn bộ callback với giới hạn thời gian (mặc định 120s của Driver, nên cấu hình timeout ngắn hơn phù hợp HTTP request, ví dụ 15–30s). **Điều kiện để retry an toàn:** Sinh mới `_id` (`ObjectId.GenerateNewId()`) bên trong callback (hoặc cùng `accountId` cố định vì lần trước đã abort sạch) và **tuyệt đối không đặt lời gọi SMTP hay side-effect ngoài DB bên trong callback Transaction**.
4. **Lỗi không rõ kết quả Commit (`UnknownTransactionCommitResult`):** MongoDB Driver tự retry `commitTransaction` một cách idempotent nhờ `txnNumber` trên server, đảm bảo không tạo trùng dữ liệu.
5. **Giới hạn cần nắm rõ:** Transaction trên MongoDB **chỉ hoạt động trên Replica Set (`rs0`) hoặc Sharded Cluster**. Hiện tại trên máy local cổng 27017 đang chạy standalone (`not running with --replSet`) — cần chạy qua `04_DATABASE/local-dev/compose.yaml` + `rs.initiate()` thì Transaction mới chạy thật.

---

## 8. Danh sách API Request / Response `[Đã phê duyệt routes + Đề xuất payload]`

| Method & Route | Request JSON | Response thành công | Lỗi chính (`ApiError`) |
|---|---|---|---|
| `POST /api/v1/auth/register/request-otp` | `{ "username": "khach01", "email": "khach01@dpv.vn", "password": "Password123" }` | `202 Accepted`<br>`{ "email": "khach01@dpv.vn", "otpExpiresInSeconds": 300, "resendAfterSeconds": 60, "registrationExpiresAtUtc": "...", "message": "..." }` | `400 VALIDATION_ERROR`, `409` *(hoặc generic — xem D7)*, `429 OTP_RATE_LIMIT_EXCEEDED`, `503 EMAIL_DELIVERY_FAILED` |
| `POST /api/v1/auth/register/verify-otp` | `{ "email": "khach01@dpv.vn", "otp": "123456" }` | `201 Created`<br>`{ "accountId": "...", "username": "khach01", "email": "khach01@dpv.vn", "roles": ["KHACH_HANG"], "status": "HOAT_DONG", "emailVerified": true, "message": "Đăng ký và xác minh Email thành công. Vui lòng đăng nhập." }` *(KHÔNG có `accessToken`)* | `400 INVALID_OTP` / `OTP_EXPIRED` / `REGISTRATION_EXPIRED`, `404 PENDING_REGISTRATION_NOT_FOUND`, `409 USERNAME_ALREADY_EXISTS` / `EMAIL_ALREADY_EXISTS`, `429 OTP_MAX_ATTEMPTS_EXCEEDED` |
| `POST /api/v1/auth/register/resend-otp` | `{ "email": "khach01@dpv.vn" }` | `200 OK`<br>`{ "email": "khach01@dpv.vn", "otpExpiresInSeconds": 300, "resendAfterSeconds": 60, "remainingResends": 3, "message": "..." }` | `400 REGISTRATION_EXPIRED`, `404 PENDING_REGISTRATION_NOT_FOUND`, `429 OTP_COOLDOWN_ACTIVE` / `OTP_RATE_LIMIT_EXCEEDED`, `503 EMAIL_DELIVERY_FAILED` |
| `POST /api/v1/auth/login` `[Đã tồn tại]` | `{ "username": "khach01", "password": "Password123" }` | `200 OK` `{ "accessToken", "tokenType": "Bearer", "expiresInSeconds": 900, "user": { ... } }` | `400`, `401`, `403`, `423` |
| `GET /api/v1/auth/me` `[Đã tồn tại]` | Header `Authorization: Bearer <jwt>` | `200 OK` `{ "accountId", "username", "email", "roles", "status", "emailVerified", "lastLoginAtUtc" }` | `401`, `403`, `404` |

*(Ghi chú D5: `POST /api/v1/auth/register` hiện có trong `AuthController.cs` và `RegisterCommandHandler.cs` sẽ bị loại bỏ hoàn toàn khi triển khai AUTH-03).*

---

## 9. Cấu trúc kiến trúc dự kiến (Tận dụng tối đa cấu trúc sẵn có) `[Đề xuất kỹ thuật]`

Đối chiếu trực tiếp với các thư mục **đã tồn tại** trong `03_SOURCE_CODE/DPV.Backend/` (không tạo thư mục thừa):

- **`DPV.Domain/Entities/`** `[Đã tồn tại]`:
  - Giữ & sửa `Account.cs`: thêm `CreateVerifiedCustomerRegistration(...)` đặt `isEmailVerified: true`, `status: Account.ActiveStatus`.
  - Thêm `PendingRegistration.cs`: entity thuần biểu diễn `DANG_KY_CHO_XAC_MINH` + các hàm kiểm tra hạn (`IsExpired`, `IsOtpExpired`, `CanResend`, `HasExceededMaxAttempts`).
- **`DPV.Application/`**:
  - `Common/Interfaces/` `[Đã tồn tại]`: thêm `IEmailService.cs`, `IOtpService.cs`, `IPendingRegistrationRepository.cs` (tái sử dụng `IAccountRepository`, `IRoleRepository`, `ITransactionUnitOfWork`, `IPasswordHasher`, `IDateTimeProvider`).
  - `Features/Identity/Commands/` `[Đã tồn tại]`: thêm `RequestRegisterOtpCommandHandler.cs`, `VerifyRegisterOtpCommandHandler.cs`, `ResendRegisterOtpCommandHandler.cs`; gỡ bỏ `RegisterCommandHandler.cs` (D5); giữ nguyên `LoginCommandHandler.cs`.
  - `Features/Identity/{DTOs,Validators}/` `[Đã tồn tại]`: mở rộng `AuthDtos.cs` và `IdentityValidators.cs` cho 3 command OTP.
- **`DPV.Infrastructure/`**:
  - `Email/` `[Đã tồn tại — đang trống .gitkeep]`: thêm `SmtpOptions.cs`, `MailKitEmailService.cs`.
  - `Security/` `[Đã tồn tại]`: thêm `OtpOptions.cs`, `SecureOtpService.cs` (CSPRNG + HMAC-SHA256 + `FixedTimeEquals`); giữ nguyên `MicrosoftPasswordHasher.cs`, `JwtTokenService.cs`.
  - `Persistence/MongoDB/` `[Đã tồn tại]`: thêm `Documents/DangKyChoXacMinhDocument.cs`, `Repositories/PendingRegistrationRepository.cs`; cập nhật `Configuration/MongoCollectionNames.cs`, `Configuration/MongoDbContext.cs`, `Mappings/IdentityDocumentMapper.cs`, nâng cấp `Repositories/MongoTransactionUnitOfWork.cs` dùng `WithTransactionAsync`; cập nhật `DependencyInjection/InfrastructureServiceCollectionExtensions.cs`.
- **`DPV_BACKEND/`**:
  - `Contracts/Identity/{Requests,Responses}/` `[Đã tồn tại]`: thay `RegisterRequest`/`RegisterResponse` cũ bằng các contract cho `RequestRegisterOtp`, `VerifyRegisterOtp`, `ResendRegisterOtp`.
  - `Controllers/AuthController.cs` `[Đã tồn tại]`: thay endpoint `/register` cũ bằng `/register/request-otp`, `/register/verify-otp`, `/register/resend-otp`; giữ nguyên `/login` và `/me`.
  - `Extensions/AuthServiceCollectionExtensions.cs` `[Đã tồn tại]`: đăng ký 3 handler mới + cấu hình `AddRateLimiter` (ASP.NET Core `.NET 10` tích hợp sẵn — không cần cài thêm package).
  - `Program.cs` `[Đã tồn tại]`: thêm `app.UseRateLimiter()` đúng thứ tự pipeline.

### Đánh giá ASP.NET Core Rate Limiting (D4)
- **Cách áp dụng cho môi trường hiện tại:** Dùng `Microsoft.AspNetCore.RateLimiting` tích hợp sẵn của ASP.NET Core 10 với `PartitionedRateLimiter` (Fixed/Sliding Window 1 giờ, `PermitLimit = 5`) cho cặp route `request-otp` + `resend-otp`, phân vùng theo **IP** và kiểm tra thêm bộ đếm theo **normalized Email** (kết hợp `so_lan_gui_otp` bền vững trong MongoDB).
- **Giới hạn đã nhận diện rõ:**
  1. In-memory rate limiter sẽ **mất bộ đếm khi ứng dụng restart** (bộ đếm `so_lan_gui_otp` trong MongoDB vẫn giữ được cho bản ghi 30 phút đang chờ).
  2. Khi scale nhiều instance sau Load Balancer, mỗi instance có bộ nhớ riêng (tổng lượt có thể nhân theo số instance) → khi lên Production cần chuyển sang Distributed Rate Limiter dùng Redis (`DPV.Infrastructure/Caching/`).

---

## 10. Các Package, Cấu hình & File tham chiếu cần xử lý `[Đã xác minh + Đề xuất]`

### 10.1. Kết quả kiểm tra NuGet (`NU1902`, `NU1903` & `MailKit`) `[Đã xác minh từ project.assets.json & nuget.org]`

| Package | Project đích | Phiên bản hiện tại | Phiên bản mới nhất trên NuGet (cho `.NET 10`) | Nguồn gốc & Đánh giá |
|---|---|---|---|---|
| `MailKit` | `DPV.Infrastructure` | *(Chưa cài)* | **`5.1.0`** *(hoặc nhánh `4.x` ổn định nếu cần kiểm tra TFM lúc cài)* | Cần thêm mới để triển khai `MailKitEmailService` (D6). |
| `Microsoft.Extensions.Identity.Core` | `DPV.Infrastructure` | `10.0.11` | **`10.0.16`** *(nhánh `11.0.1` là cho .NET 11 — KHÔNG dùng cho `net10.0`)* | **Đề xuất nâng lên `10.0.16`** — vá trực tiếp cả `NU1902` (`GHSA-47j5-f64q-w7xc`) và `NU1903` (`GHSA-fq9x-gv3c-8fxr`). |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `DPV_BACKEND` | `10.0.11` | **`10.0.16`** | **Đề xuất nâng đồng bộ `10.0.16`** để tránh lệch phiên bản với các gói Microsoft `.NET 10` khác. |
| `Microsoft.AspNetCore.OpenApi` | `DPV_BACKEND` | `10.0.11` | **`10.0.16`** | **Đề xuất nâng đồng bộ `10.0.16`**. |
| `Microsoft.AspNetCore.Mvc.Testing` | `DPV.IntegrationTests` | `10.0.11` | **`10.0.16`** | **Đề xuất nâng đồng bộ `10.0.16`**. |
| `System.IdentityModel.Tokens.Jwt` | `DPV.Infrastructure` | `8.25.0` | `8.25.0` *(đã là mới nhất)* | Giữ nguyên `8.25.0`. |
| `Microsoft.Bcl.Cryptography` *(Transitive)* | `DPV.Infrastructure`, `DPV_BACKEND` | `10.0.2` *(resolved)* | **`10.0.16`** | **Đã xác minh nguyên nhân từ `obj/project.assets.json`:** Do `Microsoft.IdentityModel.Tokens 8.25.0` khai báo dependency tối thiểu `>= 10.0.2`, NuGet resolve bản thấp nhất `10.0.2` gây `NU1903` (`GHSA-jhxf-6qff-p2jg`). **Không tự ý pin** — trình 2 lựa chọn để chủ dự án duyệt: (1) Giữ nguyên, chờ bản `Microsoft.IdentityModel.Tokens` mới nâng min-version; hoặc (2) Chỉ thêm `<PackageReference Include="Microsoft.Bcl.Cryptography" Version="10.0.16" />` (ghi rõ chú thích security override) nếu yêu cầu build 0 cảnh báo `NU1903`. |

### 10.2. Cấu hình môi trường & Mailpit (`04_DATABASE/local-dev/compose.yaml`) `[Đã xác minh]`
- `04_DATABASE/local-dev/compose.yaml` hiện chỉ có service `mongodb` (`127.0.0.1:27017:27017`). Cổng `1025` (SMTP) và `8025` (Web UI) đều đang trống.
- Đề xuất bổ sung service `mailpit` (`image: axllent/mailpit`) bind `127.0.0.1:1025:1025` và `127.0.0.1:8025:8025` (không đụng service/volume `mongodb`).
- **Phân biệt cấu hình Development vs Production (KHÔNG đưa secret vào Git):**
  - `appsettings.json`: chỉ khai báo khung `Smtp` (`Host`, `Port`, `UseSsl`, `UseStartTls`, `FromAddress`, `FromName`, `Username = ""`, `Password = ""`) và `Otp` (`SecretKey = ""`, `CodeLength = 6`, `OtpExpiryMinutes = 5`, `MaxFailedAttempts = 5`, `ResendCooldownSeconds = 60`, `MaxSendsPerHour = 5`, `PendingRegistrationExpiryMinutes = 30`).
  - `appsettings.Development.json`: trỏ `Smtp:Host = "127.0.0.1"`, `Smtp:Port = 1025`, `Smtp:UseSsl = false`, `Smtp:UseStartTls = false`.
  - **Local Secrets (hướng dẫn cho thành viên nhóm — không commit):**
    ```powershell
    cd 03_SOURCE_CODE/DPV.Backend/DPV_BACKEND
    dotnet user-secrets set "Otp:SecretKey" "<chuoi-bi-mat-otp-toi-thieu-32-ky-tu>"
    # Production / SMTP thật nạp thêm qua Environment Variables:
    # Smtp__Host, Smtp__Port, Smtp__UseStartTls=true, Smtp__Username, Smtp__Password
    ```

### 10.3. Danh sách file tham chiếu `56_COLLECTIONS` cần rà soát khi đổi sang `57_COLLECTIONS` (D2) `[Đã xác minh]`
Khi bước triển khai đổi tên file Schema V2 sang `57_COLLECTIONS`, cần cập nhật đồng bộ:
- `04_DATABASE/Mongodb/schema/DPV_TourDuLich_MONGODB_SCHEMA_V2_56_COLLECTIONS.js` (dòng 19, 113 + tên file)
- `04_DATABASE/Mongodb/README.md` (dòng 3, 11)
- Ghi chú cập nhật trong `09_TEAM_MANAGEMENT/DPV_TASK_ALLOCATION_START_2026-12-10.md` và các spec liên quan (nếu cần đồng bộ tài liệu nhóm; riêng các file lịch sử/archive giữ nguyên theo `SOURCE_OF_TRUTH.md`).

---

## 11. Kế hoạch triển khai AUTH-03 theo từng giai đoạn (Commit nhỏ, độc lập) `[Đề xuất kỹ thuật]`

1. **Giai đoạn 3.1 — Schema V2 & Local Infra (Mailpit):** Cập nhật Schema V2 (56 → 57 collections với `DANG_KY_CHO_XAC_MINH` + 3 index gồm TTL) + thêm `mailpit` vào `04_DATABASE/local-dev/compose.yaml` + cập nhật README. *(Commit riêng `chore(db): add DANG_KY_CHO_XAC_MINH collection and Mailpit local service`).*
2. **Giai đoạn 3.2 — NuGet, Options, Email & OTP Security Services:** Cài `MailKit`, nâng đồng bộ Microsoft `10.0.16`, viết `IEmailService`, `IOtpService`, `SmtpOptions`, `MailKitEmailService`, `OtpOptions`, `SecureOtpService` (CSPRNG + HMAC-SHA256 + `FixedTimeEquals`). *(Build + Unit Test OTP hashing/timing → Commit riêng).*
3. **Giai đoạn 3.3 — Domain & MongoDB Persistence cho `DANG_KY_CHO_XAC_MINH`:** Viết `PendingRegistration`, cập nhật `Account.CreateVerifiedCustomerRegistration`, `DangKyChoXacMinhDocument`, `PendingRegistrationRepository`, nâng cấp `MongoTransactionUnitOfWork` sang `WithTransactionAsync`. *(Build + ArchitectureTests → Commit riêng).*
4. **Giai đoạn 3.4 — Application Handlers (`request-otp`, `verify-otp`, `resend-otp`) & gỡ đăng ký trực tiếp:** Viết 3 handler + validator, gỡ `RegisterCommandHandler`, cập nhật `AuthController`, Contracts, Rate Limiting. *(Build + Test → Commit riêng).*
5. **Giai đoạn 3.5 — Unit Tests, Integration Tests & Kiểm thử thật trên Replica Set `rs0` + Mailpit:** Bổ sung đủ test case ở Mục 12, xác minh thực tế trên MongoDB `rs0` + Mailpit UI (`http://127.0.0.1:8025`). *(Commit riêng).*

---

## 12. Rủi ro còn tồn tại, Điểm cần chốt nốt và Kế hoạch kiểm thử

### 12.1. Các điểm nhỏ cần chốt trước khi code `[Cần xác nhận]`
1. **Chọn phương án xử lý lỗi SMTP khi `resend-otp` (Mục 6):** **6.A (`Dual-Slot` giữ OTP cũ khi SMTP lỗi)** hay **6.B (`Single-Slot` tối giản)**?
2. **Chính sách phản hồi chống Account Enumeration ở `request-otp` / `resend-otp` (Mục 3.3):**
   - *Mức A (Ưu tiên bảo mật cao):* Luôn trả thông điệp chung `202` khi `email`/`username` đã tồn tại trong `TAI_KHOAN` (tránh dò tài khoản), chỉ báo rõ lỗi trùng lúc `verify-otp`.
   - *Mức B (Ưu tiên trải nghiệm Demo rõ ràng):* Trả `409 EMAIL_ALREADY_EXISTS` / `USERNAME_ALREADY_EXISTS` ngay ở `request-otp` để dễ trình diễn lỗi trùng lặp trực tiếp trên UI/Swagger.
3. **Xử lý cảnh báo transitive `Microsoft.Bcl.Cryptography 10.0.2` (`NU1903`, Mục 10.1):** Chấp nhận chờ `Microsoft.IdentityModel.Tokens` cập nhật, hay cho phép thêm `<PackageReference Include="Microsoft.Bcl.Cryptography" Version="10.0.16" />` để build 0 cảnh báo `NU1903`?

### 12.2. Danh mục Test Case bắt buộc cho giai đoạn triển khai AUTH-03
- **Happy Path:** `request-otp` → nhận OTP thật trên Mailpit → `verify-otp` → kiểm tra `TAI_KHOAN` (`email_da_xac_thuc = true`, `trang_thai = "HOAT_DONG"`), `TAI_KHOAN_VAI_TRO` (`KHACH_HANG`), `DANG_KY_CHO_XAC_MINH` đã bị xóa, `KHACH_HANG` không được tạo, response không có JWT → `login` bằng `ten_dang_nhap` + `password` → gọi `/me`.
- **OTP Validation & Security:** OTP sai 1–4 lần (`so_lan_nhap_sai` tăng), sai lần 5 vô hiệu OTP (`429`), OTP hết hạn sau 5 phút (`400 OTP_EXPIRED`), lượt đăng ký quá 30 phút dù TTL chưa xóa (`400 REGISTRATION_EXPIRED`), OTP đã dùng không thể dùng lại, so sánh constant-time, không có OTP/password_hash trong log & response.
- **Resend & Rate Limit:** Chặn gửi lại trong 60s (`429 OTP_COOLDOWN_ACTIVE`), gửi lại thành công sau 60s reset `so_lan_nhap_sai = 0` và vô hiệu mã cũ, vượt 5 lần/giờ theo Email hoặc IP (`429 OTP_RATE_LIMIT_EXCEEDED`).
- **Concurrency & Failure Resilience:**
  - Hai request `verify-otp` đồng thời với cùng OTP → chỉ 1 thành công, 1 bị từ chối.
  - Username/Email bị tài khoản khác tạo giữa lúc chờ OTP → `verify-otp` trả `409` và rollback sạch.
  - SMTP lỗi ở `request-otp` → xóa bù bản ghi tạm, trả `503`.
  - SMTP lỗi ở `resend-otp` → không hỏng mã OTP cũ (nếu chọn 6.A), không phạt cooldown 60s.
  - MongoDB Transaction lỗi giữa `TAI_KHOAN` và `TAI_KHOAN_VAI_TRO` → rollback toàn bộ (không tạo account mồ côi, không mất pending).
  - Gọi `POST /api/v1/auth/register` cũ → trả `404` (đảm bảo không còn đường bypass OTP).

---

## Checklist chuẩn bị cho giai đoạn AUTH-03 IMPLEMENTATION

- [ ] Chủ dự án xác nhận 3 điểm chốt cuối tại Mục 12.1 (Phương án 6.A/6.B cho SMTP error; Mức A/B cho Account Enumeration; Cách xử lý transitive `Microsoft.Bcl.Cryptography`).
- [ ] Môi trường Docker Desktop sẵn sàng chạy `04_DATABASE/local-dev/compose.yaml` (tắt `mongod` standalone Windows đang chiếm cổng `27017` để chạy MongoDB Replica Set `rs0` + Mailpit `1025`/`8025`).
- [ ] Khởi tạo Replica Set `rs0` bằng `rs.initiate(...)` và chạy Schema V2 (57 collections) vào `dpv_tour_dulich` sau khi cập nhật ở Giai đoạn 3.1.
- [ ] Thiết lập `dotnet user-secrets` cho `MongoDb:ConnectionString`, `Jwt:SecretKey`, `Otp:SecretKey` (không commit secret vào Git).
- [ ] Giữ nguyên nhánh `feature/Vuong_backend_auth`, thực hiện từng giai đoạn 3.1 → 3.5, chạy `dotnet build` & `dotnet test` (Architecture + Unit + Integration) PASS trước mỗi commit riêng.
