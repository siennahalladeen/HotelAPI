using System.Text;
using Microsoft.Extensions.Options;

namespace StayConnect.Client.Services;

public sealed class StayConnectApiOptions
{
    public string BaseUrl { get; set; } =
        "http://localhost:5230/";

    public string ApiKey { get; set; } = "";

    public string ApiKeyHeader { get; set; } =
        "x-apikey";
}

public sealed record ApiCallResult(
    int StatusCode,
    string ReasonPhrase,
    string ContentType,
    string Body)
{
    public bool IsSuccess =>
        StatusCode >= 200 && StatusCode < 300;
}

public sealed class StayConnectApiClient
{
    private readonly HttpClient _http;
    private readonly StayConnectApiOptions _options;

    public StayConnectApiClient(
        HttpClient http,
        IOptions<StayConnectApiOptions> options)
    {
        _http = http;
        _options = options.Value;

        if (!Uri.TryCreate(
                _options.BaseUrl,
                UriKind.Absolute,
                out var baseUri))
        {
            throw new InvalidOperationException(
                "Api:BaseUrl must be an absolute URL.");
        }

        _http.BaseAddress = baseUri.ToString().EndsWith("/")
            ? baseUri
            : new Uri(baseUri + "/");

        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<ApiCallResult> SendAsync(
        HttpMethod method,
        string relativePath,
        string? jsonBody = null,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            method,
            relativePath);

        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            request.Headers.TryAddWithoutValidation(
                _options.ApiKeyHeader,
                _options.ApiKey);
        }

        if (jsonBody is not null &&
            method != HttpMethod.Get &&
            method != HttpMethod.Delete)
        {
            request.Content = new StringContent(
                jsonBody,
                Encoding.UTF8,
                "application/json");
        }

        using var response = await _http.SendAsync(
            request,
            cancellationToken);

        var body = await response.Content.ReadAsStringAsync(
            cancellationToken);

        return new ApiCallResult(
            (int)response.StatusCode,
            response.ReasonPhrase ?? "",
            response.Content.Headers.ContentType?.ToString() ?? "",
            body);
    }
}