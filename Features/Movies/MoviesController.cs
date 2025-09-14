using Microsoft.AspNetCore.Mvc;

namespace FirstApp.Features.Movies
{
    [Route("movies")]
    public class MoviesController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            var movies = new[] {
                new { Id = 1, Title = "Contoso: The Movie" },
                new { Id = 2, Title = "Razor Return" }
            };
            return View(movies);
        }

        [HttpGet("details/{id:int}")]
        public IActionResult Details(int id)
        {
            var movie = new { Id = id, Title = $"Movie #{id}" };
            return View(movie);
        }
    }
}
