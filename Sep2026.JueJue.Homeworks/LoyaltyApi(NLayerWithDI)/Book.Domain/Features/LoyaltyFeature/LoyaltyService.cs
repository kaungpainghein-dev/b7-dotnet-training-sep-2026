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

    public LoyaltyService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private HttpClient CreateLoyaltyClient()
    {
        HttpClient client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_configuration["LoyaltyApi:BaseUrl"]!);
        client.DefaultRequestHeaders.Add("x-system-id", _configuration["LoyaltyApi:SystemId"]!);
        client.DefaultRequestHeaders.Add("x-api-key", _configuration["LoyaltyApi:ApiKey"]!);
        return client;
    }

    public async Task<Result<AwardPointsResponse>> AwardPoints(AwardPointsRequest request)
    {
        try
        {
            HttpClient client = CreateLoyaltyClient();

            string jsonBody = JsonConvert.SerializeObject(new
            {
                externalUserId = request.ExternalUserId,
                fullName = request.FullName,
                eventKey = request.EventKey,
                customerAmount = request.CustomerAmount,
                referenceId = request.ReferenceId
            });
            var content = new StringContent(jsonBody, Encoding.UTF8, Application.Json);

            var response = await client.PostAsync("/api/v1/events/process", content);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return Result<AwardPointsResponse>.Failure(
                    $"Loyalty API error ({(int)response.StatusCode}): {json}",
                    ResultStatus.SystemError);
            }

            var data = JsonConvert.DeserializeObject<AwardPointsResponse>(json)!;
            return Result<AwardPointsResponse>.Success(data, "Points awarded successfully.");
        }
        catch (Exception)
        {
            return Result<AwardPointsResponse>.Failure(
                "Loyalty API cannot be called right now.",
                ResultStatus.SystemError);
        }
    }

    public async Task<Result<LoyaltyBalanceResponse>> GetBalance(string externalUserId)
    {
        try
        {
            HttpClient client = CreateLoyaltyClient();

            var response = await client.GetAsync($"/api/v1/accounts/lookup/{externalUserId}");
            string json = await response.Content.ReadAsStringAsync();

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