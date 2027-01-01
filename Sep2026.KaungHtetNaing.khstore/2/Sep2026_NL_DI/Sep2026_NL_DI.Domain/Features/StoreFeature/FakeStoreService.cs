using Sep2026_NL_DI.DataAccess.AppDbContextModels;

namespace Sep2026_NL_DI.Domain.Features.StoreFeature;

public class FakeStoreService : IStoreService
{
    public async Task<List<TblKhstore>> storeList()
    {
        return new List<TblKhstore>
        {
            new TblKhstore { KhstoreId = 1, Product = "Pepsi", Price = 1000 },
            new TblKhstore { KhstoreId = 2, Product = "Hamburger", Price = 3000 }
        };
    }
}
