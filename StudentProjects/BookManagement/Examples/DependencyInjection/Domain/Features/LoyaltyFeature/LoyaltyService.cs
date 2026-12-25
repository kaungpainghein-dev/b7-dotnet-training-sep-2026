using Book.Domain.Common;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Book.Domain.Features.LoyaltyFeature;

public class LoyaltyService : ILoyaltyService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    // Constructor DI: ASP.NET Core automatically injects IHttpClientFactory and IConfiguration
    public LoyaltyService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    // Shared helper so we don't repeat BaseAddress and header setup in every method
    private HttpClient CreateLoyaltyClient()
    {
        // Create a managed HttpClient from the factory (prevents socket exhaustion & handles DNS updates)
        HttpClient client = _httpClientFactory.CreateClient();

        // Read BaseUrl and auth credentials from Book.Api/appsettings.json -> "LoyaltyApi" section
        client.BaseAddress = new Uri(_configuration["LoyaltyApi:BaseUrl"]!);
        client.DefaultRequestHeaders.Add("x-system-id", _configuration["LoyaltyApi:SystemId"]!);
        client.DefaultRequestHeaders.Add("x-api-key", _configuration["LoyaltyApi:ApiKey"]!);

        return client;
    }

    // Step 1: Award points when a customer buys books (POST /api/v1/events/process)
    public async Task<Result<AwardPointsResponse>> AwardPoints(AwardPointsRequest request)
    {
        try
        {
            HttpClient client = CreateLoyaltyClient();

            // Convert our request object to JSON using camelCase property names expected by LoyaltyDesk
            string jsonBody = JsonConvert.SerializeObject(new
            {
                externalUserId = request.ExternalUserId,
                fullName = request.FullName,
                eventKey = request.EventKey,
                customerAmount = request.CustomerAmount,
                referenceId = request.ReferenceId
            });

            // Wrap the JSON string in StringContent with UTF-8 encoding and "application/json" content type
            var content = new StringContent(jsonBody, Encoding.UTF8, Application.Json);

            // Send POST request to LoyaltyDesk
            var response = await client.PostAsync("/api/v1/events/process", content);
            string json = await response.Content.ReadAsStringAsync();

            // If LoyaltyDesk responds with 4xx/5xx (e.g., invalid rule or bad API key), return Failure Result
            if (!response.IsSuccessStatusCode)
            {
                return Result<AwardPointsResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {json}",
                    ResultStatus.SystemError);
            }

            // Deserialize the JSON response (e.g., { "currentBalance": 10 }) into AwardPointsResponse
            var data = JsonConvert.DeserializeObject<AwardPointsResponse>(json)!;
            return Result<AwardPointsResponse>.Success(data, "Points awarded successfully.");
        }
        catch (Exception)
        {
            // If LoyaltyDesk is completely down, offline, or times out, HttpClient throws an exception.
            // Catching it and returning Result.Failure keeps our Book API alive without crashing!
            return Result<AwardPointsResponse>.Failure(
                "Loyalty API cannot be called right now.",
                ResultStatus.SystemError);
        }
    }

    // Step 2: Check a customer's current point balance (GET /api/v1/accounts/lookup/{externalUserId})
    public async Task<Result<LoyaltyBalanceResponse>> GetBalance(string externalUserId)
    {
        try
        {
            HttpClient client = CreateLoyaltyClient();

            // GET request doesn't need a request body
            var response = await client.GetAsync($"/api/v1/accounts/lookup/{externalUserId}");
            string json = await response.Content.ReadAsStringAsync();

            // If the customer doesn't exist yet or API returns error, return NotFound Result
            if (!response.IsSuccessStatusCode)
            {
                return Result<LoyaltyBalanceResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {json}",
                    ResultStatus.NotFound);
            }

            var data = JsonConvert.DeserializeObject<LoyaltyBalanceResponse>(json)!;
            return Result<LoyaltyBalanceResponse>.Success(data);
        }
        catch (Exception)
        {
            return Result<LoyaltyBalanceResponse>.Failure(
                "Loyalty API cannot be called right now.",
                ResultStatus.SystemError);
        }
    }

    // Step 3: Get all active rewards from LoyaltyDesk (GET /api/v1/rewards/active)
    public async Task<Result<List<LoyaltyRewardResponse>>> GetActiveRewards()
    {
        try
        {
            HttpClient client = CreateLoyaltyClient();

            var response = await client.GetAsync("/api/v1/rewards/active");
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return Result<List<LoyaltyRewardResponse>>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {json}",
                    ResultStatus.SystemError);
            }

            // Deserialize the JSON array into a List<LoyaltyRewardResponse>
            var data = JsonConvert.DeserializeObject<List<LoyaltyRewardResponse>>(json)!;
            return Result<List<LoyaltyRewardResponse>>.Success(data);
        }
        catch (Exception)
        {
            return Result<List<LoyaltyRewardResponse>>.Failure(
                "Loyalty API cannot be called right now.",
                ResultStatus.SystemError);
        }
    }

    // Step 4: Claim/redeem a reward using the customer's points (POST /api/v1/redemption/claim)
    public async Task<Result<ClaimRewardResponse>> ClaimReward(ClaimRewardRequest request)
    {
        try
        {
            HttpClient client = CreateLoyaltyClient();

            string jsonBody = JsonConvert.SerializeObject(new
            {
                externalUserId = request.ExternalUserId,
                rewardId = request.RewardId,
                referenceId = request.ReferenceId
            });
            var content = new StringContent(jsonBody, Encoding.UTF8, Application.Json);

            var response = await client.PostAsync("/api/v1/redemption/claim", content);
            string json = await response.Content.ReadAsStringAsync();

            // e.g., if customer doesn't have enough points or reward is out of stock
            if (!response.IsSuccessStatusCode)
            {
                return Result<ClaimRewardResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {json}",
                    ResultStatus.ValidationError);
            }

            var data = JsonConvert.DeserializeObject<ClaimRewardResponse>(json)!;
            return Result<ClaimRewardResponse>.Success(data, "Reward claimed successfully.");
        }
        catch (Exception)
        {
            return Result<ClaimRewardResponse>.Failure(
                "Loyalty API cannot be called right now.",
                ResultStatus.SystemError);
        }
    }
}