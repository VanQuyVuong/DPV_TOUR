using System.Text.RegularExpressions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departments.DTOs;
using DPV.Domain.Common;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Documents;
using MongoDB.Bson;
using MongoDB.Driver;

namespace DPV.Infrastructure.Persistence.MongoDB.Repositories;

public sealed class ManagerDepartmentRepository : IManagerDepartmentRepository
{
    private readonly MongoDbContext _context;

    public ManagerDepartmentRepository(MongoDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    private IMongoCollection<ManagerBanDocument> Bans =>
        _context.Database.GetCollection<ManagerBanDocument>(MongoCollectionNames.Ban);

    private IMongoCollection<ManagerPhanCongBanDocument> Assignments =>
        _context.Database.GetCollection<ManagerPhanCongBanDocument>(MongoCollectionNames.PhanCongBan);

    private IMongoCollection<ManagerTourDocument> Tours =>
        _context.Database.GetCollection<ManagerTourDocument>(MongoCollectionNames.Tour);

    public async Task<PagedResult<ManagerDepartmentSummaryDto>> GetPagedAsync(
        ManagerDepartmentQueryCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var filters = new List<FilterDefinition<ManagerBanDocument>>();
        if (!string.IsNullOrWhiteSpace(criteria.Status))
        {
            filters.Add(Builders<ManagerBanDocument>.Filter.Eq(x => x.TrangThai, criteria.Status));
        }

        if (!string.IsNullOrWhiteSpace(criteria.Search))
        {
            var regex = new BsonRegularExpression(Regex.Escape(criteria.Search), "i");
            filters.Add(Builders<ManagerBanDocument>.Filter.Or(
                Builders<ManagerBanDocument>.Filter.Regex(x => x.MaBan, regex),
                Builders<ManagerBanDocument>.Filter.Regex(x => x.TenBan, regex),
                Builders<ManagerBanDocument>.Filter.Regex(x => x.LinhVucPhuTrach, regex),
                Builders<ManagerBanDocument>.Filter.Regex(x => x.MoTa, regex)));
        }

        var combined = filters.Count > 0
            ? Builders<ManagerBanDocument>.Filter.And(filters)
            : FilterDefinition<ManagerBanDocument>.Empty;

        var totalCount = await Bans.CountDocumentsAsync(combined, cancellationToken: cancellationToken);
        if (totalCount == 0)
        {
            return new PagedResult<ManagerDepartmentSummaryDto>(
                Array.Empty<ManagerDepartmentSummaryDto>(), 0, criteria.Page, criteria.PageSize);
        }

        var docs = await Bans.Find(combined)
            .SortBy(x => x.TenBan)
            .ThenBy(x => x.Id)
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Limit(criteria.PageSize)
            .ToListAsync(cancellationToken);

        var items = await HydrateSummariesAsync(docs, cancellationToken);
        return new PagedResult<ManagerDepartmentSummaryDto>(items, totalCount, criteria.Page, criteria.PageSize);
    }

    public async Task<ManagerDepartmentDetailDto?> GetDetailAsync(
        string departmentId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departmentId, out var banOid))
        {
            return null;
        }

        var ban = await Bans.Find(x => x.Id == banOid).FirstOrDefaultAsync(cancellationToken);
        if (ban is null)
        {
            return null;
        }

        var tourCount = await Tours.CountDocumentsAsync(
            Builders<ManagerTourDocument>.Filter.Eq(x => x.BanId, ban.Id),
            cancellationToken: cancellationToken);

