using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;

namespace BookNLayer.Domain.Features.BookFeature
{
    public interface IBookService
    {
        //Task<TblBook> CreateBook(TblBook book);
        //Task<TblBook?> DeleteBook(int id);
        //Task<TblBook?> GetBook(int id);
        //Task<List<TblBook>> GetBooks();
        //Task<TblBook?> PatchBook(int id, TblBook book);
        //Task<TblBook?> UpdateBook(int id, TblBook book);

        // Operations that return data use Result<T>
        // Operations that return data use Result<T>
        Task<Result<List<TblBook>>> GetBooks();
        Task<Result<TblBook>> GetBook(int id);
        Task<Result<TblBook>> CreateBook(BookRequest request);
        Task<Result<TblBook>> UpdateBook(int id, BookRequest request);
        Task<Result<TblBook>> PatchBook(int id, BookPatchRequest request);
        // Delete doesn't need to return data, so non-generic Result is enough
        Task<Result> DeleteBook(int id);

    }
}