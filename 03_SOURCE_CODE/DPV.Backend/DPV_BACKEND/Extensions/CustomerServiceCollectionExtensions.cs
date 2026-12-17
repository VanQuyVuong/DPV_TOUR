using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.Queries;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;

namespace DPV_BACKEND.Extensions;

public static class CustomerServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<GetPublicToursQueryHandler>();
        services.AddScoped<GetPublicTourDetailQueryHandler>();
        services.AddScoped<GetPublicTourDeparturesQueryHandler>();
        services.AddScoped<GetMyWishlistQueryHandler>();
        services.AddScoped<AddToWishlistCommandHandler>();
        services.AddScoped<RemoveFromWishlistCommandHandler>();
        services.AddScoped<GetMyProfileQueryHandler>();
        services.AddScoped<UpdateMyProfileCommandHandler>();
        services.AddScoped<CreateBookingCommandHandler>();
        services.AddScoped<GetMyBookingsQueryHandler>();
        services.AddScoped<GetMyBookingDetailQueryHandler>();
        services.AddScoped<SimulateBookingPaymentCommandHandler>();
        services.AddScoped<GetBookingInvoiceQueryHandler>();

        return services;
    }
}
