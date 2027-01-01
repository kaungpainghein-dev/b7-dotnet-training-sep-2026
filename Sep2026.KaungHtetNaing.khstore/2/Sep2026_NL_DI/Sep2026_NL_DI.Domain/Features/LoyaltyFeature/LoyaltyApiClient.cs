using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace Sep2026_NL_DI.Domain.Features.LoyaltyFeature;

public interface ILoyaltyApiClient
{
    Task<ApiResult<BalanceResponse>> ProcessEventAsync(ThirdPartyEventRequest request, CancellationToken ct = default);
    Task<ApiResult<AccountLookupResponse>> LookupAccountAsync(string externalUserId, CancellationToken ct = default);
    Task<ApiResult<List<RewardResponse>>> GetActiveRewardsAsync(CancellationToken ct = default);
    Task<ApiResult<ClaimApiResponse>> ClaimRewardAsync(ThirdPartyClaimRequest request, CancellationToken ct = default);
}

/// <summary>
/// Typed client created through IHttpClientFactory (see LoyaltyServiceCollectionExtensions).
/// BaseAddress and x-system-id / x-api-key headers are configured there.
/// </summary>
public class LoyaltyApiClient : ILoyaltyApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<LoyaltyApiClient> _logger;

    public LoyaltyApiClient(HttpClient http, ILogger<LoyaltyApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public Task<ApiResult<BalanceResponse>> ProcessEventAsync(ThirdPartyEventRequest request, CancellationToken ct = default)
        => SendAsync<BalanceResponse>(() => _http.PostAsJsonAsync("events/process", request, ct), ct);

    public Task<ApiResult<AccountLookupResponse>> LookupAccountAsync(string externalUserId, CancellationToken ct = default)
        => SendAsync<AccountLookupResponse>(() => _http.GetAsync($"accounts/lookup/{Uri.EscapeDataString(externalUserId)}", ct), ct);

    public Task<ApiResult<List<RewardResponse>>> GetActiveRewardsAsync(CancellationToken ct = default)
        => SendAsync<List<RewardResponse>>(() => _http.GetAsync("rewards/active", ct), ct);

    public Task<ApiResult<ClaimApiResponse>> ClaimRewardAsync(ThirdPartyClaimRequest request, CancellationToken ct = default)
        => SendAsync<ClaimApiResponse>(() => _http.PostAsJsonAsync("redemption/claim", request, ct), ct);

    private async Task<ApiResult<T>> SendAsync<T>(Func<Task<HttpResponseMessage>> call, CancellationToken ct)
    {
        try
        {
            using var response = await call();
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("Third-party API returned {Status}: {Body}", (int)response.StatusCode, body);
                return ApiResult<T>.Fail((int)response.StatusCode, body);
            }

            var data = await response.Content.ReadFromJsonAsync<T>(ct);
            return data is null
                ? ApiResult<T>.Fail(502, "Third-party API returned an empty response.")
                : ApiResult<T>.Ok(data, (int)response.StatusCode);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            _logger.LogError(ex, "Third-party API call failed");
            return ApiResult<T>.Fail(502, $"Third-party API call failed: {ex.Message}");
        }
    }
}
