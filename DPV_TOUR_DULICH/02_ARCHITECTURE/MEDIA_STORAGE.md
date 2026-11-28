# Media Storage Architecture — Proposed

- Ảnh/video lớn lưu ở Object Storage (S3-compatible/Azure Blob hoặc nhà cung cấp được chọn), không lưu binary lớn trong MongoDB và không phụ thuộc ổ đĩa local của API server.
- MongoDB lưu metadata: owner, entity reference, storage key, MIME, size, hash, visibility, moderation status, timestamps.
- Upload có thể qua backend hoặc signed URL có thời hạn; backend phải xác thực quyền sở hữu và liên kết file với đúng entity.
- Kiểm tra extension + MIME + file signature, giới hạn dung lượng, tên file ngẫu nhiên, chống path traversal, scan malware nếu khả thi.
- File riêng tư dùng signed URL ngắn hạn; public assets có thể qua CDN.
- Video cần xử lý async (queue/worker), thumbnail/transcode và streaming khi use case yêu cầu.
- Chính sách retention, xóa, backup, consent và dữ liệu cá nhân cần được PO/khách hàng duyệt.
