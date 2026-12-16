using DPV.Application.Features.Departments.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface IDepartmentHeadScopeRepository
{
    Task<DepartmentHeadScopeDto?> GetActiveScopeByAccountIdAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);
}
