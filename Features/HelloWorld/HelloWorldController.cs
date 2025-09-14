using Microsoft.AspNetCore.Mvc;

namespace FirstApp.Features.HelloWorld
{
    [Route("hello")]
    public class HelloWorldController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            ViewData["Message"] = "Hello from feature-folder MVC!";
            return View();
        }

        [HttpGet("welcome/{name?}/{numTimes:int?}")]
        public IActionResult Welcome(string? name = "Student", int? numTimes = 1)
        {
            ViewData["Name"] = name ?? "Student";
            ViewData["NumTimes"] = numTimes ?? 1;
            return View();
        }
    }
}
