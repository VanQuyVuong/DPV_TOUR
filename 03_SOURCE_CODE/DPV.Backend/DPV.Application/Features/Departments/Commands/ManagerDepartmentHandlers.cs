using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Departments.Validators;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Departments.Commands;

    public sealed record CreateManagerDepartmentCommand(
        string Code,
        string Name,
        string? Description,
        string? DomainArea,
        string? IpAddress,
        string? CorrelationId);

    public sealed class CreateManagerDepartmentCommandHandler
    {
        private readonly IManagerDepartmentRepository _repository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public CreateManagerDepartmentCommandHandler(
            IManagerDepartmentRepository repository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartmentSummaryDto> HandleAsync(
            CreateManagerDepartmentCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            var errors = ManagerDepartmentValidators.ValidateCreate(
                command.Code, command.Name, command.Description, command.DomainArea);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var code = command.Code.Trim().ToUpperInvariant();
            if (await _repository.ExistsByCodeAsync(code, cancellationToken))
            {
                throw new ConflictAppException(
                    "DEPARTMENT_CODE_EXISTS",
                    $"Mã phòng ban '{code}' đã tồn tại.");
            }

            var now = _dateTimeProvider.UtcNow;
            var created = await _repository.CreateAsync(
                new CreateManagerDepartmentRecord(
                    Code: code,
                    Name: command.Name.Trim(),
                    Description: NormalizeOptional(command.Description),
                    DomainArea: NormalizeOptional(command.DomainArea),
                    CreatedAtUtc: now),
                cancellationToken);

            await WriteAuditAsync(
                ManagerRules.ActionCreateDepartment,
                created.DepartmentId,
                oldData: null,
                newData: new Dictionary<string, string?>
                {
                    ["ma_ban"] = created.Code,
                    ["ten_ban"] = created.Name,
                    ["trang_thai"] = created.Status
                },
                command.IpAddress,
                command.CorrelationId,
                now,
                cancellationToken);

            return created;
        }

        private async Task WriteAuditAsync(
            string action,
            string departmentId,
            IReadOnlyDictionary<string, string?>? oldData,
            IReadOnlyDictionary<string, string?>? newData,
            string? ipAddress,
            string? correlationId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: action,
                    tableName: ManagerRules.DepartmentResourceType,
                    recordId: departmentId,
                    oldData: oldData,
                    newData: newData,
                    ipAddress: ipAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.DepartmentResourceType,
                    resourceId: departmentId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: correlationId),
                cancellationToken);
        }

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public sealed record UpdateManagerDepartmentCommand(
        string DepartmentId,
        string Name,
        string? Description,
        string? DomainArea,
        string? IpAddress,
        string? CorrelationId);

    public sealed class UpdateManagerDepartmentCommandHandler
    {
        private readonly IManagerDepartmentRepository _repository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateManagerDepartmentCommandHandler(
            IManagerDepartmentRepository repository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartmentSummaryDto> HandleAsync(
            UpdateManagerDepartmentCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            var errors = ManagerDepartmentValidators.ValidateUpdate(
                command.Name, command.Description, command.DomainArea);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var existing = await _repository.GetDetailAsync(command.DepartmentId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban.");
            }

            var updated = await _repository.UpdateAsync(
                command.DepartmentId,
                new UpdateManagerDepartmentRecord(
                    Name: command.Name.Trim(),
                    Description: string.IsNullOrWhiteSpace(command.Description) ? null : command.Description.Trim(),
                    DomainArea: string.IsNullOrWhiteSpace(command.DomainArea) ? null : command.DomainArea.Trim()),
                cancellationToken);

            if (updated is null)
            {
                throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionUpdateDepartment,
                    tableName: ManagerRules.DepartmentResourceType,
                    recordId: updated.DepartmentId,
                    oldData: new Dictionary<string, string?>
                    {
                        ["ten_ban"] = existing.Name,
                        ["linh_vuc_phu_trach"] = existing.DomainArea
                    },
                    newData: new Dictionary<string, string?>
                    {
                        ["ten_ban"] = updated.Name,
                        ["linh_vuc_phu_trach"] = updated.DomainArea
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.DepartmentResourceType,
                    resourceId: updated.DepartmentId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return updated;
        }
    }

    public sealed record UpdateManagerDepartmentStatusCommand(
        string DepartmentId,
        string Status,
        string? IpAddress,
        string? CorrelationId);

    public sealed class UpdateManagerDepartmentStatusCommandHandler
    {
        private readonly IManagerDepartmentRepository _repository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateManagerDepartmentStatusCommandHandler(
            IManagerDepartmentRepository repository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartmentSummaryDto> HandleAsync(
            UpdateManagerDepartmentStatusCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            var errors = ManagerDepartmentValidators.ValidateStatus(command.Status);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var targetStatus = command.Status.Trim().ToUpperInvariant();
            var existing = await _repository.GetDetailAsync(command.DepartmentId, cancellationToken);
            if (existing is null)
            {
                throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban.");
            }

            var updated = await _repository.UpdateStatusAsync(command.DepartmentId, targetStatus, cancellationToken);
            if (updated is null)
            {
                throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionUpdateDepartmentStatus,
                    tableName: ManagerRules.DepartmentResourceType,
                    recordId: updated.DepartmentId,
                    oldData: new Dictionary<string, string?> { ["trang_thai"] = existing.Status },
                    newData: new Dictionary<string, string?> { ["trang_thai"] = updated.Status },
                    ipAddress: command.IpAddress,
                    createdAtUtc: _dateTimeProvider.UtcNow,
                    resourceType: ManagerRules.DepartmentResourceType,
                    resourceId: updated.DepartmentId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return updated;
        }
    }

    public sealed record AssignDepartmentStaffCommand(
        string DepartmentId,
        string StaffProfileId,
        string Position,
        string? Note,
        string? IpAddress,
        string? CorrelationId);

    public sealed class AssignDepartmentStaffCommandHandler
    {
        private readonly IManagerDepartmentRepository _repository;
        private readonly IManagerStaffResolver _staffResolver;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public AssignDepartmentStaffCommandHandler(
            IManagerDepartmentRepository repository,
            IManagerStaffResolver staffResolver,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _staffResolver = staffResolver ?? throw new ArgumentNullException(nameof(staffResolver));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartmentAssignmentDto> HandleAsync(
            AssignDepartmentStaffCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            var errors = ManagerDepartmentValidators.ValidateAssignStaff(
                command.StaffProfileId, command.Position, command.Note);
            if (errors.Count > 0)
            {
                throw new ValidationAppException(errors);
            }

            var accountId = _currentUserService.AccountId;
            var actorStaff = !string.IsNullOrWhiteSpace(accountId)
                ? await _staffResolver.GetActiveStaffByAccountIdAsync(accountId, cancellationToken)
                : null;

            var now = _dateTimeProvider.UtcNow;
            var position = command.Position.Trim().ToUpperInvariant();
            var result = await _repository.AssignStaffAsync(
                new AssignDepartmentStaffRecord(
                    DepartmentId: command.DepartmentId.Trim(),
                    StaffProfileId: command.StaffProfileId.Trim(),
                    Position: position,
                    StartDateUtc: now,
                    AssignedByStaffProfileId: actorStaff?.StaffProfileId,
                    Note: string.IsNullOrWhiteSpace(command.Note) ? null : command.Note.Trim()),
                cancellationToken);

            switch (result.Outcome)
            {
                case ManagerAssignmentOutcome.DepartmentNotFound:
                    throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban.");
                case ManagerAssignmentOutcome.StaffNotFound:
                    throw new NotFoundAppException("STAFF_PROFILE_NOT_FOUND", "Không tìm thấy hồ sơ nhân sự đang hoạt động.");
                case ManagerAssignmentOutcome.LeaderAlreadyAssigned:
                    throw new ConflictAppException(
                        "DEPARTMENT_LEADER_EXISTS",
                        "Phòng ban này đã có một Trưởng ban đang phụ trách. Vui lòng kết thúc phân công cũ trước.");
                case ManagerAssignmentOutcome.StaffAlreadyAssigned:
                case ManagerAssignmentOutcome.DuplicateConflict:
                    throw new ConflictAppException(
                        "STAFF_ALREADY_ASSIGNED",
                        "Nhân sự này đã được phân công đang hoạt động trong phòng ban.");
            }

            var assignment = result.Assignment!;
            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: accountId,
                    action: ManagerRules.ActionAssignDepartmentStaff,
                    tableName: ManagerRules.DepartmentResourceType,
                    recordId: command.DepartmentId,
                    oldData: null,
                    newData: new Dictionary<string, string?>
                    {
                        ["nhan_su_id"] = assignment.StaffProfileId,
                        ["vi_tri_trong_ban"] = assignment.Position,
                        ["trang_thai"] = assignment.Status
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.DepartmentResourceType,
                    resourceId: command.DepartmentId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return assignment;
        }
    }

    public sealed record EndDepartmentAssignmentCommand(
        string DepartmentId,
        string AssignmentId,
        string? IpAddress,
        string? CorrelationId);

    public sealed class EndDepartmentAssignmentCommandHandler
    {
        private readonly IManagerDepartmentRepository _repository;
        private readonly ISystemAuditLogRepository _auditLogRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public EndDepartmentAssignmentCommandHandler(
            IManagerDepartmentRepository repository,
            ISystemAuditLogRepository auditLogRepository,
            ICurrentUserService currentUserService,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
            _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
            _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
        }

        public async Task<ManagerDepartmentAssignmentDto> HandleAsync(
            EndDepartmentAssignmentCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            var now = _dateTimeProvider.UtcNow;
            var ended = await _repository.EndAssignmentAsync(
                command.DepartmentId, command.AssignmentId, now, cancellationToken);

            if (ended is null)
            {
                throw new NotFoundAppException(
                    "ASSIGNMENT_NOT_FOUND",
                    "Không tìm thấy phân công đang hoạt động trong phòng ban này.");
            }

            await _auditLogRepository.CreateAsync(
                new SystemAuditLog(
                    id: _auditLogRepository.GenerateId(),
                    actorAccountId: _currentUserService.AccountId,
                    action: ManagerRules.ActionEndDepartmentAssignment,
                    tableName: ManagerRules.DepartmentResourceType,
                    recordId: command.DepartmentId,
                    oldData: new Dictionary<string, string?> { ["trang_thai"] = ManagerRules.DepartmentAssignmentActive },
                    newData: new Dictionary<string, string?>
                    {
                        ["nhan_su_id"] = ended.StaffProfileId,
                        ["vi_tri_trong_ban"] = ended.Position,
                        ["trang_thai"] = ended.Status
                    },
                    ipAddress: command.IpAddress,
                    createdAtUtc: now,
                    resourceType: ManagerRules.DepartmentResourceType,
                    resourceId: command.DepartmentId,
                    result: SystemAuditLog.ResultSuccess,
                    correlationId: command.CorrelationId),
                cancellationToken);

            return ended;
        }
    }
