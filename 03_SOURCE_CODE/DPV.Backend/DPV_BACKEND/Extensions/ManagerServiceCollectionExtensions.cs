using DPV.Application.Features.Departures.Commands;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Departments.Commands;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.Queries;
using DPV.Infrastructure.DependencyInjection;

namespace DPV_BACKEND.Extensions;

public static class ManagerServiceCollectionExtensions
{
    public static IServiceCollection AddManagerServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddManagerInfrastructureServices();

        // Dashboard & Lookups
        services.AddScoped<GetManagerDashboardQueryHandler>();
        services.AddScoped<GetManagerLookupsQueryHandler>();

        // MGR-01: Departments & Assignments
        services.AddScoped<GetManagerDepartmentsQueryHandler>();
        services.AddScoped<GetManagerDepartmentDetailQueryHandler>();
        services.AddScoped<CreateManagerDepartmentCommandHandler>();
        services.AddScoped<UpdateManagerDepartmentCommandHandler>();
        services.AddScoped<UpdateManagerDepartmentStatusCommandHandler>();
        services.AddScoped<AssignDepartmentStaffCommandHandler>();
        services.AddScoped<EndDepartmentAssignmentCommandHandler>();

        // MGR-02: Tours
        services.AddScoped<GetManagerToursQueryHandler>();
        services.AddScoped<GetManagerTourDetailQueryHandler>();
        services.AddScoped<CreateManagerTourCommandHandler>();
        services.AddScoped<UpdateManagerTourCommandHandler>();
        services.AddScoped<TransitionManagerTourStatusCommandHandler>();

        // MGR-03: Departures, Itineraries & Guide Assignments
        services.AddScoped<GetManagerDeparturesQueryHandler>();
        services.AddScoped<GetManagerDepartureDetailQueryHandler>();
        services.AddScoped<CreateManagerDepartureCommandHandler>();
        services.AddScoped<UpdateManagerDepartureCommandHandler>();
        services.AddScoped<UpdateManagerDepartureStatusCommandHandler>();
        services.AddScoped<SaveDepartureItineraryCommandHandler>();
        services.AddScoped<AssignDepartureGuideCommandHandler>();
        services.AddScoped<CancelDepartureGuideCommandHandler>();

        return services;
    }
}
