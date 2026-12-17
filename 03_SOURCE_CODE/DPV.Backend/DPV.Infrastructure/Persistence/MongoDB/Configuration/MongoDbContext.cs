using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Configuration;

public sealed class MongoDbContext
{
    public IMongoClient Client { get; }
    public IMongoDatabase Database { get; }

    public MongoDbContext(IMongoClient client, MongoDbOptions options)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.DatabaseName))
        {
            throw new InvalidOperationException("Cấu hình 'MongoDb:DatabaseName' không được để trống.");
        }

        Client = client;
        Database = client.GetDatabase(options.DatabaseName);
    }

    public IMongoCollection<TaiKhoanDocument> TaiKhoan =>
        Database.GetCollection<TaiKhoanDocument>(MongoCollectionNames.TaiKhoan);

    public IMongoCollection<VaiTroDocument> VaiTro =>
        Database.GetCollection<VaiTroDocument>(MongoCollectionNames.VaiTro);

    public IMongoCollection<TaiKhoanVaiTroDocument> TaiKhoanVaiTro =>
        Database.GetCollection<TaiKhoanVaiTroDocument>(MongoCollectionNames.TaiKhoanVaiTro);

    public IMongoCollection<DangKyChoXacMinhDocument> DangKyChoXacMinh =>
        Database.GetCollection<DangKyChoXacMinhDocument>(MongoCollectionNames.DangKyChoXacMinh);

    public IMongoCollection<HoSoNhanSuDocument> HoSoNhanSu =>
        Database.GetCollection<HoSoNhanSuDocument>(MongoCollectionNames.HoSoNhanSu);

    public IMongoCollection<KhachHangDocument> KhachHang =>
        Database.GetCollection<KhachHangDocument>(MongoCollectionNames.KhachHang);

    public IMongoCollection<NhatKyHeThongDocument> NhatKyHeThong =>
        Database.GetCollection<NhatKyHeThongDocument>(MongoCollectionNames.NhatKyHeThong);

    public IMongoCollection<QuyenDocument> Quyen =>
        Database.GetCollection<QuyenDocument>(MongoCollectionNames.Quyen);

    public IMongoCollection<VaiTroQuyenDocument> VaiTroQuyen =>
        Database.GetCollection<VaiTroQuyenDocument>(MongoCollectionNames.VaiTroQuyen);

    public IMongoCollection<LichSuVaiTroDocument> LichSuVaiTro =>
        Database.GetCollection<LichSuVaiTroDocument>(MongoCollectionNames.LichSuVaiTro);

    public IMongoCollection<TourDocument> Tours =>
        Database.GetCollection<TourDocument>(MongoCollectionNames.Tours);

    public IMongoCollection<DepartureDocument> Departures =>
        Database.GetCollection<DepartureDocument>(MongoCollectionNames.Departures);

    public IMongoCollection<CustomerProfileDocument> CustomerProfiles =>
        Database.GetCollection<CustomerProfileDocument>(MongoCollectionNames.CustomerProfiles);

    public IMongoCollection<BookingDocument> Bookings =>
        Database.GetCollection<BookingDocument>(MongoCollectionNames.Bookings);
}
