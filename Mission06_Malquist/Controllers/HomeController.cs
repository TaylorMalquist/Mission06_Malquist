using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission06_Malquist.Models;

namespace Mission06_Malquist.Controllers
{
    public class HomeController : Controller
    {

        private MovieContext _movieContext;

        public HomeController(MovieContext temp) //Constructor
        { 
            _movieContext = temp;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Joel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddMovie(movie response) 
        {
            _movieContext.Movies.Add(response); //Add record to the database
            _movieContext.SaveChanges();

            return View("Confirmation");
        }
    }
}
