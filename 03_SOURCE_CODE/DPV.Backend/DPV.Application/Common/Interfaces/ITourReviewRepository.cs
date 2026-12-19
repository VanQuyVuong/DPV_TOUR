using DPV.Application.Common.Models;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Common.Interfaces;

public interface ITourReviewRepository
{
    Task<DepartmentHeadDashboardDataDto> GetDashboardDataAsync(
        IReadOnlyList<string> departmentIds,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task<PagedResult<TourReviewSummaryDto>> GetPagedToursAsync(
        DepartmentTourQueryCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<TourReviewDetailDto?> GetTourDetailInScopeAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default);

    Task<TourReviewDetailDto?> GetAdminTourDetailAsync(
        string tourId,
        CancellationToken cancellationToken = default);

    Task<bool> TryUpdateAdminTourReviewStatusAsync(
        string tourId,
        string expectedCurrentStatus,
        string targetStatus,
        string? reviewerStaffProfileId,
        DateTime reviewedAtUtc,
        string? rejectionReason,
        CancellationToken cancellationToken = default);

    Task<TourReviewActionTargetDto?> GetTourForReviewActionAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        CancellationToken cancellationToken = default);

    Task<bool> TryUpdateTourReviewStatusAsync(
        string tourId,
        IReadOnlyList<string> departmentIds,
        string expectedCurrentStatus,
        string targetStatus,
        string reviewerStaffProfileId,
        DateTime reviewedAtUtc,
        string? rejectionReason,
        CancellationToken cancellationToken = default);
}
