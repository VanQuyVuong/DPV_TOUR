# ADM-05 — Tổng quan và danh mục trong giới hạn demo

**Role:** `ADMIN`  
**Status:** Demo function specification. Bám theo 11 collections hiện tại; API phải đối chiếu source.

## 1. Mục tiêu
Phân biệt trang Admin template với dữ liệu thực; chỉ làm dashboard read-only từ collection demo có thật.

## 2. Luồng nghiệp vụ
1. ADMIN mở dashboard → backend tổng hợp counts từ accounts, roles, departments, tours, departures, bookings, audit_logs nếu đã có API.
2. Hiển thị thời điểm truy vấn và trạng thái dữ liệu; không hiển thị số giả.
3. Với từng tab danh mục, kiểm tra collection tương ứng trước khi bật CRUD.

## 3. Quy tắc bắt buộc
- AdminTongQuanViewModel đang dùng IAdminDemoDataService, pending tours/workload/audit là template, chưa chứng minh tích hợp DB.
- AdminQuanLyDanhMucViewModel liệt kê QUOC_GIA, TINH_THANH, DIA_DIEM, LOAI_TOUR, NGON_NGU, CHUYEN_MON_HDV; các collection này không có trong 11 collections demo.
- Không tự thêm master-data collections hoặc approval workflow.
- Tour demo chỉ DRAFT/PUBLISHED/INACTIVE; không có CHO_DUYET/DA_DUYET/TU_CHOI.
- Không có payment collection nên không hiển thị doanh thu.

## 4. Dữ liệu và nguồn liên quan
- Collections: accounts, roles, departments, tours, departures, bookings, audit_logs.
- Nguồn UI/source: Desktop AdminTongQuanViewModel.cs, AdminQuanLyDanhMucViewModel.cs; scripts/01_init_demo.js.
- Đối chiếu `COMMON/01_DEMO_DATA_CONTRACT.md`; không lấy schema 56 collections của hệ thống đầy đủ làm schema demo.

## 5. Tiêu chí nghiệm thu
- Dashboard chỉ lấy data có thật; không hard-code KPI.
- Widget thiếu data source phải ẩn hoặc ghi OUT OF DEMO SCOPE.
- Master data không có collection phải BLOCKED, không dùng mock như dữ liệu thật.
- Không triển khai approve tour trong demo.

## 6. Ranh giới
Không tự thêm role, collection, field, enum, API hoặc state. Nếu cần dữ liệu chưa có trong demo schema, đánh dấu BLOCKED/OUT OF DEMO SCOPE và xin duyệt change request.
