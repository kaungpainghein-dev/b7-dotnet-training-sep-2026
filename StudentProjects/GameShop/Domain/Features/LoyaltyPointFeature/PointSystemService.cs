using Microsoft.EntityFrameworkCore;
using Sep2026.GameShop.Database.GameShopAppDbContext;
using Sep2026.GameShop.Domain.Shared.Utils;
using Sep2026.GameShop.Domain.Shared.PointSystemClient;
using Sep2026.GameShop.Domain.Shared.PointSystemClient.Models;

namespace Sep2026.GameShop.Domain.Features.LoyaltyPointFeature;

public class PointSystemService : IPointSystemService
{
    private readonly IPointSystemClient _client;
    private readonly GameShopAppDbContext _db;

    public PointSystemService(IPointSystemClient client, GameShopAppDbContext db)
    {
        _client = client;
        _db = db;
    }

    public Task<List<ViewRewardsResponse>> ViewRewardsAsync()
    {
        return _client.ExecuteAsync<string,List<ViewRewardsResponse>>(PointSystemEndpoints.ViewRewards, null)!;
    }


    public Task<ViewBalanceResponse> ViewBalanceAsync(int customerId)
    {
        return _client.ExecuteAsync<string, ViewBalanceResponse>(PointSystemEndpoints.ViewBalance, $"customer-{customerId}")!;
    }


    public Task<PointSystemResponse> ClaimRewardAsync(CustomClaimRewardRequest request)
    {
        var claimRewardRequest = ModelConverter.ToClaimRewardRequest(request);
        return _client.ExecuteAsync<ClaimRewardRequest, PointSystemResponse>(PointSystemEndpoints.ClaimRewards, claimRewardRequest)!;
    }

    public async Task<string> AddPointAsync(CustomAddPointRequest request)
    {
        try
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId && !c.IsDeleted);
            if (customer == null)
                throw new PointSystemServiceException("Customer not found", PointSystemServiceFailure.InvalidRequest);

            if (request.CustomerAmount < 0 || request.CustomerAmount > int.MaxValue)
                return "Loyalty points could not be awarded: amount exceeds the point service limit.";

            var processEventRequest = new AddPointRequest
            {
                CustomerAmount = Convert.ToInt32(request.CustomerAmount),
                ExternalUserId = $"customer-{customer.Id}",
                Email = customer.CustomerEmail ?? "",
                FullName = customer.CustomerName,
                Mobile = customer.CustomerPhoneNumber,
                EventKey = request.EventKey,
                ReferenceId = request.ReferenceId
            };

            var result = await _client.ExecuteAsync<AddPointRequest,AddPointResponse>(PointSystemEndpoints.AddPoint, processEventRequest);
            return $"Points Received.Total point : {result.CurrentBalance} points";
        }
        catch (PointSystemServiceException ex)
        {
            return ex.Message;
        }
    }


}
