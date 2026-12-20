using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Commands;

public sealed class AdminTourManagementCommandHandler(
    ICurrentUserService currentUser,
    IAdminTourManagementRepository repository,
    ITourReviewRepository tourReads,
    ISystemAuditLogRepository auditLogs,
    ITransactionUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public Task<AdminTourWriteResultDto> CreateAsync(AdminTourWriteDto request, string? ipAddress, string? correlationId, CancellationToken cancellationToken = default) =>
        ExecuteAsAdminAsync(async accountId =>
        {
            var value = AdminTourWriteValidators.Validate(request);
            var now = clock.UtcNow;
            return await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var id = await repository.CreateAsync(value, accountId, now, ct);
                var createdDetail = await tourReads.GetAdminTourDetailAsync(id, ct);
                var createdCode = !string.IsNullOrWhiteSpace(createdDetail?.Code) ? createdDetail.Code : value.Code;
                var auditId = auditLogs.GenerateId();
                await auditLogs.CreateAsync(new SystemAuditLog(
                    auditId, accountId, "CREATE_TOUR", TourReviewRules.TourTableName, id,
                    null,
                    new Dictionary<string, string?> { ["ma_tour"] = createdCode, ["ten_tour"] = value.Name, ["trang_thai"] = TourReviewRules.TourApprovedStatus },
                    ipAddress, now, TourReviewRules.TourResourceType, id, SystemAuditLog.ResultSuccess, correlationId), ct);
                return new AdminTourWriteResultDto(id, createdCode, value.Name, TourReviewRules.TourApprovedStatus, "Tour đã được tạo và chuyển thẳng sang trạng thái đã duyệt.");
            }, cancellationToken);
        }, cancellationToken);

    public Task<AdminTourWriteResultDto> UpdateAsync(string tourId, AdminTourWriteDto request, string? ipAddress, string? correlationId, CancellationToken cancellationToken = default) =>
        ExecuteAsAdminAsync(async accountId =>
        {
            var value = AdminTourWriteValidators.Validate(request);
            return await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                var before = await tourReads.GetAdminTourDetailAsync(tourId, ct)
                    ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");
                await repository.UpdateAsync(tourId, value, accountId, clock.UtcNow, ct);
                var auditId = auditLogs.GenerateId();
                await auditLogs.CreateAsync(new SystemAuditLog(
                    auditId, accountId, "UPDATE_TOUR", TourReviewRules.TourTableName, tourId,
                    new Dictionary<string, string?> { ["ma_tour"] = before.Code, ["ten_tour"] = before.Name, ["trang_thai"] = before.Status },
                    new Dictionary<string, string?> { ["ma_tour"] = value.Code, ["ten_tour"] = value.Name, ["trang_thai"] = before.Status },
                    ipAddress, clock.UtcNow, TourReviewRules.TourResourceType, tourId, SystemAuditLog.ResultSuccess, correlationId), ct);
                return new AdminTourWriteResultDto(tourId, value.Code, value.Name, before.Status, "Đã cập nhật đầy đủ thông tin tour.");
            }, cancellationToken);
        }, cancellationToken);

    public Task<AdminTourDeleteResultDto> DeleteAsync(string tourId, string? ipAddress, string? correlationId, CancellationToken cancellationToken = default) =>
        ExecuteAsAdminAsync(accountId => unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var before = await tourReads.GetAdminTourDetailAsync(tourId, ct)
                ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");
            var result = await repository.DeleteOrRetireAsync(tourId, ct);
            var now = clock.UtcNow;
            await auditLogs.CreateAsync(new SystemAuditLog(
                auditLogs.GenerateId(), accountId, result.Retired ? "RETIRE_TOUR" : "DELETE_TOUR",
                TourReviewRules.TourTableName, tourId,
                new Dictionary<string, string?> { ["ma_tour"] = before.Code, ["ten_tour"] = before.Name, ["trang_thai"] = before.Status },
                new Dictionary<string, string?> { ["trang_thai"] = result.Status, ["retired"] = result.Retired.ToString().ToLowerInvariant() },
                ipAddress, now, TourReviewRules.TourResourceType, tourId, SystemAuditLog.ResultSuccess, correlationId), ct);
            return result;
        }, cancellationToken), cancellationToken);

    private Task<TResult> ExecuteAsAdminAsync<TResult>(Func<string, Task<TResult>> operation, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(currentUser.AccountId))
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu đăng nhập tài khoản ADMIN.");
        return operation(currentUser.AccountId);
    }
}
