# WEB RULES — Next.js + React + TypeScript

**Project root:** `03_SOURCE_CODE/DPV.Web/`  
**Alias:** `@/*` → `./*` (`tsconfig.json`)

## 1. Cấu trúc thư mục chuẩn
- `app/` — Next.js App Router (routes, layouts, loading/error boundaries; giữ page mỏng).
- `features/<feature>/` — module theo nghiệp vụ gồm `components/`, `hooks/`, `services/`, `types/`.
- `components/` — component dùng chung (`ui/`, `layout/`, `common/`).
- `lib/api/` — base HTTP client gọi Backend API (không tạo thêm `services/` trùng lặp ở root).
- `hooks/`, `types/`, `utils/`, `public/`, `tests/`.

## 2. Quy tắc bắt buộc
- Web chỉ xử lý presentation và client state; không chứa secret hoặc MongoDB URI; không tự tính giá/quyền/state cuối.
- Không cài thêm UI library, state management hay package mới khi chưa có Task/ADR duyệt.
- Không sửa hoặc xóa 51 UX/UI prototypes tại `07_UI_UX/REFERENCE_DESIGNS/EXISTING_PROTOTYPES/`.
- Đọc `03_SOURCE_CODE/DPV.Web/AGENTS.md` để lưu ý breaking changes của Next.js 16.
- Khi thiếu folder/interface dùng chung thì báo reviewer trước khi tạo mới.
- Verify trước khi bàn giao: `npm run lint` và `npm run build` (tại `03_SOURCE_CODE/DPV.Web`).
