using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;

public class LoyaltyService : ILoyaltyService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public LoyaltyService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private bool IsEnabled()
    {
        return _configuration.GetValue<bool>("LoyaltyApi:Enabled");
    }

    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("LoyaltyApi");
        var systemId = _configuration["LoyaltyApi:SystemId"] ?? string.Empty;
        var apiKey = _configuration["LoyaltyApi:ApiKey"] ?? string.Empty;

        client.DefaultRequestHeaders.Remove("x-system-id");
        client.DefaultRequestHeaders.Remove("x-api-key");
        client.DefaultRequestHeaders.Add("x-system-id", systemId);
        client.DefaultRequestHeaders.Add("x-api-key", apiKey);

        return client;
    }

    private static ErrorType MapErrorType(HttpStatusCode statusCode)
    {
        if (statusCode == HttpStatusCode.NotFound)
        {
            return ErrorType.NotFound;
        }

        if (statusCode == HttpStatusCode.Conflict)
        {
            return ErrorType.Conflict;
        }

        if ((int)statusCode >= 500)
        {
            return ErrorType.ServiceUnavailable;
        }

        return ErrorType.Validation;
    }

    public async Task<Result<LoyaltyEventResponse>> ProcessEventAsync(LoyaltyEventRequest request)
    {
        if (!IsEnabled())
        {
            return Result<LoyaltyEventResponse>.Failure(
                "Loyalty API integration is disabled.",
                ErrorType.Disabled);
        }

        try
        {
            var client = CreateClient();

            var payload = new
            {
                externalUserId = request.ExternalUserId,
                fullName = request.FullName,
                eventKey = string.IsNullOrWhiteSpace(request.EventKey)
                    ? (_configuration["LoyaltyApi:PurchaseEventKey"] ?? "PURCHASE")
                    : request.EventKey,
                customerAmount = request.CustomerAmount,
                referenceId = request.ReferenceId,
                mobile = request.Mobile,
                email = request.Email
            };

            var response = await client.PostAsJsonAsync("/api/v1/events/process", payload);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Result<LoyaltyEventResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {error}",
                    MapErrorType(response.StatusCode));
            }

            var data = await response.Content.ReadFromJsonAsync<LoyaltyEventResponse>();
            if (data == null)
            {
                return Result<LoyaltyEventResponse>.Failure(
                    "Empty response from Loyalty API.",
                    ErrorType.ServiceUnavailable);
            }

            return Result<LoyaltyEventResponse>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<LoyaltyEventResponse>.Failure(
                $"Loyalty API unavailable: {ex.Message}",
                ErrorType.ServiceUnavailable);
        }
    }

    public async Task<Result<LoyaltyAccountResponse>> GetAccountLookupAsync(string externalUserId)
    {
        if (!IsEnabled())
        {
            return Result<LoyaltyAccountResponse>.Failure(
                "Loyalty API integration is disabled.",
                ErrorType.Disabled);
        }

        try
        {
            var client = CreateClient();
            var encodedUserId = Uri.EscapeDataString(externalUserId);
            var response = await client.GetAsync($"/api/v1/accounts/lookup/{encodedUserId}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Result<LoyaltyAccountResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {error}",
                    MapErrorType(response.StatusCode));
            }

            var data = await response.Content.ReadFromJsonAsync<LoyaltyAccountResponse>();
            if (data == null)
            {
                return Result<LoyaltyAccountResponse>.Failure(
                    "Empty response from Loyalty API.",
                    ErrorType.ServiceUnavailable);
            }

            return Result<LoyaltyAccountResponse>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<LoyaltyAccountResponse>.Failure(
                $"Loyalty API unavailable: {ex.Message}",
                ErrorType.ServiceUnavailable);
        }
    }

    public async Task<Result<List<LoyaltyRewardResponse>>> GetActiveRewardsAsync()
    {
        if (!IsEnabled())
        {
            return Result<List<LoyaltyRewardResponse>>.Failure(
                "Loyalty API integration is disabled.",
                ErrorType.Disabled);
        }

        try
        {
            var client = CreateClient();
            var response = await client.GetAsync("/api/v1/rewards/active");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Result<List<LoyaltyRewardResponse>>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {error}",
                    MapErrorType(response.StatusCode));
            }

            var data = await response.Content.ReadFromJsonAsync<List<LoyaltyRewardResponse>>();
            return Result<List<LoyaltyRewardResponse>>.Success(data ?? new List<LoyaltyRewardResponse>());
        }
        catch (Exception ex)
        {
            return Result<List<LoyaltyRewardResponse>>.Failure(
                $"Loyalty API unavailable: {ex.Message}",
                ErrorType.ServiceUnavailable);
        }
    }

    public async Task<Result<LoyaltyClaimResponse>> ClaimRewardAsync(LoyaltyClaimRequest request)
    {
        if (!IsEnabled())
        {
            return Result<LoyaltyClaimResponse>.Failure(
                "Loyalty API integration is disabled.",
                ErrorType.Disabled);
        }

        try
        {
            var client = CreateClient();
            var payload = new
            {
                externalUserId = request.ExternalUserId,
                rewardId = request.RewardId,
                referenceId = request.ReferenceId,
                notes = request.Notes
            };

            var response = await client.PostAsJsonAsync("/api/v1/redemption/claim", payload);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Result<LoyaltyClaimResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {error}",
                    MapErrorType(response.StatusCode));
            }

            var data = await response.Content.ReadFromJsonAsync<LoyaltyClaimResponse>();
            if (data == null)
            {
                return Result<LoyaltyClaimResponse>.Failure(
                    "Empty response from Loyalty API.",
                    ErrorType.ServiceUnavailable);
            }

            return Result<LoyaltyClaimResponse>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<LoyaltyClaimResponse>.Failure(
                $"Loyalty API unavailable: {ex.Message}",
                ErrorType.ServiceUnavailable);
        }
    }
}