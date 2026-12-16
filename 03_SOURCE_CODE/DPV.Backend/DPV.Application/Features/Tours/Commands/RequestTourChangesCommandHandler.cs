using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Tours.Commands;

public sealed record RequestTourChangesCommand(
    string TourId,
    string? Reason,
    string? IpAddress = null,
    string? CorrelationId = null);

public sealed class RequestTourChangesCommandHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly ITourReviewRepository _tourReviewRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RequestTourChangesCommandHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        ITourReviewRepository tourReviewRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _tourReviewRepository = tourReviewRepository ?? throw new ArgumentNullException(nameof(tourReviewRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public Task<TourReviewActionResultDto> HandleAsync(
        RequestTourChangesCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var (tourId, reason) = TourReviewValidators.ValidateRequestChanges(command.TourId, command.Reason);

        return TourReviewDecisionExecutor.ExecuteAsync(
            scopeResolver: _scopeResolver,
            tourReviewRepository: _tourReviewRepository,
            auditLogRepository: _auditLogRepository,
            unitOfWork: _unitOfWork,
            dateTimeProvider: _dateTimeProvider,
            tourId: tourId,
            targetStatus: TourReviewRules.TourRejectedStatus,
            auditAction: TourReviewRules.ActionRequestTourChanges,
            rejectionReason: reason,
            ipAddress: command.IpAddress,
            correlationId: command.CorrelationId,
            successMessage: "Đã gửi yêu cầu chỉnh sửa tour.",
            cancellationToken: cancellationToken);
    }
}
