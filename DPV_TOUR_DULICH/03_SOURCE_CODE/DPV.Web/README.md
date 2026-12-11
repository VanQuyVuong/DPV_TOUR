# DPV.Web — Next.js + React + TypeScript

**Project root:** `03_SOURCE_CODE/DPV.Web/`  
**Stack đã duyệt (ADR-007):** Next.js (`16.4.6`, App Router) + React (`19.3.0`) + TypeScript (`^5`) + Tailwind CSS (`4.3.3`)  
**Path alias:** `@/*` → `./*` (`tsconfig.json`)

## 1. Cấu trúc thư mục chuẩn & nơi đặt file mới

| Thư mục | Nhiệm vụ |
|---|---|
| `app/` | Next.js App Router: pages, layouts, route groups, loading/error boundaries (giữ page mỏng). |
| `features/` | Module nghiệp vụ theo feature: `features/<feature>/{components,hooks,services,types}/`. |
| `components/` | Component dùng chung toàn ứng dụng: `ui/`, `layout/`, `common/`. |
| `lib/api/` | Base HTTP client, auth header/cookie handling, error normalization gọi Backend API. |
| `hooks/` | Custom React hooks dùng chung. |
| `types/` | Shared TypeScript types, API response envelopes, pagination/error types. |
| `utils/` | Pure helper functions không phụ thuộc React. |
| `public/` | Static assets. |
| `tests/` | Frontend unit/component/E2E tests (chốt runner trong `WEB-001`). |

## 2. Nguyên tắc bắt buộc

- Không cài thêm UI library, state management hay package mới khi chưa có Task/ADR duyệt.
- Không kết nối MongoDB trực tiếp; không chứa secret trong `NEXT_PUBLIC_*`.
- Không sửa hoặc xóa 51 UX/UI prototypes tại `07_UI_UX/REFERENCE_DESIGNS/EXISTING_PROTOTYPES/`.
- Đọc thêm `AGENTS.md` (gốc repo) và `03_SOURCE_CODE/DPV.Web/AGENTS.md` (lưu ý Next.js 16).

## 3. Lệnh kiểm tra

```bash
cd 03_SOURCE_CODE/DPV.Web
npm run lint
npm run build
```
