using Microsoft.AspNetCore.Mvc;
using Mission06_Durfee.Models;

namespace Mission06_Durfee.Controllers
{
    public class MoviesController : Controller
    {
        private MovieContext _context;

        public MoviesController(MovieContext temp)
        {
            _context = temp;
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }

        public IActionResult List()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }


        [HttpPost]
        public IActionResult AddMovie(Movie response)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(response);
                _context.SaveChanges();

                return View("Confirmation", response);
            }

            return View(response);
        }
    }
}