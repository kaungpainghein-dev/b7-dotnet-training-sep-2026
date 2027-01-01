using Microsoft.EntityFrameworkCore;
using MT.PosSystem.NLayer.DataAccess.AppDbContextModels;
using MT.PosSystem.NLayer.Domain.Features.CategoryFeature;
using MT.PosSystem.NLayer.Domain.Features.CustomerFeature;
using MT.PosSystem.NLayer.Domain.Features.LoyaltyFeature;
using MT.PosSystem.NLayer.Domain.Features.OrderFeature;
using MT.PosSystem.NLayer.Domain.Features.ProductFeature;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ILoyaltyService, LoyaltyService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection"));
});

builder.Services.AddHttpClient("LoyaltyApi", client =>
{
    var baseUrl = builder.Configuration["LoyaltyApi:BaseUrl"] ?? "https://loyalty-point-system-two.vercel.app";
    var timeoutSeconds = builder.Configuration.GetValue<int?>("LoyaltyApi:TimeoutSeconds") ?? 10;

    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
