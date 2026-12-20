using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DPV.Infrastructure.Persistence.MongoDB.Documents;

/// <summary>
/// BSON document matching the official LICH_SU_VAI_TRO collection in Schema V2.
/// </summary>
[BsonIgnoreExtraElements]
public sealed class LichSuVaiTroDocument
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("tai_khoan_id")]
    public ObjectId TaiKhoanId { get; set; }

    [BsonElement("vai_tro_id")]
    public ObjectId VaiTroId { get; set; }

    [BsonElement("hanh_dong")]
    public string HanhDong { get; set; } = string.Empty;

    [BsonElement("thoi_gian_bat_dau")]
    public DateTime? ThoiGianBatDau { get; set; }

    [BsonElement("thoi_gian_ket_thuc")]
    public DateTime? ThoiGianKetThuc { get; set; }

    [BsonElement("nguoi_thuc_hien_id")]
    public ObjectId? NguoiThucHienId { get; set; }

    [BsonElement("ly_do")]
    public string? LyDo { get; set; }

    [BsonElement("ngay_tao")]
    public DateTime NgayTao { get; set; }
}
