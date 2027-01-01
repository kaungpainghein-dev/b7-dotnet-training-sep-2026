using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Sep2026IhttpclientSample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BirdController : ControllerBase
{

    private readonly IHttpClientFactory _httpClientFactory;
    
    // to use the value from appsettings.json with 'GetSection().Value'
    private readonly IConfiguration _configuration;

    public BirdController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    // Normal HTTPCLIENT build style
    //private readonly HttpClient client;
    //public BirdController()
    //{
    //    client = new HttpClient();
    //}

    // require to put the method name, if not then it's will show Ambiguous error
    [HttpGet]
    public async Task<IActionResult> GetBirdsAsync()
    {
        HttpClient client = _httpClientFactory.CreateClient();
        // It's can be nullable so that's why set '!' at the Value
        client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
        var response =  await client.GetAsync("/birds");

        // if its return 404 then it's will return that which empty
        // this is what the other api response
        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }

        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync();

            List<ThirdPartyBirdResponse> thirdPartyBirds = JsonConvert.DeserializeObject<List<ThirdPartyBirdResponse>(json);
            List<BirdResponse> birds = thirdPartyBirds.Select(x => new BirdResponse
            {
                BirdId = x.Id,
                BirdName = x.BirdMyanmarName,
                BirdDescription = x.Description
            }).ToList();

            return Ok(birds);
        }
    }
}

public class BirdResponse
{
    public int BirdId { get; set; }
    public string BirdName { get; set; }
    public string BirdDescription { get; set; }

}

// This is using third party API so need to do the conversation
// these BirdName and BirdDescription are not match where it's BirdMyanmarName and Description in third party API
// ( To do that , copied from the third party API response, and 
// go to 'Edit' > 'Paste Special' > 'Paset JSON as Classes' )  then it's will generate 'Rootobject'
public class ThirdPartyBirdResponse
{
    public int Id { get; set; }
    public string BirdMyanmarName { get; set; }
    public string BirdEnglishName { get; set; }

    public string Description { get; set; }

    public string ImagePath { get; set; }

}
