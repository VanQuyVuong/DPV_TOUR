using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class TourRepository : ITourRepository
{
    private readonly MongoDbContext _context;

    public TourRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<CustomerTourV2Document> Tours =>
        _context.Database.GetCollection<CustomerTourV2Document>(MongoCollectionNames.Tour);

    private IMongoCollection<CustomerLoaiTourV2Document> TourTypes =>
        _context.Database.GetCollection<CustomerLoaiTourV2Document>(MongoCollectionNames.LoaiTour);

    private IMongoCollection<CustomerDotKhoiHanhV2Document> Departures =>
        _context.Database.GetCollection<CustomerDotKhoiHanhV2Document>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<CustomerTourDiaDiemV2Document> TourPlaces =>
        _context.Database.GetCollection<CustomerTourDiaDiemV2Document>(MongoCollectionNames.TourDiaDiem);

    private IMongoCollection<CustomerDiaDiemV2Document> Places =>
        _context.Database.GetCollection<CustomerDiaDiemV2Document>(MongoCollectionNames.DiaDiem);

    private IMongoCollection<CustomerTinhThanhV2Document> Provinces =>
        _context.Database.GetCollection<CustomerTinhThanhV2Document>(MongoCollectionNames.TinhThanh);

    public async Task<PagedResult<Tour>> GetAdminToursAsync(
        string? search, string? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var fb = Builders<CustomerTourV2Document>.Filter;
        var filters = new List<FilterDefinition<CustomerTourV2Document>>();
        if (!string.IsNullOrWhiteSpace(status)) filters.Add(fb.Eq(t => t.TrangThai, status));
        if (!string.IsNullOrWhiteSpace(search))
        {
            var regex = new BsonRegularExpression(System.Text.RegularExpressions.Regex.Escape(search.Trim()), "i");
            filters.Add(fb.Or(fb.Regex(t => t.TenTour, regex), fb.Regex(t => t.MaTour, regex)));
        }

        var filter = filters.Count == 0 ? FilterDefinition<CustomerTourV2Document>.Empty : fb.And(filters);
        var total = await Tours.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var docs = await Tours.Find(filter).SortByDescending(t => t.NgayTao)
            .Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync(cancellationToken);
        var items = await EnrichTourListAsync(docs, includeDestinations: false, cancellationToken);
        return new PagedResult<Tour>(items, total, page, pageSize);
    }

    public async Task<PagedResult<Tour>> GetPublicToursAsync(
        PublicTourFilter filter,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 50);

        var fb = Builders<CustomerTourV2Document>.Filter;
        var filters = new List<FilterDefinition<CustomerTourV2Document>>
        {
            fb.Eq(t => t.TrangThai, TourStatus.CongKhai)
        };

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var regex = new BsonRegularExpression(
                System.Text.RegularExpressions.Regex.Escape(filter.Search.Trim()), "i");
            filters.Add(fb.Or(
                fb.Regex(t => t.TenTour, regex),
                fb.Regex(t => t.MaTour, regex),
                fb.Regex(t => t.MoTaNgan, regex)));
        }

        if (!string.IsNullOrWhiteSpace(filter.TourTypeId) && ObjectId.TryParse(filter.TourTypeId, out var typeOid))
        {
            filters.Add(fb.Eq(t => t.LoaiTourId, typeOid));
        }

        if (filter.MinPrice.HasValue)
        {
            filters.Add(fb.Gte(t => t.GiaNguoiLon, filter.MinPrice.Value));
        }

        if (filter.MaxPrice.HasValue)
        {
            filters.Add(fb.Lte(t => t.GiaNguoiLon, filter.MaxPrice.Value));
        }

        var combined = fb.And(filters);
        var total = await Tours.CountDocumentsAsync(combined, cancellationToken: cancellationToken);
        var docs = await Tours.Find(combined)
            .SortByDescending(t => t.NgayTao)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        var enriched = await EnrichTourListAsync(docs, includeDestinations: false, cancellationToken);
        return new PagedResult<Tour>(enriched, total, page, pageSize);
    }

    public async Task<Tour?> GetPublicTourByIdAsync(string tourId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(tourId, out var oid))
        {
            return null;
        }

        var doc = await Tours
            .Find(t => t.Id == oid && t.TrangThai == TourStatus.CongKhai)
            .FirstOrDefaultAsync(cancellationToken);

        if (doc is null)
        {
            return null;
        }

        var list = await EnrichTourListAsync([doc], includeDestinations: true, cancellationToken);
        return list.FirstOrDefault();
    }

    public async Task<IReadOnlyList<Tour>> GetPublicToursByIdsAsync(
        IReadOnlyCollection<string> tourIds,
        CancellationToken cancellationToken)
    {
        var oids = tourIds
            .Select(id => ObjectId.TryParse(id, out var oid) ? oid : (ObjectId?)null)
            .Where(oid => oid.HasValue)
            .Select(oid => oid!.Value)
            .Distinct()
            .ToArray();

        if (oids.Length == 0)
        {
            return [];
        }

        var filter = Builders<CustomerTourV2Document>.Filter.And(
            Builders<CustomerTourV2Document>.Filter.In(t => t.Id, oids),
            Builders<CustomerTourV2Document>.Filter.Eq(t => t.TrangThai, TourStatus.CongKhai));

        var docs = await Tours.Find(filter).ToListAsync(cancellationToken);
        return await EnrichTourListAsync(docs, includeDestinations: false, cancellationToken);
    }

    private async Task<IReadOnlyList<Tour>> EnrichTourListAsync(
        IReadOnlyList<CustomerTourV2Document> docs,
        bool includeDestinations,
        CancellationToken cancellationToken)
    {
        if (docs.Count == 0)
        {
            return [];
        }

        var tourIds = docs.Select(d => d.Id).ToArray();
        var typeIds = docs.Select(d => d.LoaiTourId).Distinct().ToArray();

        var typeDocs = await TourTypes
            .Find(Builders<CustomerLoaiTourV2Document>.Filter.In(x => x.Id, typeIds))
            .ToListAsync(cancellationToken);
        var typeMap = typeDocs.ToDictionary(x => x.Id, x => x.TenLoaiTour);

        var openDeps = await Departures
            .Find(Builders<CustomerDotKhoiHanhV2Document>.Filter.And(
                Builders<CustomerDotKhoiHanhV2Document>.Filter.In(x => x.TourId, tourIds),
                Builders<CustomerDotKhoiHanhV2Document>.Filter.Eq(x => x.TrangThai, DepartureStatus.MoDangKy)))
            .ToListAsync(cancellationToken);
        var openCountMap = openDeps
            .GroupBy(d => d.TourId)
            .ToDictionary(g => g.Key, g => g.Count());

        var destMap = new Dictionary<ObjectId, IReadOnlyList<TourDestinationItem>>();
        if (includeDestinations)
        {
            var tourPlaceDocs = await TourPlaces
                .Find(Builders<CustomerTourDiaDiemV2Document>.Filter.In(x => x.TourId, tourIds))
                .SortBy(x => x.ThuTu)
                .ToListAsync(cancellationToken);

            if (tourPlaceDocs.Count > 0)
            {
                var placeIds = tourPlaceDocs.Select(x => x.DiaDiemId).Distinct().ToArray();
                var placeDocs = await Places
                    .Find(Builders<CustomerDiaDiemV2Document>.Filter.In(x => x.Id, placeIds))
                    .ToListAsync(cancellationToken);
                var placeMap = placeDocs.ToDictionary(x => x.Id);

                var provinceIds = placeDocs.Select(x => x.TinhThanhId).Distinct().ToArray();
                var provinceDocs = await Provinces
                    .Find(Builders<CustomerTinhThanhV2Document>.Filter.In(x => x.Id, provinceIds))
                    .ToListAsync(cancellationToken);
                var provinceMap = provinceDocs.ToDictionary(x => x.Id, x => x.TenTinhThanh);

                foreach (var group in tourPlaceDocs.GroupBy(x => x.TourId))
                {
                    var items = group
                        .Select(tp =>
                        {
                            placeMap.TryGetValue(tp.DiaDiemId, out var place);
                            string? provinceName = null;
                            if (place is not null)
                            {
                                provinceMap.TryGetValue(place.TinhThanhId, out provinceName);
                            }

                            return new TourDestinationItem
                            {
                                PlaceId = tp.DiaDiemId.ToString(),
                                PlaceName = place?.TenDiaDiem ?? string.Empty,
                                ProvinceName = provinceName,
                                Order = tp.ThuTu,
                                Note = tp.GhiChu
                            };
                        })
                        .ToArray();
                    destMap[group.Key] = items;
                }
            }
        }

        return docs.Select(d => new Tour
        {
            Id = d.Id.ToString(),
            Code = d.MaTour,
            Name = d.TenTour,
            ShortDescription = d.MoTaNgan,
            Description = d.MoTa,
            Days = d.SoNgay,
            Nights = d.SoDem,
            AdultPrice = d.GiaNguoiLon,
            ChildPrice = d.GiaTreEm,
            InfantPrice = d.GiaEmBe,
            MinGuests = d.SoNguoiToiThieu,
            MaxGuests = d.SoNguoiToiDa,
            TourTypeId = d.LoaiTourId.ToString(),
            TourTypeName = typeMap.GetValueOrDefault(d.LoaiTourId),
            DepartmentId = d.BanId.ToString(),
            Status = d.TrangThai,
            CreatedAtUtc = d.NgayTao,
            OpenDepartureCount = openCountMap.GetValueOrDefault(d.Id),
            CoverImageUrl = d.AnhBia,
            Images = (d.HinhAnh ?? [])
                .OrderBy(i => i.ThuTu)
                .Select(i => new TourImageItem
                {
                    Url = i.Url,
                    Title = i.TieuDe,
                    Caption = i.MoTa,
                    Placement = string.IsNullOrWhiteSpace(i.ViTri) ? TourImagePlacements.Gallery : i.ViTri,
                    Order = i.ThuTu
                })
                .ToArray(),
            Destinations = destMap.GetValueOrDefault(d.Id) ?? []
        }).ToArray();
    }
}
