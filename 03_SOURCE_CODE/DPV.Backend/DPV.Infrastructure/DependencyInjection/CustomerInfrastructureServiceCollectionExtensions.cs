using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DPV.Infrastructure.DependencyInjection;

public static class CustomerInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerInfrastructureServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<ITourRepository, TourRepository>();
        services.AddScoped<IDepartureRepository, DepartureRepository>();
        services.AddScoped<IPublicDepartureReadRepository, PublicDepartureReadRepository>();
        services.AddScoped<ICustomerProfileRepository, CustomerProfileRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBookingCancellationRepository, BookingCancellationRepository>();
        services.AddScoped<ICustomerWishlistRepository, CustomerWishlistRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        return services;
    }
}
