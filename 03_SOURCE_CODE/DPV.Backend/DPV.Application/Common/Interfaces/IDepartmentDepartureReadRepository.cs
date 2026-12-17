using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface IDepartmentDepartureReadRepository
{
    Task<bool> IsTourInScopeAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default);

    Task<PagedResult<DepartmentDepartureSummaryDto>> GetPagedDeparturesAsync(
        DepartmentDepartureQueryCriteria criteria,
        CancellationToken cancellationToken = default);
}
