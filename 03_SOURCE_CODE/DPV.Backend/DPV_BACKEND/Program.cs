using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.Queries;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Users.Commands;
using DPV.Application.Features.Users.Queries;
using DPV.Infrastructure.DependencyInjection;
using DPV_BACKEND.Extensions;
using DPV_BACKEND.Middleware;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace DPV_BACKEND
{
    public class Program
    {
        public static async Task<int> Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info.Title = "DPV TOUR — Authentication API";
                    document.Info.Version = "v1";
                    document.Info.Description =
                        "API xác thực Email OTP, đăng nhập JWT và phân quyền theo 5 vai trò chính thức của DPV TOUR.";

                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Nhập JWT Access Token nhận từ POST /api/v1/auth/login (Scalar tự động thêm tiền tố Bearer)."
                    };

                    return Task.CompletedTask;
                });
            });

            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddAuthServices(builder.Configuration);
            builder.Services.AddAdminUserServices();
            builder.Services.AddDepartmentHeadServices();
            builder.Services.AddGuideServices();
            builder.Services.AddScoped<GetPublicToursQueryHandler>();
            builder.Services.AddScoped<GetPublicTourDetailQueryHandler>();
            builder.Services.AddScoped<GetPublicTourDeparturesQueryHandler>();
            builder.Services.AddScoped<GetMyProfileQueryHandler>();
            builder.Services.AddScoped<UpdateMyProfileCommandHandler>();
            builder.Services.AddScoped<CreateBookingCommandHandler>();
            builder.Services.AddScoped<GetMyBookingsQueryHandler>();
            builder.Services.AddScoped<GetMyBookingDetailQueryHandler>();

            var app = builder.Build();

            if (IdentitySeedCliRunner.HasSeedCommand(args))
            {
                return await IdentitySeedCliRunner.RunAsync(app, args);
            }

            app.UseMiddleware<GlobalExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options.Title = "DPV TOUR — Authentication API";
                    options.Theme = ScalarTheme.Default;
                    options.AddPreferredSecuritySchemes("Bearer");
                });
            }
            else
            {
                app.UseHttpsRedirection();
            }

            app.UseCors(AuthServiceCollectionExtensions.FrontendCorsPolicy);
            app.UseMiddleware<OtpEmailPartitionMiddleware>();
            app.UseRateLimiter();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
            return 0;
        }
    }
}
