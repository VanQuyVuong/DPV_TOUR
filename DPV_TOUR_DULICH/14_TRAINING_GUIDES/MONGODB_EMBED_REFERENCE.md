# MongoDB: Embed và Reference

Embed = lưu dữ liệu con trong cùng document. Reference = lưu ID trỏ sang document khác.

Embed phù hợp khi dữ liệu con thường được đọc cùng parent, vòng đời phụ thuộc, số lượng có giới hạn và cập nhật cùng nhau. Reference phù hợp khi dữ liệu có vòng đời riêng, được dùng chung, tăng trưởng lớn hoặc cần query/update độc lập.

Không chuyển SQL table sang MongoDB một-một một cách máy móc. Không embed mảng không giới hạn. Không dùng transaction để bù cho mọi thiết kế kém; trước tiên thiết kế aggregate và atomic update hợp lý.