        var assignments = await Assignments
            .Find(Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.BanId, ban.Id))
            .SortByDescending(x => x.NgayBatDau)
            .ToListAsync(cancellationToken);

        var staffIds = assignments.Select(a => a.NhanSuId).Distinct().ToList();
        var staffDocs = staffIds.Count > 0
            ? await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, staffIds))
                .ToListAsync(cancellationToken)
            : [];
        var staffMap = staffDocs.ToDictionary(s => s.Id);

        var assignmentDtos = assignments.Select(a =>
        {
            staffMap.TryGetValue(a.NhanSuId, out var staff);
            return new ManagerDepartmentAssignmentDto(
                AssignmentId: a.Id.ToString(),
                StaffProfileId: a.NhanSuId.ToString(),
                StaffCode: staff?.MaNhanSu ?? string.Empty,
                StaffName: staff?.HoTen ?? string.Empty,
                Position: a.ViTriTrongBan,
                StartDateUtc: a.NgayBatDau,
                EndDateUtc: a.NgayKetThuc,
                Status: a.TrangThai,
                Note: a.GhiChu);
        }).ToList();

        return new ManagerDepartmentDetailDto(
            DepartmentId: ban.Id.ToString(),
            Code: ban.MaBan,
            Name: ban.TenBan,
            Description: ban.MoTa,
            DomainArea: ban.LinhVucPhuTrach,
            Status: ban.TrangThai,
            CreatedAtUtc: ban.NgayTao,
            TourCount: tourCount,
            Assignments: assignmentDtos);
    }

    public async Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var count = await Bans.CountDocumentsAsync(
            Builders<ManagerBanDocument>.Filter.Eq(x => x.MaBan, code),
            cancellationToken: cancellationToken);
        return count > 0;
    }

    public async Task<bool> ExistsActiveByIdAsync(string departmentId, CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departmentId, out var banOid))
        {
            return false;
        }

        var count = await Bans.CountDocumentsAsync(
            Builders<ManagerBanDocument>.Filter.And(
                Builders<ManagerBanDocument>.Filter.Eq(x => x.Id, banOid),
                Builders<ManagerBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentStatusActive)),
            cancellationToken: cancellationToken);
        return count > 0;
    }

    public async Task<ManagerDepartmentSummaryDto> CreateAsync(
        CreateManagerDepartmentRecord record,
        CancellationToken cancellationToken = default)
    {
        var doc = new ManagerBanDocument
        {
            Id = ObjectId.GenerateNewId(),
            MaBan = record.Code,
            TenBan = record.Name,
            MoTa = record.Description,
            LinhVucPhuTrach = record.DomainArea,
            TrangThai = ManagerRules.DepartmentStatusActive,
            NgayTao = record.CreatedAtUtc
        };

        await Bans.InsertOneAsync(doc, cancellationToken: cancellationToken);
        return new ManagerDepartmentSummaryDto(
            doc.Id.ToString(), doc.MaBan, doc.TenBan, doc.MoTa, doc.LinhVucPhuTrach,
            doc.TrangThai, doc.NgayTao, 0, 0, null);
    }

    public async Task<ManagerDepartmentSummaryDto?> UpdateAsync(
        string departmentId,
        UpdateManagerDepartmentRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departmentId, out var banOid))
        {
            return null;
        }

        var update = Builders<ManagerBanDocument>.Update
            .Set(x => x.TenBan, record.Name)
            .Set(x => x.MoTa, record.Description)
            .Set(x => x.LinhVucPhuTrach, record.DomainArea);

        var updated = await Bans.FindOneAndUpdateAsync(
            Builders<ManagerBanDocument>.Filter.Eq(x => x.Id, banOid),
            update,
            new FindOneAndUpdateOptions<ManagerBanDocument> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        if (updated is null)
        {
            return null;
        }

        return (await HydrateSummariesAsync([updated], cancellationToken))[0];
    }

    public async Task<ManagerDepartmentSummaryDto?> UpdateStatusAsync(
        string departmentId,
        string targetStatus,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departmentId, out var banOid))
        {
            return null;
        }

        var updated = await Bans.FindOneAndUpdateAsync(
            Builders<ManagerBanDocument>.Filter.Eq(x => x.Id, banOid),
            Builders<ManagerBanDocument>.Update.Set(x => x.TrangThai, targetStatus),
            new FindOneAndUpdateOptions<ManagerBanDocument> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        if (updated is null)
        {
            return null;
        }

        return (await HydrateSummariesAsync([updated], cancellationToken))[0];
    }

    public async Task<ManagerDepartmentAssignmentResult> AssignStaffAsync(
        AssignDepartmentStaffRecord record,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(record.DepartmentId, out var banOid))
        {
            return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.DepartmentNotFound);
        }

        if (!ObjectId.TryParse(record.StaffProfileId, out var staffOid))
        {
            return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.StaffNotFound);
        }

        var banExists = await Bans.CountDocumentsAsync(
            Builders<ManagerBanDocument>.Filter.Eq(x => x.Id, banOid),
            cancellationToken: cancellationToken) > 0;
        if (!banExists)
        {
            return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.DepartmentNotFound);
        }

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.And(
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, staffOid),
                Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.StaffStatusActive)))
            .FirstOrDefaultAsync(cancellationToken);
        if (staff is null)
        {
            return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.StaffNotFound);
        }

        if (string.Equals(record.Position, ManagerRules.DepartmentPositionLeader, StringComparison.Ordinal))
        {
            var leaderExists = await Assignments.CountDocumentsAsync(
                Builders<ManagerPhanCongBanDocument>.Filter.And(
                    Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.BanId, banOid),
                    Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.ViTriTrongBan, ManagerRules.DepartmentPositionLeader),
                    Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentAssignmentActive),
                    Builders<ManagerPhanCongBanDocument>.Filter.Or(
                        Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                        Builders<ManagerPhanCongBanDocument>.Filter.Gte(x => x.NgayKetThuc, record.StartDateUtc))),
                cancellationToken: cancellationToken) > 0;
            if (leaderExists)
            {
                return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.LeaderAlreadyAssigned);
            }
        }

        var alreadyAssigned = await Assignments.CountDocumentsAsync(
            Builders<ManagerPhanCongBanDocument>.Filter.And(
                Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.BanId, banOid),
                Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.NhanSuId, staffOid),
                Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentAssignmentActive),
                Builders<ManagerPhanCongBanDocument>.Filter.Or(
                    Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<ManagerPhanCongBanDocument>.Filter.Gte(x => x.NgayKetThuc, record.StartDateUtc))),
            cancellationToken: cancellationToken) > 0;
        if (alreadyAssigned)
        {
            return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.StaffAlreadyAssigned);
        }

        ObjectId? assignedByOid = ObjectId.TryParse(record.AssignedByStaffProfileId, out var parsedActor)
            ? parsedActor
            : null;

        var doc = new ManagerPhanCongBanDocument
        {
            Id = ObjectId.GenerateNewId(),
            NhanSuId = staffOid,
            BanId = banOid,
            ViTriTrongBan = record.Position,
            NgayBatDau = record.StartDateUtc,
            NgayKetThuc = null,
            TrangThai = ManagerRules.DepartmentAssignmentActive,
            NguoiPhanCongId = assignedByOid,
            GhiChu = record.Note
        };

        try
        {
            await Assignments.InsertOneAsync(doc, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return new ManagerDepartmentAssignmentResult(ManagerAssignmentOutcome.DuplicateConflict);
        }

        return new ManagerDepartmentAssignmentResult(
            ManagerAssignmentOutcome.Success,
            new ManagerDepartmentAssignmentDto(
                AssignmentId: doc.Id.ToString(),
                StaffProfileId: staff.Id.ToString(),
                StaffCode: staff.MaNhanSu,
                StaffName: staff.HoTen,
                Position: doc.ViTriTrongBan,
                StartDateUtc: doc.NgayBatDau,
                EndDateUtc: null,
                Status: doc.TrangThai,
                Note: doc.GhiChu));
    }

    public async Task<ManagerDepartmentAssignmentDto?> EndAssignmentAsync(
        string departmentId,
        string assignmentId,
        DateTime endedAtUtc,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(departmentId, out var banOid) ||
            !ObjectId.TryParse(assignmentId, out var assignOid))
        {
            return null;
        }

        var filter = Builders<ManagerPhanCongBanDocument>.Filter.And(
            Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.Id, assignOid),
            Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.BanId, banOid),
            Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentAssignmentActive));

        var update = Builders<ManagerPhanCongBanDocument>.Update
            .Set(x => x.TrangThai, ManagerRules.DepartmentAssignmentEnded)
            .Set(x => x.NgayKetThuc, endedAtUtc);

        var updated = await Assignments.FindOneAndUpdateAsync(
            filter,
            update,
            new FindOneAndUpdateOptions<ManagerPhanCongBanDocument> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        if (updated is null)
        {
            return null;
        }

        var staff = await _context.HoSoNhanSu
            .Find(Builders<HoSoNhanSuDocument>.Filter.Eq(x => x.Id, updated.NhanSuId))
            .FirstOrDefaultAsync(cancellationToken);

        return new ManagerDepartmentAssignmentDto(
            AssignmentId: updated.Id.ToString(),
            StaffProfileId: updated.NhanSuId.ToString(),
            StaffCode: staff?.MaNhanSu ?? string.Empty,
            StaffName: staff?.HoTen ?? string.Empty,
            Position: updated.ViTriTrongBan,
            StartDateUtc: updated.NgayBatDau,
            EndDateUtc: updated.NgayKetThuc,
            Status: updated.TrangThai,
            Note: updated.GhiChu);
    }

    private async Task<IReadOnlyList<ManagerDepartmentSummaryDto>> HydrateSummariesAsync(
        IReadOnlyList<ManagerBanDocument> docs,
        CancellationToken cancellationToken)
    {
        var banIds = docs.Select(d => d.Id).ToList();

        var tourCounts = await Tours.Aggregate()
            .Match(Builders<ManagerTourDocument>.Filter.In(x => x.BanId, banIds))
            .Group(x => x.BanId, g => new { BanId = g.Key, Count = (long)g.Count() })
            .ToListAsync(cancellationToken);
        var tourCountMap = tourCounts.ToDictionary(x => x.BanId, x => x.Count);

        var utcNow = DateTime.UtcNow;
        var activeAssignments = await Assignments
            .Find(Builders<ManagerPhanCongBanDocument>.Filter.And(
                Builders<ManagerPhanCongBanDocument>.Filter.In(x => x.BanId, banIds),
                Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.TrangThai, ManagerRules.DepartmentAssignmentActive),
                Builders<ManagerPhanCongBanDocument>.Filter.Or(
                    Builders<ManagerPhanCongBanDocument>.Filter.Eq(x => x.NgayKetThuc, null),
                    Builders<ManagerPhanCongBanDocument>.Filter.Gte(x => x.NgayKetThuc, utcNow))))
            .ToListAsync(cancellationToken);

        var leaderStaffIds = activeAssignments
            .Where(a => string.Equals(a.ViTriTrongBan, ManagerRules.DepartmentPositionLeader, StringComparison.Ordinal))
            .Select(a => a.NhanSuId)
            .Distinct()
            .ToList();

        var staffDocs = leaderStaffIds.Count > 0
            ? await _context.HoSoNhanSu
                .Find(Builders<HoSoNhanSuDocument>.Filter.In(x => x.Id, leaderStaffIds))
                .ToListAsync(cancellationToken)
            : [];
        var staffMap = staffDocs.ToDictionary(s => s.Id, s => s.HoTen);

        var assignByBan = activeAssignments
            .GroupBy(a => a.BanId)
            .ToDictionary(g => g.Key, g => g.ToList());

        return docs.Select(d =>
        {
            var list = assignByBan.GetValueOrDefault(d.Id) ?? [];
            var leader = list.FirstOrDefault(a =>
                string.Equals(a.ViTriTrongBan, ManagerRules.DepartmentPositionLeader, StringComparison.Ordinal));
            var leaderName = leader is not null ? staffMap.GetValueOrDefault(leader.NhanSuId) : null;

            return new ManagerDepartmentSummaryDto(
                DepartmentId: d.Id.ToString(),
                Code: d.MaBan,
                Name: d.TenBan,
                Description: d.MoTa,
                DomainArea: d.LinhVucPhuTrach,
                Status: d.TrangThai,
                CreatedAtUtc: d.NgayTao,
                TourCount: tourCountMap.GetValueOrDefault(d.Id),
                ActiveStaffCount: list.Count,
                LeaderName: leaderName);
        }).ToList();
    }
}
