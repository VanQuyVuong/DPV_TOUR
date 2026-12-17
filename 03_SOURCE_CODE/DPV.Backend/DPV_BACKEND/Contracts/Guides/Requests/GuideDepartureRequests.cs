using DPV.Application.Features.Guides.Validators;
using DPV.Domain.Common;

namespace DPV_BACKEND.Contracts.Guides.Requests;

public sealed record GetGuideDeparturesRequest(
    string? Scope = GuideScheduleRules.ScopeActiveUpcoming,
    string? DepartureStatus = null,
    string? GuideRole = null,
    string? Search = null,
    DateTime? FromDateUtc = null,
    DateTime? ToDateUtc = null,
    int Page = GuideQueryValidators.DefaultSchedulePage,
    int PageSize = GuideQueryValidators.DefaultSchedulePageSize);

public sealed record GetGuidePassengersRequest(
    string? Search = null,
    string? PassengerType = null,
    int Page = GuideQueryValidators.DefaultPassengersPage,
    int PageSize = GuideQueryValidators.DefaultPassengersPageSize);
