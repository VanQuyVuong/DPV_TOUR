using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Queries;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Reports;

public sealed class AdminAuditLogHandlersTests
{
    [Fact]
    public async Task GetAuditLogs_ValidFilters_NormalizesAndReturnsSortedPagedLogs()
    {
        var repo = new FakeAuditLogQueryRepository();
        var t1 = new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc);
        var t2 = new DateTime(2026, 12, 16, 11, 0, 0, DateTimeKind.Utc);

        repo.Add(
            id: "507f1f77bcf86cd799439011",
            actorId: "507f1f77bcf86cd799439001",
            actorUsername: "demo_admin",
            action: SystemAuditLog.ActionLockAccount,
            resourceType: "TAI_KHOAN",
            result: SystemAuditLog.ResultSuccess,
            createdAtUtc: t1);
        repo.Add(
            id: "507f1f77bcf86cd799439012",
            actorId: "507f1f77bcf86cd799439001",
            actorUsername: "demo_admin",
            action: AdminAuditActions.AssignRole,
            resourceType: "TAI_KHOAN",
            result: SystemAuditLog.ResultSuccess,
            createdAtUtc: t2);

        var handler = new GetAuditLogsQueryHandler(repo);
        var paged = await handler.HandleAsync(new GetAuditLogsQuery(
            Action: " assign_role ",
            ResourceType: " tai_khoan ",
            ActorAccountId: "507f1f77bcf86cd799439001",
            Result: " thanh_cong ",
            FromUtc: t1,
            ToUtc: t2,
            Page: 1,
            PageSize: 10));

