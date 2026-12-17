using System.Net;
using System.Net.Http;
using System.Text;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;

namespace DPV.Desktop.UnitTests;

public sealed class LiveDesktopApiClientTests
{
    [Fact]
    public async Task LoginAsync_SendsUsernamePasswordAndSetsBearerHeaderForSubsequentRequests()
    {
        var requests = new List<HttpRequestMessage>();
        var handler = new StubHttpMessageHandler(req =>
        {
            requests.Add(req);

            if (req.RequestUri!.AbsolutePath == "/api/v1/auth/login")
            {
                return JsonResponse(HttpStatusCode.OK, """
                {
                  "accessToken": "jwt-token-123",
                  "tokenType": "Bearer",
                  "expiresInSeconds": 900,
                  "user": {
                    "accountId": "67a111111111111111111111",
                    "username": "demo_admin",
                    "email": "admin@dpv.local",
                    "roles": ["ADMIN"],
                    "status": "HOAT_DONG",
                    "emailVerified": true
                  }
                }
                """);
            }

            if (req.RequestUri.AbsolutePath == "/api/v1/workspaces/admin")
            {
                return JsonResponse(HttpStatusCode.OK, """
                {
                  "roleCode": "ADMIN",
                  "roleDisplayName": "Quản trị viên",
                  "accountId": "67a111111111111111111111",
                  "username": "demo_admin",
                  "activeRoles": ["ADMIN"]
                }
                """);
            }

            return JsonResponse(HttpStatusCode.NotFound, "{}");
        });

        using var httpClient = new HttpClient(handler);
        using var apiClient = new DesktopApiClient(httpClient, "http://localhost:5078");
        var authService = new DesktopAuthApiService(apiClient);

        var login = await authService.LoginAsync("demo_admin", "secret-input");
        var access = await authService.VerifyWorkspaceAccessAsync("ADMIN");

        Assert.Equal("demo_admin", login.User.Username);
        Assert.Equal("ADMIN", access.RoleCode);
        Assert.Equal("jwt-token-123", apiClient.AccessToken);
        Assert.Equal(2, requests.Count);
        Assert.Null(requests[0].Headers.Authorization);
        Assert.Equal("Bearer", requests[1].Headers.Authorization?.Scheme);
        Assert.Equal("jwt-token-123", requests[1].Headers.Authorization?.Parameter);

        authService.SignOut();
        Assert.Null(apiClient.AccessToken);
        Assert.Null(authService.CurrentSession);
    }

    [Fact]
    public async Task ApiClient_ParsesRfc9457ApiErrorWithCodeValidationAndLockout()
    {
        var handler = new StubHttpMessageHandler(_ => JsonResponse(
            (HttpStatusCode)423,
            """
            {
              "type": "https://dpv.tour/errors/ACCOUNT_TEMPORARILY_LOCKED",
              "title": "Tài khoản đang tạm khóa do sai mật khẩu nhiều lần.",
              "status": 423,
              "code": "ACCOUNT_TEMPORARILY_LOCKED",
              "traceId": "trace-abc",
              "lockedUntilUtc": "2026-12-17T14:30:00Z"
            }
            """));

        using var httpClient = new HttpClient(handler);
        using var apiClient = new DesktopApiClient(httpClient, "http://localhost:5078");

        var ex = await Assert.ThrowsAsync<DesktopApiException>(() =>
            apiClient.PostAsync<LoginApiRequest, LoginApiResponse>("/api/v1/auth/login", new LoginApiRequest("demo_admin", "wrong")));

        Assert.Equal(423, ex.StatusCode);
        Assert.Equal("ACCOUNT_TEMPORARILY_LOCKED", ex.ErrorCode);
        Assert.NotNull(ex.LockedUntilUtc);
        Assert.Contains("Khóa đến", ex.ToUserMessage());
    }

    [Fact]
    public void ApiClient_RejectsNonHttpBaseUrl()
    {
        using var apiClient = new DesktopApiClient(new HttpClient(new StubHttpMessageHandler(_ => JsonResponse(HttpStatusCode.OK, "{}"))));
        Assert.Throws<ArgumentException>(() => apiClient.ConfigureBaseUrl("ftp://invalid-server"));
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode code, string json) =>
        new(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) => _responder = responder;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_responder(request));
    }
}
