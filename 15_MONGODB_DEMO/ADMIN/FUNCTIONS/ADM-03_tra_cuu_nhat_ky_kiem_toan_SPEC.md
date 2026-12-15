# ADM-03 — Tra cứu nhật ký kiểm toán

**Role:** `ADMIN`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Cho ADMIN xem các sự kiện bảo mật/quản trị trong audit_logs.

## 2. Luồng nghiệp vụ
1. ADMIN mở audit → backend xác thực role.
2. Lọc theo event, target_type, actor_account_id hoặc thời gian nếu API hỗ trợ.
3. Backend truy vấn audit_logs, mới nhất trước, phân trang.
4. Chi tiết record chỉ đọc.

## 3. Quy tắc bắt buộc
- audit_logs fields: actor_account_id, event, target_type, target_id, ip_address, created_at.
- Không tự thêm payload/user-agent nếu chưa duyệt.
- Audit append-only về nghiệp vụ; không có edit/delete.
- Không log password, OTP, JWT, refresh token, secret hoặc PII không cần thiết.

## 4. Dữ liệu và nguồn liên quan
- Collections: audit_logs.
- Nguồn UI/source: scripts/01_init_demo.js; Desktop Admin dashboard template RecentAudits.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Chỉ ADMIN xem logs.
- Sort created_at giảm dần.
- Không có thao tác sửa/xóa audit.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
