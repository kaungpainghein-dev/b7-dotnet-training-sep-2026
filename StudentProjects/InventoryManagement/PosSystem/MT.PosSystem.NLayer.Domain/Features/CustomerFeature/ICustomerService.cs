using MT.PosSystem.NLayer.Domain.Common;

namespace MT.PosSystem.NLayer.Domain.Features.CustomerFeature;

public interface ICustomerService
{
    Task<Result<List<CustomerResponse>>> GetAllAsync();
    Task<Result<CustomerResponse>> GetByIdAsync(int id);
    Task<Result<List<CustomerResponse>>> LookupAsync(string? keyword);
    Task<Result<CustomerResponse>> CreateAsync(CustomerRequest request);
    Task<Result<CustomerResponse>> UpdateAsync(int id, CustomerRequest request);
    Task<Result<bool>> DeleteAsync(int id);
}
