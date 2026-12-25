//using Book.DataAccess.AppDbContextModels;
//using Microsoft.EntityFrameworkCore;

//namespace Book.Domain.Features.AuthorFeature;

//public class AuthorService : IAuthorService
//{
//    private readonly AppDbContext _db;

//    public AuthorService(AppDbContext db)
//    {
//        _db = db;
//    }

//    //private readonly AppDbContext _db = new AppDbContext();

//    public async Task<List<TblAuthor>> GetAuthors()
//    {
//        List<TblAuthor> lst = await _db.TblAuthors
//            .AsNoTracking()
//            .Where(x => x.DeleteFlag == false)
//            .ToListAsync();

//        return lst;
//    }

//    public async Task<TblAuthor?> GetAuthor(int id)
//    {
//        var item = await _db.TblAuthors
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);

//        return item;
//    }

//    public async Task<TblAuthor> CreateAuthor(TblAuthor author)
//    {
//        author.DeleteFlag = false;
//        await _db.TblAuthors.AddAsync(author);
//        await _db.SaveChangesAsync();

//        return author;
//    }

//    public async Task<TblAuthor?> UpdateAuthor(int id, TblAuthor author)
//    {
//        var item = await _db.TblAuthors
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);
//        if (item is null)
//        {
//            return null;
//        }

//        item.AuthorName = author.AuthorName;

//        _db.Entry(item).State = EntityState.Modified;
//        await _db.SaveChangesAsync();

//        return item;
//    }

//    public async Task<TblAuthor?> PatchAuthor(int id, TblAuthor author)
//    {
//        var item = await _db.TblAuthors
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);
//        if (item is null)
//        {
//            return null;
//        }

//        if (!string.IsNullOrEmpty(author.AuthorName))
//        {
//            item.AuthorName = author.AuthorName;
//        }

//        _db.Entry(item).State = EntityState.Modified;
//        await _db.SaveChangesAsync();

//        return item;
//    }

//    public async Task<TblAuthor?> DeleteAuthor(int id)
//    {
//        var item = await _db.TblAuthors
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);
//        if (item is null)
//        {
//            return null;
//        }

//        item.DeleteFlag = true;
//        _db.Entry(item).State = EntityState.Modified;
//        await _db.SaveChangesAsync();

//        return item;
//    }
//}

using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Book.Domain.Features.AuthorFeature;

public class AuthorService : IAuthorService
{
    private readonly AppDbContext _db;

    public AuthorService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<TblAuthor>>> GetAuthors()
    {
        List<TblAuthor> lst = await _db.TblAuthors
            .AsNoTracking()
            .Where(x => x.DeleteFlag == false)
            .ToListAsync();

        return Result<List<TblAuthor>>.Success(lst);
    }

    public async Task<Result<TblAuthor>> GetAuthor(int id)
    {
        var item = await _db.TblAuthors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result<TblAuthor>.Failure("Author not found.", ResultStatus.NotFound);
        }

        return Result<TblAuthor>.Success(item);
    }

    public async Task<Result<TblAuthor>> CreateAuthor(AuthorRequest request)
    {
        // Business validation: author name cannot be empty
        if (string.IsNullOrWhiteSpace(request.AuthorName))
        {
            return Result<TblAuthor>.Failure("Author name is required.", ResultStatus.ValidationError);
        }

        var author = new TblAuthor
        {
            AuthorName = request.AuthorName,
            DeleteFlag = false
        };

        await _db.TblAuthors.AddAsync(author);
        await _db.SaveChangesAsync();

        return Result<TblAuthor>.Success(author, "Author created successfully.");
    }

    public async Task<Result<TblAuthor>> UpdateAuthor(int id, AuthorRequest request)
    {
        var item = await _db.TblAuthors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result<TblAuthor>.Failure("Author not found.", ResultStatus.NotFound);
        }

        item.AuthorName = request.AuthorName;

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return Result<TblAuthor>.Success(item, "Author updated successfully.");
    }

    public async Task<Result<TblAuthor>> PatchAuthor(int id, AuthorRequest request)
    {
        var item = await _db.TblAuthors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result<TblAuthor>.Failure("Author not found.", ResultStatus.NotFound);
        }

        if (!string.IsNullOrEmpty(request.AuthorName))
        {
            item.AuthorName = request.AuthorName;
        }

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return Result<TblAuthor>.Success(item, "Author updated successfully.");
    }

    public async Task<Result> DeleteAuthor(int id)
    {
        var item = await _db.TblAuthors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AuthorId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result.Failure("Author not found.", ResultStatus.NotFound);
        }

        item.DeleteFlag = true;
        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return Result.Success("Author deleted successfully.");
    }
}