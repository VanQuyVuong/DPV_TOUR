using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Bookings.DTOs;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Entities;
using DPV.Domain.Enums;
using DPV_BACKEND;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using DPV_BACKEND.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Bson;

namespace DPV.IntegrationTests.Api;

public sealed class CustomerEndpointsTests : IClassFixture<CustomerEndpointsTests.CustomerApiFactory>
{
    private readonly CustomerApiFactory _factory;

    public CustomerEndpointsTests(CustomerApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PublicToursAndDepartures_AllowAnonymous_AndHideNonPublicTours()
    {
        using var client = _factory.CreateClient();
        var publicTourId = ObjectId.GenerateNewId().ToString();
        var draftTourId = ObjectId.GenerateNewId().ToString();
        var openDepId = ObjectId.GenerateNewId().ToString();
        var fullDepId = ObjectId.GenerateNewId().ToString();

        _factory.SeedTour(publicTourId, "TOUR-PUB-01", "Ha Long 3N2D", TourStatus.CongKhai, 3_500_000m);
        _factory.SeedTour(draftTourId, "TOUR-DRAFT-01", "Tour Nhap", TourStatus.Nhap, 2_000_000m);
        _factory.SeedDeparture(openDepId, publicTourId, "DOT-OPEN-01", DepartureStatus.MoDangKy, 10, 2, 3_500_000m);
        _factory.SeedDeparture(fullDepId, publicTourId, "DOT-FULL-01", DepartureStatus.DaDay, 10, 10, 3_500_000m);

        var listRes = await client.GetAsync("/api/v1/tours?search=Ha%20Long");
        Assert.Equal(HttpStatusCode.OK, listRes.StatusCode);
        var list = await listRes.Content.ReadFromJsonAsync<PagedResult<PublicTourDto>>();
        Assert.NotNull(list);
        Assert.Contains(list.Items, t => t.Id == publicTourId);
        Assert.DoesNotContain(list.Items, t => t.Id == draftTourId);

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/v1/tours/{draftTourId}")).StatusCode);

        var depRes = await client.GetAsync($"/api/v1/tours/{publicTourId}/departures");
        Assert.Equal(HttpStatusCode.OK, depRes.StatusCode);
        var deps = await depRes.Content.ReadFromJsonAsync<List<PublicDepartureDto>>();
        Assert.NotNull(deps);
        Assert.Single(deps);
        Assert.Equal(openDepId, deps[0].Id);
    }

    [Fact]
    public async Task CustomerProtectedEndpoints_RequireKhachHangRole()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];
        var adminUser = $"cus_test_admin_{suffix}";
        _factory.SeedAccount(adminUser, $"{adminUser}@dpv.local", "StrongPass1", [Role.AdminRoleCode]);
        var adminToken = await LoginAndGetTokenAsync(client, adminUser, "StrongPass1");

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/customer/profile")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/customer/wishlist")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/bookings")).StatusCode);

        using var adminProfileReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/customer/profile", adminToken);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(adminProfileReq)).StatusCode);

        using var adminBookingReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/bookings", adminToken);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(adminBookingReq)).StatusCode);
    }

    [Fact]
    public async Task CustomerFullFlow_AndAntiIdorAcrossTwoCustomers_WorkCorrectly()
    {
        using var client = _factory.CreateClient();
        var suffix = Guid.NewGuid().ToString("N")[..6];

        var userA = $"cus_a_{suffix}";
        var userB = $"cus_b_{suffix}";
        _factory.SeedAccount(userA, $"{userA}@dpv.local", "CustomerPass1", [Role.CustomerRoleCode]);
        _factory.SeedAccount(userB, $"{userB}@dpv.local", "CustomerPass1", [Role.CustomerRoleCode]);

        var tokenA = await LoginAndGetTokenAsync(client, userA, "CustomerPass1");
        var tokenB = await LoginAndGetTokenAsync(client, userB, "CustomerPass1");

        var tourId = ObjectId.GenerateNewId().ToString();
        var depId = ObjectId.GenerateNewId().ToString();
        _factory.SeedTour(tourId, $"TOUR-CUS-{suffix}", "Da Nang 4N3D", TourStatus.CongKhai, 4_000_000m);
        _factory.SeedDeparture(depId, tourId, $"DOT-CUS-{suffix}", DepartureStatus.MoDangKy, 5, 0, 4_000_000m);

        // 1. Profile update auto-creates KHACH_HANG with KH-000xxx
        using (var putProfileReq = CreateAuthorizedRequest(HttpMethod.Put, "/api/v1/customer/profile", tokenA))
        {
            putProfileReq.Content = JsonContent.Create(new UpdateCustomerProfileHttpRequest(
                "Nguyen Van A",
                new DateTime(1995, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                "NAM",
                "0912345678",
                "Da Nang",
                "VN"));
            var res = await client.SendAsync(putProfileReq);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var profile = await res.Content.ReadFromJsonAsync<CustomerProfileDto>();
            Assert.NotNull(profile);
            Assert.StartsWith("KH-", profile.CustomerCode, StringComparison.Ordinal);
            Assert.Equal("Nguyen Van A", profile.FullName);
        }

        // 2. Wishlist add (idempotent) + get + delete
        using (var addWish1 = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/customer/wishlist/{tourId}", tokenA))
        using (var addWish2 = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/customer/wishlist/{tourId}", tokenA))
        {
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(addWish1)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(addWish2)).StatusCode);
        }

        using (var getWish = CreateAuthorizedRequest(HttpMethod.Get, "/api/v1/customer/wishlist", tokenA))
        {
            var res = await client.SendAsync(getWish);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var items = await res.Content.ReadFromJsonAsync<List<WishlistItemDto>>();
            Assert.NotNull(items);
            Assert.Single(items);
            Assert.Equal(tourId, items[0].TourId);
        }

        using (var delWish = CreateAuthorizedRequest(HttpMethod.Delete, $"/api/v1/customer/wishlist/{tourId}", tokenA))
        {
            Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(delWish)).StatusCode);
        }

        // 3. Customer A creates booking with HANH_KHACH
        string bookingAId;
        using (var createReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/v1/bookings", tokenA))
        {
            createReq.Content = JsonContent.Create(new CreateBookingHttpRequest(
                depId,
                "Yeu cau ghe cua so",
                [
                    new CreateBookingPassengerHttpRequest(
                        "Nguyen Van A",
                        PassengerType.NguoiLon,
                        null,
                        "NAM",
                        "VN",
                        "079095001122",
                        true,
                        "0912345678",
                        $"{userA}@dpv.local",
                        null)
                ]));

            var res = await client.SendAsync(createReq);
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
            var booking = await res.Content.ReadFromJsonAsync<BookingDto>();
            Assert.NotNull(booking);
            Assert.Equal(BookingStatus.ChoThanhToan, booking.Status);
            Assert.Equal(4_000_000m, booking.TotalAmount);
            Assert.Single(booking.Passengers);
            Assert.True(booking.Passengers[0].IsContactPerson);
            bookingAId = booking.Id;
        }

        // Ensure Customer B also has a KHACH_HANG profile so ownership check runs against a real customer record
        using (var putProfileB = CreateAuthorizedRequest(HttpMethod.Put, "/api/v1/customer/profile", tokenB))
        {
            putProfileB.Content = JsonContent.Create(new UpdateCustomerProfileHttpRequest(
                "Tran Thi B", null, "NU", "0988111222", "Ha Noi", "VN"));
            Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(putProfileB)).StatusCode);
        }

        // 4. ANTI-IDOR: Customer B cannot read, simulate payment, or view invoice of Customer A's booking
        using (var idorDetail = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/bookings/{bookingAId}", tokenB))
        {
            var res = await client.SendAsync(idorDetail);
            Assert.True(res.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound);
        }

        using (var idorPay = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/bookings/{bookingAId}/payments/simulate", tokenB))
        {
            idorPay.Content = JsonContent.Create(new SimulateBookingPaymentHttpRequest(
                "CHUYEN_KHOAN_QR_MO_PHONG",
                PaymentStatus.ThanhCong,
                $"IDEM-IDOR-{suffix}"));
            var res = await client.SendAsync(idorPay);
            Assert.True(res.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound);
        }

        using (var idorInvoice = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/bookings/{bookingAId}/invoice", tokenB))
        {
            var res = await client.SendAsync(idorInvoice);
            Assert.True(res.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound);
        }

        // 5. Customer A simulates payment THAT_BAI -> still CHO_THANH_TOAN, then THANH_CONG -> DA_THANH_TOAN + idempotency
        using (var failPay = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/bookings/{bookingAId}/payments/simulate", tokenA))
        {
            failPay.Content = JsonContent.Create(new SimulateBookingPaymentHttpRequest(
                "THE_MO_PHONG",
                PaymentStatus.ThatBai,
                $"IDEM-FAIL-{suffix}"));
            var res = await client.SendAsync(failPay);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var tx = await res.Content.ReadFromJsonAsync<PaymentTransactionDto>();
            Assert.Equal(PaymentStatus.ThatBai, tx?.Status);
        }

        var okIdemKey = $"IDEM-OK-{suffix}";
        string? firstTxCode;
        using (var okPay1 = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/bookings/{bookingAId}/payments/simulate", tokenA))
        {
            okPay1.Content = JsonContent.Create(new SimulateBookingPaymentHttpRequest(
                "CHUYEN_KHOAN_QR_MO_PHONG",
                PaymentStatus.ThanhCong,
                okIdemKey));
            var res = await client.SendAsync(okPay1);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var tx = await res.Content.ReadFromJsonAsync<PaymentTransactionDto>();
            Assert.NotNull(tx);
            Assert.Equal(PaymentStatus.ThanhCong, tx.Status);
            firstTxCode = tx.TransactionCode;
        }

        // Replay same idempotencyKey returns same transaction without duplicating
        using (var okPayReplay = CreateAuthorizedRequest(HttpMethod.Post, $"/api/v1/bookings/{bookingAId}/payments/simulate", tokenA))
        {
            okPayReplay.Content = JsonContent.Create(new SimulateBookingPaymentHttpRequest(
                "CHUYEN_KHOAN_QR_MO_PHONG",
                PaymentStatus.ThanhCong,
                okIdemKey));
            var res = await client.SendAsync(okPayReplay);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var tx = await res.Content.ReadFromJsonAsync<PaymentTransactionDto>();
            Assert.Equal(firstTxCode, tx?.TransactionCode);
        }

        // 6. Customer A views invoice + QR
        using (var invoiceReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/v1/bookings/{bookingAId}/invoice", tokenA))
        {
            var res = await client.SendAsync(invoiceReq);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var invoice = await res.Content.ReadFromJsonAsync<BookingInvoiceDto>();
            Assert.NotNull(invoice);
            Assert.Equal(BookingStatus.DaThanhToan, invoice.BookingStatus);
            Assert.Equal(firstTxCode, invoice.TransactionCode);
            Assert.Contains("DPV-INVOICE|", invoice.QrPayload, StringComparison.Ordinal);
        }
    }

    private static HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string path, string token)
    {
        var req = new HttpRequestMessage(method, path);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return req;
    }

    private static async Task<string> LoginAndGetTokenAsync(HttpClient client, string username, string password)
    {
        var res = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(username, password));
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(body);
        return body.AccessToken;
    }

    public sealed class CustomerApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryCustomerApiStore _store = new();

        public string SeedAccount(string username, string email, string plainPassword, IReadOnlyList<string> roleCodes)
        {
            using var scope = Services.CreateScope();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var utcNow = DateTime.UtcNow;
            var accountId = ObjectId.GenerateNewId().ToString();
            var account = Account.CreateSeededAccount(
                accountId,
                username,
                email.Trim().ToLowerInvariant(),
                hasher.Hash(plainPassword),
                utcNow);
            _store.SeedAccountWithRoles(account, roleCodes, utcNow);
            return accountId;
        }

        public void SeedTour(string tourId, string code, string name, string status, decimal adultPrice) =>
            _store.SeedTour(tourId, code, name, status, adultPrice);

        public void SeedDeparture(string departureId, string tourId, string code, string status, int maxSeats, int bookedSeats, decimal adultPrice) =>
            _store.SeedDeparture(departureId, tourId, code, status, maxSeats, bookedSeats, adultPrice);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("MongoDb:ConnectionString", "mongodb://127.0.0.1:27017/?replicaSet=rs0");
            builder.UseSetting("MongoDb:DatabaseName", "dpv_tour_dulich_test_customer");
            builder.UseSetting("Jwt:SecretKey", "integration-test-only-signing-key-32-bytes-min!");
            builder.UseSetting("Jwt:Issuer", "dpv-tour-backend-test");
            builder.UseSetting("Jwt:Audience", "dpv-tour-clients-test");
            builder.UseSetting("Jwt:AccessTokenMinutes", "15");
            builder.UseSetting("Otp:SecretKey", "integration-test-only-otp-hmac-key-32-bytes-min!");
            builder.UseSetting("Smtp:Host", "127.0.0.1");
            builder.UseSetting("Smtp:Port", "1025");

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccountRepository>();
                services.RemoveAll<IRoleRepository>();
                services.RemoveAll<ITourRepository>();
                services.RemoveAll<IDepartureRepository>();
                services.RemoveAll<ICustomerProfileRepository>();
                services.RemoveAll<ICustomerWishlistRepository>();
                services.RemoveAll<IBookingRepository>();
                services.RemoveAll<IPaymentRepository>();
                services.RemoveAll<ITransactionUnitOfWork>();

                services.AddSingleton<IAccountRepository>(_store);
                services.AddSingleton<IRoleRepository>(_store);
                services.AddSingleton<ITourRepository>(_store);
                services.AddSingleton<IDepartureRepository>(_store);
                services.AddSingleton<ICustomerProfileRepository>(_store);
                services.AddSingleton<ICustomerWishlistRepository>(_store);
                services.AddSingleton<IBookingRepository>(_store);
                services.AddSingleton<IPaymentRepository>(_store);
                services.AddSingleton<ITransactionUnitOfWork>(_store);
            });
        }
    }

    private sealed class InMemoryCustomerApiStore :
        IAccountRepository,
        IRoleRepository,
        ITourRepository,
        IDepartureRepository,
        ICustomerProfileRepository,
        ICustomerWishlistRepository,
        IBookingRepository,
        IPaymentRepository,
        ITransactionUnitOfWork
    {
        private readonly Dictionary<string, Account> _accounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _accountRoles = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Role> _roles = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Tour> _tours = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Departure> _departures = new(StringComparer.Ordinal);
        private readonly Dictionary<string, CustomerProfile> _customersByAccount = new(StringComparer.Ordinal);
        private readonly List<TourWishlistItem> _wishlists = [];
        private readonly Dictionary<string, Booking> _bookings = new(StringComparer.Ordinal);
        private readonly List<PaymentTransaction> _payments = [];
        private int _customerSeq;

        public InMemoryCustomerApiStore()
        {
            foreach (var code in new[] { Role.AdminRoleCode, Role.ManagerRoleCode, Role.DepartmentHeadRoleCode, Role.GuideRoleCode, Role.CustomerRoleCode })
            {
                _roles[code] = new Role(ObjectId.GenerateNewId().ToString(), code, code);
            }
        }

        public void SeedAccountWithRoles(Account account, IReadOnlyList<string> roleCodes, DateTime utcNow)
        {
            _accounts[account.Id] = account;
            _accountRoles[account.Id] = [.. roleCodes];
        }

        public void SeedTour(string tourId, string code, string name, string status, decimal adultPrice)
        {
            _tours[tourId] = new Tour
            {
                Id = tourId,
                Code = code,
                Name = name,
                ShortDescription = "Mo ta ngan",
                Description = "Mo ta day du",
                Days = 3,
                Nights = 2,
                AdultPrice = adultPrice,
                ChildPrice = adultPrice * 0.7m,
                InfantPrice = 0m,
                Status = status,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        public void SeedDeparture(string departureId, string tourId, string code, string status, int maxSeats, int bookedSeats, decimal adultPrice)
        {
            _departures[departureId] = new Departure
            {
                Id = departureId,
                TourId = tourId,
                Code = code,
                StartDateUtc = DateTime.UtcNow.AddDays(10),
                EndDateUtc = DateTime.UtcNow.AddDays(13),
                MaxSeats = maxSeats,
                BookedSeats = bookedSeats,
                AdultPrice = adultPrice,
                Status = status,
                CreatedAtUtc = DateTime.UtcNow
            };
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken)
            => operation(cancellationToken);

        public Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken)
            => operation(cancellationToken);

        public string GenerateId() => ObjectId.GenerateNewId().ToString();
        public string GenerateAssignmentId() => ObjectId.GenerateNewId().ToString();

        public Task<Account?> GetByIdAsync(string accountId, CancellationToken cancellationToken)
            => Task.FromResult(_accounts.TryGetValue(accountId, out var a) ? a : null);

        public Task<Account?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
            => Task.FromResult(_accounts.Values.FirstOrDefault(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)));

        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
            => Task.FromResult(_accounts.Values.FirstOrDefault(a => string.Equals(a.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)));

        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
            => Task.FromResult(_accounts.Values.Any(a => string.Equals(a.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)));

        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken)
            => Task.FromResult(_accounts.Values.Any(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)));

        public Task CreateAsync(Account account, CancellationToken cancellationToken)
        {
            _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task UpdateLoginStateAsync(Account account, CancellationToken cancellationToken)
        {
            _accounts[account.Id] = account;
            return Task.CompletedTask;
        }

        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken cancellationToken)
            => Task.FromResult(_roles.TryGetValue(roleCode, out var r) ? r : null);

        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken cancellationToken)
            => Task.CompletedTask;

        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken cancellationToken)
        {
            if (!_accountRoles.TryGetValue(accountId, out var codes)) return Task.FromResult<IReadOnlyList<string>>([]);
            return Task.FromResult<IReadOnlyList<string>>(codes.ToArray());
        }

        public Task<PagedResult<Tour>> GetPublicToursAsync(PublicTourFilter filter, CancellationToken cancellationToken)
        {
            var query = _tours.Values.Where(t => t.Status == TourStatus.CongKhai);
            if (!string.IsNullOrWhiteSpace(filter.Search))
                query = query.Where(t => t.Name.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));
            var items = query.ToArray();
            return Task.FromResult(new PagedResult<Tour>(items, filter.Page, filter.PageSize, items.Length));
        }

        public Task<Tour?> GetPublicTourByIdAsync(string tourId, CancellationToken cancellationToken)
            => Task.FromResult(_tours.TryGetValue(tourId, out var t) && t.Status == TourStatus.CongKhai ? t : null);

        public Task<IReadOnlyList<Tour>> GetPublicToursByIdsAsync(IReadOnlyCollection<string> tourIds, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<Tour>>(_tours.Values.Where(t => t.Status == TourStatus.CongKhai && tourIds.Contains(t.Id)).ToArray());

        public Task<IReadOnlyList<Departure>> GetOpenByTourIdAsync(string tourId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<Departure>>(_departures.Values.Where(d => d.TourId == tourId && d.Status == DepartureStatus.MoDangKy).ToArray());

        Task<Departure?> IDepartureRepository.GetByIdAsync(string departureId, CancellationToken cancellationToken)
            => Task.FromResult(_departures.TryGetValue(departureId, out var d) ? d : null);

        public Task<bool> TryReserveSeatsAsync(string departureId, int seats, CancellationToken cancellationToken)
        {
            if (!_departures.TryGetValue(departureId, out var d) || d.Status != DepartureStatus.MoDangKy) return Task.FromResult(false);
            if (d.BookedSeats + seats > d.MaxSeats) return Task.FromResult(false);
            d.BookedSeats += seats;
            if (d.BookedSeats >= d.MaxSeats) d.Status = DepartureStatus.DaDay;
            return Task.FromResult(true);
        }

        public Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken)
            => Task.FromResult(_customersByAccount.TryGetValue(accountId, out var c) ? c : null);

        public Task<CustomerProfile> EnsureByAccountIdAsync(string accountId, string defaultFullName, CancellationToken cancellationToken)
        {
            if (_customersByAccount.TryGetValue(accountId, out var existing)) return Task.FromResult(existing);
            var created = new CustomerProfile
            {
                Id = ObjectId.GenerateNewId().ToString(),
                AccountId = accountId,
                CustomerCode = $"KH-{++_customerSeq:D6}",
                FullName = defaultFullName,
                CreatedAtUtc = DateTime.UtcNow
            };
            _customersByAccount[accountId] = created;
            return Task.FromResult(created);
        }

        public async Task<CustomerProfile> UpsertByAccountIdAsync(
            string accountId, string fullName, DateTime? dateOfBirthUtc, string? gender,
            string? phone, string? address, string? nationality, CancellationToken cancellationToken)
        {
            var c = await EnsureByAccountIdAsync(accountId, fullName, cancellationToken);
            c.FullName = fullName;
            c.DateOfBirthUtc = dateOfBirthUtc;
            c.Gender = gender;
            c.Phone = phone;
            c.Address = address;
            c.Nationality = nationality;
            return c;
        }

        public Task<IReadOnlyList<TourWishlistItem>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<TourWishlistItem>>(_wishlists.Where(w => w.CustomerId == customerId).ToArray());

        public Task<TourWishlistItem> AddIdempotentAsync(string customerId, string tourId, DateTime createdAtUtc, CancellationToken cancellationToken)
        {
            var existing = _wishlists.FirstOrDefault(w => w.CustomerId == customerId && w.TourId == tourId);
            if (existing is not null) return Task.FromResult(existing);
            var item = new TourWishlistItem { Id = ObjectId.GenerateNewId().ToString(), CustomerId = customerId, TourId = tourId, CreatedAtUtc = createdAtUtc };
            _wishlists.Add(item);
            return Task.FromResult(item);
        }

        public Task RemoveAsync(string customerId, string tourId, CancellationToken cancellationToken)
        {
            _wishlists.RemoveAll(w => w.CustomerId == customerId && w.TourId == tourId);
            return Task.CompletedTask;
        }

        public Task<Booking> CreateWithPassengersAsync(Booking booking, IReadOnlyList<BookingPassenger> passengers, CancellationToken cancellationToken)
        {
            booking.Id = ObjectId.GenerateNewId().ToString();
            foreach (var p in passengers)
            {
                p.Id = ObjectId.GenerateNewId().ToString();
                p.BookingId = booking.Id;
            }
            booking.Passengers = passengers;
            _bookings[booking.Id] = booking;
            return Task.FromResult(booking);
        }

        Task<IReadOnlyList<Booking>> IBookingRepository.GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<Booking>>(_bookings.Values.Where(b => b.CustomerId == customerId).ToArray());

        Task<Booking?> IBookingRepository.GetByIdAsync(string bookingId, CancellationToken cancellationToken)
        {
            if (!_bookings.TryGetValue(bookingId, out var b)) return Task.FromResult<Booking?>(null);
            b.Payments = _payments.Where(p => p.BookingId == bookingId).ToArray();
            return Task.FromResult<Booking?>(b);
        }

        public Task<bool> TryUpdatePaymentOutcomeAsync(string bookingId, string expectedCurrentStatus, string nextBookingStatus, string nextPaymentStatus, CancellationToken cancellationToken)
        {
            if (!_bookings.TryGetValue(bookingId, out var b) || b.Status != expectedCurrentStatus) return Task.FromResult(false);
            b.Status = nextBookingStatus;
            b.PaymentStatus = nextPaymentStatus;
            return Task.FromResult(true);
        }

        public Task<PaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken)
            => Task.FromResult(_payments.FirstOrDefault(p => p.IdempotencyKey == idempotencyKey));

        public Task<IReadOnlyList<PaymentTransaction>> GetByBookingIdAsync(string bookingId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<PaymentTransaction>>(_payments.Where(p => p.BookingId == bookingId).ToArray());

        public Task<PaymentTransaction> CreateAsync(PaymentTransaction payment, CancellationToken cancellationToken)
        {
            payment.Id = ObjectId.GenerateNewId().ToString();
            _payments.Add(payment);
            return Task.FromResult(payment);
        }
    }
}
