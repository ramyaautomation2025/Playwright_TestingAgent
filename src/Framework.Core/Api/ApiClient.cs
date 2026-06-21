using System.Text.Json;
using Microsoft.Playwright;
using Serilog;

namespace Framework.Core.Api;

public class ApiClient : IAsyncDisposable
{
    private readonly IAPIRequestContext _request;
    private readonly ILogger _log;

    private ApiClient(IAPIRequestContext request, ILogger log) { _request = request; _log = log; }

    public static async Task<ApiClient> CreateAsync(IPlaywright playwright, string baseUrl, ILogger log)
    {
        var ctx = await playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = baseUrl,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Accept"] = "application/json",
                ["Content-Type"] = "application/json"
            }
        });
        return new ApiClient(ctx, log);
    }

    public Task<IAPIResponse> GetAsync(string path)
    { _log.Information("GET {Path}", path); return _request.GetAsync(path); }

    public Task<IAPIResponse> PostAsync(string path, object body)
    { _log.Information("POST {Path}", path); return _request.PostAsync(path, new() { DataObject = body }); }

    public Task<IAPIResponse> PutAsync(string path, object body)
    { _log.Information("PUT {Path}", path); return _request.PutAsync(path, new() { DataObject = body }); }

    public Task<IAPIResponse> DeleteAsync(string path)
    { _log.Information("DELETE {Path}", path); return _request.DeleteAsync(path); }

    public static async Task<T?> DeserializeAsync<T>(IAPIResponse response)
        => JsonSerializer.Deserialize<T>(await response.TextAsync(),
               new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

    public ValueTask DisposeAsync() => _request.DisposeAsync();
}