// See https://aka.ms/new-console-template for more information
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

// HTTP Client - to call API from others, then can do CRUD
Console.WriteLine("Hello, World!");

HttpClient client = new HttpClient();


HttpResponseMessage responseGet = await client.GetAsync("https://burma-project-ideas.vercel.app/art-gallery");
if (responseGet.IsSuccessStatusCode)
{
    string jsonStr = await responseGet.Content.ReadAsStringAsync();
    Console.WriteLine(jsonStr);
}

HttpResponseMessage responseGetById = await client.GetAsync("https://burma-project-ideas.vercel.app/art-gallery/1");
if (responseGetById.IsSuccessStatusCode)
{
    string jsonStr = await responseGetById.Content.ReadAsStringAsync();
    Console.WriteLine(jsonStr);
}

HttpResponseMessage responseDelete = await client.DeleteAsync("https://burma-project-ideas.vercel.app/art-gallery/1");


//await client.GetAsync("https://burma-project-ideas.vercel.app/art-gallery/1");
// without 'await' it's not going to wait for the response and will continue executing the next lines of code immediately.
// This can lead to unexpected behavior if you try to use the response before it's available.

// currently, we don't know what response will arrive so let's put that in 'response' variable.

// hold Ctrl+. and it's will make suggestion for 'HttpResponseMessage'.



ArtCreateRequest request = new ArtCreateRequest
{

      ArtName = "HEAVEN",
      ArtDescription = "သူငယ်ချင်း အတွက် အမှတ်တရ ဆွဲပေးထားတာပါ",
      ArtImageUrl = "https://burma-project-ideas.vercel.app/art-gallery/1.jpg"

};
// Convert C# obj to JSON string
string jsonCreateRequest = JsonSerializer.Serialize(request);
StringContent content = new StringContent(jsonCreateRequest, System.Text.Encoding.UTF8, Application.Json);
var responseCreate = await client.PostAsync("https://burma-project-ideas.vercel.app/art-gallery", content);
if(responseCreate.IsSuccessStatusCode)
{
    string jsonStr = await responseCreate.Content.ReadAsStringAsync();
    Console.WriteLine(jsonStr);
}


Console.WriteLine();
Console.WriteLine($"Status Code: {(int)responseCreate.StatusCode}");
Console.WriteLine($"Status: {responseCreate.StatusCode}");
Console.WriteLine($"Response: {responseCreate}");


Console.WriteLine("...");
Console.ReadLine();




//{
//    "Artist": {
//        "ArtistId": 1,
//    "ArtistName": "M Marina",
//    "Social": [
//      {
//            "Name": "facebook",
//        "Link": "https://www.facebook.com/profile.php?id=100090137542974"
//      },
//      {
//            "Name": "instagram",
//        "Link": ""
//      }
//    ],
//    "ArtistImageUrl": "https://burma-project-ideas.vercel.app/art-gallery/profile/1.jpg"
//    },
//  "Arts": [
//    {
//        "ArtId": 1,
//      "ArtName": "Marina",
//      "ArtDescription": "သူငယ်ချင်း အတွက် အမှတ်တရ ဆွဲပေးထားတာပါ",
//      "ArtImageUrl": "https://burma-project-ideas.vercel.app/art-gallery/1.jpg"
//    },
//    {
//        "ArtId": 2,
//      "ArtName": "Kudae",
//      "ArtDescription": "သူငယ်ချင်း အတွက် အမှတ်တရ ဆွဲပေးထားတာပါ",
//      "ArtImageUrl": "https://burma-project-ideas.vercel.app/art-gallery/2.jpg"
//    }
//  ]
//}


// At the top, there is an 'Edit' > 'Paste Special' > 'Paste JSON as Classes' ( Copy the JSON from the API first before do this )
public class ArtCreateRequest
{
    //public int ArtId { get; set; }
    public string ArtName { get; set; }
    public string ArtDescription { get; set; }
    public string ArtImageUrl { get; set; }
}
