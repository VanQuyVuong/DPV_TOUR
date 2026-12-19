using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Entities;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Bson;

namespace DPV.IntegrationTests.Api;

public sealed class PublicDeparturesAndMediaEndpointsTests
    : IClassFixture<CustomerEndpointsTests.CustomerApiFactory>, IDisposable
{
    private static readonly byte[] ValidPngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52
    ];

    private readonly CustomerEndpointsTests.CustomerApiFactory _baseFactory;
    private readonly Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<DPV_BACKEND.Program> _factory;
    private readonly string _tempWebRoot = Path.Combine(Path.GetTempPath(), $"dpv_api_media_{Guid.NewGuid():N}");

    public PublicDeparturesAndMediaEndpointsTests(CustomerEndpointsTests.CustomerApiFactory baseFactory)
    {
        _baseFactory = baseFactory;
        _factory = baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IPublicDepartureReadRepository>();
                services.RemoveAll<ITourMediaStorageService>();
                services.AddSingleton<IPublicDepartureReadRepository, StubPublicDepartureRepo>();
                services.AddSingleton<ITourMediaStorageService>(_ =>
                    new DPV.Infrastructure.Storage.LocalTourMediaStorageService(_tempWebRoot));
            });
        });
    }

    public void Dispose()
    {
        _factory.Dispose();
        if (Directory.Exists(_tempWebRoot))
        {
            try { Directory.Delete(_tempWebRoot, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task PublicDepartures_ReturnsIndividualDepartureCards_AndFullDetailWithMediaAndItinerary()
    {
        using var client = _factory.CreateClient();

        var listRes = await client.GetAsync("/api/v1/departures/public");
        Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);

        var paged = await listRes.Content.ReadFromJsonAsync<PagedResult<PublicDepartureCardDto>>();
        Assert.NotNull(paged);
        Assert.Equal(2, paged.TotalCount);
        Assert.Equal("DEP-HA-17", paged.Items[0].DepartureCode);
        Assert.Equal("DEP-HA-18", paged.Items[1].DepartureCode);
        Assert.Equal("/uploads/tours/da-nang-cover.svg", paged.Items[0].CoverImageUrl);

        var detailRes = await client.GetAsync($"/api/v1/departures/public/{paged.Items[0].DepartureId}");
        Assert.Equal(HttpStatusCode.OK, detailRes.StatusCode);

        var detail = await detailRes.Content.ReadFromJsonAsync<PublicDepartureDetailDto>();
        Assert.NotNull(detail);
        Assert.Equal("DEP-HA-17", detail.DepartureCode);
        Assert.Equal("/uploads/tours/da-nang-cover.svg", detail.CoverImageUrl);
        Assert.Equal(2, detail.Images.Count);
        Assert.Single(detail.Itinerary);
        Assert.Single(detail.OtherDepartures);

        var notFoundRes = await client.GetAsync($"/api/v1/departures/public/{ObjectId.GenerateNewId()}");
        Assert.Equal(HttpStatusCode.NotFound, notFoundRes.StatusCode);
    }

    [Fact]
    public async Task MediaTourUpload_EnforcesManagerOrAdminPolicy_AndSavesValidImage()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var customerUser = $"media_cus_{suffix}";
        var managerUser = $"media_mgr_{suffix}";

        _baseFactory.SeedAccount(customerUser, $"{customerUser}@dpv.local", "StrongPass1", [Role.CustomerRoleCode]);
        _baseFactory.SeedAccount(managerUser, $"{managerUser}@dpv.local", "StrongPass1", [Role.ManagerRoleCode]);

        var customerToken = await LoginAndGetTokenAsync(client, customerUser, "StrongPass1");
        var managerToken = await LoginAndGetTokenAsync(client, managerUser, "StrongPass1");

        // 1. Anonymous -> 401
        using (var form = CreatePngMultipart("cover.png"))
        {
            var res = await client.PostAsync("/api/v1/media/tours", form);
            Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
        }

        // 2. KHACH_HANG -> 403
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/media/tours"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", customerToken);
            req.Content = CreatePngMultipart("cover.png");
            var res = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        }

        // 3. QUAN_LY_TONG -> 201 Created
        using (var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/media/tours"))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", managerToken);
            req.Content = CreatePngMultipart("cover.png");
            var res = await client.SendAsync(req);
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
            var uploaded = await res.Content.ReadFromJsonAsync<UploadedTourMediaResponse>();
            Assert.NotNull(uploaded);
            Assert.StartsWith("/uploads/tours/", uploaded.Url);
            Assert.Equal("image/png", uploaded.ContentType);
        }
    }

    private static MultipartFormDataContent CreatePngMultipart(string fileName)
    {
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(ValidPngBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", fileName);
        return form;
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string username, string password)
    {
        var res = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(body);
        return body.AccessToken;
    }

    private sealed class StubPublicDepartureRepo : IPublicDepartureReadRepository
    {
        private readonly string _tourId = ObjectId.GenerateNewId().ToString();
        private readonly string _dep1Id = ObjectId.GenerateNewId().ToString();
        private readonly string _dep2Id = ObjectId.GenerateNewId().ToString();
        private readonly DateTime _d1 = new(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc);
        private readonly DateTime _d2 = new(2026, 12, 18, 0, 0, 0, DateTimeKind.Utc);

        public Task<PagedResult<PublicDepartureCardDto>> GetPublicOpenDeparturesAsync(
            PublicDepartureFilter filter,
            CancellationToken cancellationToken = default)
        {
            var items = new[]
            {
                new PublicDepartureCardDto(
                    _dep1Id, "DEP-HA-17", _d1, _d1.AddDays(3), 25, 3, 22,
                    5_190_000m, 3_690_000m, 600_000m, "MO_DANG_KY",
                    _tourId, "TOUR-HA-01", "Hội An — Đà Nẵng 4N3Đ", "Hành trình đèn lồng",
                    4, 3, ObjectId.GenerateNewId().ToString(), "Tham quan",
                    "/uploads/tours/da-nang-cover.svg", 2),
                new PublicDepartureCardDto(
                    _dep2Id, "DEP-HA-18", _d2, _d2.AddDays(3), 20, 0, 20,
                    5_290_000m, 3_790_000m, 600_000m, "MO_DANG_KY",
                    _tourId, "TOUR-HA-01", "Hội An — Đà Nẵng 4N3Đ", "Hành trình đèn lồng",
                    4, 3, ObjectId.GenerateNewId().ToString(), "Tham quan",
                    "/uploads/tours/da-nang-cover.svg", 2)
            };

            return Task.FromResult(new PagedResult<PublicDepartureCardDto>(items, items.Length, 1, 12));
        }

        public Task<PublicDepartureDetailDto?> GetPublicDepartureDetailAsync(
            string departureId,
            CancellationToken cancellationToken = default)
        {
            if (departureId != _dep1Id)
            {
                return Task.FromResult<PublicDepartureDetailDto?>(null);
            }

            var detail = new PublicDepartureDetailDto(
                _dep1Id, "DEP-HA-17", _d1, _d1.AddDays(3), 25, 3, 22,
                5_190_000m, 3_690_000m, 600_000m, "MO_DANG_KY",
                _tourId, "TOUR-HA-01", "Hội An — Đà Nẵng 4N3Đ", "Hành trình đèn lồng",
                "Mô tả chi tiết tour Hội An", 4, 3, 4, 25,
                ObjectId.GenerateNewId().ToString(), "Tham quan",
                "/uploads/tours/da-nang-cover.svg",
                [
                    new TourImageDto("/uploads/tours/ba-na-golden-bridge.svg", "Cầu Vàng", null, "GALLERY", 1),
                    new TourImageDto("/uploads/tours/hoi-an-lanterns.svg", "Hội An", null, "GIOI_THIEU", 2)
                ],
                [new PublicTourDestinationDto(ObjectId.GenerateNewId().ToString(), "Phố cổ Hội An", "Quảng Nam", 1, null)],
                [new PublicDepartureItineraryDto(ObjectId.GenerateNewId().ToString(), 1, "Đón đoàn", "Check-in", null, null, "09:00", "12:00", 1)],
                [new PublicDepartureDto(_dep2Id, _tourId, "DEP-HA-18", _d2, _d2.AddDays(3), 20, 0, 20, 5_290_000m, 3_790_000m, 600_000m, "MO_DANG_KY")]);

            return Task.FromResult<PublicDepartureDetailDto?>(detail);
        }
    }
}
