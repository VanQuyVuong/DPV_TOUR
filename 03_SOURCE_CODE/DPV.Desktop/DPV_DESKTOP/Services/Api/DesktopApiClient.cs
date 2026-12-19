using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DPV_DESKTOP.Models.Api;

namespace DPV_DESKTOP.Services.Api;

public interface IDesktopApiClient
{
    string BaseUrl { get; }
    string? AccessToken { get; }
    void ConfigureBaseUrl(string baseUrl);
    void SetAccessToken(string? accessToken);
    Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default);
    Task<TResponse> PostAsync<TRequest, TResponse>(string relativePath, TRequest? body, CancellationToken cancellationToken = default);
    Task<TResponse> PutAsync<TRequest, TResponse>(string relativePath, TRequest body, CancellationToken cancellationToken = default);
    Task<TResponse> PatchAsync<TRequest, TResponse>(string relativePath, TRequest body, CancellationToken cancellationToken = default);
    Task<TResponse> PostMultipartFileAsync<TResponse>(string relativePath, string formFieldName, string filePath, string? contentType = null, CancellationToken cancellationToken = default);
}

public sealed class DesktopApiClient : IDesktopApiClient, IDisposable
{
    public const string DefaultBaseUrl = "http://localhost:5078";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private string _baseUrl;
    private string? _accessToken;

    public DesktopApiClient(HttpClient? httpClient = null, string? baseUrl = null)
    {
        _ownsHttpClient = httpClient is null;
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        var envUrl = Environment.GetEnvironmentVariable("DPV_API_BASE_URL");
        _baseUrl = NormalizeBaseUrl(baseUrl ?? envUrl ?? DefaultBaseUrl);
    }

    public string BaseUrl => _baseUrl;
    public string? AccessToken => _accessToken;

    public void ConfigureBaseUrl(string baseUrl)
    {
        _baseUrl = NormalizeBaseUrl(baseUrl);
    }

    public void SetAccessToken(string? accessToken)
    {
        _accessToken = string.IsNullOrWhiteSpace(accessToken) ? null : accessToken.Trim();
    }

