using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Commands;

/// <summary>
/// Shared transactional workflow for TB-04 tour review actions (Approve / Request Changes),
/// enforcing department scope, self-approval prevention, valid state transition, conditional update,
/// and NHAT_KY_HE_THONG audit logging.
/// </summary>
internal static class TourReviewDecisionExecutor
{
    public static async Task<TourReviewActionResultDto> ExecuteAsync(
        ResolveDepartmentHeadScopeService scopeResolver,
        ITourReviewRepository tourReviewRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        string tourId,
        string targetStatus,
        string auditAction,
        string? rejectionReason,
        string? ipAddress,
        string? correlationId,
        string successMessage,
        CancellationToken cancellationToken)
    {
        var scope = await scopeResolver.ResolveRequiredScopeAsync(cancellationToken);

        return await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var utcNow = dateTimeProvider.UtcNow;
            var target = await tourReviewRepository.GetTourForReviewActionAsync(
                tourId,
                scope.DepartmentIds,
                ct);

            if (target is null)
            {
                throw new NotFoundAppException(
                    "TOUR_NOT_FOUND",
                    "Không tìm thấy tour trong phạm vi phòng ban được phân công.");
            }

            if (string.Equals(target.CreatedByStaffId, scope.StaffProfileId, StringComparison.Ordinal))
            {
                throw new ConflictAppException(
                    "SELF_APPROVAL_NOT_ALLOWED",
                    "Trưởng ban không thể tự duyệt hoặc từ chối tour do chính mình tạo.");
            }

            if (!string.Equals(target.Status, TourReviewRules.TourPendingReviewStatus, StringComparison.Ordinal))
            {
                throw new ConflictAppException(
                    "INVALID_TOUR_STATUS_TRANSITION",
                    $"Không thể thực hiện thao tác khi tour đang ở trạng thái '{target.Status}'. Chỉ tour '{TourReviewRules.TourPendingReviewStatus}' mới được phép xử lý.");
            }

            var updated = await tourReviewRepository.TryUpdateTourReviewStatusAsync(
                tourId: target.TourId,
                departmentIds: scope.DepartmentIds,
                expectedCurrentStatus: TourReviewRules.TourPendingReviewStatus,
                targetStatus: targetStatus,
                reviewerStaffProfileId: scope.StaffProfileId,
                reviewedAtUtc: utcNow,
                rejectionReason: rejectionReason,
                cancellationToken: ct);

            if (!updated)
            {
                throw new ConflictAppException(
                    "INVALID_TOUR_STATUS_TRANSITION",
                    "Trạng thái tour đã thay đổi trước khi thao tác được lưu. Vui lòng tải lại dữ liệu.");
            }

            var oldData = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["trang_thai"] = target.Status
            };

            var newData = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["trang_thai"] = targetStatus
            };

            if (!string.IsNullOrWhiteSpace(rejectionReason))
            {
                newData["ly_do_tu_choi"] = rejectionReason;
            }

            var auditLogId = auditLogRepository.GenerateId();
            var auditLog = new SystemAuditLog(
                id: auditLogId,
                actorAccountId: scope.AccountId,
                action: auditAction,
                tableName: TourReviewRules.TourTableName,
                recordId: target.TourId,
                oldData: oldData,
                newData: newData,
                ipAddress: ipAddress,
                createdAtUtc: utcNow,
                resourceType: TourReviewRules.TourResourceType,
                resourceId: target.TourId,
                result: SystemAuditLog.ResultSuccess,
                correlationId: correlationId);

            await auditLogRepository.CreateAsync(auditLog, ct);

            return new TourReviewActionResultDto(
                TourId: target.TourId,
                Code: target.Code,
                PreviousStatus: target.Status,
                Status: targetStatus,
                ReviewerName: scope.StaffFullName,
                ReviewedAtUtc: utcNow,
                Reason: rejectionReason,
                AuditLogId: auditLogId,
                Message: successMessage);
        }, cancellationToken);
    }
}
