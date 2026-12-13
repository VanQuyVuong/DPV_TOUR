# State Transition Catalog

**Status:** DRAFT — chưa có state machine được khách hàng phê duyệt.

| Entity | Current State | Event/Command | Preconditions | Next State | Side effects | Actor/Permission | Test ID |
|---|---|---|---|---|---|---|---|
| Booking | TBD | TBD | TBD | TBD | TBD | TBD | TBD |
| Payment | TBD | TBD | TBD | TBD | TBD | TBD | TBD |
| Refund | TBD | TBD | TBD | TBD | TBD | TBD | TBD |
| Departure | TBD | TBD | TBD | TBD | TBD | TBD | TBD |

## Rules

- Không cho client tự gửi state cuối cùng để backend tin tưởng.
- Backend kiểm tra transition hợp lệ, permission, ownership, thời điểm và điều kiện dữ liệu.
- Mọi transition tài chính/booking phải xử lý retry, idempotency và concurrency.
- State machine cần mô tả cả trạng thái lỗi, hết hạn, retry và manual intervention.
