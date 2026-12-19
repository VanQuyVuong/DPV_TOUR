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
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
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
        }

        if (command.StartDateUtc == default)
        {
            errors["startDateUtc"] = ["Vui lòng chọn ngày khởi hành dự kiến."];
        }
        if (command.EndDateUtc == default || command.EndDateUtc < command.StartDateUtc)
        {
            errors["endDateUtc"] = ["Ngày kết thúc phải lớn hơn hoặc bằng ngày khởi hành."];
        }
        if (command.MaxCapacity < 1 || command.MaxCapacity > 500)
        {
            errors["maxCapacity"] = ["Số chỗ tối đa phải từ 1 đến 500."];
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
        var record = new CreateDepartmentProposalRecord(
            ExistingTourId: normalizedTourId,
            DepartmentId: departmentId,
            TourCode: string.IsNullOrWhiteSpace(command.TourCode) ? null : command.TourCode.Trim().ToUpperInvariant(),
            TourName: string.IsNullOrWhiteSpace(command.TourName) ? null : command.TourName.Trim(),
            ShortDescription: string.IsNullOrWhiteSpace(command.ShortDescription) ? null : command.ShortDescription.Trim(),
            Description: string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
            Days: command.Days > 0 ? command.Days : Math.Max(1, (int)(command.EndDateUtc.Date - command.StartDateUtc.Date).TotalDays + 1),
            Nights: command.Nights >= 0 ? command.Nights : Math.Max(0, (int)(command.EndDateUtc.Date - command.StartDateUtc.Date).TotalDays),
            TourTypeId: string.IsNullOrWhiteSpace(command.TourTypeId) ? null : command.TourTypeId.Trim(),
            DepartureCode: string.IsNullOrWhiteSpace(command.DepartureCode) ? null : command.DepartureCode.Trim().ToUpperInvariant(),
            StartDateUtc: DateTime.SpecifyKind(command.StartDateUtc, DateTimeKind.Utc),
            EndDateUtc: DateTime.SpecifyKind(command.EndDateUtc, DateTimeKind.Utc),
            MaxCapacity: command.MaxCapacity,
            AdultPrice: command.AdultPrice,
            ChildPrice: command.ChildPrice,
            InfantPrice: command.InfantPrice,
            ProposedGuideStaffId: string.IsNullOrWhiteSpace(command.ProposedGuideStaffId) ? null : command.ProposedGuideStaffId.Trim(),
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
                    action: isExistingTour ? "PROPOSE_DEPARTURE" : "PROPOSE_TOUR",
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
                        ["hdv_de_xuat"] = created.ProposedGuideName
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
            ? $"Đã gửi đề xuất mở thêm đợt khởi hành {persisted.DepartureCode} cho tour {persisted.TourName}. Chờ Quản lý tổng / Admin duyệt mở bán."
            : $"Đã gửi đề xuất mở tour mới {persisted.TourCode} ({persisted.TourName}) kèm đợt khởi hành {persisted.DepartureCode}. Chờ Quản lý tổng / Admin duyệt.";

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