    public Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default) =>
        SendAsync<object, TResponse>(HttpMethod.Get, relativePath, body: null, includeBody: false, cancellationToken);

    public Task<TResponse> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest? body,
        CancellationToken cancellationToken = default) =>
        SendAsync<TRequest, TResponse>(HttpMethod.Post, relativePath, body, includeBody: body is not null, cancellationToken);

    public Task<TResponse> PutAsync<TRequest, TResponse>(
        string relativePath,
        TRequest body,
        CancellationToken cancellationToken = default) =>
        SendAsync<TRequest, TResponse>(HttpMethod.Put, relativePath, body, includeBody: true, cancellationToken);

    public Task<TResponse> PatchAsync<TRequest, TResponse>(
        string relativePath,
        TRequest body,
        CancellationToken cancellationToken = default) =>
        SendAsync<TRequest, TResponse>(HttpMethod.Patch, relativePath, body, includeBody: true, cancellationToken);

    public async Task<TResponse> PostMultipartFileAsync<TResponse>(
        string relativePath,
        string formFieldName,
        string filePath,
        string? contentType = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
        {
            throw new ArgumentException("File tải lên không tồn tại.", nameof(filePath));
        }

        var requestUri = BuildUri(_baseUrl, relativePath);
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(_accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        }

        using var form = new MultipartFormDataContent();
        await using var fileStream = System.IO.File.OpenRead(filePath);
        using var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            string.IsNullOrWhiteSpace(contentType) ? InferImageContentType(filePath) : contentType);
        form.Add(fileContent, formFieldName, System.IO.Path.GetFileName(filePath));
        request.Content = form;

        return await ExecuteRequestAsync<TResponse>(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TResponse> SendAsync<TRequest, TResponse>(
        HttpMethod method,
        string relativePath,
        TRequest? body,
        bool includeBody,
        CancellationToken cancellationToken)
    {
        var requestUri = BuildUri(_baseUrl, relativePath);
        using var request = new HttpRequestMessage(method, requestUri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (!string.IsNullOrWhiteSpace(_accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        }

        if (includeBody && body is not null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return await ExecuteRequestAsync<TResponse>(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TResponse> ExecuteRequestAsync<TResponse>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new DesktopApiException(
                statusCode: 0,
                errorCode: "NETWORK_UNREACHABLE",
                message: $"Không thể kết nối đến DPV Backend API tại '{_baseUrl}'. Hãy chắc chắn Backend (`dotnet run`) đang chạy.",
                innerException: ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DesktopApiException(
                statusCode: 408,
                errorCode: "REQUEST_TIMEOUT",
                message: $"Yêu cầu đến '{_baseUrl}' quá thời gian chờ. Vui lòng thử lại.",
                innerException: ex);
        }

        using (response)
        {
            var payload = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                throw ParseApiError((int)response.StatusCode, payload);
            }

            if (string.IsNullOrWhiteSpace(payload))
            {
                throw new DesktopApiException(
                    statusCode: (int)response.StatusCode,
                    errorCode: "EMPTY_RESPONSE",
                    message: "Backend trả về phản hồi rỗng không hợp lệ.");
            }

            try
            {
                var deserialized = JsonSerializer.Deserialize<TResponse>(payload, JsonOptions);
                if (deserialized is null)
                {
                    throw new DesktopApiException(
                        statusCode: (int)response.StatusCode,
                        errorCode: "DESERIALIZATION_ERROR",
                        message: "Không thể giải mã dữ liệu JSON từ Backend API.");
                }

                return deserialized;
            }
            catch (JsonException ex)
            {
                throw new DesktopApiException(
                    statusCode: (int)response.StatusCode,
                    errorCode: "INVALID_JSON",
                    message: "Dữ liệu JSON từ Backend API không khớp định dạng mong đợi.",
                    innerException: ex);
            }
        }
    }

    private static DesktopApiException ParseApiError(int statusCode, string payload)
    {
        if (!string.IsNullOrWhiteSpace(payload))
        {
            try
            {
                var error = JsonSerializer.Deserialize<ApiErrorContract>(payload, JsonOptions);
                if (error is not null && (!string.IsNullOrWhiteSpace(error.Title) || !string.IsNullOrWhiteSpace(error.Code)))
                {
                    var code = string.IsNullOrWhiteSpace(error.Code) ? $"HTTP_{statusCode}" : error.Code;
                    var title = string.IsNullOrWhiteSpace(error.Title) ? DefaultMessageForStatus(statusCode) : error.Title;
                    return new DesktopApiException(
                        statusCode: statusCode,
                        errorCode: code,
                        message: title,
                        traceId: error.TraceId,
                        validationErrors: error.Errors,
                        lockedUntilUtc: error.LockedUntilUtc,
                        retryAfterSeconds: error.RetryAfterSeconds);
                }
            }
            catch (JsonException)
            {
                // Fall back to status-based error below.
            }
        }

        return new DesktopApiException(statusCode, $"HTTP_{statusCode}", DefaultMessageForStatus(statusCode));
    }

    private static string InferImageContentType(string filePath) =>
        System.IO.Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };

    private static string DefaultMessageForStatus(int statusCode) => statusCode switch
    {
        400 => "Dữ liệu gửi lên không hợp lệ.",
        401 => "Phiên đăng nhập đã hết hạn hoặc thông tin xác thực không hợp lệ.",
        403 => "Tài khoản hiện tại không có quyền thực hiện thao tác này.",
        404 => "Không tìm thấy tài nguyên yêu cầu.",
        409 => "Thao tác bị từ chối do xung đột trạng thái nghiệp vụ.",
        423 => "Tài khoản đang bị tạm khóa đăng nhập.",
        429 => "Gửi quá nhiều yêu cầu. Vui lòng thử lại sau.",
        >= 500 => "Hệ thống Backend đang gặp lỗi nội bộ.",
        _ => $"Yêu cầu thất bại (HTTP {statusCode})."
    };

    private static string NormalizeBaseUrl(string? url)
    {
        var trimmed = string.IsNullOrWhiteSpace(url) ? DefaultBaseUrl : url.Trim().TrimEnd('/');
        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var parsed) ||
            (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException($"Địa chỉ API Backend không hợp lệ: '{url}'. Hãy dùng dạng http://localhost:5078", nameof(url));
        }

        return trimmed;
    }

    private static Uri BuildUri(string baseUrl, string relativePath)
    {
        var normalizedPath = relativePath.StartsWith('/') ? relativePath : "/" + relativePath;
        return new Uri(baseUrl + normalizedPath, UriKind.Absolute);
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}
