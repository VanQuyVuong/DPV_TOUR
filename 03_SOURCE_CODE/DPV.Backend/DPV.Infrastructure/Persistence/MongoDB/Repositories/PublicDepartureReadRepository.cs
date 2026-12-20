using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class PublicDepartureReadRepository : IPublicDepartureReadRepository
{
    private readonly MongoDbContext _context;

    public PublicDepartureReadRepository(MongoDbContext context)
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

    private IMongoCollection<CustomerLichTrinhV2Document> Itineraries =>
        _context.Database.GetCollection<CustomerLichTrinhV2Document>(MongoCollectionNames.LichTrinh);

    public async Task<PagedResult<PublicDepartureCardDto>> GetPublicOpenDeparturesAsync(
        PublicDepartureFilter filter,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 50);

        var tourFb = Builders<CustomerTourV2Document>.Filter;
        var tourFilters = new List<FilterDefinition<CustomerTourV2Document>>
        {
            tourFb.Eq(t => t.TrangThai, TourStatus.CongKhai)
        };

        if (!string.IsNullOrWhiteSpace(filter.TourTypeId) && ObjectId.TryParse(filter.TourTypeId, out var typeOid))
        {
            tourFilters.Add(tourFb.Eq(t => t.LoaiTourId, typeOid));
        }

        var publicTours = await Tours.Find(tourFb.And(tourFilters)).ToListAsync(cancellationToken);
        if (publicTours.Count == 0)
        {
            return new PagedResult<PublicDepartureCardDto>([], 0, page, pageSize);
        }

        var tourMap = publicTours.ToDictionary(t => t.Id);
        var tourIds = publicTours.Select(t => t.Id).ToArray();

        var depFb = Builders<CustomerDotKhoiHanhV2Document>.Filter;
        var depFilters = new List<FilterDefinition<CustomerDotKhoiHanhV2Document>>
        {
            depFb.In(d => d.TourId, tourIds),
            depFb.Eq(d => d.TrangThai, DepartureStatus.MoDangKy)
        };

        if (filter.FromDateUtc.HasValue)
        {
            depFilters.Add(depFb.Gte(d => d.NgayKhoiHanh, filter.FromDateUtc.Value));
        }

        if (filter.ToDateUtc.HasValue)
        {
            depFilters.Add(depFb.Lte(d => d.NgayKhoiHanh, filter.ToDateUtc.Value));
        }

        var depDocs = await Departures
            .Find(depFb.And(depFilters))
            .SortBy(d => d.NgayKhoiHanh)
            .ThenBy(d => d.Id)
            .ToListAsync(cancellationToken);

        if (depDocs.Count == 0)
        {
            return new PagedResult<PublicDepartureCardDto>([], 0, page, pageSize);
        }

        var searchTerm = filter.Search?.Trim();
        var matched = new List<(CustomerDotKhoiHanhV2Document Dep, CustomerTourV2Document Tour, decimal EffectivePrice)>(depDocs.Count);

        foreach (var dep in depDocs)
        {
            if (!tourMap.TryGetValue(dep.TourId, out var tour))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var matches =
                    dep.MaDot.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    tour.MaTour.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    tour.TenTour.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (tour.MoTaNgan?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false);
                if (!matches)
                {
                    continue;
                }
            }

            var effectivePrice = dep.GiaNguoiLon > 0 ? dep.GiaNguoiLon : tour.GiaNguoiLon;
            if (filter.MinPrice.HasValue && effectivePrice < filter.MinPrice.Value)
            {
                continue;
            }

            if (filter.MaxPrice.HasValue && effectivePrice > filter.MaxPrice.Value)
            {
                continue;
            }

            matched.Add((dep, tour, effectivePrice));
        }

        var totalCount = matched.Count;
        if (totalCount == 0)
        {
            return new PagedResult<PublicDepartureCardDto>([], 0, page, pageSize);
        }

        var pagedSlice = matched.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        var typeIds = pagedSlice.Select(x => x.Tour.LoaiTourId).Distinct().ToArray();
        var typeDocs = await TourTypes
            .Find(Builders<CustomerLoaiTourV2Document>.Filter.In(x => x.Id, typeIds))
            .ToListAsync(cancellationToken);
        var typeMap = typeDocs.ToDictionary(x => x.Id, x => x.TenLoaiTour);

        var items = pagedSlice.Select(x =>
        {
            var remaining = Math.Max(0, x.Dep.SoChoToiDa - x.Dep.SoChoDaDat);
            return new PublicDepartureCardDto(
                DepartureId: x.Dep.Id.ToString(),
                DepartureCode: x.Dep.MaDot,
                StartDateUtc: x.Dep.NgayKhoiHanh,
                EndDateUtc: x.Dep.NgayKetThuc,
                MaxSeats: x.Dep.SoChoToiDa,
                BookedSeats: x.Dep.SoChoDaDat,
                RemainingSeats: remaining,
                AdultPrice: x.EffectivePrice,
                ChildPrice: x.Dep.GiaTreEm ?? x.Tour.GiaTreEm,
                InfantPrice: x.Dep.GiaEmBe ?? x.Tour.GiaEmBe,
                Status: x.Dep.TrangThai,
                TourId: x.Tour.Id.ToString(),
                TourCode: x.Tour.MaTour,
                TourName: x.Tour.TenTour,
                ShortDescription: x.Tour.MoTaNgan,
                Days: x.Tour.SoNgay,
                Nights: x.Tour.SoDem,
                TourTypeId: x.Tour.LoaiTourId.ToString(),
                TourTypeName: typeMap.GetValueOrDefault(x.Tour.LoaiTourId),
                CoverImageUrl: x.Tour.AnhBia,
                GalleryCount: x.Tour.HinhAnh?.Count ?? 0);
        }).ToArray();

        return new PagedResult<PublicDepartureCardDto>(items, totalCount, page, pageSize);
    }

    public async Task<PublicDepartureDetailDto?> GetPublicDepartureDetailAsync(
        string departureId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departureId, out var depOid))
        {
            return null;
        }

        var dep = await Departures
            .Find(d => d.Id == depOid && (d.TrangThai == DepartureStatus.MoDangKy || d.TrangThai == DepartureStatus.DaDay))
            .FirstOrDefaultAsync(cancellationToken);

        if (dep is null)
        {
            return null;
        }

        var tour = await Tours
            .Find(t => t.Id == dep.TourId && t.TrangThai == TourStatus.CongKhai)
            .FirstOrDefaultAsync(cancellationToken);

        if (tour is null)
        {
            return null;
        }

        var tourType = await TourTypes
            .Find(x => x.Id == tour.LoaiTourId)
            .FirstOrDefaultAsync(cancellationToken);

        var destinations = await LoadDestinationsAsync(tour.Id, cancellationToken);
        var itinerary = await LoadItineraryAsync(dep.Id, cancellationToken);

        var siblingDocs = await Departures
            .Find(d => d.TourId == tour.Id && d.TrangThai == DepartureStatus.MoDangKy && d.Id != dep.Id)
            .SortBy(d => d.NgayKhoiHanh)
            .ToListAsync(cancellationToken);

        var otherDepartures = siblingDocs.Select(d => new PublicDepartureDto(
            d.Id.ToString(),
            d.TourId.ToString(),
            d.MaDot,
            d.NgayKhoiHanh,
            d.NgayKetThuc,
            d.SoChoToiDa,
            d.SoChoDaDat,
            Math.Max(0, d.SoChoToiDa - d.SoChoDaDat),
            d.GiaNguoiLon > 0 ? d.GiaNguoiLon : tour.GiaNguoiLon,
            d.GiaTreEm ?? tour.GiaTreEm,
            d.GiaEmBe ?? tour.GiaEmBe,
            d.TrangThai)).ToArray();

        var images = (tour.HinhAnh ?? [])
            .OrderBy(i => i.ThuTu)
            .Select(i => new TourImageDto(
                i.Url,
                i.TieuDe,
                i.MoTa,
                string.IsNullOrWhiteSpace(i.ViTri) ? TourImagePlacements.Gallery : i.ViTri,
                i.ThuTu))
            .ToArray();

        var effectiveAdultPrice = dep.GiaNguoiLon > 0 ? dep.GiaNguoiLon : tour.GiaNguoiLon;

        return new PublicDepartureDetailDto(
            DepartureId: dep.Id.ToString(),
            DepartureCode: dep.MaDot,
            StartDateUtc: dep.NgayKhoiHanh,
            EndDateUtc: dep.NgayKetThuc,
            MaxSeats: dep.SoChoToiDa,
            BookedSeats: dep.SoChoDaDat,
            RemainingSeats: Math.Max(0, dep.SoChoToiDa - dep.SoChoDaDat),
            AdultPrice: effectiveAdultPrice,
            ChildPrice: dep.GiaTreEm ?? tour.GiaTreEm,
            InfantPrice: dep.GiaEmBe ?? tour.GiaEmBe,
            Status: dep.TrangThai,
            TourId: tour.Id.ToString(),
            TourCode: tour.MaTour,
            TourName: tour.TenTour,
            ShortDescription: tour.MoTaNgan,
            Description: tour.MoTa,
            Days: tour.SoNgay,
            Nights: tour.SoDem,
            MinGuests: tour.SoNguoiToiThieu,
            MaxGuests: tour.SoNguoiToiDa,
            TourTypeId: tour.LoaiTourId.ToString(),
            TourTypeName: tourType?.TenLoaiTour,
            CoverImageUrl: tour.AnhBia,
            Images: images,
            Destinations: destinations,
            Itinerary: itinerary,
            OtherDepartures: otherDepartures);
    }

    private async Task<IReadOnlyList<PublicTourDestinationDto>> LoadDestinationsAsync(
        ObjectId tourId,
        CancellationToken cancellationToken)
    {
        var tourPlaceDocs = await TourPlaces
            .Find(x => x.TourId == tourId)
            .SortBy(x => x.ThuTu)
            .ToListAsync(cancellationToken);

        if (tourPlaceDocs.Count == 0)
        {
            return [];
        }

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

        return tourPlaceDocs.Select(tp =>
        {
            placeMap.TryGetValue(tp.DiaDiemId, out var place);
            string? provinceName = null;
            if (place is not null)
            {
                provinceMap.TryGetValue(place.TinhThanhId, out provinceName);
            }

            return new PublicTourDestinationDto(
                tp.DiaDiemId.ToString(),
                place?.TenDiaDiem ?? string.Empty,
                provinceName,
                tp.ThuTu,
                tp.GhiChu);
        }).ToArray();
    }

    private async Task<IReadOnlyList<PublicDepartureItineraryDto>> LoadItineraryAsync(
        ObjectId departureId,
        CancellationToken cancellationToken)
    {
        var docs = await Itineraries
            .Find(x => x.DotKhoiHanhId == departureId)
            .SortBy(x => x.NgayThu)
            .ThenBy(x => x.ThuTu)
            .ToListAsync(cancellationToken);

        if (docs.Count == 0)
        {
            return [];
        }

        var placeIds = docs
            .Where(d => d.DiaDiemId.HasValue)
            .Select(d => d.DiaDiemId!.Value)
            .Distinct()
            .ToArray();

        var placeNameMap = new Dictionary<ObjectId, string>();
        if (placeIds.Length > 0)
        {
            var placeDocs = await Places
                .Find(Builders<CustomerDiaDiemV2Document>.Filter.In(x => x.Id, placeIds))
                .ToListAsync(cancellationToken);
            placeNameMap = placeDocs.ToDictionary(x => x.Id, x => x.TenDiaDiem);
        }

        return docs.Select(d => new PublicDepartureItineraryDto(
            d.Id.ToString(),
            d.NgayThu,
            d.TieuDe,
            d.NoiDung,
            d.DiaDiemId?.ToString(),
            d.DiaDiemId.HasValue ? placeNameMap.GetValueOrDefault(d.DiaDiemId.Value) : null,
            d.GioBatDau,
            d.GioKetThuc,
            d.ThuTu)).ToArray();
    }
}
