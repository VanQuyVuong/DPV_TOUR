using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.Queries;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;
using DPV.Infrastructure.Storage;

namespace DPV_BACKEND.Extensions;

public static class CustomerServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<GetPublicToursQueryHandler>();
        services.AddScoped<GetPublicTourDetailQueryHandler>();
        services.AddScoped<GetPublicTourDeparturesQueryHandler>();
        services.AddScoped<GetPublicDeparturesQueryHandler>();
        services.AddScoped<GetPublicDepartureDetailQueryHandler>();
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
        services.AddScoped<GetBookingCancellationPreviewQueryHandler>();
        services.AddScoped<CancelMyBookingCommandHandler>();
        services.AddSingleton<ITourMediaStorageService>(sp =>
        {
            var env = sp.GetRequiredService<IWebHostEnvironment>();
            var webRoot = string.IsNullOrWhiteSpace(env.WebRootPath)
                ? Path.Combine(env.ContentRootPath, "wwwroot")
                : env.WebRootPath;
            return new LocalTourMediaStorageService(webRoot);
        });

        return services;
    }
}
