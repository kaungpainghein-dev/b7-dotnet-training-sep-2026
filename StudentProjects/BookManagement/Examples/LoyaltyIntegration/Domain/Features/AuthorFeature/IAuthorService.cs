//using Book.DataAccess.AppDbContextModels;

//namespace Book.Domain.Features.AuthorFeature
//{
//    public interface IAuthorService
//    {
//        Task<TblAuthor> CreateAuthor(TblAuthor author);
//        Task<TblAuthor?> DeleteAuthor(int id);
//        Task<TblAuthor?> GetAuthor(int id);
//        Task<List<TblAuthor>> GetAuthors();
//        Task<TblAuthor?> PatchAuthor(int id, TblAuthor author);
//        Task<TblAuthor?> UpdateAuthor(int id, TblAuthor author);
//    }
//}

using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;

namespace Book.Domain.Features.AuthorFeature
{
    public interface IAuthorService
    {
        // Operations that return data use Result<T>
        Task<Result<List<TblAuthor>>> GetAuthors();
        Task<Result<TblAuthor>> GetAuthor(int id);
        Task<Result<TblAuthor>> CreateAuthor(AuthorRequest request);
        Task<Result<TblAuthor>> UpdateAuthor(int id, AuthorRequest request);
        Task<Result<TblAuthor>> PatchAuthor(int id, AuthorRequest request);

        // Delete doesn't need to return data, so non-generic Result is enough
        Task<Result> DeleteAuthor(int id);
    }
}