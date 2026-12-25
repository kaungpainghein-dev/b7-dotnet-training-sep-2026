//using Book.DataAccess.AppDbContextModels;
//using Microsoft.EntityFrameworkCore;

//namespace BookNLayer.Domain.Features.BookFeature;

//public class BookService : IBookService
//{
//    private readonly AppDbContext _db;

//    public BookService(AppDbContext db)
//    {
//        _db = db;
//    }

//    //private readonly AppDbContext _db = new AppDbContext();

//    public async Task<List<TblBook>> GetBooks()
//    {
//        List<TblBook> lst = await _db.TblBooks
//            .AsNoTracking()
//            .Where(x => x.DeleteFlag == false)
//            .ToListAsync();

//        return lst;
//    }

//    public async Task<TblBook?> GetBook(int id)
//    {
//        var item = await _db.TblBooks
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);

//        return item;
//    }

//    public async Task<TblBook> CreateBook(TblBook book)
//    {
//        book.DeleteFlag = false;
//        await _db.TblBooks.AddAsync(book);
//        await _db.SaveChangesAsync();

//        return book;
//    }

//    public async Task<TblBook?> UpdateBook(int id, TblBook book)
//    {
//        var item = await _db.TblBooks
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);
//        if (item is null)
//        {
//            return null;
//        }

//        item.Title = book.Title;
//        item.AuthorId = book.AuthorId;
//        item.Price = book.Price;

//        _db.Entry(item).State = EntityState.Modified;
//        await _db.SaveChangesAsync();

//        return item;
//    }

//    public async Task<TblBook?> PatchBook(int id, TblBook book)
//    {
//        var item = await _db.TblBooks
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);
//        if (item is null)
//        {
//            return null;
//        }

//        if (!string.IsNullOrEmpty(book.Title))
//        {
//            item.Title = book.Title;
//        }
//        if (book.AuthorId > 0)
//        {
//            item.AuthorId = book.AuthorId;
//        }
//        if (book.Price > 0)
//        {
//            item.Price = book.Price;
//        }

//        _db.Entry(item).State = EntityState.Modified;
//        await _db.SaveChangesAsync();

//        return item;
//    }

//    public async Task<TblBook?> DeleteBook(int id)
//    {
//        var item = await _db.TblBooks
//            .AsNoTracking()
//            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);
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

namespace BookNLayer.Domain.Features.BookFeature;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Result<List<TblBook>>> GetBooks()
    {
        List<TblBook> lst = await _db.TblBooks
            .AsNoTracking()
            .Where(x => x.DeleteFlag == false)
            .ToListAsync();

        // Wrap the list inside Result<T>.Success(...)
        return Result<List<TblBook>>.Success(lst);
    }

    public async Task<Result<TblBook>> GetBook(int id)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);

        if (item is null)
        {
            // Instead of returning null, explain why it failed + set ResultStatus.NotFound
            return Result<TblBook>.Failure("Book not found.", ResultStatus.NotFound);
        }

        return Result<TblBook>.Success(item);
    }

    public async Task<Result<TblBook>> CreateBook(BookRequest request)
    {
        // Business validation example: return ValidationError instead of crashing or saving bad data
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result<TblBook>.Failure("Book title is required.", ResultStatus.ValidationError);
        }
        if (request.Price <= 0)
        {
            return Result<TblBook>.Failure("Price must be greater than 0.", ResultStatus.ValidationError);
        }

        var book = new TblBook
        {
            Title = request.Title,
            AuthorId = request.AuthorId,
            Price = request.Price,
            DeleteFlag = false
        };

        await _db.TblBooks.AddAsync(book);
        await _db.SaveChangesAsync();

        return Result<TblBook>.Success(book, "Book created successfully.");
    }

    public async Task<Result<TblBook>> UpdateBook(int id, BookRequest request)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result<TblBook>.Failure("Book not found.", ResultStatus.NotFound);
        }

        item.Title = request.Title;
        item.AuthorId = request.AuthorId;
        item.Price = request.Price;

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return Result<TblBook>.Success(item, "Book updated successfully.");
    }

    public async Task<Result<TblBook>> PatchBook(int id, BookPatchRequest request)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result<TblBook>.Failure("Book not found.", ResultStatus.NotFound);
        }

        if (!string.IsNullOrEmpty(request.Title))
        {
            item.Title = request.Title;
        }
        if (request.AuthorId is > 0)
        {
            item.AuthorId = request.AuthorId.Value;
        }
        if (request.Price is > 0)
        {
            item.Price = request.Price.Value;
        }

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return Result<TblBook>.Success(item, "Book updated successfully.");
    }

    public async Task<Result> DeleteBook(int id)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);

        if (item is null)
        {
            return Result.Failure("Book not found.", ResultStatus.NotFound);
        }

        item.DeleteFlag = true;
        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        // Non-generic Result.Success (no Data needed for delete)
        return Result.Success("Book deleted successfully.");
    }
}