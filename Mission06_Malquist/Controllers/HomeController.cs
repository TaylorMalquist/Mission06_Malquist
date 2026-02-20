using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

            ViewBag.Categories = _movieContext.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();

            return View("AddMovie", new movie());
        }

        [HttpPost]
        public IActionResult AddMovie(movie response) 
        {
            if (ModelState.IsValid)
            {
                _movieContext.Movies.Add(response); //Add record to the database
                _movieContext.SaveChanges();

                return View("Confirmation");
            }
            else //Invalid Data
            {
                ViewBag.Categories = _movieContext.Categories
                .OrderBy(x => x.CategoryName)
                .ToList(); 

                return View(response);
            }
        }

        public IActionResult MovieCollection()
        {
            var movies = _movieContext.Movies.Include(x => x.Category).ToList();

            return View(movies);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movieToEdit = _movieContext.Movies
                .Single(x => x.movieId == id);

            ViewBag.Categories = _movieContext.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();

            return View("AddMovie", movieToEdit);
        }

        [HttpPost]
        public IActionResult Edit(movie updatedInfo)
        {
            _movieContext.Update(updatedInfo);
            _movieContext.SaveChanges();

            return RedirectToAction("MovieCollection");
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var recordToDelete = _movieContext.Movies
                .Single(x => x.movieId == id);

            return View(recordToDelete);
        }

        [HttpPost]
        public IActionResult Delete(movie movie)
        {
            _movieContext.Movies.Remove(movie);
            _movieContext.SaveChanges();

            return RedirectToAction("MovieCollection");
        }
    }
}
