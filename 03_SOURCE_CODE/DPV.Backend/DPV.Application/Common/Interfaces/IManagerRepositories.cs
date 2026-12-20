using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface IManagerStaffResolver
{
    Task<ManagerStaffContextDto?> GetActiveStaffByAccountIdAsync(
        string accountId,
        CancellationToken cancellationToken = default);
}

public interface IManagerLookupRepository
{
    Task<ManagerLookupsDto> GetLookupsAsync(CancellationToken cancellationToken = default);

    Task<ManagerDashboardDto> GetDashboardAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default);
}

public interface IManagerDepartmentRepository
{
    Task<PagedResult<ManagerDepartmentSummaryDto>> GetPagedAsync(
        ManagerDepartmentQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartmentDetailDto?> GetDetailAsync(
        string departmentId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<bool> ExistsActiveByIdAsync(string departmentId, CancellationToken cancellationToken = default);

    Task<ManagerDepartmentSummaryDto> CreateAsync(
        CreateManagerDepartmentRecord record,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartmentSummaryDto?> UpdateAsync(
        string departmentId,
        UpdateManagerDepartmentRecord record,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartmentSummaryDto?> UpdateStatusAsync(
        string departmentId,
        string targetStatus,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartmentAssignmentResult> AssignStaffAsync(
        AssignDepartmentStaffRecord record,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartmentAssignmentDto?> EndAssignmentAsync(
        string departmentId,
        string assignmentId,
        DateTime endedAtUtc,
        CancellationToken cancellationToken = default);
}

public interface IManagerTourRepository
{
    Task<PagedResult<ManagerTourSummaryDto>> GetPagedAsync(
        ManagerTourQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<ManagerTourDetailDto?> GetDetailAsync(
        string tourId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<bool> TourTypeExistsAsync(string tourTypeId, CancellationToken cancellationToken = default);

    Task<bool> AllPlacesExistAsync(IReadOnlyList<string> placeIds, CancellationToken cancellationToken = default);

    Task<ManagerTourSnapshotDto?> GetSnapshotAsync(
        string tourId,
        CancellationToken cancellationToken = default);

    Task<string> CreateAsync(
        CreateManagerTourRecord record,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        string tourId,
        UpdateManagerTourRecord record,
        CancellationToken cancellationToken = default);

    Task<bool> TryTransitionStatusAsync(
        string tourId,
        string expectedStatus,
        string targetStatus,
        bool clearRejectionReason,
        CancellationToken cancellationToken = default,
        string? rejectionReason = null,
        DateTime? reviewedAtUtc = null);
}

public interface IManagerDepartureRepository
{
    Task<PagedResult<ManagerDepartureSummaryDto>> GetPagedAsync(
        ManagerDepartureQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartureDetailDto?> GetDetailAsync(
        string departureId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<ManagerDepartureSnapshotDto?> GetSnapshotAsync(
        string departureId,
        CancellationToken cancellationToken = default);

    Task<string> CreateAsync(
        CreateManagerDepartureRecord record,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(
        string departureId,
        UpdateManagerDepartureRecord record,
        CancellationToken cancellationToken = default);

    Task<bool> TryTransitionStatusAsync(
        string departureId,
        string expectedStatus,
        string targetStatus,
        CancellationToken cancellationToken = default);

    Task<bool> ReplaceItineraryAsync(
        string departureId,
        IReadOnlyList<ManagerItineraryItemInput> items,
        CancellationToken cancellationToken = default);

    Task<ManagerGuideAssignmentResult> AssignGuideAsync(
        AssignDepartureGuideRecord record,
        CancellationToken cancellationToken = default);

    Task<ManagerDepartureGuideAssignmentDto?> CancelGuideAssignmentAsync(
        string departureId,
        string assignmentId,
        CancellationToken cancellationToken = default);
}
