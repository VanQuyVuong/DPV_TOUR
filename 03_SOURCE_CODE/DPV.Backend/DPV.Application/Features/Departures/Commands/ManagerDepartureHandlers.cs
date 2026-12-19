using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Validators;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Departures.Commands;

    public sealed record CreateManagerDepartureCommand(
        string TourId,
        string Code,
        DateTime StartDateUtc,
        DateTime EndDateUtc,
        int MaxCapacity,
        decimal AdultPrice,
        decimal? ChildPrice,
        decimal? InfantPrice,
        string? Status,
        string? IpAddress,
        string? CorrelationId);

    public sealed class CreateManagerDepartureCommandHandler
    {
        private readonly IManagerDepartureRepository _departureRepository;
        private readonly IManagerTourRepository _tourRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateManagerDepartureCommandHandler(
            IManagerDepartureRepository departureRepository,
            IManagerTourRepository tourRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
            _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartureDetailDto> HandleAsync(
            CreateManagerDepartureCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var errors = ManagerDepartureValidators.ValidateCreate(
                command.TourId, command.Code, command.StartDateUtc, command.EndDateUtc,
                command.MaxCapacity, command.AdultPrice, command.ChildPrice, command.InfantPrice, command.Status);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var tour = await _tourRepository.GetSnapshotAsync(command.TourId.Trim(), cancellationToken);
            if (tour is null)
            {
                throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy sản phẩm tour.");
            }

            var code = command.Code.Trim().ToUpperInvariant();
            if (await _departureRepository.ExistsByCodeAsync(code, cancellationToken))
            {
                throw new ConflictAppException(
                    "DEPARTURE_CODE_EXISTS",
                    $"Mã đợt khởi hành '{code}' đã tồn tại.");
            }

            var initialStatus = string.IsNullOrWhiteSpace(command.Status)
                ? ManagerRules.DepartureStatusCreated
                : command.Status.Trim().ToUpperInvariant();

            var now = _dateTimeProvider.UtcNow;
            var departureId = await _departureRepository.CreateAsync(
                new CreateManagerDepartureRecord(
                    TourId: tour.TourId,
                    Code: code,
                    StartDateUtc: EnsureUtc(command.StartDateUtc),
                    EndDateUtc: EnsureUtc(command.EndDateUtc),
                    MaxCapacity: command.MaxCapacity,
                    AdultPrice: command.AdultPrice,
                    ChildPrice: command.ChildPrice,
                    InfantPrice: command.InfantPrice,
                    Status: initialStatus,
                    CreatedAtUtc: now),
                cancellationToken);

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionCreateDeparture,
                    tableName: ManagerRules.DepartureResourceType,
                    recordId: departureId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["ma_dot"] = code,
                        ["tour_id"] = tour.TourId,
                        ["trang_thai"] = initialStatus,
                        ["so_cho_toi_da"] = command.MaxCapacity.ToString()
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.DepartureResourceType,
                    resourceId: departureId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return (await _departureRepository.GetDetailAsync(departureId, cancellationToken))!;
        }

        private static DateTime EnsureUtc(DateTime value) =>
            value.Kind == DateTimeKind.Utc
                ? value
                : DateTime.SpecifyKind(value.ToUniversalTime(), DateTimeKind.Utc);
    }

    public sealed record UpdateManagerDepartureCommand(
        string DepartureId,
        DateTime StartDateUtc,
        DateTime EndDateUtc,
        int MaxCapacity,
        decimal AdultPrice,
        decimal? ChildPrice,
        decimal? InfantPrice,
        string? IpAddress,
        string? CorrelationId);

    public sealed class UpdateManagerDepartureCommandHandler
    {
        private readonly IManagerDepartureRepository _departureRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateManagerDepartureCommandHandler(
            IManagerDepartureRepository departureRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartureDetailDto> HandleAsync(
            UpdateManagerDepartureCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var errors = ManagerDepartureValidators.ValidateUpdate(
                command.StartDateUtc, command.EndDateUtc, command.MaxCapacity,
                command.AdultPrice, command.ChildPrice, command.InfantPrice);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var existing = await _departureRepository.GetSnapshotAsync(command.DepartureId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");
            }

            if (!ManagerRules.CanEditDeparture(existing.Status))
            {
                throw new ConflictAppException(
                    "DEPARTURE_NOT_EDITABLE",
                    $"Không thể chỉnh sửa đợt khởi hành ở trạng thái {existing.Status}.");
            }

            // Capacity safety invariant: booked seats are backend-managed and max capacity cannot drop below them.
            if (command.MaxCapacity < existing.BookedSeats)
            {
                throw new ConflictAppException(
                    "CAPACITY_BELOW_BOOKED_SEATS",
                    $"Sức chứa mới ({command.MaxCapacity}) không được nhỏ hơn số chỗ đã đặt ({existing.BookedSeats}).");
            }

            var updated = await _departureRepository.UpdateAsync(
                existing.DepartureId,
                new UpdateManagerDepartureRecord(
                    StartDateUtc: command.StartDateUtc.Kind == DateTimeKind.Utc
                        ? command.StartDateUtc
                        : DateTime.SpecifyKind(command.StartDateUtc.ToUniversalTime(), DateTimeKind.Utc),
                    EndDateUtc: command.EndDateUtc.Kind == DateTimeKind.Utc
                        ? command.EndDateUtc
                        : DateTime.SpecifyKind(command.EndDateUtc.ToUniversalTime(), DateTimeKind.Utc),
                    MaxCapacity: command.MaxCapacity,
                    AdultPrice: command.AdultPrice,
                    ChildPrice: command.ChildPrice,
                    InfantPrice: command.InfantPrice),
                cancellationToken);

            if (!updated)
            {
                throw new ConflictAppException(
                    "DEPARTURE_UPDATE_CONFLICT",
                    "Không thể cập nhật đợt khởi hành do số chỗ đã thay đổi. Vui lòng tải lại.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionUpdateDeparture,
                    tableName: ManagerRules.DepartureResourceType,
                    recordId: existing.DepartureId,
                    oldData: new Dictionary<string, string?>
                    {
                        ["so_cho_toi_da"] = existing.MaxCapacity.ToString()
                    },
                    newData: new Dictionary<string, string?>
                    {
                        ["so_cho_toi_da"] = command.MaxCapacity.ToString()
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.DepartureResourceType,
                    resourceId: existing.DepartureId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return (await _departureRepository.GetDetailAsync(existing.DepartureId, cancellationToken))!;
        }
    }

    public sealed record UpdateManagerDepartureStatusCommand(
        string DepartureId,
        string Status,
        string? IpAddress,
        string? CorrelationId);

    public sealed class UpdateManagerDepartureStatusCommandHandler
    {
        private readonly IManagerDepartureRepository _departureRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateManagerDepartureStatusCommandHandler(
            IManagerDepartureRepository departureRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartureDetailDto> HandleAsync(
            UpdateManagerDepartureStatusCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var targetStatus = command.Status?.Trim().ToUpperInvariant();
            if (!ManagerRules.IsValidDepartureStatus(targetStatus))
            {
                throw new BadRequestAppException(
                    "INVALID_DEPARTURE_STATUS",
                    "Trạng thái đợt khởi hành không hợp lệ.");
            }

            var existing = await _departureRepository.GetSnapshotAsync(command.DepartureId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");
            }

            if (!ManagerRules.CanTransitionDepartureStatus(existing.Status, targetStatus))
            {
                throw new ConflictAppException(
                    "INVALID_DEPARTURE_STATE_TRANSITION",
                    $"Không thể chuyển đợt khởi hành từ {existing.Status} sang {targetStatus}.");
            }

            var transitioned = await _departureRepository.TryTransitionStatusAsync(
                existing.DepartureId, existing.Status, targetStatus!, cancellationToken);
            if (!transitioned)
            {
                throw new ConflictAppException(
                    "DEPARTURE_STATE_CONFLICT",
                    "Trạng thái đợt khởi hành đã thay đổi. Vui lòng tải lại.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionUpdateDepartureStatus,
                    tableName: ManagerRules.DepartureResourceType,
                    recordId: existing.DepartureId,
                    oldData: new Dictionary<string, string?> { ["trang_thai"] = existing.Status },
                    newData: new Dictionary<string, string?> { ["trang_thai"] = targetStatus },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.DepartureResourceType,
                    resourceId: existing.DepartureId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return (await _departureRepository.GetDetailAsync(existing.DepartureId, cancellationToken))!;
        }
    }

    public sealed record SaveDepartureItineraryCommand(
        string DepartureId,
        IReadOnlyList<ManagerItineraryItemInput> Items,
        string? IpAddress,
        string? CorrelationId);

    public sealed class SaveDepartureItineraryCommandHandler
    {
        private readonly IManagerDepartureRepository _departureRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public SaveDepartureItineraryCommandHandler(
            IManagerDepartureRepository departureRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartureDetailDto> HandleAsync(
            SaveDepartureItineraryCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var errors = ManagerDepartureValidators.ValidateItinerary(command.Items);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var existing = await _departureRepository.GetSnapshotAsync(command.DepartureId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");
            }

            var normalized = (command.Items ?? [])
                .Select(i => new ManagerItineraryItemInput(
                    DayNumber: i.DayNumber,
                    Title: i.Title.Trim(),
                    Content: string.IsNullOrWhiteSpace(i.Content) ? null : i.Content.Trim(),
                    PlaceId: string.IsNullOrWhiteSpace(i.PlaceId) ? null : i.PlaceId.Trim(),
                    StartTime: string.IsNullOrWhiteSpace(i.StartTime) ? null : i.StartTime.Trim(),
                    EndTime: string.IsNullOrWhiteSpace(i.EndTime) ? null : i.EndTime.Trim(),
                    Order: i.Order))
                .OrderBy(i => i.DayNumber)
                .ThenBy(i => i.Order)
                .ToList();

            await _departureRepository.ReplaceItineraryAsync(existing.DepartureId, normalized, cancellationToken);

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionSaveDepartureItinerary,
                    tableName: ManagerRules.DepartureResourceType,
                    recordId: existing.DepartureId,
                    oldData: null,
                    newData: new Dictionary<string, string?> { ["itinerary_count"] = normalized.Count.ToString() },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.DepartureResourceType,
                    resourceId: existing.DepartureId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return (await _departureRepository.GetDetailAsync(existing.DepartureId, cancellationToken))!;
        }
    }

    public sealed record AssignDepartureGuideCommand(
        string DepartureId,
        string StaffProfileId,
        string Role,
        string? Note,
        string? IpAddress,
        string? CorrelationId);

    public sealed class AssignDepartureGuideCommandHandler
    {
        private readonly IManagerDepartureRepository _departureRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public AssignDepartureGuideCommandHandler(
            IManagerDepartureRepository departureRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartureGuideAssignmentDto> HandleAsync(
            AssignDepartureGuideCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var errors = ManagerDepartureValidators.ValidateAssignGuide(
                command.StaffProfileId, command.Role, command.Note);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var now = _dateTimeProvider.UtcNow;
            var result = await _departureRepository.AssignGuideAsync(
                new AssignDepartureGuideRecord(
                    DepartureId: command.DepartureId.Trim(),
                    StaffProfileId: command.StaffProfileId.Trim(),
                    Role: command.Role.Trim().ToUpperInvariant(),
                    AssignedAtUtc: now,
                    Note: string.IsNullOrWhiteSpace(command.Note) ? null : command.Note.Trim()),
                cancellationToken);

            switch (result.Outcome)
            {
                case ManagerGuideAssignmentOutcome.DepartureNotFound:
                    throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");
                case ManagerGuideAssignmentOutcome.StaffNotFound:
                    throw new NotFoundAppException("STAFF_PROFILE_NOT_FOUND", "Không tìm thấy hồ sơ HDV đang hoạt động.");
                case ManagerGuideAssignmentOutcome.GuideAlreadyAssigned:
                    throw new ConflictAppException(
                        "GUIDE_ALREADY_ASSIGNED",
                        "Hướng dẫn viên này đang được phân công cho đợt khởi hành.");
            }

            var assignment = result.Assignment!;
            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionAssignDepartureGuide,
                    tableName: ManagerRules.DepartureResourceType,
                    recordId: command.DepartureId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["nhan_su_id"] = assignment.StaffProfileId,
                        ["vai_tro"] = assignment.Role,
                        ["trang_thai"] = assignment.Status
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.DepartureResourceType,
                    resourceId: command.DepartureId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return assignment;
        }
    }

    public sealed record CancelDepartureGuideCommand(
        string DepartureId,
        string AssignmentId,
        string? IpAddress,
        string? CorrelationId);

    public sealed class CancelDepartureGuideCommandHandler
    {
        private readonly IManagerDepartureRepository _departureRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CancelDepartureGuideCommandHandler(
            IManagerDepartureRepository departureRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartureGuideAssignmentDto> HandleAsync(
            CancelDepartureGuideCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var cancelled = await _departureRepository.CancelGuideAssignmentAsync(
                command.DepartureId, command.AssignmentId, cancellationToken);
            if (cancelled is null)
            {
                throw new NotFoundAppException(
                    "GUIDE_ASSIGNMENT_NOT_FOUND",
                    "Không tìm thấy phân công HDV đang hoạt động.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionCancelDepartureGuide,
                    tableName: ManagerRules.DepartureResourceType,
                    recordId: command.DepartureId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["nhan_su_id"] = cancelled.StaffProfileId,
                        ["trang_thai"] = cancelled.Status
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.DepartureResourceType,
                    resourceId: command.DepartureId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return cancelled;
        }
    }
