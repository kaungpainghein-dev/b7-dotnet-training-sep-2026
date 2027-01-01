using Sep2026_NL_DI.DataAccess.AppDbContextModels;

namespace Sep2026_NL_DI.Domain.Features.StoreFeature
{
    public interface IStoreService
    {
        Task<List<TblKhstore>> storeList();
    }
}
