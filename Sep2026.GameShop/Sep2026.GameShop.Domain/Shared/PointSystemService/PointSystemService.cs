using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Shared.PointSystemService.Models;
using Sep2026.GameShop.Domain.Utils;
using System.Net.Mime;

namespace Sep2026.GameShop.Domain.Shared.PointSystemService;

public class PointSystemService : IPointSystemService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly GameShopAppDbContext _db;

    public PointSystemService(IHttpClientFactory httpClientFactory, IConfiguration configuration, GameShopAppDbContext db)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _db = db;
    }

    public async Task<PointSystemModel.ProcessEventResponse> PostProcessEventAsync(PointSystemModel.ProcessEventRequest request)
    {
        //check required fields
        if (request == null)
            throw new PointSystemServiceException("Request body should be empty", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.ExternalUserId))
            throw new PointSystemServiceException("External user Id is required", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.EventKey))
            throw new PointSystemServiceException("Event Key is required", PointSystemServiceFailure.InvalidRequest);

        //check system required fileds
        if (string.IsNullOrWhiteSpace(request.ReferenceId))
            throw new PointSystemServiceException("Reference Key is required", PointSystemServiceFailure.InvalidRequest);
        if (request.CustomerAmount < 0)
            throw new PointSystemServiceException("customer ammount should not be lower than 0", PointSystemServiceFailure.InvalidRequest);


        request.EventKey = request.EventKey.Trim().ToUpper();

        string json = ModelConverter.ToJsonString(request);
        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
        {
            RequestUri = new Uri("events/process", UriKind.Relative),
            Method = HttpMethod.Post,
            Content = new StringContent(json, System.Text.Encoding.UTF8, MediaTypeNames.Application.Json)
        };


        string responseJson = await ExecuteAsync(httpRequestMessage);
        return ModelConverter.ToObjectResponse<PointSystemModel.ProcessEventResponse>(responseJson);

    }

    //account id rules : prefix + number 
    public async Task<PointSystemModel.AccountLookUpResponse> GetAccountLookUpAsync(int customerId)
    {
        string customerIdString = $"customer-{customerId}";
        HttpRequestMessage request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"accounts/lookup/{customerIdString}", UriKind.Relative)
        };

        string responseJson = await ExecuteAsync(request);
        return ModelConverter.ToObjectResponse<PointSystemModel.AccountLookUpResponse>(responseJson);
    }

    public async Task<List<PointSystemModel.RewardResponse>> GetRewardsAsync()
    {
        HttpRequestMessage request = new HttpRequestMessage
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri("rewards/active", UriKind.Relative)
        };
        string responseJson = await ExecuteAsync(request);
        return ModelConverter.ToObjectResponse<List<PointSystemModel.RewardResponse>>(responseJson);
    }

    public async Task<bool> PostClaimRewardAsync(PointSystemModel.ClaimRewardRequest request)
    {
        //required fields checking
        if (request == null)
            throw new PointSystemServiceException("Request body must be defined", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.ExternalUserId))
            throw new PointSystemServiceException("External userId is required", PointSystemServiceFailure.InvalidRequest);
        if (string.IsNullOrWhiteSpace(request.RewardId))
            throw new PointSystemServiceException("Reward Id is required", PointSystemServiceFailure.InvalidRequest);


        string json = ModelConverter.ToJsonString(request);

        HttpRequestMessage httpRequestMessage = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            Content = new StringContent(json, System.Text.Encoding.UTF8, MediaTypeNames.Application.Json),
            RequestUri = new Uri("redemption/claim", UriKind.Relative)
        };

        await ExecuteAsync(httpRequestMessage);
        //var response = ModelConverter.ToObjectResponse<PointSystemModel.SuccessResponse>(json);

        return true;
    }

    public async Task<string> ExecuteProcessEventAsync(PointSystemModel.CustomProcessEventRequest request)
    {
        try
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId);
            if (customer == null)
                throw new PointSystemServiceException("Customer not found", PointSystemServiceFailure.InvalidRequest);

            var processEventRequest = new PointSystemModel.ProcessEventRequest
            {
                CustomerAmount = Convert.ToInt32(request.CustomerAmount),
                ExternalUserId = $"customer-{customer.Id}",
                Email = customer.CustomerEmail ?? "",
                FullName = customer.CustomerName,
                Mobile = customer.CustomerPhoneNumber,
                EventKey = request.EventKey,
                ReferenceId = $"game-session-{Guid.NewGuid()}",
            };

            var result = await PostProcessEventAsync(processEventRequest);
            return $"Points Received.Total point : {result.CurrentBalance} points";
        }
        catch (PointSystemServiceException ex)
        {
            return ex.Message;
        }
    }

    //base function 
    public async Task<string> ExecuteAsync(HttpRequestMessage request)
    {

        bool isEnabled = Convert.ToBoolean(_configuration["LoyaltyPointSystem:IsEnabled"]!);

        if (!isEnabled)
            throw new PointSystemServiceException("Loyalty point system api is disabled in appsettings.json.Make it 'IsEnable : true'", PointSystemServiceFailure.IsNotEnabled);

        //note : SendAsync method is just a low level method of all PostAsync GetAsync and so on..
        //HttpRequestMessage + HttpMethod.Method can be used as SendAsync(request).
        HttpClient httpClient = _httpClientFactory.CreateClient("LoyaltyPointSystemClient");

        try
        {
            HttpResponseMessage response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string errorJson = await response.Content.ReadAsStringAsync();
                var errorObject = ModelConverter.ToObjectResponse<PointSystemModel.ErrorResponse>(errorJson);
                string errorMessage = errorObject.Error ?? $"Fail to process.There was an error with status code {response.StatusCode}";

                throw new PointSystemServiceException(errorMessage, PointSystemServiceFailure.InvalidRequest);
            }
            string responseJson = await response.Content.ReadAsStringAsync();
            return responseJson;
        }

        catch (Exception ex)
        {
            //rethrow the PointSystemException to maintain the traceStack.
            if (ex is PointSystemServiceException)
                throw;

            //throw system error , network error or json error
            throw new PointSystemServiceException($"Loyalty Point system failure.", PointSystemServiceFailure.ApiError);
        }


    }
}

