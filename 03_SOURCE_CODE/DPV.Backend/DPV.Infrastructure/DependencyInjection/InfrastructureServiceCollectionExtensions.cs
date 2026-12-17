using System.Text;
using DPV.Application.Common.Interfaces;
using DPV.Infrastructure.Email;
using DPV.Infrastructure.Persistence.MongoDB.Configuration;
using DPV.Infrastructure.Persistence.MongoDB.Repositories;
using DPV.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace DPV.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var mongoOptions = new MongoDbOptions();
        configuration.GetSection(MongoDbOptions.SectionName).Bind(mongoOptions);

        if (string.IsNullOrWhiteSpace(mongoOptions.ConnectionString))
        {
            throw new InvalidOperationException("Thiếu cấu hình 'MongoDb:ConnectionString'.");
        }

        if (string.IsNullOrWhiteSpace(mongoOptions.DatabaseName))
        {
            throw new InvalidOperationException("Thiếu cấu hình 'MongoDb:DatabaseName'.");
        }

        services.AddSingleton(mongoOptions);
        services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoOptions.ConnectionString));
        services.AddSingleton<MongoDbContext>();

        var jwtOptions = new JwtOptions();
        configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);

        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey) ||
            Encoding.UTF8.GetByteCount(jwtOptions.SecretKey) < 32)
        {
            throw new InvalidOperationException("Thiếu hoặc không hợp lệ cấu hình 'Jwt:SecretKey' (tối thiểu 32 byte).");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
        {
            throw new InvalidOperationException("Thiếu cấu hình 'Jwt:Issuer'.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
        {
            throw new InvalidOperationException("Thiếu cấu hình 'Jwt:Audience'.");
        }

        var otpOptions = new OtpOptions();
        configuration.GetSection(OtpOptions.SectionName).Bind(otpOptions);

        if (string.IsNullOrWhiteSpace(otpOptions.SecretKey) ||
            Encoding.UTF8.GetByteCount(otpOptions.SecretKey) < 32)
        {
            throw new InvalidOperationException("Thiếu hoặc không hợp lệ cấu hình 'Otp:SecretKey' (tối thiểu 32 byte).");
        }

        var smtpOptions = new SmtpOptions();
        configuration.GetSection(SmtpOptions.SectionName).Bind(smtpOptions);

        services.AddSingleton(jwtOptions);
        services.AddSingleton(otpOptions);
        services.AddSingleton(smtpOptions);
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPasswordHasher, MicrosoftPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<IOtpService, SecureOtpService>();
        services.AddScoped<IEmailService, MailKitEmailService>();
        services.AddScoped<ITransactionUnitOfWork, MongoTransactionUnitOfWork>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPendingRegistrationRepository, PendingRegistrationRepository>();
        services.AddScoped<IAdminAccountRepository, AdminAccountRepository>();
        services.AddScoped<ISystemAuditLogRepository, SystemAuditLogRepository>();
        services.AddScoped<ITourRepository, TourRepository>();
        services.AddScoped<IDepartureRepository, DepartureRepository>();
        services.AddScoped<ICustomerProfileRepository, CustomerProfileRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        return services;
    }
}
