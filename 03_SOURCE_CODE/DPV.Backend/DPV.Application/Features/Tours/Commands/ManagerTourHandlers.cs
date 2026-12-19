using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Commands;

    public sealed record CreateManagerTourCommand(
        string Code,
        string Name,
        string? ShortDescription,
        string? Description,
        int Days,
        int Nights,
        decimal AdultPrice,
        decimal? ChildPrice,
        decimal? InfantPrice,
        int MinGuests,
        int? MaxGuests,
        string TourTypeId,
        string DepartmentId,
        string? CoverImageUrl,
        IReadOnlyList<ManagerTourImageInput> Images,
        IReadOnlyList<ManagerTourPlaceInput> Places,
        string? IpAddress,
        string? CorrelationId);

    public sealed class CreateManagerTourCommandHandler
    {
        private readonly IManagerTourRepository _tourRepository;
        private readonly IManagerDepartmentRepository _departmentRepository;
        private readonly IManagerStaffResolver _staffResolver;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateManagerTourCommandHandler(
            IManagerTourRepository tourRepository,
            IManagerDepartmentRepository departmentRepository,
            IManagerStaffResolver staffResolver,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
            _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
            _staffResolver = staffResolver ?? throw new ArgumentNullException(nameof(staffResolver));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerTourDetailDto> HandleAsync(
            CreateManagerTourCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var errors = ManagerTourValidators.ValidateCreate(
                command.Code, command.Name, command.ShortDescription, command.Description,
                command.Days, command.Nights, command.AdultPrice, command.ChildPrice, command.InfantPrice,
                command.MinGuests, command.MaxGuests, command.TourTypeId, command.DepartmentId,
                command.CoverImageUrl, command.Images, command.Places);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var accountId = _currentUserService.AccountId;
            if (string.IsNullOrWhiteSpace(accountId))
            {
                throw new UnauthorizedAppException("UNAUTHENTICATED", "Vui lòng đăng nhập lại.");
            }

            // Schema V2 contract: TOUR.nguoi_tao_id MUST store HO_SO_NHAN_SU._id (never TAI_KHOAN._id).
            var staff = await _staffResolver.GetActiveStaffByAccountIdAsync(accountId, cancellationToken);
            if (staff is null)
            {
                throw new ConflictAppException(
                    "STAFF_PROFILE_REQUIRED",
                    "Tài khoản Quản lý tổng hiện chưa có hồ sơ nhân sự (HO_SO_NHAN_SU) đang hoạt động nên không thể tạo tour mới.");
            }

            var code = (command.Code ?? string.Empty).Trim().ToUpperInvariant();
            if (!string.IsNullOrEmpty(code) && await _tourRepository.ExistsByCodeAsync(code, cancellationToken))
            {
                throw new ConflictAppException("TOUR_CODE_EXISTS", $"Mã tour '{code}' đã tồn tại.");
            }

            if (!await _departmentRepository.ExistsActiveByIdAsync(command.DepartmentId.Trim(), cancellationToken))
            {
                throw new BadRequestAppException(
                    "DEPARTMENT_INVALID",
                    "Phòng ban phụ trách không tồn tại hoặc đã ngừng hoạt động.");
            }

            if (!await _tourRepository.TourTypeExistsAsync(command.TourTypeId.Trim(), cancellationToken))
            {
                throw new BadRequestAppException("TOUR_TYPE_INVALID", "Loại tour không tồn tại.");
            }

            var places = command.Places ?? [];
            if (places.Count > 0 && !await _tourRepository.AllPlacesExistAsync(
                    places.Select(p => p.PlaceId.Trim()).Distinct(StringComparer.Ordinal).ToList(),
                    cancellationToken))
            {
                throw new BadRequestAppException("PLACE_INVALID", "Một hoặc nhiều địa điểm không tồn tại.");
            }

            var now = _dateTimeProvider.UtcNow;
            var normalizedImages = (command.Images ?? [])
                .Select(i => new ManagerTourImageInput(
                    i.Url.Trim(),
                    NormalizeOptional(i.Title),
                    NormalizeOptional(i.Caption),
                    i.Placement.Trim().ToUpperInvariant(),
                    i.Order))
                .OrderBy(i => i.Order)
                .ToList();

            var normalizedPlaces = places
                .Select(p => new ManagerTourPlaceInput(p.PlaceId.Trim(), p.Order, NormalizeOptional(p.Note)))
                .OrderBy(p => p.Order)
                .ToList();

            var tourId = await _tourRepository.CreateAsync(
                new CreateManagerTourRecord(
                    Code: code,
                    Name: command.Name.Trim(),
                    ShortDescription: NormalizeOptional(command.ShortDescription),
                    Description: NormalizeOptional(command.Description),
                    Days: command.Days,
                    Nights: command.Nights,
                    AdultPrice: command.AdultPrice,
                    ChildPrice: command.ChildPrice,
                    InfantPrice: command.InfantPrice,
                    MinGuests: command.MinGuests,
                    MaxGuests: command.MaxGuests,
                    TourTypeId: command.TourTypeId.Trim(),
                    DepartmentId: command.DepartmentId.Trim(),
                    CreatedByStaffProfileId: staff.StaffProfileId,
                    CreatedAtUtc: now,
                    CoverImageUrl: NormalizeOptional(command.CoverImageUrl),
                    Images: normalizedImages,
                    Places: normalizedPlaces),
                cancellationToken);

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: accountId,
                    action: ManagerRules.ActionCreateTour,
                    tableName: ManagerRules.TourResourceType,
                    recordId: tourId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["ma_tour"] = code,
                        ["ten_tour"] = command.Name.Trim(),
                        ["ban_id"] = command.DepartmentId.Trim(),
                        ["trang_thai"] = ManagerRules.TourStatusDraft
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.TourResourceType,
                    resourceId: tourId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return (await _tourRepository.GetDetailAsync(tourId, cancellationToken))!;
        }

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public sealed record UpdateManagerTourCommand(
        string TourId,
        string Name,
        string? ShortDescription,
        string? Description,
        int Days,
        int Nights,
        decimal AdultPrice,
        decimal? ChildPrice,
        decimal? InfantPrice,
        int MinGuests,
        int? MaxGuests,
        string TourTypeId,
        string DepartmentId,
        string? CoverImageUrl,
        IReadOnlyList<ManagerTourImageInput> Images,
        IReadOnlyList<ManagerTourPlaceInput> Places,
        string? IpAddress,
        string? CorrelationId);

    public sealed class UpdateManagerTourCommandHandler
    {
        private readonly IManagerTourRepository _tourRepository;
        private readonly IManagerDepartmentRepository _departmentRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateManagerTourCommandHandler(
            IManagerTourRepository tourRepository,
            IManagerDepartmentRepository departmentRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
            _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerTourDetailDto> HandleAsync(
            UpdateManagerTourCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var errors = ManagerTourValidators.ValidateUpdate(
                command.Name, command.ShortDescription, command.Description,
                command.Days, command.Nights, command.AdultPrice, command.ChildPrice, command.InfantPrice,
                command.MinGuests, command.MaxGuests, command.TourTypeId, command.DepartmentId,
                command.CoverImageUrl, command.Images, command.Places);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var existing = await _tourRepository.GetSnapshotAsync(command.TourId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy sản phẩm tour.");
            }

            if (!ManagerRules.CanEditTourContent(existing.Status))
            {
                throw new ConflictAppException(
                    "TOUR_LOCKED_FOR_REVIEW",
                    "Tour đang ở trạng thái CHO_DUYET nên không thể chỉnh sửa. Vui lòng chờ Trưởng ban duyệt hoặc yêu cầu chỉnh sửa.");
            }

            if (!await _departmentRepository.ExistsActiveByIdAsync(command.DepartmentId.Trim(), cancellationToken))
            {
                throw new BadRequestAppException(
                    "DEPARTMENT_INVALID",
                    "Phòng ban phụ trách không tồn tại hoặc đã ngừng hoạt động.");
            }

            if (!await _tourRepository.TourTypeExistsAsync(command.TourTypeId.Trim(), cancellationToken))
            {
                throw new BadRequestAppException("TOUR_TYPE_INVALID", "Loại tour không tồn tại.");
            }

            var places = command.Places ?? [];
            if (places.Count > 0 && !await _tourRepository.AllPlacesExistAsync(
                    places.Select(p => p.PlaceId.Trim()).Distinct(StringComparer.Ordinal).ToList(),
                    cancellationToken))
            {
                throw new BadRequestAppException("PLACE_INVALID", "Một hoặc nhiều địa điểm không tồn tại.");
            }

            var normalizedImages = (command.Images ?? [])
                .Select(i => new ManagerTourImageInput(
                    i.Url.Trim(),
                    NormalizeOptional(i.Title),
                    NormalizeOptional(i.Caption),
                    i.Placement.Trim().ToUpperInvariant(),
                    i.Order))
                .OrderBy(i => i.Order)
                .ToList();

            var normalizedPlaces = places
                .Select(p => new ManagerTourPlaceInput(p.PlaceId.Trim(), p.Order, NormalizeOptional(p.Note)))
                .OrderBy(p => p.Order)
                .ToList();

            var updated = await _tourRepository.UpdateAsync(
                command.TourId,
                new UpdateManagerTourRecord(
                    Name: command.Name.Trim(),
                    ShortDescription: NormalizeOptional(command.ShortDescription),
                    Description: NormalizeOptional(command.Description),
                    Days: command.Days,
                    Nights: command.Nights,
                    AdultPrice: command.AdultPrice,
                    ChildPrice: command.ChildPrice,
                    InfantPrice: command.InfantPrice,
                    MinGuests: command.MinGuests,
                    MaxGuests: command.MaxGuests,
                    TourTypeId: command.TourTypeId.Trim(),
                    DepartmentId: command.DepartmentId.Trim(),
                    CoverImageUrl: NormalizeOptional(command.CoverImageUrl),
                    Images: normalizedImages,
                    Places: normalizedPlaces),
                cancellationToken);

            if (!updated)
            {
                throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy sản phẩm tour.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionUpdateTour,
                    tableName: ManagerRules.TourResourceType,
                    recordId: existing.TourId,
                    oldData: new Dictionary<string, string?>
                    {
                        ["ten_tour"] = existing.Name,
                        ["ban_id"] = existing.DepartmentId,
                        ["trang_thai"] = existing.Status
                    },
                    newData: new Dictionary<string, string?>
                    {
                        ["ten_tour"] = command.Name.Trim(),
                        ["ban_id"] = command.DepartmentId.Trim(),
                        ["trang_thai"] = existing.Status
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.TourResourceType,
                    resourceId: existing.TourId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return (await _tourRepository.GetDetailAsync(existing.TourId, cancellationToken))!;
        }

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public sealed record TransitionManagerTourStatusCommand(
        string TourId,
        string Action,
        string? IpAddress,
        string? CorrelationId,
        string? Reason = null);

    public sealed class TransitionManagerTourStatusCommandHandler
    {
        private readonly IManagerTourRepository _tourRepository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public TransitionManagerTourStatusCommandHandler(
            IManagerTourRepository tourRepository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerTourActionResultDto> HandleAsync(
            TransitionManagerTourStatusCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var existing = await _tourRepository.GetSnapshotAsync(command.TourId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy sản phẩm tour.");
            }

            var (allowed, targetStatus, auditAction, clearRejection, isReviewDecision, message) = command.Action switch
            {
                ManagerRules.ActionSubmitTourForReview => (
                    ManagerRules.CanSubmitTourForReview(existing.Status),
                    ManagerRules.TourStatusPendingReview,
                    ManagerRules.ActionSubmitTourForReview,
                    true,
                    false,
                    "Đã gửi tour lên hàng chờ duyệt của Quản lý tổng / Admin."),
                ManagerRules.ActionApproveTour => (
                    ManagerRules.CanApproveTour(existing.Status),
                    ManagerRules.TourStatusApproved,
                    ManagerRules.ActionApproveTour,
                    true,
                    true,
                    "Đã duyệt sản phẩm tour. Có thể công khai mở bán ngay."),
                ManagerRules.ActionRejectTour => (
                    ManagerRules.CanRejectTour(existing.Status),
                    ManagerRules.TourStatusRejected,
                    ManagerRules.ActionRejectTour,
                    false,
                    true,
                    "Đã từ chối và yêu cầu chỉnh sửa sản phẩm tour."),
                ManagerRules.ActionPublishTour => (
                    ManagerRules.CanPublishTour(existing.Status),
                    ManagerRules.TourStatusPublished,
                    ManagerRules.ActionPublishTour,
                    false,
                    false,
                    "Đã công khai tour lên kênh Khách hàng."),
                ManagerRules.ActionDiscontinueTour => (
                    ManagerRules.CanDiscontinueTour(existing.Status),
                    ManagerRules.TourStatusDiscontinued,
                    ManagerRules.ActionDiscontinueTour,
                    false,
                    false,
                    "Đã ngừng bán sản phẩm tour."),
                ManagerRules.ActionReturnTourToDraft => (
                    ManagerRules.CanReturnTourToDraft(existing.Status),
                    ManagerRules.TourStatusDraft,
                    ManagerRules.ActionReturnTourToDraft,
                    false,
                    false,
                    "Đã đưa tour về trạng thái Nháp để chỉnh sửa."),
                _ => throw new BadRequestAppException("INVALID_TOUR_ACTION", "Thao tác trạng thái tour không hợp lệ.")
            };

            string? normalizedReason = null;
            if (string.Equals(command.Action, ManagerRules.ActionRejectTour, StringComparison.Ordinal))
            {
                normalizedReason = string.IsNullOrWhiteSpace(command.Reason) ? null : command.Reason.Trim();
                if (string.IsNullOrWhiteSpace(normalizedReason) || normalizedReason.Length < 10 || normalizedReason.Length > 1000)
                {
                    throw new ValidationAppException(new Dictionary<string, string[]>
                    {
                        ["reason"] = ["Lý do từ chối / yêu cầu chỉnh sửa phải có độ dài từ 10 đến 1000 ký tự."]
                    });
                }
            }

            if (!allowed)
            {
                throw new ConflictAppException(
                    "INVALID_TOUR_STATE_TRANSITION",
                    $"Không thể thực hiện thao tác khi tour đang ở trạng thái {existing.Status}.");
            }

            var now = _dateTimeProvider.UtcNow;
            var transitioned = await _tourRepository.TryTransitionStatusAsync(
                existing.TourId,
                existing.Status,
                targetStatus,
                clearRejection,
                cancellationToken,
                rejectionReason: normalizedReason,
                reviewedAtUtc: isReviewDecision ? now : null);

            if (!transitioned)
            {
                throw new ConflictAppException(
                    "TOUR_STATE_CONFLICT",
                    "Trạng thái tour đã thay đổi bởi người dùng khác. Vui lòng tải lại.");
            }

            var newData = new Dictionary<string, string?> { ["trang_thai"] = targetStatus };
            if (!string.IsNullOrWhiteSpace(normalizedReason))
            {
                newData["ly_do_tu_choi"] = normalizedReason;
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: auditAction,
                    tableName: ManagerRules.TourResourceType,
                    recordId: existing.TourId,
                    oldData: new Dictionary<string, string?> { ["trang_thai"] = existing.Status },
                    newData: newData,
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.TourResourceType,
                    resourceId: existing.TourId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return new ManagerTourActionResultDto(
                TourId: existing.TourId,
                Code: existing.Code,
                PreviousStatus: existing.Status,
                Status: targetStatus,
                OccurredAtUtc: now,
                Message: message);
        }
    }
