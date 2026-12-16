using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Validators;

namespace DPV.Application.Features.Reports.Queries;

public sealed record GetAuditLogDetailQuery(string AuditLogId);

public sealed class GetAuditLogDetailQueryHandler
{
    private readonly IAdminAuditLogQueryRepository _auditLogQueryRepository;

    public GetAuditLogDetailQueryHandler(IAdminAuditLogQueryRepository auditLogQueryRepository)
    {
        _auditLogQueryRepository = auditLogQueryRepository ?? throw new ArgumentNullException(nameof(auditLogQueryRepository));
    }

    public async Task<AdminAuditLogDetailDto> HandleAsync(
        GetAuditLogDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var auditLogId = AdminAuditLogValidators.ValidateAuditLogId(query.AuditLogId);
        var detail = await _auditLogQueryRepository.GetAuditLogDetailByIdAsync(auditLogId, cancellationToken);
        if (detail is null)
        {
            throw new NotFoundAppException("AUDIT_LOG_NOT_FOUND", "Không tìm thấy bản ghi nhật ký hệ thống.");
        }

        // Defense-in-depth sanitization of old/new data payloads.
        return detail with
        {
            OldData = AdminAuditLogValidators.SanitizeAuditPayload(detail.OldData),
            NewData = AdminAuditLogValidators.SanitizeAuditPayload(detail.NewData)
        };
    }
}
