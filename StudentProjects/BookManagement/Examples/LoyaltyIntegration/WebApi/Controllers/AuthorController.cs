//using Book.DataAccess.AppDbContextModels;
//using Book.Domain.Features.AuthorFeature;
//using Microsoft.AspNetCore.Mvc;

//namespace Book.Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthorController : ControllerBase
//    {
//        private readonly IAuthorService _authorService;

//        public AuthorController(IAuthorService authorService)
//        {
//            _authorService = authorService;
//        }



//        //private readonly AuthorService _authorService = new AuthorService();

//        [HttpGet]
//        public async Task<IActionResult> GetAuthors()
//        {
//            var lst = await _authorService.GetAuthors();
//            return Ok(lst);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetAuthor(int id)
//        {
//            var item = await _authorService.GetAuthor(id);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok(item);
//        }

//        [HttpPost]
//        public async Task<IActionResult> CreateAuthor(TblAuthor author)
//        {
//            var model = await _authorService.CreateAuthor(author);
//            return Ok(model);
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateAuthor(int id, TblAuthor author)
//        {
//            var item = await _authorService.UpdateAuthor(id, author);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok(item);
//        }

//        [HttpPatch("{id}")]
//        public async Task<IActionResult> PatchAuthor(int id, TblAuthor author)
//        {
//            var item = await _authorService.PatchAuthor(id, author);
//            if (item is null)
//            {
//                return NotFound();
//            }

//            return Ok(item);
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteAuthor(int id)
//        {
//            var item = await _authorService.DeleteAuthor(id);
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
using Book.Domain.Features.AuthorFeature;
using Microsoft.AspNetCore.Mvc;

namespace Book.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            var result = await _authorService.GetAuthors();
            return HandleResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthor(int id)
        {
            var result = await _authorService.GetAuthor(id);
            return HandleResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthor(AuthorRequest request)
        {
            var result = await _authorService.CreateAuthor(request);
            return HandleResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(int id, AuthorRequest request)
        {
            var result = await _authorService.UpdateAuthor(id, request);
            return HandleResult(result);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchAuthor(int id, AuthorRequest request)
        {
            var result = await _authorService.PatchAuthor(id, request);
            return HandleResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var result = await _authorService.DeleteAuthor(id);
            return HandleResult(result);
        }

        // Translates ResultStatus into the matching HTTP status code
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