using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class DepartmentDepartureReadRepository : IDepartmentDepartureReadRepository
{
    private readonly MongoDbContext _context;

    public DepartmentDepartureReadRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<DepartmentHeadTourDocument> Tours =>
        _context.Database.GetCollection<DepartmentHeadTourDocument>(MongoCollectionNames.Tour);

    private IMongoCollection<DepartmentHeadDotKhoiHanhDocument> Departures =>
        _context.Database.GetCollection<DepartmentHeadDotKhoiHanhDocument>(MongoCollectionNames.DotKhoiHanh);

    private IMongoCollection<DepartmentHeadBookingAggregateDocument> Bookings =>
        _context.Database.GetCollection<DepartmentHeadBookingAggregateDocument>(MongoCollectionNames.Booking);

    public async Task<bool> IsTourInScopeAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(tourId, out var tourOid))
        {
            return false;
        }

        var banOids = ParseObjectIds(departmentIds);
        if (banOids.Count == 0)
        {
            return false;
        }

        var filter = Builders<DepartmentHeadTourDocument>.Filter.And(
            Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, tourOid),
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids));

        var count = await Tours.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        return count > 0;
    }

    public async Task<PagedResult<DepartmentDepartureSummaryDto>> GetPagedDeparturesAsync(
        DepartmentDepartureQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var banOids = ParseObjectIds(criteria.DepartmentIds);
        if (banOids.Count == 0)
        {
            return new PagedResult<DepartmentDepartureSummaryDto>(
                Array.Empty<DepartmentDepartureSummaryDto>(), 0, criteria.Page, criteria.PageSize);
        }

        var tourFilters = new List<FilterDefinition<DepartmentHeadTourDocument>>
        {
            Builders<DepartmentHeadTourDocument>.Filter.In(x => x.BanId, banOids)
        };

        if (!string.IsNullOrWhiteSpace(criteria.TourId) && ObjectId.TryParse(criteria.TourId, out var tourOid))
        {
            tourFilters.Add(Builders<DepartmentHeadTourDocument>.Filter.Eq(x => x.Id, tourOid));
        }

        var scopedTours = await Tours
            .Find(Builders<DepartmentHeadTourDocument>.Filter.And(tourFilters))
            .ToListAsync(cancellationToken);

        if (scopedTours.Count == 0)
        {
            return new PagedResult<DepartmentDepartureSummaryDto>(
                Array.Empty<DepartmentDepartureSummaryDto>(), 0, criteria.Page, criteria.PageSize);
        }

        var tourMap = scopedTours.ToDictionary(t => t.Id);
        var scopedTourIds = scopedTours.Select(t => t.Id).ToList();

        var depFilters = new List<FilterDefinition<DepartmentHeadDotKhoiHanhDocument>>
        {
            Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.In(x => x.TourId, scopedTourIds)
        };

        if (criteria.FromDateUtc.HasValue)
        {
            depFilters.Add(Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Gte(x => x.NgayKhoiHanh, criteria.FromDateUtc.Value));
        }

        if (criteria.ToDateUtc.HasValue)
        {
            depFilters.Add(Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Lte(x => x.NgayKhoiHanh, criteria.ToDateUtc.Value));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Status))
        {
            depFilters.Add(Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.Eq(x => x.TrangThai, criteria.Status));
        }

        var combined = Builders<DepartmentHeadDotKhoiHanhDocument>.Filter.And(depFilters);
        var totalCount = await Departures.CountDocumentsAsync(combined, cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            return new PagedResult<DepartmentDepartureSummaryDto>(
                Array.Empty<DepartmentDepartureSummaryDto>(), 0, criteria.Page, criteria.PageSize);
        }

        var docs = await Departures.Find(combined)
            .SortBy(x => x.NgayKhoiHanh)
            .ThenBy(x => x.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        var depIds = docs.Select(d => d.Id).ToList();
        var bookingMatch = Builders<DepartmentHeadBookingAggregateDocument>.Filter.And(
            Builders<DepartmentHeadBookingAggregateDocument>.Filter.In(x => x.DotKhoiHanhId, depIds),
            Builders<DepartmentHeadBookingAggregateDocument>.Filter.Nin(x => x.TrangThai, TourReviewRules.ExcludedBookingStatusesFromTotals));

        var bookingAggregates = await Bookings.Aggregate()
            .Match(bookingMatch)
            .Group(
                x => x.DotKhoiHanhId,
                g => new
                {
                    DepartureId = g.Key,
                    BookingCount = (long)g.Count(),
                    GuestCount = (long)g.Sum(b => b.TongSoNguoi)
                })
            .ToListAsync(cancellationToken);

        var bookingMap = bookingAggregates.ToDictionary(x => x.DepartureId, x => (x.BookingCount, x.GuestCount));

        var items = docs.Select(d =>
        {
            tourMap.TryGetValue(d.TourId, out var tour);
            bookingMap.TryGetValue(d.Id, out var stats);
            return new DepartmentDepartureSummaryDto(
                DepartureId: d.Id.ToString(),
                Code: d.MaDot,
                TourId: d.TourId.ToString(),
                TourCode: tour?.MaTour ?? string.Empty,
                TourName: tour?.TenTour ?? string.Empty,
                StartDateUtc: d.NgayKhoiHanh,
                EndDateUtc: d.NgayKetThuc,
                Capacity: d.SoChoToiDa,
                BookedSeats: d.SoChoDaDat,
                AvailableSeats: Math.Max(0, d.SoChoToiDa - d.SoChoDaDat),
                Status: d.TrangThai,
                BookingCount: stats.BookingCount,
                GuestCount: stats.GuestCount);
        }).ToList();

        return new PagedResult<DepartmentDepartureSummaryDto>(items, totalCount, criteria.Page, criteria.PageSize);
    }

    private static List<ObjectId> ParseObjectIds(IReadOnlyList<string> ids)
    {
        var result = new List<ObjectId>(ids.Count);
        foreach (var id in ids)
        {
            if (ObjectId.TryParse(id, out var oid))
            {
                result.Add(oid);
            }
        }

        return result;
    }
}
