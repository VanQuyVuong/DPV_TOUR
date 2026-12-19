using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

[BsonIgnoreExtraElements]
public sealed class AdminAccountDepartmentAssignmentReadDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("nhan_su_id")]
    public ObjectId NhanSuId { get; set; }

    [BsonElement("ban_id")]
    public ObjectId BanId { get; set; }

    [BsonElement("vi_tri_trong_ban")]
    public string ViTriTrongBan { get; set; } = string.Empty;

    [BsonElement("ngay_bat_dau")]
    public DateTime NgayBatDau { get; set; }

    [BsonElement("ngay_ket_thuc")]
    public DateTime? NgayKetThuc { get; set; }

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}

[BsonIgnoreExtraElements]
public sealed class AdminAccountDepartmentReadDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("ma_ban")]
    public string MaBan { get; set; } = string.Empty;

    [BsonElement("ten_ban")]
    public string TenBan { get; set; } = string.Empty;

    [BsonElement("trang_thai")]
    public string TrangThai { get; set; } = string.Empty;
}
