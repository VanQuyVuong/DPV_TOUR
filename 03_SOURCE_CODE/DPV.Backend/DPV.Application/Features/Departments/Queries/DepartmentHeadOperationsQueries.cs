using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.Validators;

namespace DPV.Application.Features.Departments.Queries;

public sealed class GetDepartmentHeadAnalyticsQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly IDepartmentHeadOperationsRepository _operationsRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetDepartmentHeadAnalyticsQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        IDepartmentHeadOperationsRepository operationsRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<DepartmentHeadAnalyticsDto> HandleAsync(CancellationToken cancellationToken = default)
    {
        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        return await _operationsRepository.GetAnalyticsAsync(
            scope.DepartmentIds,
            _dateTimeProvider.UtcNow,
            cancellationToken);
    }
}

public sealed class GetDepartmentDeparturePassengersQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly IDepartmentHeadOperationsRepository _operationsRepository;

    public GetDepartmentDeparturePassengersQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        IDepartmentHeadOperationsRepository operationsRepository)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
    }

    public async Task<DepartmentDeparturePassengersDetailDto> HandleAsync(
        string departureId,
        CancellationToken cancellationToken = default)
    {
        var normalizedId = TourReviewValidators.ValidateObjectId(departureId, "departureId");
        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);

        var detail = await _operationsRepository.GetDeparturePassengersInScopeAsync(
            normalizedId,
            scope.DepartmentIds,
            cancellationToken);

        if (detail is null)
        {
            throw new NotFoundAppException(
                "DEPARTURE_NOT_FOUND",
                "Không tìm thấy đợt khởi hành trong phạm vi phòng ban được phân công.");
        }

        return detail;
    }
}

public sealed class GetDepartmentTeamQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly IDepartmentHeadOperationsRepository _operationsRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetDepartmentTeamQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        IDepartmentHeadOperationsRepository operationsRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<IReadOnlyList<DepartmentTeamMemberDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        return await _operationsRepository.GetDepartmentTeamAsync(
            scope.DepartmentIds,
            _dateTimeProvider.UtcNow,
            cancellationToken);
    }
}

public sealed class GetDepartmentHeadLookupsQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly IDepartmentHeadOperationsRepository _operationsRepository;

    public GetDepartmentHeadLookupsQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        IDepartmentHeadOperationsRepository operationsRepository)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _operationsRepository = operationsRepository ?? throw new ArgumentNullException(nameof(operationsRepository));
    }

    public async Task<DepartmentHeadLookupsDto> HandleAsync(CancellationToken cancellationToken = default)
    {
        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        return await _operationsRepository.GetLookupsAsync(scope.Departments, cancellationToken);
    }
}