        Assert.Equal(1, paged.TotalCount);
        Assert.Single(paged.Items);
        Assert.Equal("507f1f77bcf86cd799439012", paged.Items[0].AuditLogId);
        Assert.Equal(AdminAuditActions.AssignRole, paged.Items[0].Action);
    }

    [Theory]
    [InlineData(0, 20, null, null)]
    [InlineData(1, 0, null, null)]
    [InlineData(1, 101, null, null)]
    [InlineData(1, 20, "not-an-object-id", null)]
    [InlineData(1, 20, null, "bad-resource-id")]
    public async Task GetAuditLogs_InvalidParams_Throws400ValidationError(
        int page,
        int pageSize,
        string? actorAccountId,
        string? resourceId)
    {
        var handler = new GetAuditLogsQueryHandler(new FakeAuditLogQueryRepository());

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new GetAuditLogsQuery(
                ActorAccountId: actorAccountId,
                ResourceId: resourceId,
                Page: page,
                PageSize: pageSize)));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    [Fact]
    public async Task GetAuditLogs_FromGreaterThanTo_Throws400ValidationError()
    {
        var handler = new GetAuditLogsQueryHandler(new FakeAuditLogQueryRepository());
        var now = new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new GetAuditLogsQuery(FromUtc: now, ToUtc: now.AddMinutes(-5))));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    [Fact]
    public async Task GetAuditLogDetail_SanitizesSensitiveKeysInOldAndNewData()
    {
        var repo = new FakeAuditLogQueryRepository();
        const string logId = "507f1f77bcf86cd799439055";
        repo.Add(
            id: logId,
            actorId: "507f1f77bcf86cd799439001",
            actorUsername: "demo_admin",
            action: SystemAuditLog.ActionLockAccount,
            resourceType: "TAI_KHOAN",
            result: SystemAuditLog.ResultSuccess,
            createdAtUtc: DateTime.UtcNow,
            oldData: new Dictionary<string, string?>
            {
                ["trang_thai"] = "HOAT_DONG",
                ["password_hash"] = "SECRET_HASH_1",
                ["otp_hash"] = "SECRET_OTP"
            },
            newData: new Dictionary<string, string?>
            {
                ["trang_thai"] = "DA_KHOA",
                ["ly_do"] = "Vi phạm",
                ["accessToken"] = "JWT_LEAK",
                ["client_secret"] = "TOP_SECRET"
            });

        var handler = new GetAuditLogDetailQueryHandler(repo);
        var detail = await handler.HandleAsync(new GetAuditLogDetailQuery(logId));

        Assert.NotNull(detail.OldData);
        Assert.Single(detail.OldData);
        Assert.Equal("HOAT_DONG", detail.OldData["trang_thai"]);
        Assert.False(detail.OldData.ContainsKey("password_hash"));
        Assert.False(detail.OldData.ContainsKey("otp_hash"));

        Assert.NotNull(detail.NewData);
        Assert.Equal(2, detail.NewData.Count);
        Assert.Equal("DA_KHOA", detail.NewData["trang_thai"]);
        Assert.Equal("Vi phạm", detail.NewData["ly_do"]);
        Assert.False(detail.NewData.ContainsKey("accessToken"));
        Assert.False(detail.NewData.ContainsKey("client_secret"));
    }

    [Fact]
    public async Task GetAuditLogDetail_NotFound_Throws404()
    {
        var handler = new GetAuditLogDetailQueryHandler(new FakeAuditLogQueryRepository());

        var ex = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetAuditLogDetailQuery("507f1f77bcf86cd799439099")));

        Assert.Equal(404, ex.StatusCode);
        Assert.Equal("AUDIT_LOG_NOT_FOUND", ex.ErrorCode);
    }

    private sealed class FakeAuditLogQueryRepository : IAdminAuditLogQueryRepository
    {
        private readonly List<AdminAuditLogDetailDto> _entries = [];

        public void Add(
            string id,
            string? actorId,
            string? actorUsername,
            string action,
            string? resourceType,
            string? result,
            DateTime createdAtUtc,
            IReadOnlyDictionary<string, string?>? oldData = null,
            IReadOnlyDictionary<string, string?>? newData = null)
        {
            _entries.Add(new AdminAuditLogDetailDto(
                AuditLogId: id,
                ActorAccountId: actorId,
                ActorUsername: actorUsername,
                ActorEmail: actorUsername is null ? null : $"{actorUsername}@dpv.local",
                Action: action,
                TableName: resourceType,
                RecordId: actorId,
                ResourceType: resourceType,
                ResourceId: actorId,
                Result: result,
                IpAddress: "127.0.0.1",
                CorrelationId: "trace-1",
                CreatedAtUtc: createdAtUtc,
                OldData: oldData,
                NewData: newData));
        }

        public Task<PagedResult<AdminAuditLogSummaryDto>> GetPagedAuditLogsAsync(
            AdminAuditLogQueryCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            var query = _entries.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(criteria.Action))
                query = query.Where(e => e.Action == criteria.Action);
            if (!string.IsNullOrWhiteSpace(criteria.ResourceType))
                query = query.Where(e => e.ResourceType == criteria.ResourceType);
            if (!string.IsNullOrWhiteSpace(criteria.ActorAccountId))
                query = query.Where(e => e.ActorAccountId == criteria.ActorAccountId);
            if (!string.IsNullOrWhiteSpace(criteria.Result))
                query = query.Where(e => e.Result == criteria.Result);
            if (criteria.FromUtc.HasValue)
                query = query.Where(e => e.CreatedAtUtc >= criteria.FromUtc.Value);
            if (criteria.ToUtc.HasValue)
                query = query.Where(e => e.CreatedAtUtc <= criteria.ToUtc.Value);

            var ordered = query.OrderByDescending(e => e.CreatedAtUtc).ThenByDescending(e => e.AuditLogId, StringComparer.Ordinal).ToList();
            var pageItems = ordered
                .Skip((criteria.Page - 1) * criteria.PageSize)
                .Take(criteria.PageSize)
                .Select(e => new AdminAuditLogSummaryDto(
                    e.AuditLogId, e.ActorAccountId, e.ActorUsername, e.ActorEmail,
                    e.Action, e.TableName, e.RecordId, e.ResourceType, e.ResourceId,
                    e.Result, e.IpAddress, e.CorrelationId, e.CreatedAtUtc,
                    HasChanges: e.OldData is { Count: > 0 } || e.NewData is { Count: > 0 }))
                .ToList();

            return Task.FromResult(new PagedResult<AdminAuditLogSummaryDto>(pageItems, ordered.Count, criteria.Page, criteria.PageSize));
        }

        public Task<AdminAuditLogDetailDto?> GetAuditLogDetailByIdAsync(
            string auditLogId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_entries.FirstOrDefault(e => e.AuditLogId == auditLogId));
    }
}
