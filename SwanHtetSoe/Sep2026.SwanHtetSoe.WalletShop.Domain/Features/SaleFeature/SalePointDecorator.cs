using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Sep2026.SwanHtetSoe.WalletShop.Database.Models;
using Sep2026.WalletShop.Domain.Models.Sales;

namespace Sep2026.WalletShop.Features.SaleFeature
{
    public class SalePointDecorator : ISaleService
    {
        private readonly ISaleService    _inner;
        private readonly IPointApiClient _pointApiClient;
        private readonly IUserService    _userService;

        public SalePointDecorator(ISaleService inner, IPointApiClient pointApiClient, IUserService userService)
        {
            _inner          = inner;
            _pointApiClient = pointApiClient;
            _userService    = userService;
        }

        public Task<List<SaleDto>> GetMyPurchases(int userId) => _inner.GetMyPurchases(userId);

        public async Task<SellResult<WalletDto>> SellWalletAsync(SellWalletDto dto)
        {
            SellResult<WalletDto> result = await _inner.SellWalletAsync(dto);
            if (result.IsSuccess && dto.UserId.HasValue)
            {  
                var user      = await _userService.GetById(dto.UserId.Value);
                var purchases = await _inner.GetMyPurchases(dto.UserId.Value);  
                var lastPurchase = purchases.LastOrDefault();
                var totalAmount = result.Value!.CalculateTotalAmount(dto.Qty);

                await AwardPointsForFirstPurchase(user, purchases, lastPurchase, totalAmount);
                await AwardPointsForPurchase(user, lastPurchase, totalAmount);
            }
            return result;
        }

        private async Task AwardPointsForFirstPurchase(UserDto? user, List<SaleDto> purchases, SaleDto? lastPurchase, decimal totalAmount)
        {
            if (purchases.Count == 1 && user != null)
                await ProcessPointEventAsync(new PointEventParamDto
                {
                    User        = user,
                    EventKey    = EventKeys.FIRST_PURCHASE,
                    TotalAmount = totalAmount,
                    ReferenceId = lastPurchase?.InvoiceNo ?? string.Empty,
                    Context     = "first purchase"
                });
        }

        private async Task AwardPointsForPurchase(UserDto? user, SaleDto? lastPurchase, decimal totalAmount)
        {
            if (user != null)
                await ProcessPointEventAsync(new PointEventParamDto
                {
                    User        = user,
                    EventKey    = EventKeys.PURCHASE,
                    TotalAmount = totalAmount,
                    ReferenceId = lastPurchase?.InvoiceNo ?? string.Empty,
                    Context     = "purchase"
                });
        }

        private async Task ProcessPointEventAsync(PointEventParamDto param)
        {
            try
            {
                await _pointApiClient.ProcessEventAsync(new ProcessEventRequest
                {
                    ExternalUserId = param.User.UserCode,
                    FullName       = param.User.FullName,
                    Mobile         = param.User.Mobile,
                    Email          = param.User.Email,
                    EventKey       = param.EventKey,
                    CustomerAmount = param.TotalAmount,
                    ReferenceId    = param.ReferenceId
                });
            }
            catch (Exception ex) { Console.WriteLine($"Point API error ({param.Context}): {ex.Message}"); }
        }
    }
}
