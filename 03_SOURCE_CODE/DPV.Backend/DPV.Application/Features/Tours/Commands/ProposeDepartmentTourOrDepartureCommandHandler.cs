using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Commands;

public sealed record ProposeDepartmentTourOrDepartureCommand(
    string? ExistingTourId,
    string DepartmentId,
    string? TourCode,
    string? TourName,
    string? ShortDescription,
    string? Description,
    int Days,
    int Nights,
    string? TourTypeId,
    string? DepartureCode,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    int? MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string? ProposedGuideStaffId,
    string? Note,
    string? IpAddress,
    string? CorrelationId);

public sealed class ProposeDepartmentTourOrDepartureCommandHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly IDepartmentHeadOperationsRepository _operationsRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ProposeDepartmentTourOrDepartureCommandHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        IDepartmentHeadOperationsRepository operationsRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<DepartmentProposalResultDto> HandleAsync(
        ProposeDepartmentTourOrDepartureCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        var departmentId = string.IsNullOrWhiteSpace(command.DepartmentId)
            ? scope.DepartmentIds[0]
            : command.DepartmentId.Trim();

        if (!scope.ContainsDepartment(departmentId))
        {
            throw new ForbiddenAppException(
                "DEPARTMENT_SCOPE_FORBIDDEN",
                "Phòng ban được chọn nằm ngoài phạm vi phụ trách của bạn.");
        }

        var isExistingTour = !string.IsNullOrWhiteSpace(command.ExistingTourId);
        string? normalizedTourId = null;

        if (isExistingTour)
        {
            normalizedTourId = TourReviewValidators.ValidateObjectId(command.ExistingTourId!, "existingTourId");

            if (!command.StartDateUtc.HasValue || command.StartDateUtc.Value == default)
            {
                errors["startDateUtc"] = ["Vui lòng chọn ngày khởi hành."];
            }
            if (!command.EndDateUtc.HasValue || command.EndDateUtc.Value == default ||
                (command.StartDateUtc.HasValue && command.EndDateUtc.Value < command.StartDateUtc.Value))
            {
                errors["endDateUtc"] = ["Ngày kết thúc phải lớn hơn hoặc bằng ngày khởi hành."];
            }
            var cap = command.MaxCapacity ?? 0;
            if (cap < 1 || cap > 500)
            {
                errors["maxCapacity"] = ["Số chỗ tối đa phải từ 1 đến 500."];
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(command.TourName) || command.TourName.Trim().Length < 3)
            {
                errors["tourName"] = ["Tên tour đề xuất phải có ít nhất 3 ký tự."];
            }
            if (string.IsNullOrWhiteSpace(command.TourTypeId))
            {
                errors["tourTypeId"] = ["Vui lòng chọn loại tour."];
            }
            if (command.Days < 1 || command.Days > 60)
            {
                errors["days"] = ["Số ngày phải từ 1 đến 60."];
            }
            if (command.Nights < 0 || command.Nights > 60)
            {
                errors["nights"] = ["Số đêm không hợp lệ."];
            }
            if (command.MaxCapacity.HasValue && (command.MaxCapacity.Value < 1 || command.MaxCapacity.Value > 500))
            {
                errors["maxCapacity"] = ["Số khách tối đa phải từ 1 đến 500."];
            }
        }

        if (command.AdultPrice <= 0)
        {
            errors["adultPrice"] = ["Giá người lớn phải lớn hơn 0."];
        }
        if (command.ChildPrice.HasValue && command.ChildPrice.Value < 0)
        {
            errors["childPrice"] = ["Giá trẻ em không được âm."];
        }
        if (command.InfantPrice.HasValue && command.InfantPrice.Value < 0)
        {
            errors["infantPrice"] = ["Giá em bé không được âm."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationAppException(errors);
        }

        var now = _dateTimeProvider.UtcNow;
        DateTime? startDateUtc = isExistingTour && command.StartDateUtc.HasValue
            ? DateTime.SpecifyKind(command.StartDateUtc.Value, DateTimeKind.Utc)
            : null;
        DateTime? endDateUtc = isExistingTour && command.EndDateUtc.HasValue
            ? DateTime.SpecifyKind(command.EndDateUtc.Value, DateTimeKind.Utc)
            : null;
        var resolvedMaxCapacity = command.MaxCapacity ?? 25;

        var record = new CreateDepartmentProposalRecord(
            ExistingTourId: normalizedTourId,
            DepartmentId: departmentId,
            TourCode: string.IsNullOrWhiteSpace(command.TourCode) ? null : command.TourCode.Trim().ToUpperInvariant(),
            TourName: string.IsNullOrWhiteSpace(command.TourName) ? null : command.TourName.Trim(),
            ShortDescription: string.IsNullOrWhiteSpace(command.ShortDescription) ? null : command.ShortDescription.Trim(),
            Description: string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            Days: command.Days > 0
                ? command.Days
                : (startDateUtc.HasValue && endDateUtc.HasValue
                    ? Math.Max(1, (int)(endDateUtc.Value.Date - startDateUtc.Value.Date).TotalDays + 1)
                    : 1),
            Nights: command.Nights >= 0
                ? command.Nights
                : (startDateUtc.HasValue && endDateUtc.HasValue
                    ? Math.Max(0, (int)(endDateUtc.Value.Date - startDateUtc.Value.Date).TotalDays)
                    : 0),
            TourTypeId: string.IsNullOrWhiteSpace(command.TourTypeId) ? null : command.TourTypeId.Trim(),
            DepartureCode: isExistingTour && !string.IsNullOrWhiteSpace(command.DepartureCode)
                ? command.DepartureCode.Trim().ToUpperInvariant()
                : null,
            StartDateUtc: startDateUtc,
            EndDateUtc: endDateUtc,
            MaxCapacity: resolvedMaxCapacity,
            AdultPrice: command.AdultPrice,
            ChildPrice: command.ChildPrice,
            InfantPrice: command.InfantPrice,
            ProposedGuideStaffId: isExistingTour && !string.IsNullOrWhiteSpace(command.ProposedGuideStaffId)
                ? command.ProposedGuideStaffId.Trim()
                : null,
            Note: string.IsNullOrWhiteSpace(command.Note) ? null : command.Note.Trim(),
            CreatedByStaffProfileId: scope.StaffProfileId,
            CreatedAtUtc: now);

        string auditLogId = _auditLogRepository.GenerateId();

        var persisted = await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var created = await _operationsRepository.CreateProposalAsync(record, ct);

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: auditLogId,
                    actorAccountId: scope.AccountId,
                    action: isExistingTour ? ManagerRules.ActionCreateDeparture : "PROPOSE_TOUR",
                    tableName: isExistingTour ? ManagerRules.DepartureResourceType : ManagerRules.TourResourceType,
                    recordId: isExistingTour ? (created.DepartureId ?? created.TourId) : created.TourId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["tour_id"] = created.TourId,
                        ["ma_tour"] = created.TourCode,
                        ["dot_khoi_hanh_id"] = created.DepartureId,
                        ["ma_dot"] = created.DepartureCode,
                        ["trang_thai_tour"] = created.TourStatus,
                        ["trang_thai_dot"] = created.DepartureStatus,
                        ["hdv_phu_trach"] = created.ProposedGuideName
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: isExistingTour ? ManagerRules.DepartureResourceType : ManagerRules.TourResourceType,
                    resourceId: isExistingTour ? (created.DepartureId ?? created.TourId) : created.TourId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                ct);

            return created;
        }, cancellationToken);

        var message = isExistingTour
            ? $"Đã tạo và mở bán đợt khởi hành {persisted.DepartureCode} cho tour {persisted.TourName} (không cần duyệt lại)."
            : $"Đã gửi đề xuất mở tour mới {persisted.TourCode} ({persisted.TourName}) chờ Quản lý tổng / Admin duyệt. Sau khi tour được duyệt, bạn có thể tự tạo đợt khởi hành ngay.";

        return new DepartmentProposalResultDto(
            ProposalType: persisted.ProposalType,
            TourId: persisted.TourId,
            TourCode: persisted.TourCode,
            TourName: persisted.TourName,
            TourStatus: persisted.TourStatus,
            DepartureId: persisted.DepartureId,
            DepartureCode: persisted.DepartureCode,
            DepartureStatus: persisted.DepartureStatus,
            ProposedGuideName: persisted.ProposedGuideName,
            AuditLogId: auditLogId,
            Message: message);
    }
}
