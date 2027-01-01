using Microsoft.EntityFrameworkCore;
using TestBogus.Data;
using TestBogus.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IStudentBogusSeeder, StudentBogusSeeder>();

var app = builder.Build();

// Seed Bogus student records on application startup.
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<IStudentBogusSeeder>();
    var seedCount = builder.Configuration.GetValue<int?>("BogusSettings:SeedCount") ?? 10;
    await seeder.SeedAsync(seedCount);
}

app.MapGet("/", async (AppDbContext db) =>
{
    var students = await db.Students
        .AsNoTracking()
        .OrderBy(s => s.Id)
        .ToListAsync();

    return Results.Ok(new
    {
        Message = "TestBogus is running. Startup Bogus seed completed.",
        TotalCount = students.Count,
        Students = students
    });
});

app.MapGet("/api/students", async (AppDbContext db) =>
    Results.Ok(await db.Students.AsNoTracking().OrderBy(s => s.Id).ToListAsync()));

app.MapPost("/api/students/seed/{count:int?}", async (int? count, IStudentBogusSeeder seeder) =>
{
    var requestedCount = count is > 0 ? count.Value : 5;
    var inserted = await seeder.SeedAsync(requestedCount);
    return Results.Ok(new
    {
        InsertedCount = inserted.Count,
        InsertedStudents = inserted
    });
});

app.Run();
