using Bogus;
using TestBogus.Data;
using TestBogus.Models;

namespace TestBogus.Services;

public interface IStudentBogusSeeder
{
    Task<List<Student>> SeedAsync(int count, CancellationToken cancellationToken = default);
}

public class StudentBogusSeeder(
    AppDbContext dbContext,
    ILogger<StudentBogusSeeder> logger) : IStudentBogusSeeder
{
    private readonly Faker<Student> _studentFaker = new Faker<Student>()
        .RuleFor(s => s.StudentName, f =>
        {
            var fullName = f.Name.FullName();
            return fullName.Length > 50 ? fullName[..50] : fullName;
        });

    public async Task<List<Student>> SeedAsync(int count, CancellationToken cancellationToken = default)
    {
        if (count <= 0)
        {
            return [];
        }

        var fakeStudents = _studentFaker.Generate(count);

        await dbContext.Students.AddRangeAsync(fakeStudents, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Inserted {Count} Bogus student(s) into dbo.tb_student. IDs: {Ids}",
            fakeStudents.Count,
            string.Join(", ", fakeStudents.Select(s => s.Id)));

        return fakeStudents;
    }
}

