using Microsoft.AspNetCore.Mvc;

namespace Sep2026.MvcApp.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult StudentList()
        {
            ViewBag.TestName = "Mg Mg";
            ViewData["TestName2"] = "Ma Ma";

            StudentResponse response = new StudentResponse()
            {
                FullName = "Testing"
            };

            return View(response);
        }
    }

    public class StudentResponse
    {
        public string FullName { get; set; }
    }
}
