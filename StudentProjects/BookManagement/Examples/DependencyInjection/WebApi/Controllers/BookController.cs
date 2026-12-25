//using Book.DataAccess.AppDbContextModels;
//using BookNLayer.Domain.Features.BookFeature;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace BookNLayer.Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class BookController : ControllerBase
//    {
//        private readonly IBookService _bookService;

//        public BookController(IBookService bookService)
//        {
//            _bookService = bookService;
//        }




//        // private readonly BookService _bookService = new BookService();

//        [HttpGet]
//        public async Task<IActionResult> GetBooks()
//        {
//            var lst = await _bookService.GetBooks();
//            return Ok(lst);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetBook(int id)
//        {
//            var item = await _bookService.GetBook(id);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok(item);
//        }

//        [HttpPost]
//        public async Task<IActionResult> CreateBook(TblBook book)
//        {
//            var model = await _bookService.CreateBook(book);
//            return Ok(model);
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateBook(int id, TblBook book)
//        {
//            var item = await _bookService.UpdateBook(id, book);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok(item);
//        }

//        [HttpPatch("{id}")]
//        public async Task<IActionResult> PatchBook(int id, TblBook book)
//        {
//            var item = await _bookService.PatchBook(id, book);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok(item);
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteBook(int id)
//        {
//            var item = await _bookService.DeleteBook(id);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok();
//        }
//    }
//}


using Book.DataAccess.AppDbContextModels;
using Book.Domain.Common;
using BookNLayer.Domain.Features.BookFeature;
using Microsoft.AspNetCore.Mvc;

namespace BookNLayer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks()
        {
            var result = await _bookService.GetBooks();
            return HandleResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var result = await _bookService.GetBook(id);
            return HandleResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookRequest request)
        {
            var result = await _bookService.CreateBook(request);
            return HandleResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, BookRequest request)
        {
            var result = await _bookService.UpdateBook(id, request);
            return HandleResult(result);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchBook(int id, BookPatchRequest request)
        {
            var result = await _bookService.PatchBook(id, request);
            return HandleResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _bookService.DeleteBook(id);
            return HandleResult(result);
        }

        // Translates ResultStatus into the matching HTTP status code (200, 400, 404, 409, 500)
        // Notice both Result and Result<T> inherit from Result, so one helper handles all endpoints!
        private IActionResult HandleResult(Result result)
        {
            return result.Status switch
            {
                ResultStatus.Success => Ok(result),
                ResultStatus.NotFound => NotFound(result),
                ResultStatus.ValidationError => BadRequest(result),
                ResultStatus.Conflict => Conflict(result),
                _ => StatusCode(500, result)
            };
        }
    }
}