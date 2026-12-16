using DPV.Application.Common.Models;
using DPV.Application.Features.Guides.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface IGuideScheduleRepository
{
    Task<GuideStaffProfileSummaryDto?> GetGuideProfileByAccountIdAsync(
        string accountId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<GuideAssignedDepartureItemDto>> GetAssignedDeparturesAsync(
        GuideScheduleQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<GuideDepartureDetailLookupResult> GetAssignedDepartureDetailAsync(
        string departureId,
        string staffProfileId,
        CancellationToken cancellationToken = default);

    Task<GuideDeparturePassengersLookupResult> GetAssignedDeparturePassengersAsync(
        GuidePassengerQueryCriteria criteria,
        CancellationToken cancellationToken = default);
}
