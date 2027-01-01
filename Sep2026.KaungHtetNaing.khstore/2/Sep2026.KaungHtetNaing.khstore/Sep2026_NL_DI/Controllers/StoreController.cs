using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sep2026_NL_DI.Domain.Features.StoreFeature;

namespace Sep2026_NL_DI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        private readonly IStoreService _storeService;

        private readonly IConfiguration _configuration;

        // the Constructor Injection, it's come from  'builder.Services.AddScoped<IStoreService, FakeStoreService>();' where 
        // it's registered in Program.cs that shared
        public StoreController(IStoreService storeService, IConfiguration configuration)
        {
            _storeService = storeService;
            _configuration = configuration;
        }

        // Normal way to create instance of the object
        //public StoreController()
        //{
        //    _storeService = new StoreService();
        //}

        // https://localhost:3000/api/store
        [HttpGet]
        public async Task<IActionResult> storeList()
        {
            var testingValue = _configuration.GetSection("Testing").Value;
            var response = await _storeService.storeList();
            return Ok(response);
        }
    
    }
}
