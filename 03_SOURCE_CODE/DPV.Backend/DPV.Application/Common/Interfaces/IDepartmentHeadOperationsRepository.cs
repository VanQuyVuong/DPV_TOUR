using DPV.Application.Features.Departments.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface IDepartmentHeadOperationsRepository
{
    Task<DepartmentHeadAnalyticsDto> GetAnalyticsAsync(
        IReadOnlyList<string> departmentIds,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<DepartmentDeparturePassengersDetailDto?> GetDeparturePassengersInScopeAsync(
        string departureId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DepartmentTeamMemberDto>> GetDepartmentTeamAsync(
        IReadOnlyList<string> departmentIds,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<DepartmentHeadLookupsDto> GetLookupsAsync(
        IReadOnlyList<AssignedDepartmentDto> departments,
        CancellationToken cancellationToken = default);

    Task<DepartmentProposalPersistenceResult> CreateProposalAsync(
        CreateDepartmentProposalRecord record,
        CancellationToken cancellationToken = default);
}
