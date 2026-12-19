using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Commands;

public sealed record AdminTourDecisionCommand(
    string TourId,
    string TargetStatus,
    string? Reason = null,
    string? IpAddress = null,
    string? CorrelationId = null);

/// <summary>Allows ADMIN to approve or reject a pending tour, recording the decision atomically.</summary>
public sealed class AdminTourDecisionCommandHandler(
    ICurrentUserService currentUser,
    ITourReviewRepository tours,
    IAdminAccountRepository accounts,
    ISystemAuditLogRepository auditLogs,
    ITransactionUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    public async Task<TourReviewActionResultDto> HandleAsync(
        AdminTourDecisionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (!currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(currentUser.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu đăng nhập tài khoản ADMIN.");
        }

        var tourId = TourReviewValidators.ValidateObjectId(command.TourId, "tourId");
        var targetStatus = command.TargetStatus.Trim().ToUpperInvariant();
        string? reason = null;
        string action;
        string successMessage;
        Func<string, bool> canTransition;
        string invalidTransitionMessage;
        if (string.Equals(targetStatus, TourReviewRules.TourApprovedStatus, StringComparison.Ordinal))
        {
            action = TourReviewRules.ActionApproveTour;
            successMessage = "Admin đã duyệt tour.";
            canTransition = TourReviewRules.CanApprove;
            invalidTransitionMessage = $"Chỉ tour '{TourReviewRules.TourPendingReviewStatus}' mới được admin duyệt.";
        }
        else if (string.Equals(targetStatus, TourReviewRules.TourRejectedStatus, StringComparison.Ordinal))
        {
            (_, reason) = TourReviewValidators.ValidateRequestChanges(tourId, command.Reason);
            action = TourReviewRules.ActionRequestTourChanges;
            successMessage = "Admin đã từ chối tour và lưu lý do.";
            canTransition = TourReviewRules.CanRequestChanges;
            invalidTransitionMessage = $"Chỉ tour '{TourReviewRules.TourPendingReviewStatus}' mới được admin từ chối.";
        }
        else if (string.Equals(targetStatus, TourReviewRules.TourPublishedStatus, StringComparison.Ordinal))
        {
            action = TourReviewRules.ActionPublishTour;
            successMessage = "Admin đã công khai tour.";
            canTransition = TourReviewRules.CanPublish;
            invalidTransitionMessage = $"Chỉ tour '{TourReviewRules.TourApprovedStatus}' mới được công khai.";
        }
        else if (string.Equals(targetStatus, TourReviewRules.TourDiscontinuedStatus, StringComparison.Ordinal))
        {
            action = TourReviewRules.ActionDiscontinueTour;
            successMessage = "Admin đã ngừng bán tour.";
            canTransition = TourReviewRules.CanDiscontinue;
            invalidTransitionMessage = $"Chỉ tour '{TourReviewRules.TourApprovedStatus}' hoặc '{TourReviewRules.TourPublishedStatus}' mới được ngừng bán.";
        }
        else
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["targetStatus"] = ["Chỉ chấp nhận DA_DUYET, TU_CHOI, CONG_KHAI hoặc NGUNG_BAN."] },
                "Trạng thái đích không được hỗ trợ cho thao tác quản trị tour.");
        }

        var utcNow = clock.UtcNow;
        var accountId = currentUser.AccountId;
        return await unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var tour = await tours.GetAdminTourDetailAsync(tourId, ct)
                ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");
            if (!canTransition(tour.Status))
            {
                throw new ConflictAppException(
                    "INVALID_TOUR_STATUS_TRANSITION",
                    invalidTransitionMessage);
            }

            var actor = await accounts.GetAccountDetailByIdAsync(accountId, utcNow, ct)
                ?? throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản admin.");
            var reviewerStaffId = actor.StaffProfile?.StaffProfileId;
            var updated = await tours.TryUpdateAdminTourReviewStatusAsync(
                tourId,
                tour.Status,
                targetStatus,
                reviewerStaffId,
                utcNow,
                reason,
                ct);
            if (!updated)
            {
                throw new ConflictAppException(
                    "INVALID_TOUR_STATUS_TRANSITION",
                    "Trạng thái tour đã thay đổi. Hãy tải lại thông tin trước khi duyệt.");
            }

            var newData = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["trang_thai"] = targetStatus
            };
            if (reason is not null) newData["ly_do_tu_choi"] = reason;
            var auditId = auditLogs.GenerateId();
            await auditLogs.CreateAsync(new SystemAuditLog(
                id: auditId,
                actorAccountId: accountId,
                action: action,
                tableName: TourReviewRules.TourTableName,
                recordId: tourId,
                oldData: new Dictionary<string, string?>(StringComparer.Ordinal) { ["trang_thai"] = tour.Status },
                newData: newData,
                ipAddress: command.IpAddress,
                createdAtUtc: utcNow,
                resourceType: TourReviewRules.TourResourceType,
                resourceId: tourId,
                result: SystemAuditLog.ResultSuccess,
                correlationId: command.CorrelationId), ct);

            return new TourReviewActionResultDto(
                tourId,
                tour.Code,
                tour.Status,
                targetStatus,
                actor.StaffProfile?.FullName ?? actor.Username,
                utcNow,
                reason,
                auditId,
                successMessage);
        }, cancellationToken);
    }
}
