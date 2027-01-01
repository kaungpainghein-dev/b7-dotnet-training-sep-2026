using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MT.PosSystem.NLayer.DataAccess.AppDbContextModels;
using MT.PosSystem.NLayer.Domain.Common;
using MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;

namespace MT.PosSystem.NLayer.Domain.Features.CustomerFeature;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;
    private readonly ILoyaltyService _loyaltyService;
    private readonly IConfiguration _configuration;

    public CustomerService(AppDbContext db, ILoyaltyService loyaltyService, IConfiguration configuration)
    {
        _db = db;
        _loyaltyService = loyaltyService;
        _configuration = configuration;
    }

    public async Task<Result<List<CustomerResponse>>> GetAllAsync()
    {
        List<CustomerResponse> lst = await _db.Customers
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.CustomerId)
            .Select(x => new CustomerResponse
            {
                CustomerId = x.CustomerId,
                CustomerCode = x.CustomerCode,
                FullName = x.FullName,
                Phone = x.Phone,
                Email = x.Email,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Result<List<CustomerResponse>>.Success(lst);
    }

    public async Task<Result<CustomerResponse>> GetByIdAsync(int id)
    {
        CustomerResponse? item = await _db.Customers
            .AsNoTracking()
            .Where(x => x.CustomerId == id && !x.IsDeleted)
            .Select(x => new CustomerResponse
            {
                CustomerId = x.CustomerId,
                CustomerCode = x.CustomerCode,
                FullName = x.FullName,
                Phone = x.Phone,
                Email = x.Email,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .FirstOrDefaultAsync();

        if (item == null)
        {
            return Result<CustomerResponse>.Failure("Customer not found.", ErrorType.NotFound);
        }

        return Result<CustomerResponse>.Success(item);
    }

    public async Task<Result<List<CustomerResponse>>> LookupAsync(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return await GetAllAsync();
        }

        var term = keyword.Trim();

        List<CustomerResponse> lst = await _db.Customers
            .AsNoTracking()
            .Where(x => !x.IsDeleted &&
                        (x.CustomerCode.Contains(term) ||
                         (x.Phone != null && x.Phone.Contains(term)) ||
                         x.FullName.Contains(term)))
            .OrderBy(x => x.CustomerId)
            .Select(x => new CustomerResponse
            {
                CustomerId = x.CustomerId,
                CustomerCode = x.CustomerCode,
                FullName = x.FullName,
                Phone = x.Phone,
                Email = x.Email,
                IsDeleted = x.IsDeleted,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Result<List<CustomerResponse>>.Success(lst);
    }

    public async Task<Result<CustomerResponse>> CreateAsync(CustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerCode) || string.IsNullOrWhiteSpace(request.FullName))
        {
            return Result<CustomerResponse>.Failure("CustomerCode and FullName are required.", ErrorType.Validation);
        }

        var code = request.CustomerCode.Trim();

        bool exists = await _db.Customers
            .AnyAsync(x => x.CustomerCode == code && !x.IsDeleted);

        if (exists)
        {
            return Result<CustomerResponse>.Failure("CustomerCode already exists.", ErrorType.Conflict);
        }

        var entity = new Customer
        {
            CustomerCode = code,
            FullName = request.FullName.Trim(),
            Phone = request.Phone?.Trim(),
            Email = request.Email?.Trim(),
            IsDeleted = false,
            CreatedAt = DateTime.Now
        };

        await _db.Customers.AddAsync(entity);
        await _db.SaveChangesAsync();

        var response = new CustomerResponse
        {
            CustomerId = entity.CustomerId,
            CustomerCode = entity.CustomerCode,
            FullName = entity.FullName,
            Phone = entity.Phone,
            Email = entity.Email,
            IsDeleted = entity.IsDeleted,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
        // Award signup bonus points after customer is saved
        var signupEventKey = _configuration["LoyaltyApi:SignupEventKey"] ?? "CUSTOMER_SIGNUP";
        var loyaltyResult = await _loyaltyService.ProcessEventAsync(new LoyaltyEventRequest
        {
            ExternalUserId = entity.CustomerCode,
            FullName = entity.FullName,
            EventKey = signupEventKey,
            CustomerAmount = 0,
            ReferenceId = $"SIGNUP-{entity.CustomerCode}",
            Mobile = entity.Phone,
            Email = entity.Email
        });
        if (loyaltyResult.IsSuccess && loyaltyResult.Data != null)
        {
            response.LoyaltyPointsBalance = loyaltyResult.Data.CurrentBalance;
            response.LoyaltyMessage = "Signup bonus points awarded successfully.";
        }
        else
        {
            response.LoyaltyMessage = loyaltyResult.ErrorMessage;
        }

        return Result<CustomerResponse>.Success(response);
    }

    public async Task<Result<CustomerResponse>> UpdateAsync(int id, CustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerCode) || string.IsNullOrWhiteSpace(request.FullName))
        {
            return Result<CustomerResponse>.Failure("CustomerCode and FullName are required.", ErrorType.Validation);
        }

        var entity = await _db.Customers
            .FirstOrDefaultAsync(x => x.CustomerId == id && !x.IsDeleted);

        if (entity == null)
        {
            return Result<CustomerResponse>.Failure("Customer not found.", ErrorType.NotFound);
        }

        var code = request.CustomerCode.Trim();

        bool duplicate = await _db.Customers
            .AnyAsync(x => x.CustomerCode == code && x.CustomerId != id && !x.IsDeleted);

        if (duplicate)
        {
            return Result<CustomerResponse>.Failure("CustomerCode already exists.", ErrorType.Conflict);
        }

        entity.CustomerCode = code;
        entity.FullName = request.FullName.Trim();
        entity.Phone = request.Phone?.Trim();
        entity.Email = request.Email?.Trim();
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        var response = new CustomerResponse
        {
            CustomerId = entity.CustomerId,
            CustomerCode = entity.CustomerCode,
            FullName = entity.FullName,
            Phone = entity.Phone,
            Email = entity.Email,
            IsDeleted = entity.IsDeleted,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };

        return Result<CustomerResponse>.Success(response);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var entity = await _db.Customers
            .FirstOrDefaultAsync(x => x.CustomerId == id && !x.IsDeleted);

        if (entity == null)
        {
            return Result<bool>.Failure("Customer not found.", ErrorType.NotFound);
        }

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}
